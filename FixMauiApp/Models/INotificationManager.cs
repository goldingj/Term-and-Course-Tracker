using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FixMauiApp.Services
{
    public interface INotificationManager
    {
        Task ShowNotification(string title, string message, DateTime NotifyTime, int id);
    }
}
