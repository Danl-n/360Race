using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

//ESCUDERIAS
namespace _360Race_Backend.Models
{
    public class Equipo
    {
        [Key]   
        public int Id { get; set; }
        [Required]
        public string Nombre { get; set; }
        public string Nacionalidad { get; set; }

    }
}