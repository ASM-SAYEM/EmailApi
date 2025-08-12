using EmailApi.Models;
using MailKit.Security;
using Microsoft.AspNetCore.Mvc;
using MimeKit;
using MimeKit.Text;
using MailKit.Net.Smtp;

namespace EmailApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmailController : ControllerBase
    {
        private readonly string _emailAddress = "asmsayemsetu@gmail.com"; // your email
        private readonly string _emailPassword = "affr kcuy mohs mqsf"; // Gmail App Password

        [HttpPost]
        public IActionResult SendEmail([FromBody] EmailRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest(new { message = "All fields (Name, Email, Message) are required." });
            }

            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse(_emailAddress));
            email.To.Add(MailboxAddress.Parse(_emailAddress)); // send email to your address or dynamically to another address
            email.Subject = $"Message from {request.Name}";
            email.Body = new TextPart(TextFormat.Plain)
            {
                Text = $"From: {request.Email}\n\n{request.Message}"
            };

            using var smtp = new SmtpClient();
            try
            {
                smtp.Connect("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                smtp.Authenticate(_emailAddress, _emailPassword); // Gmail App Password
                smtp.Send(email);
                smtp.Disconnect(true);

                return Ok(new { message = "Email sent successfully", success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Email sending failed: {ex.Message}", success = false });
            }
        }
    }
}
