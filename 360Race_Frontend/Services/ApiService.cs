using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using _360Race_Frontend.Models;
using Newtonsoft.Json;

namespace _360Race_Frontend.Services
{
    internal class ApiService
    {
        private readonly HttpClient _client;
        private readonly string _baseUrl = "https://localhost:44349/api";

        public ApiService()
        {
            _client = new HttpClient()
            {
                BaseAddress = new Uri(_baseUrl)
            };
        }

        //--------------------------------- USUARIO ----------------------------------------------//
        //Usuario - Login
        public async Task<Usuario> Login(LoginDto dto)
        {

            var json = JsonConvert.SerializeObject(dto);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("usuarios/login", content);

            if (!response.IsSuccessStatusCode)
                return null;

            var resultado= await response.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<Usuario>(resultado);

        }

        //Usuario - Registrar
        public async Task<bool> Registrar(RegistroDto dto)
        {
            //en la api el dto devuelve un string, solamente se declara un bool para confirmar que el usuario 
            //se ha creado y se deja que el view model reciba esos datos y el api service envia estos datos al backend
            
            var json = JsonConvert.SerializeObject(dto);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("usuarios/registrar", content);

            return response.IsSuccessStatusCode;
        }

        //Obtener Usuario por ID
        public async Task<Usuario> ObtenerUsuarioPorId(int id)
        {
            var response = await _client.GetAsync($"usuarios/{id}");

            if (!response.IsSuccessStatusCode)
                return null;

            var body = await response.Content.ReadAsStringAsync();
            
            var usuario = JsonConvert.DeserializeObject<Usuario>(body);

            return usuario;
        }
    }
}
