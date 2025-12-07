using _360Race_Backend.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _360Race_Backend.Services
{
    public class PilotoService
    {
        private readonly AppDbContext _context;

        public PilotoService()
        { 
            _context = new AppDbContext();
        }

        public List<Piloto> ObtenerTodos()
        {
            return _context.Pilotos.ToList();
        }

        public Piloto ObtenerIdPiloto(int id) 
        {
            return _context.Pilotos.FirstOrDefault(p => p.Id == id);
        }

        public List<Piloto> BuscarPilotoNombre(string nombre)
        {
            if(string.IsNullOrEmpty(nombre)) 
                return ObtenerTodos();

            return _context.Pilotos.Where(p => p.Nombre.Contains(nombre)).ToList();
        }

        public List<Piloto> BuscarPorEquipo(string equipo)
        {
            return _context.Pilotos.Where(p => p.Equipo.Contains(equipo)).ToList();
        }

        public List<Piloto> BuscarPorNacionalidad(string nacionalidad)
        {
            return _context.Pilotos.Where(p => p.Nacionalidad.Contains(nacionalidad)).ToList();
        }
    }
}