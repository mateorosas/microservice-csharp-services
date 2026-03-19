using MassiveCustomCcc.Application.Interfaces;
using MassiveCustomCcc.Domain.Entities;
using MassiveCustomCcc.Domain.Interfaces;

namespace MassiveCustomCcc.Application
{
    public class ProcessLogGeneral : IProcessLogGeneral
    {
        private readonly ILoggerWriter _loggerWriter;

        public ProcessLogGeneral(ILoggerWriter loggerWriter)
        {
            _loggerWriter = loggerWriter;
        }

        public async Task ProcessLogOrchestrator(string state)
        {
            const int OK_CODE_STATUS_INT = 200;
            const int ERROR_CODE_STATUS_INT = 500;

            const string CONSOLE_NAME = "massive custom";
            const string CONSOLE_START_TEXT = "Running Process";
            const string CONSOLE_COMPLETE_TEXT = "Process Completed";
            const string CONSOLE_DISABLE_TEXT = "Console disable";
            const string CONSOLE_OUT_TIME_TEXT = "Non-working hours";

            var auditLog = new AuditLog();
            auditLog.ExecutionTime = DateTime.Now;
            auditLog.ProcessDetails = CONSOLE_NAME;

            if (state == CONSOLE_START_TEXT)
            {
                auditLog.ExecutionStatus = OK_CODE_STATUS_INT;
                auditLog.Description = CONSOLE_START_TEXT;
            }

            if (state == CONSOLE_DISABLE_TEXT)
            {
                auditLog.ExecutionStatus = ERROR_CODE_STATUS_INT;
                auditLog.Description = CONSOLE_DISABLE_TEXT;
            }

            if (state == CONSOLE_OUT_TIME_TEXT)
            {
                auditLog.ExecutionStatus = ERROR_CODE_STATUS_INT;
                auditLog.Description = CONSOLE_OUT_TIME_TEXT;
            }

            if (state == CONSOLE_COMPLETE_TEXT)
            {
                auditLog.ExecutionStatus = OK_CODE_STATUS_INT;
                auditLog.Description = CONSOLE_COMPLETE_TEXT;
            }


            await _loggerWriter.InsertLogEntryAsync(auditLog);
        }


        public async Task ProcessLogCountingProcess(string state, int amount)
        {
            const string CONSOLE_NAME = "massive custom";
            const int OK_CODE_STATUS_INT = 200;
            var text_amount = $"Process: {state} has counted a total of #:{amount}";

            var auditLog = new AuditLog();

            auditLog.ProcessDetails = CONSOLE_NAME;
            auditLog.ExecutionStatus = OK_CODE_STATUS_INT;
            auditLog.Description = text_amount;
            auditLog.ExecutionTime = DateTime.Now;

            await _loggerWriter.InsertLogEntryAsync(auditLog);
        }
    }
}
