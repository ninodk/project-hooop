using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace BlazorPurchaseOrders.Data
{
    public interface IEmailSender
    {
        Task<bool> SendEmail(string toEmail, string subject, string body);
    }

    public class EmailSender : IEmailSender
    {
        private readonly IConfiguration configuration;

        public EmailSender(IConfiguration Configuration)
        {
            configuration = Configuration;
        }

        public async Task<bool> SendEmail(string toEmail, string subject, string body)
        {
            var apiKey = configuration["SENDGRID_APIKEY"];
            var client = new SendGridClient(apiKey);
            var FromFriendlyName = configuration["SenderEmailFriendlyName"];
            var FromEmailAddress = configuration["SenderEmail"];
            var from = new EmailAddress(FromEmailAddress, FromFriendlyName);
            var to = new EmailAddress(toEmail, toEmail);
            var plainTextContent = body;
            var htmlContent = body;
            var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, htmlContent);
            var response = await client.SendEmailAsync(msg).ConfigureAwait(false);
            return response.IsSuccessStatusCode;
        }
    }
}

