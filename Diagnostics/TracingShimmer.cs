using System.Runtime.CompilerServices;
using Syncfusion.Maui.Toolkit.Shimmer;

namespace MauiDashboardRepro.Diagnostics;

public class TracingShimmer : SfShimmer
{
    public string ProbeName { get; set; } = "sample";
    public bool RestoreContentOnReconnect { get; set; }

    protected override void OnHandlerChanging(HandlerChangingEventArgs args)
    {
        Record($"changing old={args.OldHandler is not null} new={args.NewHandler is not null}");
        if (args.NewHandler is null)
            ProbeLog.Write($"disconnect-stack {ProbeName}: {Environment.StackTrace}");
        base.OnHandlerChanging(args);
    }

    protected override void OnHandlerChanged()
    {
        Record("before Syncfusion.OnHandlerChanged");
        base.OnHandlerChanged();
        Record("after Syncfusion.OnHandlerChanged");
        // Diagnostic experiment only: reinsert the unchanged Content object.
        // This does not repair the disposed shimmer drawable or its animation.
        if (RestoreContentOnReconnect && Handler is not null && Content is View content &&
            !((IVisualTreeElement)this).GetVisualChildren().Contains(content))
        {
            Content = null!;
            Content = content;
            Record("after diagnostic content reinsertion");
        }
    }

    public void Record(string stage)
    {
        var children = ((IVisualTreeElement)this).GetVisualChildren();
        ProbeLog.Write($"shimmer {ProbeName}#{RuntimeHelpers.GetHashCode(this)} {stage}; " +
            $"handler={Handler is not null}; active={IsActive}; children={children.Count}; " +
            $"contentInTree={Content is not null && children.Contains(Content)}; " +
            $"content={Content?.GetType().Name}; contentHandler={(Content as View)?.Handler is not null}");
    }
}

public static class ProbeLog
{
    private static readonly object Gate = new();
    public static string LogPath => Path.Combine(FileSystem.AppDataDirectory, "handler-probe.log");
    public static void Write(string message)
    {
        var line = $"{DateTime.UtcNow:O} {message}";
        Console.WriteLine(line);
        lock (Gate) File.AppendAllText(LogPath, line + Environment.NewLine);
    }
}
