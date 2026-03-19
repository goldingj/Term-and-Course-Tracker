using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FixMauiApp.Services;

namespace FixMauiApp.Services
{
    public class NotificationManagerService : INotificationManager
    {
        public async Task ShowNotification(string title, string message, DateTime NotifyTime, int id)
        {
            var notification = new Plugin.LocalNotification.NotificationRequest
            {
                NotificationId = id,
                Title = title,
                Description = message,
                Schedule =
                {
                    NotifyTime = NotifyTime
                }
            };
            await Plugin.LocalNotification.LocalNotificationCenter.Current.Show(notification);
        }
    }
}
