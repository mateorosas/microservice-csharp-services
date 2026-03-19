using MassiveCustomCcc.Domain.Entities;
using MassiveCustomCcc.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace MassiveCustomCcc.Infrastructure
{
    public class LoggerWriter : ILoggerWriter
    {
        private readonly string _connectionString;

        public LoggerWriter(IConfiguration configuration)
        {
            _connectionString = configuration["ConnectionStrings:connectionCcc"] ?? string.Empty;
        }

        public async Task InsertLogEntryAsync(AuditLog auditLog)
        {
            var query = @"INSERT INTO integrations.cc_logs_general_execution (
                            process_details, 
                            execution_status, 
                            execution_time, 
                            description) 
                        VALUES (
                            @processDetails, 
                            @executionStatus, 
                            @executionTime, 
                            @description)";

            try
            {
                await using var connection = new NpgsqlConnection(_connectionString);
                await connection.OpenAsync();

                await using var command = new NpgsqlCommand(query, connection);
                command.Parameters.AddWithValue("@processDetails", auditLog.ProcessDetails ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@executionStatus", auditLog.ExecutionStatus);
                command.Parameters.AddWithValue("@executionTime", auditLog.ExecutionTime);
                command.Parameters.AddWithValue("@description", auditLog.Description ?? (object)DBNull.Value);

                await command.ExecuteNonQueryAsync();

            }
            catch (NpgsqlException ex)
            {
                throw new NpgsqlException(ex.ToString());
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.ToString());
            }
        }
    }
}
