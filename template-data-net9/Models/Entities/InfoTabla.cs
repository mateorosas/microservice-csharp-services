using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace template_data_net9.Models.Entities
{
    [Table(name: "InfoTabla", Schema = "dbo")]
    public class InfoTabla
    {
        [Key]
        [Column(name: "Id")]
        public int Id { get; set; }

        [Column(name: "Nombre")]
        public required string Nombre { get; set; }

        [Column(name: "Apellidos")]
        public required string Apellidos { get; set; }

        [Column(name: "Telefono")]
        public required string Telefono { get; set; }       
    }
}
