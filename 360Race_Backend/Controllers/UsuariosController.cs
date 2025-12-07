using _360Race_Backend.Models;
using _360Race_Backend.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;


namespace _360Race_Backend.Controllers
{
    [RoutePrefix("api/usuarios")]
    public class UsuariosController : ApiController
    {
        private readonly UsuarioService _usuarioService = new UsuarioService();

        [HttpPost]
        [Route("login")]
        public IHttpActionResult Login(LoginDto loginData)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var usuario = _usuarioService.Login(loginData.NombreUsuario, loginData.Password);

            if (usuario == null)
                return Unauthorized();

            return Ok(usuario);
        }

        [HttpPost]
        [Route("registrar")]
        public IHttpActionResult Registrar(RegistroDto data)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            bool creado = _usuarioService.Registrar(data.NombreUsuario, data.Password, data.Rol);

            if (!creado)
                return BadRequest("El Usuario ya existe");

            return Ok("Usuario creado");
        }

        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult ObtenerUsuarioPorId(int id)
        {
            var usuario = _usuarioService.ObtenerUsuarioPorId(id);

            if(usuario == null)
                return NotFound();

            return Ok(usuario);
        }

        public class LoginDto
        {
            public string NombreUsuario { get; set; }
            public string Password { get; set; }
        }

        public class RegistroDto
        {
            public string NombreUsuario { get; set; } 
            public string Password { get; set; }
            public string Rol { get; set; }
        }
    }
}
