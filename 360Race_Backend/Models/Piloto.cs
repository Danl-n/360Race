using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace _360Race_Backend.Models
{
    public class Piloto
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; }

        [Required]
        public string Equipo { get; set; }
        public string Nacionalidad { get; set; }

        public DateTime FechaNacimiento { get; set; }

    }
}