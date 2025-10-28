using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net;
using System.Net.Mail;

namespace InternshipMonitoringProject.Models
{
    public class EmailService
    {
        private readonly string smtpServer;
        private readonly int smtpPort;
        private readonly string smtpUsername;
        private readonly string smtpPassword;
        private readonly bool smtpEnableSsl;

        public EmailService()
        {
            smtpServer = System.Configuration.ConfigurationManager.AppSettings["SmtpServer"];
            smtpPort = int.Parse(System.Configuration.ConfigurationManager.AppSettings["SmtpPort"]);
            smtpUsername = System.Configuration.ConfigurationManager.AppSettings["SmtpUsername"];
            smtpPassword = System.Configuration.ConfigurationManager.AppSettings["SmtpPassword"];
            smtpEnableSsl = true;
        }

        public void SendEmail(string to, string subject, string body)
        {
            var client = new SmtpClient(smtpServer, smtpPort)
            {
                Credentials = new NetworkCredential(smtpUsername, smtpPassword),
                EnableSsl = true
            };

            var mailMessage = new MailMessage(smtpUsername, to, subject, body);

            client.Send(mailMessage);
        }
    }
}