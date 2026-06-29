using MahApps.Metro.Controls;
using MahApps.Metro.Controls.Dialogs;

using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

using Wazhechin.Desktop.Views.Dialogs;
using Wazhechin.ViewModel.Service;

using MessageDialogResult = Wazhechin.ViewModel.Service.MessageDialogResult;

namespace Wazhechin.Desktop.Services;

public class MessageService : IMessageService
{
	private MetroWindow Win;
	public async Task<MessageDialogResult> ShowWarning(string message, string caption)
	{
		var msg =
			MessageBox.Show(message, caption, MessageBoxButton.YesNo, MessageBoxImage.Warning);
		var res =await ShowCustomDialogAsync(caption, message, "Warning");

		return res ? MessageDialogResult.Yes : MessageDialogResult.No;
	}
	public async Task ShowError(string message, string caption)
		=>await ShowCustomDialogAsync(caption, message, "Error");
	public async Task<MessageDialogResult> ShowInfo(string message, string caption)
	{
		var res =await ShowCustomDialogAsync(caption, message);
		return res? MessageDialogResult.Yes : MessageDialogResult.No;
	}
	public async Task ShowSuccess(string message, string caption)
		=> await ShowCustomDialogAsync(caption,message);
	private async Task<bool> ShowCustomDialogAsync(string title, string message, string msgType = "Info")
	{
		var tcs = new TaskCompletionSource<bool>();

		await Application.Current.Dispatcher.BeginInvoke(async () =>
		{
			try
			{
				var result = await ShowMessageAsync(title, message, msgType);
				tcs.SetResult(result);
			}
			catch (Exception ex)
			{
				tcs.SetException(ex);
			}
		});

		return await tcs.Task;
	}
	private async Task<bool> ShowMessageAsync(string title, string message, string msgType = "Info")
	{
		var activeWindow = Application.Current.Windows
			.OfType<Window>()
			.FirstOrDefault(w => w.IsActive);
		if (activeWindow is MetroWindow metroWindow)
		{
			var tcs = new TaskCompletionSource<bool>();
			UserControl view = msgType.ToLower() switch
			{
				"info" => new InfoDialogView { Title = title, Message = message },
				"warning" => new InfoDialogView { Title = title, Message = message },
				"error" => new ErrorDialogView { Title = title, Message = message },
				_ => throw new ArgumentException("", nameof(msgType))
			};
			var customDialog = new CustomDialog(metroWindow)
			{
				Title = null,
				Content = view,
				Tag = tcs
			};
			await metroWindow.ShowMetroDialogAsync(customDialog);
			var res = await tcs.Task;
			return res;
		}
		else if (activeWindow != null)
		{
			var result = MessageBox.Show(
				activeWindow,
				message,
				title,
				MessageBoxButton.OK,
				MessageBoxImage.Information,
				MessageBoxResult.OK,
				MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
			return result == MessageBoxResult.OK;
		}
		else
		{
			MessageBox.Show(
				"هیچ پنجره فعالی پیدا نشد!",
				"خطا",
				MessageBoxButton.OK,
				MessageBoxImage.Error,
				MessageBoxResult.OK,
				MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
			return false;
		}
	}
}