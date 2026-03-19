using MassiveCustomCcc.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Npgsql;
using System.Text;

namespace MassiveCustomCcc.Infrastructure
{
    public class AddressReader : IAddressReader
    {
        private readonly string _connectionString;

        public AddressReader(IConfiguration configuration)
        {
            _connectionString = configuration["ConnectionStrings:connectionCcc"] ?? string.Empty;
        }

        public async Task<Dictionary<string, string>> GetCodes()
        {
            var query = @"SELECT atis, name
                            FROM integrations.cc_address_code";
            var addressDictionary = new Dictionary<string, string>();

            try
            {
                await using var connection = new NpgsqlConnection(_connectionString);
                await connection.OpenAsync();

                await using var command = new NpgsqlCommand(query, connection);
                await using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    var atis = reader.GetString(0);
                    var name = reader.GetString(1);

                    addressDictionary.Add(atis, name);
                }
            }
            catch (NpgsqlException ex)
            {
                throw new NpgsqlException(ex.Message);
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }

            return addressDictionary;
        }
    }
}
