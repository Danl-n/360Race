using _360Race_Frontend.Services;
using _360Race_Frontend.Models;
using _360Race_Frontend.ViewModels;

namespace _360Race_Frontend.Views;

public partial class LoginPage : ContentPage
{
	ApiService _api = new ApiService();
	public LoginPage()
	{
		InitializeComponent();
		BindingContext = new LoginViewModel();
	}

	private async void OnLoginClicked(object sender, EventArgs e)
	{
		var usuario = await _api.Login(txtUsuario.Text, txtPassword.Text);

		if (usuario == null)
		{
			await DisplayAlert("Error: ", "El usuario o contraseña ingresados no son correctos!", "OK");
			return;
		}

		await DisplayAlert("Bienvenido", $"Hola{usuario.NombreUsuario}", "OK");

		if (usuario.Rol == "Admin")
			await Navigation.PushAsync(new AdminDashboardPage());
		else
			await Navigation.PushAsync(new AficionadoDashboardPage());
	}
}