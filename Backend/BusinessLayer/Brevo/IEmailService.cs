using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Brevo
{
    public interface IEmailService
    {
        Task SendEmailAsync(
            string recipientEmail,
            string recipientName,
            string subject,
            string htmlContent,
            string verificationLink);
    }
}
