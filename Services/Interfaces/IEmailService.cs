using ECommerce_Web.Models.Entities;

namespace ECommerce_Web.Services.Interfaces
{
    public interface IEmailService
    {
        Task SendOrderNotificationToAdminAsync(Order order);

        /// <summary>
        /// Sends the notification in the background so checkout can respond immediately.
        /// </summary>
        void QueueOrderNotificationToAdmin(Order order);
    }
}
