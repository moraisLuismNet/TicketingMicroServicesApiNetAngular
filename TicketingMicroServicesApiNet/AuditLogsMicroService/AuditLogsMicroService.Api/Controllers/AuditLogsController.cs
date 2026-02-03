using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AuditLogsMicroService.Application.Interfaces.Persistence;
using AuditLogsMicroService.Domain.Entities;

namespace AuditLogsMicroService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AuditLogsController : ControllerBase
{
    private readonly IAuditLogRepository _auditLogRepository;

    public AuditLogsController(IAuditLogRepository auditLogRepository)
    {
        _auditLogRepository = auditLogRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var logs = await _auditLogRepository.GetAllAsync();
        return Ok(logs);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var log = await _auditLogRepository.GetByIdAsync(id);
        if (log == null) return NotFound();
        return Ok(log);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AuditLog auditLog)
    {
        auditLog.CreatedAt = DateTime.UtcNow;
        await _auditLogRepository.AddAsync(auditLog);
        await _auditLogRepository.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = auditLog.Id }, auditLog);
    }
}
