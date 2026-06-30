using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.ServiceProcess;
using System.Text;
using System.Threading;

namespace WindowsServiceDailyMail
{
	public partial class MailService : ServiceBase
	{
		public MailService()
		{
			InitializeComponent();
		}
		public static string smtp_server = "smtp.gmail.com";
		public static string sender_email = "khushboodev23@gmail.com";
		public static string sender_password = "SendGrid123*@2020";
		public static string to_email = "testmailB@yopmail.com";
		protected override void OnStart(string[] args)
		{
			// Set up email credentials and details
			string smtpServer = smtp_server;
			int smtpPort = 587; // Change to your SMTP port if necessary
			string senderEmail = sender_email;
			string senderPassword = sender_password;
			string recipientEmail = to_email;
			string subject = "Daily Report";
			string body = "This is the daily report email.";

			// Set up scheduler to run every day
			Timer timer = new Timer(SendEmail, null, TimeSpan.Zero, TimeSpan.FromDays(1));

			// Keep the program running
			Console.WriteLine("Press any key to exit...");
			Console.ReadKey();
		}

		protected override void OnStop()
		{
		}


		static void SendEmail(object state)
		{
			// Email details
			string smtpServer = smtp_server;
			int smtpPort = 587; // Change to your SMTP port if necessary
			string senderEmail = sender_email;
			string senderPassword = sender_password;
			string recipientEmail = to_email;
			string subject = "Daily Report";
			string body = "This is the daily report email.";

			// Create and configure the SMTP client
			using (SmtpClient client = new SmtpClient(smtpServer, smtpPort))
			{
				client.EnableSsl = true;
				client.Credentials = new NetworkCredential(senderEmail, senderPassword);

				// Create the email message
				MailMessage message = new MailMessage(senderEmail, recipientEmail, subject, body);

				try
				{
					// Send the email
					client.Send(message);
					Console.WriteLine("Email sent successfully!");
				}
				catch (Exception ex)
				{
					Console.WriteLine($"Failed to send email: {ex.Message}");
				}
			}

		}
		}
}
