using Microsoft.EntityFrameworkCore;
using template_data_net9.Models.Entities;

namespace template_data_net9.Data
{
    public class ContextMain: DbContext
    {
        public ContextMain(DbContextOptions<ContextMain> options)
            : base(options)
        {
        }

        public virtual DbSet<InfoTabla> InfoTablas { get; set; }
    }
}
