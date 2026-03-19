using MassiveCustomCcc.Domain.Entities;
using MassiveCustomCcc.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace MassiveCustomCcc.Infrastructure
{
    public class CommunicationReader : ICommunicationReader
    {
        private readonly string _connectionString;

        public CommunicationReader(IConfiguration configuration)
        {
            _connectionString = configuration["ConnectionStrings:connectionCcc"] ?? string.Empty;
        }

        public async Task<List<string>> PhoneNumbersNotified(int days)
        {
            var listPhoneNumbers = new List<string>();
            var today = DateTime.Now.Date;
            var cutTimeOff = today.AddDays(-days);
            var query = $@" SELECT phone
                                FROM integrations.notifications
                                WHERE http_code = 200
                                    AND DATE(notified_at) >= @CutTimeOff 
                                    AND DATE(notified_at) <= @Today
                                ORDER BY 1 DESC;";

            try
            {
                await using var connection = new NpgsqlConnection(_connectionString);
                await connection.OpenAsync();

                await using var command = new NpgsqlCommand(query, connection);
                command.Parameters.AddWithValue("@CutTimeOff", cutTimeOff);
                command.Parameters.AddWithValue("@Today", today);

                await using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var phoneNumber = reader.GetString(0); // phone_number
                    listPhoneNumbers.Add(phoneNumber);
                }

                return listPhoneNumbers;
            }
            catch (NpgsqlException ex)
            {
                throw new NpgsqlException(ex.ToString(), ex);
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.ToString(), ex);
            }
        }

        public async Task<List<string>> RejectedPreviouslyToday(string table)
        {
            var listPhoneNumbers = new List<string>();
            var today = DateTime.Now.Date;
            var query = $@" SELECT service_number
                                FROM integrations.{table} 
                                WHERE rejection_date:: date = @Today
                                AND process = 'CU19'";

            try
            {
                await using var connection = new NpgsqlConnection(_connectionString);
                await connection.OpenAsync();

                await using var command = new NpgsqlCommand(query, connection);
                command.Parameters.AddWithValue("@Today", today);

                await using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var phoneNumber = reader.GetString(0); // phone_number
                    listPhoneNumbers.Add(phoneNumber);
                }

                return listPhoneNumbers;
            }
            catch (NpgsqlException ex)
            {
                throw new NpgsqlException(ex.ToString(), ex);
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.ToString(), ex);
            }
        }
    }
}
