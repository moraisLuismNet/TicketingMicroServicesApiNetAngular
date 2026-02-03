using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NotificationsMicroService.Domain.Interfaces;

namespace NotificationsMicroService.Infrastructure.Services;

public class BrevoEmailService : IEmailService
{
    private readonly ILogger<BrevoEmailService> _logger;
    private readonly IConfiguration _configuration;
    private readonly HttpClient _httpClient;

    public BrevoEmailService(ILogger<BrevoEmailService> logger, IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
        _httpClient = new HttpClient();
    }

    public async Task<(bool Success, string? ErrorMessage)> SendEmailAsync(string to, string subject, string body)
    {
        var apiKey = _configuration["EmailConfiguration:BrevoApiKey"];
        var fromEmail = _configuration["EmailConfiguration:FromEmail"];
        var fromName = _configuration["EmailConfiguration:FromName"];

        if (string.IsNullOrEmpty(apiKey))
        {
            _logger.LogWarning("Brevo API Key is missing. Email not sent.");
            return (false, "Brevo API Key is missing.");
        }

        var requestBody = new
        {
            sender = new { name = fromName, email = fromEmail },
            to = new[] { new { email = to } },
            subject = subject,
            htmlContent = body
        };

        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.brevo.com/v3/smtp/email");
            request.Headers.Add("api-key", apiKey);
            request.Content = JsonContent.Create(requestBody);

            var response = await _httpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Email sent successfully via Brevo to {To}.", to);
                return (true, null);
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                _logger.LogError("Failed to send email via Brevo. Status: {StatusCode}, Error: {Error}", response.StatusCode, error);
                return (false, $"Brevo API Error: {response.StatusCode} - {error}");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while sending email via Brevo.");
            return (false, $"Internal Error: {ex.Message}");
        }
    }
}
