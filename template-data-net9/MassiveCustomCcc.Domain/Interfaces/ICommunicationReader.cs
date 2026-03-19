using MassiveCustomCcc.Domain.Entities;

namespace MassiveCustomCcc.Domain.Interfaces
{
    public interface ICommunicationReader
    {
        Task<List<string>> PhoneNumbersNotified(int days);
    }
}
