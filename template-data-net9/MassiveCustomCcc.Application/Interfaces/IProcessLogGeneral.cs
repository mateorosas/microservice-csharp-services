namespace MassiveCustomCcc.Application.Interfaces
{
    public interface IProcessLogGeneral
    {
        Task ProcessLogOrchestrator(string state);
        Task ProcessLogCountingProcess(string state, int amount);
    }
}
