using _360Race_Backend.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;


namespace _360Race_Backend.Controllers
{
    public class RankingEquiposController : ApiController   
    {
        private static List<RankingEquipo> _rankingEquipos = new List<RankingEquipo>
        {
                new RankingEquipo {Id=1, Nombre="McLaren", Posicion=1, Puntaje=800},
                new RankingEquipo {Id=2, Nombre="Mercedes", Posicion=2, Puntaje=459 },
                new RankingEquipo {Id=3, Nombre="Red Bull", Posicion=3, Puntaje=426 },
                new RankingEquipo {Id=4, Nombre="Ferrari", Posicion=4, Puntaje=382 },
                new RankingEquipo {Id=5, Nombre="Williams", Posicion=5, Puntaje=132 },
                new RankingEquipo {Id=6, Nombre="Racing Bulls", Posicion=6, Puntaje=92 },
                new RankingEquipo {Id=7, Nombre="Aston Martin", Posicion=7, Puntaje=80 },
                new RankingEquipo {Id=8, Nombre="Haas", Posicion=8, Puntaje=73 },
                new RankingEquipo {Id=9, Nombre="Sauber", Posicion=9, Puntaje=68 },
                new RankingEquipo {Id=10, Nombre="Alpine", Posicion=10, Puntaje=22 },
        };

        [HttpGet]
        public IHttpActionResult ObtenerTodos()
        {
            return Ok(_rankingEquipos);
        }

        [HttpGet]
        public IHttpActionResult Obtener(int id)
        {
            var rank= _rankingEquipos.FirstOrDefault(r=>r.Id==id);
            if (rank == null)
                return NotFound();

            return Ok(rank);
        }
    }
}