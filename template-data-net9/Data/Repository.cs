using Microsoft.EntityFrameworkCore;
using template_data_net9.Data.Contracts;
using template_data_net9.Models.Entities;

namespace template_data_net9.Data
{
    public class Repository : IRepository
    {
        private readonly ContextMain _context;

        public Repository(ContextMain ctx)
        {
            _context = ctx;
        }

        public async Task<List<InfoTabla>> GetDataAsync()
        {
            var query = await _context.InfoTablas.ToListAsync();
            return query;
        }

        public async Task<InfoTabla> GetDataByIdAsync(int id)
        {
            var query = await _context.InfoTablas.FirstOrDefaultAsync(x => x.Id == id);
            return query!;
        }

        public async Task<bool> AddDataAsync(InfoTabla data)
        {
            _ = await _context.InfoTablas.AddAsync(data);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdatetDataAsync(InfoTabla data)
        {
            InfoTabla? datasample = await _context.InfoTablas.FirstOrDefaultAsync(x => x.Id == data.Id);
            if (datasample != null)
            {
                datasample.Nombre = data.Nombre;
                datasample.Apellidos = data.Apellidos;
                datasample.Telefono = data.Telefono;

                _context.InfoTablas.Attach(datasample);
                return await _context.SaveChangesAsync() > 0;
            }

            return false;
        }

        public async Task<bool> DeletetDataAsync(int id)
        {
            InfoTabla? datasample = await _context.InfoTablas.FirstOrDefaultAsync(x => x.Id == id);
            if (datasample != null)
            {
                _context.InfoTablas.Remove(datasample);
                return await _context.SaveChangesAsync() > 0;
            }
            return false;
        }
    }
}
