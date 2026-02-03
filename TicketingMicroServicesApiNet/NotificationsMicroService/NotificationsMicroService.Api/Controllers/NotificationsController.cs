using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NotificationsMicroService.Application.DTOs;
using NotificationsMicroService.Application.Interfaces.Persistence;
using NotificationsMicroService.Domain.Entities;
using NotificationsMicroService.Domain.Interfaces;

namespace NotificationsMicroService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly INotificationRepository _notificationRepository;
    private readonly IEmailService _emailService;

    public NotificationsController(INotificationRepository notificationRepository, IEmailService emailService)
    {
        _notificationRepository = notificationRepository;
        _emailService = emailService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var notifications = await _notificationRepository.GetAllAsync();
        return Ok(notifications);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var notification = await _notificationRepository.GetByIdAsync(id);
        if (notification == null) return NotFound();
        return Ok(notification);
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetByUserId(int userId)
    {
        var notifications = await _notificationRepository.GetByUserIdAsync(userId);
        return Ok(notifications);
    }

    [HttpPost("send-email")]
    public async Task<IActionResult> SendEmail([FromBody] SendEmailRequest request)
    {
        // Create notification record
        var notification = new Notification
        {
            UserId = 0, // Could be enhanced to accept UserId
            Title = request.Subject,
            Message = request.Body,
            IsRead = false,
            Status = "Pending"
        };

        await _notificationRepository.AddAsync(notification);
        await _notificationRepository.SaveChangesAsync();

        // Send email
        var result = await _emailService.SendEmailAsync(request.To, request.Subject, request.Body);

        // Update notification status
        notification.Status = result.Success ? "Sent" : "Failed";
        notification.ErrorMessage = result.ErrorMessage;

        await _notificationRepository.UpdateAsync(notification);
        await _notificationRepository.SaveChangesAsync();

        if (result.Success)
        {
            return Ok(new { message = "Email sent successfully" });
        }

        return BadRequest(new { message = "Failed to send email", error = result.ErrorMessage });
    }
}
