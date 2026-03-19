using MassiveCustomCcc.Domain.Entities;

namespace MassiveCustomCcc.Domain.Interfaces
{
    public interface IApiEva
    {
        Task<List<Notifications>> SendNotifications(List<User> messages);
    }
}
