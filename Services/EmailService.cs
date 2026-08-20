using System.Net;
using System.Net.Mail;
using System.Text;
using ECommerce_Web.Models.Entities;
using ECommerce_Web.Services.Interfaces;

namespace ECommerce_Web.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration config, ILogger<EmailService> logger)
        {
            _config = config;
            _logger = logger;
        }

        public void QueueOrderNotificationToAdmin(Order order)
        {
            _ = Task.Run(async () =>
            {
                try
                {
                    await SendOrderNotificationToAdminAsync(order);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Background order email failed for {OrderNumber}.", order.OrderNumber);
                }
            });
        }

        public async Task SendOrderNotificationToAdminAsync(Order order)
        {
            var adminEmail = _config["EmailSettings:AdminEmail"] ?? "farvamukhtar432@gmail.com";
            var subject = $"New order {order.OrderNumber} — Rs {order.TotalAmount:N0}";
            var body = BuildOrderEmailHtml(order);

            try
            {
                var host = _config["EmailSettings:SmtpHost"];
                var username = _config["EmailSettings:SmtpUsername"];
                var password = _config["EmailSettings:SmtpPassword"];
                var port = int.TryParse(_config["EmailSettings:SmtpPort"], out var p) ? p : 587;
                var from = _config["EmailSettings:FromEmail"] ?? username ?? adminEmail;
                var fromName = _config["EmailSettings:FromName"] ?? "Mashion Farva";

                if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                {
                    await SaveEmailFallbackAsync(adminEmail, subject, body);
                    _logger.LogWarning(
                        "SMTP not configured. Order email for {OrderNumber} saved under App_Data/Emails. " +
                        "Set EmailSettings:SmtpPassword (Gmail App Password) in appsettings.Secrets.json to send real emails.",
                        order.OrderNumber);
                    return;
                }

                using var message = new MailMessage
                {
                    From = new MailAddress(from, fromName),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };
                message.To.Add(adminEmail);
                if (!string.IsNullOrWhiteSpace(order.Email))
                    message.ReplyToList.Add(order.Email);

                using var client = new SmtpClient(host, port)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential(username, password),
                    Timeout = 20000
                };

                await client.SendMailAsync(message);
                _logger.LogInformation("Order notification email sent to {AdminEmail} for {OrderNumber}.", adminEmail, order.OrderNumber);
            }
            catch (Exception ex)
            {
                await SaveEmailFallbackAsync(adminEmail, subject, body);
                _logger.LogError(ex, "Failed to send order email for {OrderNumber}. Saved fallback copy under App_Data/Emails.", order.OrderNumber);
            }
        }

        private static string BuildOrderEmailHtml(Order order)
        {
            var sb = new StringBuilder();
            sb.Append("<div style='font-family:Segoe UI,Arial,sans-serif;max-width:640px;margin:0 auto;'>");
            sb.Append("<h2 style='color:#b03052;'>New order received</h2>");
            sb.Append($"<p><strong>Order:</strong> {WebUtility.HtmlEncode(order.OrderNumber)}</p>");
            sb.Append($"<p><strong>Date (UTC):</strong> {order.CreatedAt:yyyy-MM-dd HH:mm}</p>");
            sb.Append($"<p><strong>Customer:</strong> {WebUtility.HtmlEncode(order.CustomerName)}</p>");
            sb.Append($"<p><strong>Email:</strong> {WebUtility.HtmlEncode(order.Email)}</p>");
            sb.Append($"<p><strong>Phone:</strong> {WebUtility.HtmlEncode(order.Phone)}</p>");
            sb.Append($"<p><strong>City:</strong> {WebUtility.HtmlEncode(order.City ?? "-")}</p>");
            sb.Append($"<p><strong>Address:</strong> {WebUtility.HtmlEncode(order.ShippingAddress)}</p>");
            sb.Append($"<p><strong>Payment:</strong> {order.PaymentMethod}</p>");
            sb.Append($"<p><strong>Status:</strong> {order.Status}</p>");
            sb.Append("<table style='width:100%;border-collapse:collapse;margin-top:16px;'>");
            sb.Append("<thead><tr style='background:#fbeef2;'>");
            sb.Append("<th style='text-align:left;padding:8px;border:1px solid #eee;'>Product</th>");
            sb.Append("<th style='text-align:center;padding:8px;border:1px solid #eee;'>Qty</th>");
            sb.Append("<th style='text-align:right;padding:8px;border:1px solid #eee;'>Price</th>");
            sb.Append("<th style='text-align:right;padding:8px;border:1px solid #eee;'>Line</th>");
            sb.Append("</tr></thead><tbody>");

            foreach (var item in order.Items)
            {
                var line = item.UnitPrice * item.Quantity;
                sb.Append("<tr>");
                sb.Append($"<td style='padding:8px;border:1px solid #eee;'>{WebUtility.HtmlEncode(item.ProductName)}</td>");
                sb.Append($"<td style='padding:8px;border:1px solid #eee;text-align:center;'>{item.Quantity}</td>");
                sb.Append($"<td style='padding:8px;border:1px solid #eee;text-align:right;'>Rs {item.UnitPrice:N0}</td>");
                sb.Append($"<td style='padding:8px;border:1px solid #eee;text-align:right;'>Rs {line:N0}</td>");
                sb.Append("</tr>");
            }

            sb.Append("</tbody></table>");
            sb.Append($"<p style='font-size:1.15rem;margin-top:16px;'><strong>Total: Rs {order.TotalAmount:N0}</strong></p>");
            sb.Append("<p style='color:#888;font-size:12px;'>This email was sent by Mashion Farva store.</p>");
            sb.Append("</div>");
            return sb.ToString();
        }

        private async Task SaveEmailFallbackAsync(string to, string subject, string body)
        {
            try
            {
                var folder = Path.Combine(Directory.GetCurrentDirectory(), "App_Data", "Emails");
                Directory.CreateDirectory(folder);
                var file = Path.Combine(folder, $"{DateTime.UtcNow:yyyyMMdd_HHmmss}_{Guid.NewGuid():N}.html");
                var html = $"<p><strong>To:</strong> {WebUtility.HtmlEncode(to)}</p>" +
                           $"<p><strong>Subject:</strong> {WebUtility.HtmlEncode(subject)}</p><hr/>{body}";
                await File.WriteAllTextAsync(file, html);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Could not write email fallback file.");
            }
        }
    }
}
