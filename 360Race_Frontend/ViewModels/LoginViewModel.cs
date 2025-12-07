using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using _360Race_Frontend.Models;
using _360Race_Frontend.Services;

namespace _360Race_Frontend.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private readonly ApiService _api;

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private string _nombreUsuario;
        public string NombreUsuario
        {
            get => _nombreUsuario;
            set { _nombreUsuario = value; OnPropertyChanged(nameof(NombreUsuario)); }
        }

        private string _password;
        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(nameof(Password)); }
        }

        public ICommand LoginCommand { get; }

        public LoginViewModel()
        {
            _api = new ApiService();
            LoginCommand = new Command(async () => await Login());
        }

        private async Task Login()
        {
            var dto = new LoginDto
            {
                NombreUsuario = this.NombreUsuario,
                Password = this.Password
            };

            var usuario = await _api.Login(dto);

            if (usuario == null)
            {
                await App.Current.MainPage.DisplayAlert("Error", "Usuario o contraseña incorrectos", "OK");
                return;
            };

            await App.Current.MainPage.DisplayAlert("Bienvenido",$"Hola {usuario.NombreUsuario}","OK");

            if (usuario.Rol == "Admin")
                await Shell.Current.GoToAsync($"AdminDashboardPage?UserId={usuario.Id}");
            else
                await Shell.Current.GoToAsync($"AficionadoDashboardPage?UserId={usuario.Id}");
        }

    }
}
