using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace _360Race_Backend.Models
{
    public class RankingEquipo
    {
        [Key]
        public int Id { get; set; }
        //public int Temporada { get; set; }
        public string Nombre { get; set; }
        public int Posicion { get; set; }
        public int Puntaje { get; set; }
    }
}