using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using TeachMeWrong.Api.Configurations.Settings;
using TeachMeWrong.Api.Exceptions;

namespace TeachMeWrong.Api.Services;

#pragma warning disable SYSLIB0013 // SmtpClient is obsolete but is the requested transport for this project.
public sealed class SmtpEmailSender : IEmailSender
{
    private readonly SmtpSettings _settings;
    private readonly ILogger<SmtpEmailSender> _logger;

    public SmtpEmailSender(IOptions<SmtpSettings> options, ILogger<SmtpEmailSender> logger)
    {
        _settings = options.Value;
        _logger = logger;
    }

    public bool IsConfigured => _settings.IsConfigured;

    public async Task SendAsync(string toEmail, string subject, string htmlBody, CancellationToken cancellationToken = default)
    {
        EnsureConfigured();

        try
        {
            var from = string.IsNullOrWhiteSpace(_settings.FromName)
                ? new MailAddress(_settings.FromAddress)
                : new MailAddress(_settings.FromAddress, _settings.FromName);

            using var message = new MailMessage
            {
                From = from,
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true,
            };
            message.To.Add(new MailAddress(toEmail));

            using var client = new SmtpClient(_settings.Host, _settings.Port)
            {
                EnableSsl = _settings.UseSsl,
                Timeout = Math.Max(1, _settings.TimeoutSeconds) * 1000,
                DeliveryMethod = SmtpDeliveryMethod.Network,
            };

            if (!string.IsNullOrWhiteSpace(_settings.Username))
            {
                client.Credentials = new NetworkCredential(_settings.Username, _settings.Password);
            }

            await client.SendMailAsync(message, cancellationToken);
        }
        catch (SmtpFailedRecipientException ex)
        {
            _logger.LogError(ex, "SMTP recipient was rejected for {Recipient}", toEmail);
            throw new AppException(
                "Email delivery failed. Check SMTP configuration.",
                HttpStatusCode.BadGateway,
                errorCode: "SMTP_SEND_FAILED");
        }
        catch (SmtpException ex)
        {
            _logger.LogError(ex, "SMTP delivery failed for {Recipient}", toEmail);
            throw new AppException(
                "Email delivery failed. Check SMTP configuration.",
                HttpStatusCode.BadGateway,
                errorCode: "SMTP_SEND_FAILED");
        }
        catch (FormatException ex)
        {
            _logger.LogError(ex, "SMTP address configuration is invalid");
            throw new AppException(
                "SMTP address configuration is invalid.",
                HttpStatusCode.ServiceUnavailable,
                errorCode: "SMTP_NOT_CONFIGURED");
        }
    }

    private void EnsureConfigured()
    {
        if (!IsConfigured)
        {
            throw new AppException(
                "SMTP is not configured. Set Smtp:Host, Smtp:Port and Smtp:FromAddress before requesting account emails.",
                HttpStatusCode.ServiceUnavailable,
                errorCode: "SMTP_NOT_CONFIGURED");
        }

        if (!string.IsNullOrWhiteSpace(_settings.Username) && string.IsNullOrWhiteSpace(_settings.Password))
        {
            throw new AppException(
                "SMTP is not configured: a password is required when SMTP username is set.",
                HttpStatusCode.ServiceUnavailable,
                errorCode: "SMTP_NOT_CONFIGURED");
        }
    }
}
#pragma warning restore SYSLIB0013
