using MassiveCustomCcc.Domain.Entities;

namespace MassiveCustomCcc.Application.Interfaces
{
    public interface IAddressValidator
    {
        Task<List<User>> ApplyFilter(List<User> users);
    }
}
