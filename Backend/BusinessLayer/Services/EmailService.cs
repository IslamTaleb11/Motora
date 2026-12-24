using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.Json;

namespace BusinessLayer.Services;

public class EmailService
{
    private readonly SmtpSettings _settings;
    private readonly string _frontendUrl;
    private readonly ILogger<EmailService> _logger;
    private static readonly HttpClient BrevoClient = new();
    private readonly string? _brevoApiKey;
    private readonly string _brevoApiUrl;

    public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
    {
        _logger = logger;
        _brevoApiKey = FirstConfiguredValue(
            configuration["BrevoSettings:ApiKey"],
            configuration["BREVO_API_KEY"]);
        _brevoApiUrl = FirstConfiguredValue(
            configuration["BrevoSettings:ApiUrl"],
            "https://api.brevo.com/v3/smtp/email")!;

        // SMTP is only a fallback. Do not make SMTP credentials mandatory when
        // the production deployment is configured to use Brevo's HTTP API.
        var section = configuration.GetSection("SmtpSettings");
        _settings = new SmtpSettings
        {
            Host = section["Host"] ?? string.Empty,
            Port = int.TryParse(section["Port"], out var port) ? port : 587,
            Username = section["Username"] ?? string.Empty,
            Password = section["Password"] ?? string.Empty,
            FromEmail = section["FromEmail"] ?? string.Empty,
            FromName = section["FromName"] ?? "Motora"
        };
        _frontendUrl = configuration["FrontendUrl"] ?? throw new InvalidOperationException("FrontendUrl missing");
    }

    public async Task SendVerificationEmail(string toEmail, string token)
    {
        var verifyLink = $"{_frontendUrl}/verify-email?token={token}";
        var body = new EmailTemplateBuilder(_settings.FromName, _frontendUrl)
            .BuildVerificationEmail(verifyLink, toEmail);

        await SendEmail(toEmail, "Verify your email — Motora", body.Html, body.PlainText);
    }

    public async Task SendPasswordResetEmail(string toEmail, string token)
    {
        var resetLink = $"{_frontendUrl}/reset-password?token={token}";
        var body = new EmailTemplateBuilder(_settings.FromName, _frontendUrl)
            .BuildPasswordResetEmail(resetLink, toEmail);

        await SendEmail(toEmail, "Reset your password — Motora", body.Html, body.PlainText);
    }

    private async Task SendEmail(string toEmail, string subject, string htmlBody, string plainTextBody)
    {
        if (!string.IsNullOrWhiteSpace(_brevoApiKey))
        {
            await SendEmailThroughBrevoApi(toEmail, subject, htmlBody, plainTextBody);
            return;
        }

        if (string.IsNullOrWhiteSpace(_settings.Host) ||
            string.IsNullOrWhiteSpace(_settings.Username) ||
            string.IsNullOrWhiteSpace(_settings.Password) ||
            string.IsNullOrWhiteSpace(_settings.FromEmail))
        {
            throw new InvalidOperationException(
                "Email delivery is not configured. Set BrevoSettings:ApiKey (or BREVO_API_KEY), or complete SmtpSettings.");
        }

        using var client = new SmtpClient();
        try
        {
            // Do not block on async MailKit operations. Blocking here can exhaust
            // ASP.NET request threads and hides the original SMTP exception in an
            // AggregateException, making registration appear to hang or fail.
            await client.ConnectAsync(_settings.Host, _settings.Port, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(_settings.Username, _settings.Password);

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_settings.FromName, _settings.FromEmail));
            message.To.Add(MailboxAddress.Parse(toEmail));
            message.Subject = subject;

            // Multipart/alternative so email clients pick the best available format.
            var builder = new BodyBuilder
            {
                TextBody = plainTextBody,
                HtmlBody = htmlBody,
            };
            message.Body = builder.ToMessageBody();

            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SMTP delivery failed for verification/reset email to {Recipient} using {Host}:{Port}",
                toEmail, _settings.Host, _settings.Port);
            throw;
        }
    }

    private static string? FirstConfiguredValue(params string?[] values) =>
        values.FirstOrDefault(value => !string.IsNullOrWhiteSpace(value))?.Trim();

    private async Task SendEmailThroughBrevoApi(string toEmail, string subject, string htmlBody, string plainTextBody)
    {
        var payload = new
        {
            sender = new { name = _settings.FromName, email = _settings.FromEmail },
            to = new[] { new { email = toEmail } },
            subject,
            htmlContent = htmlBody,
            textContent = plainTextBody
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, _brevoApiUrl)
        {
            Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
        };
        request.Headers.Add("api-key", _brevoApiKey);

        try
        {
            using var response = await BrevoClient.SendAsync(request);
            if (response.IsSuccessStatusCode)
                return;

            var responseBody = await response.Content.ReadAsStringAsync();
            _logger.LogError("Brevo API rejected email to {Recipient} with status {StatusCode}: {ResponseBody}",
                toEmail, (int)response.StatusCode, responseBody);
            throw new InvalidOperationException($"Brevo API rejected the email ({(int)response.StatusCode}).");
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            _logger.LogError(ex, "Brevo API delivery failed for email to {Recipient} using {Endpoint}",
                toEmail, _brevoApiUrl);
            throw;
        }
    }
}

public class EmailTemplateBuilder
{
    private readonly string _fromName;
    private readonly string _frontendUrl;

    public EmailTemplateBuilder(string fromName, string frontendUrl)
    {
        _fromName = fromName;
        _frontendUrl = frontendUrl;
    }

    public (string Html, string PlainText) BuildVerificationEmail(string verifyLink, string toEmail)
    {
        var plain = $"""
        Hi there,

        Thanks for creating your {_fromName} account.

        To get started, please verify your email address by clicking the link below:

        {verifyLink}

        Once your email is verified, you’ll be able to log in and start using {_fromName}.

        This verification link expires in 24 hours.

        If you didn’t create an account with {_fromName}, you can safely ignore this email. No action is needed.

        Thanks,
        The {_fromName} Team
        """;

        var html = $$"""
        <!DOCTYPE html>
        <html lang="en">
        <head>
            <meta charset="UTF-8">
            <meta name="viewport" content="width=device-width, initial-scale=1.0">
            <meta name="color-scheme" content="light">
            <meta name="supported-color-schemes" content="light">
            <title>Verify your email — {{_fromName}}</title>
            <style>
                @media only screen and (max-width: 520px) {
                    .container { width: 100% !important; }
                    .content { padding: 0 24px !important; }
                    .button-cell { padding: 18px 16px !important; }
                }
            </style>
        </head>
        <body style="margin:0;padding:0;background-color:#f6f7f9;-webkit-text-size-adjust:100%;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Oxygen,Ubuntu,sans-serif;color:#17202a;">
            <!-- Preheader for clients that display the first lines of the email -->
            <div style="display:none;max-height:0;overflow:hidden;opacity:0;color:transparent;line-height:1px;font-size:1px;">
                Verify your email address to finish creating your {{_fromName}} account.
            </div>
            <table role="presentation" cellspacing="0" cellpadding="0" border="0" width="100%" style="background-color:#f6f7f9;">
                <tr>
                    <td align="center" style="padding:40px 20px;">
                        <table role="presentation" class="container" cellspacing="0" cellpadding="0" border="0" width="100%" style="max-width:480px;width:100%;background-color:#ffffff;border-radius:16px;box-shadow:0 8px 30px rgba(23,32,42,0.08);overflow:hidden;">
                            <!-- Header -->
                            <tr>
                                <td class="header" style="padding:38px 40px 30px;text-align:center;border-bottom:1px solid #eef1f4;">
                                    <div style="display:inline-flex;align-items:center;justify-content:center;gap:10px;">
                                        <span style="display:inline-block;width:38px;height:38px;line-height:38px;text-align:center;background-color:#2563eb;color:#ffffff;border-radius:10px;font-size:20px;font-weight:800;letter-spacing:0;">M</span>
                                        <span style="font-size:18px;font-weight:800;letter-spacing:2.5px;color:#17202a;">MOTORA</span>
                                    </div>
                                </td>
                            </tr>

                            <!-- Main content -->
                            <tr>
                                <td class="content" style="padding:38px 40px 34px;">
                                    <p style="margin:0 0 10px;font-size:14px;line-height:1.5;font-weight:700;letter-spacing:1.2px;text-transform:uppercase;color:#2563eb;">Welcome to {{_fromName}}</p>
                                    <h1 style="margin:0 0 16px;font-size:28px;line-height:1.25;font-weight:800;letter-spacing:-0.6px;color:#17202a;">Verify your email address</h1>
                                    <p style="margin:0 0 12px;font-size:16px;line-height:1.65;color:#4b5563;">Hi there,</p>
                                    <p style="margin:0 0 28px;font-size:16px;line-height:1.65;color:#4b5563;">Thanks for creating your {{_fromName}} account. To get started, please confirm your email address by using the button below.</p>

                                    <!-- CTA -->
                                    <div style="text-align:center;margin:0 0 30px;">
                                        <table role="presentation" cellspacing="0" cellpadding="0" border="0" width="100%" style="max-width:340px;margin:0 auto;">
                                            <tr>
                                                <td class="button-cell" align="center" bgcolor="#2563eb" style="border-radius:10px;mso-padding-alt:16px 28px;">
                                                    <a href="{{verifyLink}}" target="_blank" style="display:inline-block;min-width:230px;padding:16px 28px;font-size:16px;line-height:1.4;font-weight:700;color:#ffffff;text-decoration:none;border-radius:10px;box-shadow:0 5px 14px rgba(37,99,235,0.22);">Verify my email address</a>
                                                </td>
                                            </tr>
                                        </table>
                                    </div>

                                    <p style="margin:0 0 28px;font-size:14px;line-height:1.6;color:#6b7280;text-align:center;">Once your email is verified, you’ll be able to log in and start using {{_fromName}}.</p>

                                    <!-- Expiration notice -->
                                    <table role="presentation" cellspacing="0" cellpadding="0" border="0" width="100%" style="margin:0 0 26px;">
                                        <tr>
                                            <td style="padding:16px 18px;background-color:#eff6ff;border-left:4px solid #2563eb;border-radius:8px;font-size:14px;line-height:1.55;color:#374151;">
                                                <strong style="color:#17202a;">This link expires in 24 hours.</strong><br>
                                                If the button does not work, copy and paste this link into your browser:<br>
                                                <a href="{{verifyLink}}" style="color:#2563eb;text-decoration:underline;word-break:break-all;">{{verifyLink}}</a>
                                            </td>
                                        </tr>
                                    </table>

                                    <!-- Security note -->
                                    <p style="margin:0;font-size:14px;line-height:1.6;color:#6b7280;">If you didn’t create an account with {{_fromName}}, you can safely ignore this email. No action is needed.</p>
                                </td>
                            </tr>

                            <!-- Footer -->
                            <tr>
                                <td style="padding:22px 40px;border-top:1px solid #eef1f4;text-align:center;">
                                    <p style="margin:0 0 4px;font-size:13px;line-height:1.5;color:#6b7280;">Thanks,<br><strong style="color:#374151;">The {{_fromName}} Team</strong></p>
                                    <p style="margin:8px 0 0;font-size:12px;line-height:1.5;color:#9ca3af;">&copy; {{DateTime.UtcNow.Year}} {{_fromName}}. All rights reserved.</p>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </body>
        </html>
        """;

        return (html, plain);
    }

    public (string Html, string PlainText) BuildPasswordResetEmail(string resetLink, string toEmail)
    {
        var plain = $"""
        Hi there,

        We received a request to reset the password for your {_fromName} account.

        You can reset your password by visiting the link below:

        {resetLink}

        This link expires in 24 hours. If you didn't request a password reset, you can safely ignore this email.

        Thanks,
        The {_fromName} Team
        """;

        var html = $$"""
        <!DOCTYPE html>
        <html lang="en">
        <head>
            <meta charset="UTF-8">
            <meta name="viewport" content="width=device-width, initial-scale=1.0">
            <meta name="color-scheme" content="light">
            <meta name="supported-color-schemes" content="light">
            <title>Reset your password — {{_fromName}}</title>
            <style>
                @media only screen and (max-width: 520px) {
                    .container { width: 100% !important; }
                    .content { padding: 0 24px !important; }
                    .button-cell { padding: 18px 16px !important; }
                }
            </style>
        </head>
        <body style="margin:0;padding:0;background-color:#f6f7f9;-webkit-text-size-adjust:100%;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Oxygen,Ubuntu,sans-serif;color:#17202a;">
            <div style="display:none;max-height:0;overflow:hidden;opacity:0;color:transparent;line-height:1px;font-size:1px;">
                Reset your password for your {{_fromName}} account.
            </div>
            <table role="presentation" cellspacing="0" cellpadding="0" border="0" width="100%" style="background-color:#f6f7f9;">
                <tr>
                    <td align="center" style="padding:40px 20px;">
                        <table role="presentation" class="container" cellspacing="0" cellpadding="0" border="0" width="100%" style="max-width:480px;width:100%;background-color:#ffffff;border-radius:16px;box-shadow:0 8px 30px rgba(23,32,42,0.08);overflow:hidden;">
                            <tr>
                                <td class="header" style="padding:38px 40px 30px;text-align:center;border-bottom:1px solid #eef1f4;">
                                    <div style="display:inline-flex;align-items:center;justify-content:center;gap:10px;">
                                        <span style="display:inline-block;width:38px;height:38px;line-height:38px;text-align:center;background-color:#2563eb;color:#ffffff;border-radius:10px;font-size:20px;font-weight:800;letter-spacing:0;">M</span>
                                        <span style="font-size:18px;font-weight:800;letter-spacing:2.5px;color:#17202a;">MOTORA</span>
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td class="content" style="padding:38px 40px 34px;">
                                    <p style="margin:0 0 10px;font-size:14px;line-height:1.5;font-weight:700;letter-spacing:1.2px;text-transform:uppercase;color:#2563eb;">Password reset</p>
                                    <h1 style="margin:0 0 16px;font-size:28px;line-height:1.25;font-weight:800;letter-spacing:-0.6px;color:#17202a;">Reset your password</h1>
                                    <p style="margin:0 0 12px;font-size:16px;line-height:1.65;color:#4b5563;">Hi there,</p>
                                    <p style="margin:0 0 28px;font-size:16px;line-height:1.65;color:#4b5563;">We received a request to reset the password for your {{_fromName}} account. Click the button below to choose a new password.</p>
                                    <div style="text-align:center;margin:0 0 30px;">
                                        <table role="presentation" cellspacing="0" cellpadding="0" border="0" align="center">
                                            <tr>
                                                <td class="button-cell" style="background-color:#2563eb;border-radius:10px;padding:18px 22px;">
                                                    <a href="{{resetLink}}" style="display:inline-block;color:#ffffff;text-decoration:none;font-weight:700;font-size:16px;">Reset password</a>
                                                </td>
                                            </tr>
                                        </table>
                                    </div>
                                    <p style="margin:0 0 6px;font-size:14px;line-height:1.5;color:#6b7280;">This link expires in 24 hours.</p>
                                    <p style="margin:18px 0 0;font-size:14px;line-height:1.5;color:#6b7280;">If you didn't request a password reset, you can safely ignore this email.</p>
                                </td>
                            </tr>
                            <tr>
                                <td style="padding:22px 40px;background-color:#fbfbfc;border-top:1px solid #eef1f4;text-align:center;color:#94a3b8;font-size:13px;">© {{DateTime.UtcNow.Year}} {{_fromName}}. All rights reserved.</td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </body>
        </html>
        """;

        // replace template placeholders with real values
        html = html.Replace("{{_fromName}}", _fromName).Replace("{{resetLink}}", resetLink);

        return (html, plain);
    }
}

public class SmtpSettings
{
    public string Host { get; set; } = null!;
    public int Port { get; set; }
    public string Username { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string FromEmail { get; set; } = null!;
    public string FromName { get; set; } = null!;
}