using CommunityToolkit.Mvvm.Input;
using MauiDashboardRepro.Models;

namespace MauiDashboardRepro.PageModels;

public interface IProjectTaskPageModel
{
	IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
	bool IsBusy { get; }
}