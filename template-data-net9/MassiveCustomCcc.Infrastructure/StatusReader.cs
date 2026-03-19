using MassiveCustomCcc.Domain.Entities;
using MassiveCustomCcc.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace MassiveCustomCcc.Infrastructure
{
    public class StatusReader : IStatusReader
    {
        private readonly string _connectionString;

        public StatusReader(IConfiguration configuration)
        {
            _connectionString = configuration["ConnectionStrings:connectionCcc"] ?? string.Empty;
        }

        public async Task<StatusProcessConsole> GetDetails(string process)
        {
            var consoleStatus = new StatusProcessConsole();
            var query = @"SELECT *
                        FROM integrations.cc_config 
                        WHERE process_id = @Process;";

            try
            {
                await using var connection = new NpgsqlConnection(_connectionString);
                await connection.OpenAsync();

                await using var command = new NpgsqlCommand(query, connection);
                command.Parameters.AddWithValue("@Process", process.ToLower());

                await using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    consoleStatus.Process = process;
                    consoleStatus.State = reader.GetBoolean(reader.GetOrdinal("console_state"));
                    consoleStatus.InitHour = reader.GetInt32(reader.GetOrdinal("console_timer_start"));
                    consoleStatus.EndHour = reader.GetInt32(reader.GetOrdinal("console_timer_end"));
                }
            }
            catch (NpgsqlException e)
            {
                throw new NpgsqlException(e.ToString());
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.ToString());
            }

            return consoleStatus;
        }

        public async Task<bool> IsProcessEnabled(string process)
        {
            var status = await GetDetails(process);
            return status.CanExecuted();
        }
    }
}
