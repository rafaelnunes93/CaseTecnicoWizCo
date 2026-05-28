using static Wiz.Domain.SeedWork.NotificationModel;

namespace Wiz.Domain.SeedWork
{
    public interface INotification
    {
        NotificationModel NotificationModel { get; }
        bool HasNotification { get; }
        void AddNotification(string key, string message, ENotificationType type);
        int GetStatusCode();
    }
}
