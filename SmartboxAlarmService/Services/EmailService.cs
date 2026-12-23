using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Text;
using MailKit;
using MailKit.Net.Smtp;


namespace SmartboxAlarmService.Services
{
    class EmailService
    {
        public EmailService(IConfiguration configuration)
        {  
            this.senderEmail = configuration.GetSection("EmailServiceSettings:senderEmail").Value;
            this.recieverEmail = configuration.GetSection("EmailServiceSettings:recieverEmail").Value;
            this.appPassword = configuration.GetSection("EmailServiceSettings:appPassword").Value;
            this.MessageFrom = configuration.GetSection("EmailServiceSettings:MessageFrom").Value;
            this.MessageTo = configuration.GetSection("EmailServiceSettings:MessageTo").Value;
            this.Host = configuration.GetSection("EmailServiceSettings:Host").Value;
            this.Port = Int32.Parse(configuration.GetSection("EmailServiceSettings:Port").Value);
        }

        private string senderEmail;
        private string appPassword;
        private string MessageFrom;
        private string MessageTo;
        private string Host;
        private int Port;
        private string recieverEmail;

        public async Task SendEmail(string Subject, string Body)
        {
            // 2. Draft the email message
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(this.MessageFrom, this.senderEmail));
            message.To.Add(new MailboxAddress(this.MessageTo, this.recieverEmail));
            message.Subject = Subject;

            // Create the body content
            var bodyBuilder = new BodyBuilder { HtmlBody = Body };
            message.Body = bodyBuilder.ToMessageBody();

            // 3. Connect to Google SMTP and send
            using (var client = new SmtpClient())
            {           
                await client.ConnectAsync(this.Host, this.Port, SecureSocketOptions.StartTls);         
                await client.AuthenticateAsync(senderEmail, appPassword);  
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }    
        }
    }
}
