using LMS.Application.Common.Interfaces;

namespace LMS.Infrastructure.Services;

// Placeholder — wire up SMTP/SendGrid in production
public class EmailService : IEmailService
{
    public Task SendAsync(string to, string subject, string body, CancellationToken ct = default)
    {
        // TODO: implement email provider
        return Task.CompletedTask;
    }
}
