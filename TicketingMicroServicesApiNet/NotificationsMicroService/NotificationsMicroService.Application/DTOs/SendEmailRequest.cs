namespace NotificationsMicroService.Application.DTOs;

public record SendEmailRequest(
    string To,
    string Subject,
    string Body
);
