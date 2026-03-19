using MassiveCustomCcc.Domain.Entities;

namespace MassiveCustomCcc.Domain.Interfaces
{
    public interface IStatusReader
    {
        Task<StatusProcessConsole> GetDetails(string process);
        Task<bool> IsProcessEnabled(string process);
    }
}
