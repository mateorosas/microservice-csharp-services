using MassiveCustomCcc.Application.Interfaces;
using MassiveCustomCcc.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace MassiveCustomCcc.Application
{
    public class ProcessTriggerOrch : IProcessTriggerOrch
    {
        const string CONSOLE_NAME = "massive custom";
        const string CONSOLE_START_TEXT = "Running Process";
        const string CONSOLE_DISABLE_TEXT = "Console disable";
        const string CONSOLE_OUT_TIME_TEXT = "Non-working hours";
        const string CONSOLE_COMPLETE_TEXT = "Process Completed";

        private readonly ILogger<ProcessTriggerOrch> _logger;
        private readonly IStatusReader _statusProcess;
        private readonly IProcessLogGeneral _processLogGeneral;
        private readonly IProcessRunConsoleOrch _processRunConsole;

        public ProcessTriggerOrch(
            ILogger<ProcessTriggerOrch> logger,
            IStatusReader statusProcess,
            IProcessLogGeneral processLogGeneral,
            IProcessRunConsoleOrch processRunConsole)
        {
            _logger = logger;
            _statusProcess = statusProcess;
            _processLogGeneral = processLogGeneral;
            _processRunConsole = processRunConsole;
        }

        public async Task RunProcess()
        {
            _logger.LogInformation($"{CONSOLE_NAME} : {CONSOLE_START_TEXT}");

            try
            {
                var status = await _statusProcess.GetDetails(CONSOLE_NAME);
                var IsEnableStatus = status.CanExecuted();
                var IsValidtimeStatus = status.IsRunTimeUp();

                if (IsEnableStatus && IsValidtimeStatus)
                {
                    await _processLogGeneral.ProcessLogOrchestrator(CONSOLE_START_TEXT);

                    await _processRunConsole.StartConsoleAsync();

                    await _processLogGeneral.ProcessLogOrchestrator(CONSOLE_COMPLETE_TEXT);
                }
                else if (IsEnableStatus)
                {
                    _logger.LogWarning("### -> {Log}", CONSOLE_OUT_TIME_TEXT);
                    await _processLogGeneral.ProcessLogOrchestrator(CONSOLE_OUT_TIME_TEXT);
                }
                else
                {
                    _logger.LogWarning("### -> {Log}", CONSOLE_DISABLE_TEXT);
                    await _processLogGeneral.ProcessLogOrchestrator(CONSOLE_DISABLE_TEXT);
                }
            }
            catch (Exception ex)
            {
                await _processLogGeneral.ProcessLogOrchestrator(ex.Message);
                throw;
            }
        }
    }
}
