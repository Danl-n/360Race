using _360Race_Backend.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Security.Cryptography;
using System.Web.UI;
using System.Runtime.Remoting;
using System.Runtime.InteropServices;
using System.Text;

namespace _360Race_Backend.Services
{
    public class UsuarioService
    {
        private readonly AppDbContext _context;

        public UsuarioService()
        {
            _context = new AppDbContext();
        }

        public Usuario Login(string nombreUsuario, string password)
        {
            string passwordHash = HashPassword(password);
            var usuario = _context.Usuarios.FirstOrDefault(u => u.NombreUsuario == nombreUsuario && u.Password == passwordHash);
            return usuario;
        }

        public bool Registrar(string nombreUsuario, string password, string rol)
        {
            bool exists = _context.Usuarios.Any(u => u.NombreUsuario == nombreUsuario);
            if (exists)
                return false;

            var nuevoUsuario = new Usuario
            {
                NombreUsuario = nombreUsuario,
                Password = HashPassword(password),
                Rol = rol
            };

            _context.Usuarios.Add(nuevoUsuario);
            _context.SaveChanges();
            return true;
        }

        public Usuario ObtenerUsuarioPorId(int id) 
        {
            return _context.Usuarios.FirstOrDefault(u => u.Id == id);
        }

        public bool UsuarioAdmin(int id) 
        {
            var usuario = ObtenerUsuarioPorId(id);
            if(usuario == null)
                return false;

            return usuario.Rol == "Admin";
        }

        public bool UsuarioAficionado(int id)
        {
            var usuario = ObtenerUsuarioPorId(id);
            if (usuario == null) return false;

            return usuario.Rol == "Aficionado";
        }

        public string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();

                foreach (var b in bytes) 
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}