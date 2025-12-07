using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using _360Race_Backend.Models;

namespace _360Race_Backend.Controllers
{
    public class CarrerasController : ApiController
    {
        private readonly AppDbContext _context = new AppDbContext();

        [HttpGet]
        public IHttpActionResult ObtenerTodos() 
        {
            var carreras = _context.Carreras.ToList();
            return Ok(carreras);
        }

        [HttpGet]
        public IHttpActionResult Obtener(int id)
        {
            var carrera = _context.Carreras.Find(id);
            if(carrera == null) 
                return NotFound();

            return Ok(carrera);
        }

        [HttpPost]
        public IHttpActionResult Crear(Carrera carrera)
        {
            _context.Carreras.Add(carrera);
            _context.SaveChanges();
            return Ok(carrera);
        }

        [HttpPut]
        public IHttpActionResult Editar(int id,Carrera c)
        {
            var carrera = _context.Carreras.Find(id);
            if( carrera == null )
                return NotFound();

            carrera.NumeroCarrera = c.NumeroCarrera;
            carrera.Fecha = c.Fecha;
            carrera.NombreCircuito = c.NombreCircuito;

            _context.SaveChanges();
            return Ok(carrera);
        }

        [HttpDelete]
        public IHttpActionResult Eliminar(int id)
        {
            var carrera = _context.Carreras.Find(id);
            if(carrera == null)
                return NotFound();

            _context.Carreras.Find(id);
            _context.SaveChanges();

            return Ok("Carrera eliminada");
        }

    }
}