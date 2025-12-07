using _360Race_Backend.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace _360Race_Backend.Controllers
{
    public class EquiposController : ApiController
    {
        private readonly AppDbContext _context = new AppDbContext();

        [HttpGet]
        public IHttpActionResult ObtenerTodos()
        {
            return Ok(_context.Equipos.ToList());
        }

        [HttpGet]
        public IHttpActionResult Obtener(int id)
        {
            var equipo = _context.Equipos.Find(id);
            if (equipo == null)
                return NotFound();

            return Ok(equipo);
        }

        [HttpPost]
        public IHttpActionResult Crear(Equipo equipo)
        {
            _context.Equipos.Add(equipo);
            _context.SaveChanges();
            return Ok(equipo);
        }

        [HttpPut]
        public IHttpActionResult Editar(int id, Equipo e)
        {
            var equipo = _context.Equipos.Find(id);
            if(equipo == null)
                return NotFound();

            equipo.Nombre = e.Nombre;
            equipo.Nacionalidad= e.Nacionalidad;

            _context.SaveChanges();
            return Ok(equipo);
        }

        [HttpDelete]
        public IHttpActionResult Eliminar(int id)
        {
            var equipo = _context.Equipos.Find(id);
            if(equipo == null)
                return NotFound();

            _context.Equipos.Remove(equipo);
            _context.SaveChanges();

            return Ok("Equipo eliminado");
        }
      
    }
}