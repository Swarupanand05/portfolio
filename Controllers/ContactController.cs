using Microsoft.AspNetCore.Mvc;
using PortfolioApp.Models;
using System.Net;
using System.Net.Mail;

namespace PortfolioApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContactController(IConfiguration config) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Submit([FromBody] ContactFormModel form)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { success = false, message = "Invalid form data." });

            try
            {
                var smtp = config.GetSection("SmtpSettings");
                var host     = smtp["Host"]     ?? "smtp.gmail.com";
                var port     = int.Parse(smtp["Port"] ?? "587");
                var user     = smtp["Username"] ?? "";
                var pass     = smtp["Password"] ?? "";
                var toEmail  = smtp["ToEmail"]  ?? "spb05092004@gmail.com";

                // If SMTP credentials are not configured, log and return success for demo
                if (string.IsNullOrWhiteSpace(pass))
                {
                    Console.WriteLine($"[Contact] {form.Name} <{form.Email}>: {form.Subject}");
                    Console.WriteLine($"[Contact] Message: {form.Message}");
                    return Ok(new { success = true, message = $"Thank you {form.Name}! I\u2019ll get back to you soon." });
                }

                using var client = new SmtpClient(host, port)
                {
                    EnableSsl   = true,
                    Credentials = new NetworkCredential(user, pass)
                };

                var mail = new MailMessage
                {
                    From    = new MailAddress(user, "Portfolio Contact"),
                    Subject = $"[Portfolio] {form.Subject} \u2014 from {form.Name}",
                    Body    = $"You received a new message from your portfolio contact form.\n\n" +
                              $"Name:    {form.Name}\n" +
                              $"Email:   {form.Email}\n" +
                              $"Subject: {form.Subject}\n\n" +
                              $"Message:\n{form.Message}",
                    IsBodyHtml = false
                };
                mail.To.Add(toEmail);
                mail.ReplyToList.Add(new MailAddress(form.Email, form.Name));

                await client.SendMailAsync(mail);
                return Ok(new { success = true, message = $"Thank you {form.Name}! I\u2019ll get back to you soon." });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Contact Error] {ex.Message}");
                return StatusCode(500, new { success = false, message = "Email could not be sent. Please reach me at spb05092004@gmail.com" });
            }
        }
    }
}
