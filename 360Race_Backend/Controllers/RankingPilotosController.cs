using _360Race_Backend.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;


namespace _360Race_Backend.Controllers
{
    public class RankingPilotosController : ApiController
    {
        private static List<RankingPiloto> _rankingPilotos = new List<RankingPiloto>
        {
            new RankingPiloto{ Id= 1, Piloto = "Lando Norris", Puntaje = 408, Posición= 1 },
            new RankingPiloto{Id= 2,Piloto = "Max Verstappen", Puntaje = 396, Posición = 2 },
            new RankingPiloto{Id = 3,Piloto= "Oscar Piastri", Puntaje = 392, Posición= 3 },
            new RankingPiloto{Id=4,Piloto= "George Russell", Puntaje= 309, Posición=4 },
            new RankingPiloto{Id=5,Piloto="Charles Leclerc", Puntaje=230, Posición=5 },
            new RankingPiloto{Id=6,Piloto="Lewis Hamilton", Puntaje=152, Posición=6 },
            new RankingPiloto{Id=7,Piloto="Kimi Antonelli", Puntaje= 150, Posición=7 },
            new RankingPiloto{Id=8,Piloto="Alexander Albon", Puntaje=72, Posición=8 },
            new RankingPiloto{Id=9,Piloto="Carlos Sainz", Puntaje=64, Posición=9 },
            new RankingPiloto{Id=10,Piloto="Isack Hadjar", Puntaje=51, Posición =10 },
            new RankingPiloto{Id=11,Piloto="Nico Hulkenberg", Puntaje=49, Posición=11 },
            new RankingPiloto{Id=12,Piloto="Fernando Alonso", Puntaje=48, Posición=12 },
            new RankingPiloto{Id=13,Piloto="Oliver Bearman", Puntaje=41, Posición=13 }
        };

        [HttpGet]
        public IHttpActionResult ObtenerTodos()
        {
            return Ok(_rankingPilotos);
        }

        [HttpGet]
        public IHttpActionResult Obtener(int id)
        {
            var rank= _rankingPilotos.FirstOrDefault(r  => r.Id==id);
            if(rank==null)
                return NotFound();

            return Ok(rank);
        }
    }
}