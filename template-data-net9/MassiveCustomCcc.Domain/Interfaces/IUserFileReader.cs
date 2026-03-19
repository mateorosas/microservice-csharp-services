using MassiveCustomCcc.Domain.Entities;

namespace MassiveCustomCcc.Domain.Interfaces
{
    public interface IUserFileReader
    {
        Task<IEnumerable<User>> ReadUsersAsync();
    }
}
