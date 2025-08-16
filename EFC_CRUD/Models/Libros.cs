using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFC_CRUD.Models
{
    [Table("LIBROS")]
    public class Libros
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("Id_LIBRO")]
        public int id;

        [Required]
        [MaxLength(100)]
        [Column("NOMBRE")]
        public string nombre;

        [Required]
        [MaxLength(100)]
        [Column("AUTOR")]
        public string autor;

        [Required]
        [Column("FECHA_PUBLICACION")]
        public DateTime fechaPublicacion;

        [Required]
        [MaxLength(100)]
        [Column("GENERO")]
        public string genero;

        [Required]
        [MaxLength(100)]
        [Column("EDITORIAL")]
        public string editorial;

        //DESKTOP-ILL864I
    }
}
