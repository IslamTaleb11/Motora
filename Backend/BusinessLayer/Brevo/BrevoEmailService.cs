using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using System.Text.Json;

namespace BusinessLayer.Brevo
{
    public class BrevoEmailService : IEmailService
    {
        private readonly HttpClient _httpClient;
        private readonly BrevoSettings _settings;
        private readonly string _fromName;
        public BrevoEmailService(
            HttpClient httpClient,
            IOptions<BrevoSettings> options)
        {
            _httpClient = httpClient;
            _settings = options.Value;
            _fromName = options.Value.SenderName ?? "Motora";
        }

        private (string Html, string PlainText) BuildVerificationEmail(string verifyLink, string toEmail)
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


        public async Task SendEmailAsync(
            string recipientEmail,
            string recipientName,
            string subject,
            string htmlContent,
            string verificationLink)
        {
            var emailBody = BuildVerificationEmail(verificationLink, recipientEmail);
            var emailData = new
            {
                sender = new
                {
                    name = _settings.SenderName,
                    email = _settings.SenderEmail
                },

                to = new[]
                {
                new
                {
                    email = recipientEmail,
                    name = recipientName
                }
            },

                subject,
                htmlContent = emailBody.Html,
                textContent = emailBody.PlainText
            };

            if (string.IsNullOrWhiteSpace(_settings.ApiKey))
            {
                throw new InvalidOperationException(
                    "Brevo email is not configured. Set BrevoSettings:ApiKey or BREVO_API_KEY.");
            }

            using var request = new HttpRequestMessage(HttpMethod.Post, "smtp/email")
            {
                Content = JsonContent.Create(emailData)
            };

            // Set the credential on the exact request sent to Brevo. This avoids
            // depending on a named/typed HttpClient default header being applied
            // by the deployment's DI configuration.
            request.Headers.TryAddWithoutValidation("api-key", _settings.ApiKey.Trim());

            using var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                throw new HttpRequestException(
                    $"Brevo email failed: {error}",
                    null,
                    response.StatusCode);
            }
        }
    }
}
