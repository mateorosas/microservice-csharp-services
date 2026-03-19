namespace MassiveCustomCcc.Domain.Interfaces
{
    public interface IAddressReader
    {
        Task<Dictionary<string, string>> GetCodes();
    }
}
