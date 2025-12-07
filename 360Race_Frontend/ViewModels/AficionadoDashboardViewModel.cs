using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _360Race_Frontend.Models;
using _360Race_Frontend.Services;

namespace _360Race_Frontend.ViewModels
{
    public class AficionadoDashboardViewModel : INotifyPropertyChanged
    {
        private readonly ApiService _api = new ApiService();

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private Usuario _usuario;
        public Usuario Usuario
        {
            get => _usuario;
            set
            {
                _usuario = value;
                OnPropertyChanged(nameof(Usuario));
            }
        }

        public int IdUsuario { get; set; }

        public async Task CargarUsuario()
        {
            Usuario = await _api.ObtenerUsuarioPorId(IdUsuario);
        }
    }
}
