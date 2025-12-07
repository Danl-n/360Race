using _360Race_Backend.Models;
using _360Race_Backend.Services;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Web;
using System.Web.Http;
using System.Web.Http.Results;

namespace _360Race_Backend.Controllers
{
    [RoutePrefix("api/pilotos")]
    public class PilotosController : ApiController
    {
        //se supone que el controlador no debe intervenir en la base de datos
        private readonly AppDbContext _context = new AppDbContext();
        private readonly PilotoService _pilotoService = new PilotoService();

        [HttpGet]
        [Route ("pilotos")]
        public IHttpActionResult ObtenerPilotos()
        {
            var resultado = _pilotoService.ObtenerTodos();
            return Ok(resultado);
        }

        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult ObtenerPiloto(int id)
        {
            var resultado = _pilotoService.ObtenerIdPiloto(id);
            return Ok(resultado);
        }

        [HttpPost]
        public IHttpActionResult CrearPiloto(Piloto piloto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Pilotos.Add(piloto);
            _context.SaveChanges();

            return Ok(piloto);
        }

        [HttpPut]
        public IHttpActionResult EditarPiloto(int id, Piloto editado)
        {
            var actual = _context.Pilotos.Find(id);

            if (actual == null)
                return NotFound();

            actual.Nombre = editado.Nombre;
            actual.FechaNacimiento = editado.FechaNacimiento;
            actual.Nacionalidad = editado.Nacionalidad;
            actual.Equipo = editado.Equipo;

            _context.SaveChanges();

            return Ok("Piloto actualizado correctamente");
        }

        [HttpDelete]
        public IHttpActionResult EliminarPiloto(int id)
        {
            var piloto = _context.Pilotos.Find(id);

            if (piloto == null)
                return NotFound();

            _context.Pilotos.Remove(piloto);
            _context.SaveChanges();

            return Ok("Piloto eliminado");
        }

        [HttpGet]
        [Route("buscar/{nombre}")]
        public IHttpActionResult BuscarPiloto(string nombre)
        {
            var resultado = _pilotoService.BuscarPilotoNombre(nombre);

            return Ok(resultado);
        }

        [HttpGet]
        [Route("equipo/{equipo}")]
        public IHttpActionResult BuscarPorEquipo(string Equipo) 
        {
            var resultado = _pilotoService.BuscarPorEquipo(Equipo);
            return Ok(resultado);
        }

        [HttpGet]
        [Route("nacionalidad/{nacionalidad}")]
        public IHttpActionResult BuscarPorNacionalidad(string nacionalidad) 
        {
            var resultado = _pilotoService.BuscarPorNacionalidad(nacionalidad);
            return Ok(resultado);
        }

        
    }
}
