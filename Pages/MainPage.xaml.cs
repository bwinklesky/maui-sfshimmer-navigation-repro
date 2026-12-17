using MauiDashboardRepro.Models;
using MauiDashboardRepro.PageModels;

namespace MauiDashboardRepro.Pages;

public partial class MainPage : ContentPage
{
	public MainPage(MainPageModel model)
	{
		InitializeComponent();
		BindingContext = model;
	}
}