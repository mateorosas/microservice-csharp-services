using MassiveCustomCcc.Domain.Entities;
using MassiveCustomCcc.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace MassiveCustomCcc.Infrastructure
{
    public class CommunicationWriter : ICommunicationWriter
    {

        private readonly string _connectionString;

        public CommunicationWriter(IConfiguration configuration)
        {
            _connectionString = configuration["ConnectionStrings:connectionCcc"] ?? string.Empty;
        }

        public async Task<bool> SavedNotifiedUsers(List<Notifications> users)
        {
            var query = $@"INSERT INTO integrations.notifications(
                        process_id,
                        cai,
                        name,
                        phone,
                        address,
                        city,
                        http_code,
                        http_message,
                        notified_at
                        )
                    VALUES
                        (
                        @ProcessId,
                        @Cai,
                        @Name,
                        @Phone,
                        @Address,
                        @City,
                        @Code,
                        @Message,
                        @NotifiedAt
                        )
                    ON CONFLICT (id) DO NOTHING";

            await using var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync();
            await using var transaction = await connection.BeginTransactionAsync();

            await using var batch = new NpgsqlBatch(connection, transaction);

            foreach (var user in users)
            {
                var command = new NpgsqlBatchCommand(query);
                command.Parameters.AddWithValue("@ProcessId", user.ProcessId);
                command.Parameters.AddWithValue("@Cai",       user.Cai);
                command.Parameters.AddWithValue("@Name",      user.Name);
                command.Parameters.AddWithValue("@Phone",     user.Phone);
                command.Parameters.AddWithValue("@Address",   user.Address);
                command.Parameters.AddWithValue("@City",      user.City);
                command.Parameters.AddWithValue("@Code",      user.Code);
                command.Parameters.AddWithValue("@Message",   user.Message ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@NotifiedAt", user.NotifiedAt);

                batch.BatchCommands.Add(command);
            }

            var results = await batch.ExecuteNonQueryAsync();
            await transaction.CommitAsync();

            return results == users.Count;
        }
    }
}
