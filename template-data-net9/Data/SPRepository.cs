using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using template_data_net9.Data.Contracts;
using template_data_net9.Models.Entities;

namespace template_data_net9.Data
{
    public class SPRepository : ISPRepository
    {
        private const string _sp_GetBusiness = "sp_GetBusiness";
        private readonly ContextMain _context;

        public SPRepository(ContextMain ctx)
        {
            _context = ctx;
        }

        public async Task<List<InfoTabla>> GetDataByIdAsync(int id)
        {
            var idParam = new SqlParameter("@id", id);
            var query = await _context.InfoTablas.FromSqlRaw($"Exec {_sp_GetBusiness} @id", idParam).ToListAsync();
            return query;
        }

        public async Task<(bool, int)> GetDataByIdOutputAsync(string nombre)
        {
            SqlParameter outputParameter = new("@id", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output,
            };

            var created = await _context.Database
                .ExecuteSqlRawAsync($"Exec {_sp_GetBusiness} @nombre, @id OUTPUT",
                new SqlParameter("@nombre", nombre),
                outputParameter);

            var result = (int)outputParameter.Value;

            return (created > 0, result)!;

        }

    }
}
