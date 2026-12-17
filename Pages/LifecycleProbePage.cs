using MauiDashboardRepro.Diagnostics;

namespace MauiDashboardRepro.Pages;

public class LifecycleProbePage : ContentPage
{
    private readonly ContentView _native;
    private readonly TracingShimmer _stock;
    private readonly TracingShimmer _reinsert;

    public LifecycleProbePage()
    {
        Title = "Lifecycle probe";
        _native = new ContentView { Content = new Label { Text = "NATIVE CONTENT SURVIVES", TextColor = Colors.White } };
        _stock = new TracingShimmer { ProbeName = "constant-stock", IsActive = false,
            Content = new Label { Text = "STOCK SHIMMER CONTENT", TextColor = Colors.Black } };
        _reinsert = new TracingShimmer { ProbeName = "constant-reinsert", IsActive = false,
            RestoreContentOnReconnect = true,
            Content = new Label { Text = "REINSERTED SHIMMER CONTENT", TextColor = Colors.Black } };
        Content = new VerticalStackLayout
        {
            Padding = 20, Spacing = 15,
            Children =
            {
                new Label { Text = "Constant content; no database, bindings, chart, effects or refresh control." },
                new Label { Text = "Native MAUI ContentView" }, Card(_native),
                new Label { Text = "Unmodified SfShimmer lifecycle" }, Card(_stock),
                new Label { Text = "SfShimmer with diagnostic content reinsertion" }, Card(_reinsert)
            }
        };
        _native.HandlerChanged += (_, _) => RecordNative("HandlerChanged");
    }

    private static Border Card(View view) => new()
    {
        BackgroundColor = Colors.DarkSlateGray, Padding = 12, HeightRequest = 65, Content = view
    };

    private void RecordNative(string stage)
        => ProbeLog.Write($"native {stage}; handler={_native.Handler is not null}; " +
            $"contentInTree={((IVisualTreeElement)_native).GetVisualChildren().Contains(_native.Content)}; " +
            $"contentHandler={_native.Content?.Handler is not null}");

    protected override void OnAppearing()
    {
        base.OnAppearing();
        RecordNative("Appearing");
        _stock.Record("Appearing");
        _reinsert.Record("Appearing");
    }
}
