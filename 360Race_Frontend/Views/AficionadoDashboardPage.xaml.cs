using _360Race_Frontend.Services;
using _360Race_Frontend.Models;
using _360Race_Frontend.ViewModels;

namespace _360Race_Frontend.Views;

[QueryProperty(nameof(IdUsuario), "IdUsuario")]
public partial class AficionadoDashboardPage : ContentPage
{
	private AficionadoDashboardViewModel ViewModel;

	private readonly ApiService _api = new ApiService();

	public int IdUsuario { get; set; }
	public AficionadoDashboardPage()
	{
		InitializeComponent();
		ViewModel = new AficionadoDashboardViewModel();
		BindingContext = ViewModel;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		ViewModel.IdUsuario = IdUsuario;
		await ViewModel.CargarUsuario();
	}
}