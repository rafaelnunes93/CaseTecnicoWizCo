using FluentValidation;
using Wiz.Domain.SeedWork;
using static Wiz.Domain.SeedWork.NotificationModel;

namespace WizCo.Application.Common
{
    public abstract class BaseService(INotification notification)
    {
        protected readonly INotification _notification = notification;

        protected async Task<T> ExecuteAsync<T>(Func<Task<T>> action) where T : new()
        {
            try
            {
                return await action();
            }
            catch (Exception ex)
            {
                _notification.AddNotification(
                    "InternalServerError",
                    ex.Message,
                    ENotificationType.InternalServerError
                );
                return new T();
            }
        }

        protected void Validate<T>(T request, AbstractValidator<T> validator)
        {
            var result = validator.Validate(request);
            if (!result.IsValid)
                foreach (var error in result.Errors)
                    _notification.AddNotification(
                        error.PropertyName,
                        error.ErrorMessage,
                        ENotificationType.BadRequestError
                    );
        }
    }
}