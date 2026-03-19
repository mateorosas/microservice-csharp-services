using MassiveCustomCcc.Domain.Entities;

namespace MassiveCustomCcc.Domain.Interfaces
{
    public interface ICommunicationWriter
    {
        Task<bool> SavedNotifiedUsers(List<Notifications> users);
    }
}
