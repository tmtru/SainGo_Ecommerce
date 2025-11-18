using Application.Services.Common;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;

namespace Infrastructure.Services.OrderServices.EmailService
{
	public class EmailService : IEmailService
	{
		private readonly EmailSettings _settings;

		public EmailService(IOptions<EmailSettings> options)
		{
			_settings = options.Value;
		}

		public async Task SendEmailAsync(string to, string subject, string body, bool isHtml = true)
		{
			var message = new MailMessage
			{
				From = new MailAddress(_settings.FromEmail),
				Subject = subject,
				Body = body,
				IsBodyHtml = isHtml
			};

			message.To.Add(to);

			using var smtp = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
			{
				Credentials = new NetworkCredential(_settings.SmtpUser, _settings.SmtpPass),
				EnableSsl = true
			};

			await smtp.SendMailAsync(message);
		}
	}
}
