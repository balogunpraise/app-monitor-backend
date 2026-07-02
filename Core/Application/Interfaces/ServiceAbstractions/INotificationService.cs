using Core.Application.Requests;

namespace Core.Application.Interfaces.ServiceAbstractions
{
    public interface INotificationService
    {
        Task SendNotification(SendNotificationRequest request);
    }
}
