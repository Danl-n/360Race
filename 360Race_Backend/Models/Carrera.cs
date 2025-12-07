using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace _360Race_Backend.Models
{
    public class Carrera
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public DateTime Fecha { get; set; }
        [Required]
        public int NumeroCarrera { get; set; }
        public string NombreCircuito { get; set; }

    }
}