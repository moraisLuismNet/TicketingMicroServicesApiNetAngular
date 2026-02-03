using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketsMicroService.Application.DTOs.Ticket;
using TicketsMicroService.Application.DTOs.External;
using TicketsMicroService.Application.Interfaces.Persistence;
using TicketsMicroService.Domain.Entities;
using TicketsMicroService.Domain.Interfaces;
using TicketsMicroService.Domain.Enums;
using System.Net.Http.Headers;

namespace TicketsMicroService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TicketsController : ControllerBase
{
    private readonly ITicketRepository _ticketRepository;
    private readonly IStorageService _storageService;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public TicketsController(
        ITicketRepository ticketRepository, 
        IStorageService storageService, 
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration)
    {
        _ticketRepository = ticketRepository;
        _storageService = storageService;
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var tickets = await _ticketRepository.GetAllAsync();
        var ticketDtos = new List<TicketDTO>();
        var authHeader = Request.Headers["Authorization"].ToString();

        foreach (var ticket in tickets)
        {
            var dto = await MapToDto(ticket, authHeader);
            ticketDtos.Add(dto);
        }

        return Ok(ticketDtos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var ticket = await _ticketRepository.GetByIdAsync(id);
        if (ticket == null) return NotFound();
        
        var authHeader = Request.Headers["Authorization"].ToString();
        var dto = await MapToDto(ticket, authHeader);
        return Ok(dto);
    }

    private async Task<TicketDTO> MapToDto(Ticket ticket, string authHeader)
    {
        var dto = new TicketDTO
        {
            Id = ticket.Id,
            Title = ticket.Title,
            Description = ticket.Description,
            Priority = ticket.Priority,
            Status = ticket.Status,
            CreatorId = ticket.CreatorId,
            AssignedAgentId = ticket.AssignedAgentId,
            CreatedAt = ticket.CreatedAt,
            UpdatedAt = ticket.UpdatedAt,
            Attachments = ticket.Attachments.Select(a => new TicketAttachmentDTO
            {
                Id = a.Id,
                FileName = a.FileName,
                FilePath = a.FilePath,
                Url = a.Url,
                ContentType = a.ContentType,
                Size = a.Size,
                UploaderName = "Unknown", // Placeholder for now or fetch if needed
                CreatedAt = a.CreatedAt
            }).ToList()
        };

        // Fetch User Info
        var creator = await FetchUserAsync(ticket.CreatorId, authHeader);
        if (creator != null)
        {
            dto.CreatorName = creator.FullName;
            dto.CreatorEmail = creator.Email;
        }

        if (ticket.AssignedAgentId.HasValue)
        {
            var agent = await FetchUserAsync(ticket.AssignedAgentId.Value, authHeader);
            if (agent != null)
            {
                dto.AssignedAgentName = agent.FullName;
                dto.AssignedAgentEmail = agent.Email;
            }
        }

        return dto;
    }

    private async Task<UserDTO?> FetchUserAsync(int userId, string authHeader)
    {
        try
        {
            var client = _httpClientFactory.CreateClient();
            if (!string.IsNullOrEmpty(authHeader))
            {
                client.DefaultRequestHeaders.Authorization = AuthenticationHeaderValue.Parse(authHeader);
            }

            var usersUrl = _configuration["ServiceUrls:Users"] ?? "http://localhost:5007";
            var response = await client.GetAsync($"{usersUrl}/api/users/{userId}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<UserDTO>();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to fetch user {userId}: {ex.Message}");
        }
        return null;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTicketRequest request)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                        ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            return Unauthorized("User ID not found in token.");
        }

        var authHeader = Request.Headers["Authorization"].ToString();

        // 1. Create Ticket
        var ticket = new Ticket
        {
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            Status = TicketStatus.Open,
            CreatorId = userId,
            CreatedAt = DateTime.UtcNow
        };

        // Attachments are now handled by a separate endpoint

        await _ticketRepository.AddAsync(ticket);
        await _ticketRepository.SaveChangesAsync();

        // 3. Notify Creator
        var creator = await FetchUserAsync(userId, authHeader);
        if (creator != null)
        {
            await NotifyAsync(creator.Email, "Ticket Created", $"Hi {creator.FullName}, your ticket '{ticket.Title}' has been created successfully (ID: #{ticket.Id}).", authHeader);
        }

        // 4. Notify Agents
        var agents = await FetchAgentsAsync(authHeader);
        foreach (var agent in agents)
        {
            await NotifyAsync(agent.Email, "New Ticket Pending Assignment", $"A new ticket '{ticket.Title}' (ID: #{ticket.Id}) has been created and is waiting for assignment.", authHeader);
        }

        // 5. Audit Log (using DTO to avoid circular references during serialization)
        var ticketDto = await MapToDto(ticket, authHeader);
        await LogAuditAsync(userId, "Create", "Ticket", ticket.Id, null, JsonSerializer.Serialize(ticketDto), authHeader);

        return CreatedAtAction(nameof(GetById), new { id = ticket.Id }, ticketDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTicketRequest request)
    {
        var ticket = await _ticketRepository.GetByIdAsync(id);
        if (ticket == null) return NotFound();

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                        ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            return Unauthorized("User ID not found in token.");
        }

        var authHeader = Request.Headers["Authorization"].ToString();
        
        // Map current state to DTO for audit before update
        var oldTicketDto = await MapToDto(ticket, authHeader);
        var oldValues = JsonSerializer.Serialize(oldTicketDto);
        
        var oldStatus = ticket.Status;
        var oldAgentId = ticket.AssignedAgentId;

        if (request.Title != null) ticket.Title = request.Title;
        if (request.Description != null) ticket.Description = request.Description;
        if (request.Priority.HasValue) ticket.Priority = request.Priority.Value;
        if (request.Status.HasValue) ticket.Status = request.Status.Value;
        if (request.AssignedAgentId.HasValue) ticket.AssignedAgentId = request.AssignedAgentId.Value;

        ticket.UpdatedAt = DateTime.UtcNow;

        await _ticketRepository.SaveChangesAsync();

        // Notify creator if ticket is closed
        if (ticket.Status == TicketStatus.Closed && oldStatus != TicketStatus.Closed)
        {
            var creator = await FetchUserAsync(ticket.CreatorId, authHeader);
            if (creator != null)
            {
                await NotifyAsync(creator.Email, "Ticket Closed", $"Your ticket '{ticket.Title}' (ID: #{ticket.Id}) has been closed.", authHeader);
            }
        }

        // Notify creator if agent is assigned
        if (ticket.AssignedAgentId.HasValue && ticket.AssignedAgentId != oldAgentId)
        {
             var creator = await FetchUserAsync(ticket.CreatorId, authHeader);
             var agent = await FetchUserAsync(ticket.AssignedAgentId.Value, authHeader);
             if (creator != null && agent != null)
             {
                 await NotifyAsync(creator.Email, "Agent Assigned", $"Agent {agent.FullName} has been assigned to your ticket '{ticket.Title}'.", authHeader);
             }
        }

        // Map new state to DTO for audit
        var newTicketDto = await MapToDto(ticket, authHeader);
        await LogAuditAsync(userId, "Update", "Ticket", ticket.Id, oldValues, JsonSerializer.Serialize(newTicketDto), authHeader);

        return Ok(newTicketDto);
    }

    [HttpPost("{ticketId}/attachments")]
    public async Task<IActionResult> UploadAttachment(int ticketId, IFormFile file)
    {
        var ticket = await _ticketRepository.GetByIdAsync(ticketId);
        if (ticket == null) return NotFound();

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                        ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            return Unauthorized("User ID not found in token.");
        }

        if (file == null || file.Length == 0) return BadRequest("No file uploaded.");

        using var stream = file.OpenReadStream();
        var url = await _storageService.UploadFileAsync(stream, file.FileName);

        var attachment = new TicketAttachment
        {
            FileName = file.FileName,
            Url = url,
            PublicId = Guid.NewGuid().ToString(),
            FilePath = url,
            ContentType = file.ContentType,
            Size = file.Length,
            UploaderId = userId,
            TicketId = ticketId,
            CreatedAt = DateTime.UtcNow
        };

        ticket.Attachments.Add(attachment);
        await _ticketRepository.SaveChangesAsync();

        return Ok(new TicketAttachmentDTO
        {
            Id = attachment.Id,
            FileName = attachment.FileName,
            FilePath = attachment.FilePath,
            Url = attachment.Url,
            ContentType = attachment.ContentType,
            Size = attachment.Size,
            UploaderName = "You", // Since the current user uploaded it
            CreatedAt = attachment.CreatedAt
        });
    }

    private async Task<IEnumerable<UserDTO>> FetchAgentsAsync(string authHeader)
    {
        try
        {
            var client = _httpClientFactory.CreateClient();
            if (!string.IsNullOrEmpty(authHeader))
            {
                client.DefaultRequestHeaders.Authorization = AuthenticationHeaderValue.Parse(authHeader);
            }

            // Role 1 is Agent
            var usersUrl = _configuration["ServiceUrls:Users"] ?? "http://localhost:5007";
            var response = await client.GetAsync($"{usersUrl}/api/users?role=1");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<IEnumerable<UserDTO>>() ?? Enumerable.Empty<UserDTO>();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to fetch agents: {ex.Message}");
        }
        return Enumerable.Empty<UserDTO>();
    }

    private async Task NotifyAsync(string toEmail, string subject, string body, string authHeader)
    {
        try
        {
            var client = _httpClientFactory.CreateClient();
            if (string.IsNullOrEmpty(authHeader)) return;

            client.DefaultRequestHeaders.Authorization = AuthenticationHeaderValue.Parse(authHeader);

            var notificationRequest = new SendEmailRequest(
                To: toEmail,
                Subject: subject,
                Body: body
            );

            var notificationsUrl = _configuration["ServiceUrls:Notifications"] ?? "http://localhost:5278";
            var response = await client.PostAsJsonAsync($"{notificationsUrl}/api/notifications/send-email", notificationRequest);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Notification failed: {response.StatusCode} - {error}");
            }
        }
        catch (Exception ex)
        {
            // Log error but don't fail the main request
            Console.WriteLine($"Notification exception: {ex.Message}");
        }
    }

    private async Task LogAuditAsync(int userId, string action, string entity, int recordId, string? oldValues, string newValues, string authHeader)
    {
        try
        {
            var client = _httpClientFactory.CreateClient();
            if (!string.IsNullOrEmpty(authHeader))
            {
                client.DefaultRequestHeaders.Authorization = AuthenticationHeaderValue.Parse(authHeader);
            }

            var auditRequest = new CreateAuditLogRequest
            {
                EntityName = entity,
                Action = action,
                RecordId = recordId,
                OldValues = oldValues ?? "{}",
                NewValues = newValues,
                UserId = userId
            };

            var auditLogsUrl = _configuration["ServiceUrls:AuditLogs"] ?? "http://localhost:5001";
            await client.PostAsJsonAsync($"{auditLogsUrl}/api/auditlogs", auditRequest);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Audit log failed: {ex.Message}");
        }
    }
}
