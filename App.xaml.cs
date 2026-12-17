using Microsoft.Extensions.DependencyInjection;

namespace MauiDashboardRepro;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
        MauiDashboardRepro.Diagnostics.ProbeLog.Write("SESSION toolkit=" + typeof(Syncfusion.Maui.Toolkit.Shimmer.SfShimmer).Assembly.GetName().Version + "; maui=" + typeof(ContentPage).Assembly.GetName().Version);
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new AppShell());
	}
}