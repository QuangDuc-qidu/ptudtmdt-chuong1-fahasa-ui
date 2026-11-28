using System.Net;
using System.Net.Mail;
using KhungHinh.Models;

namespace KhungHinh.Services;

public sealed class OrderMailer(IConfiguration config, ILogger<OrderMailer> logger)
{
    public async Task SendAsync(Order order)
    {
        var email = config.GetSection("Email");
        var address = email["Address"];
        var password = email["AppPassword"];
        if (string.IsNullOrWhiteSpace(address) || string.IsNullOrEmpty(password)) return;

        try
        {
            using var message = new MailMessage(address, order.Shipping.Email);
            message.Subject = $"Khung Hình xác nhận đơn {order.OrderCode}";
            message.Body = $"Chào {order.Shipping.Name},\n\nĐơn {order.OrderCode} đã được ghi nhận.\n" +
                string.Join("\n", order.Items.Select(item => $"{item.Quantity} × {item.MovieTitle}")) +
                $"\n\nTổng cộng: {order.Total:N0} đồng.\nCảm ơn bạn đã đặt phim tại Khung Hình.";
            using var client = new SmtpClient(email["Host"] ?? "smtp.gmail.com", email.GetValue("Port", 587))
            {
                EnableSsl = email.GetValue("EnableSsl", true),
                Credentials = new NetworkCredential(address, password)
            };
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(8));
            await client.SendMailAsync(message, timeout.Token);
        }
        catch (Exception error) when (error is SmtpException or OperationCanceledException or FormatException)
        {
            logger.LogWarning("Email xác nhận cho {OrderCode} chưa gửi được ({ErrorType}).",
                order.OrderCode, error.GetType().Name);
        }
    }
}
