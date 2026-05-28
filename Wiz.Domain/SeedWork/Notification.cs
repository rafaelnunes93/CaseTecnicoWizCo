using System.Diagnostics.CodeAnalysis;
using static Wiz.Domain.SeedWork.NotificationModel;

namespace Wiz.Domain.SeedWork
{
    [ExcludeFromCodeCoverage]
    public class Notification : INotification
    {
        private readonly NotificationModel _notification = new();

        public bool HasNotification => _notification.FieldMessages.Any() || _notification.GeneralMessages.Any();
        public NotificationModel NotificationModel => _notification;

        public void AddNotification(string key, string message, ENotificationType type)
        {
            _notification.NotificationType = type;

            var msg = new NotificationModel.NotificationMessage
            {
                Key = key,
                Message = message
            };

            if (type == ENotificationType.BadRequestError)
                _notification.FieldMessages.Add(msg);
            else
                _notification.GeneralMessages.Add(msg);
        }

        public int GetStatusCode() => _notification.NotificationType switch
        {
            ENotificationType.NotFound => 404,
            ENotificationType.BusinessRules => 422,
            ENotificationType.BadRequestError => 400,
            ENotificationType.Unauthorized => 401,
            ENotificationType.InternalServerError => 500,
            _ => 400
        };
    }
}
