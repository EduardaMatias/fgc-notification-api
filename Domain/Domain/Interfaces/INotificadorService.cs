namespace Domain.Interfaces
{
    public interface INotificationService
    {
        Task EnviarAsync(Guid userId, string mensagem);
    }
}
