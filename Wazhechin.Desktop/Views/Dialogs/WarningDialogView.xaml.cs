using MahApps.Metro.Controls;
using MahApps.Metro.Controls.Dialogs;

using System.Windows;
using System.Windows.Controls;

namespace Wazhechin.Desktop.Views.Dialogs
{

	public partial class WarningDialogView : UserControl
	{
		public WarningDialogView()
		{
			InitializeComponent();
		}
		public string Message
		{
			get => (string)GetValue(MessageProperty);
			set => SetValue(MessageProperty, value);
		}

		public static readonly DependencyProperty MessageProperty =
			DependencyProperty.Register(nameof(Message), typeof(string), typeof(WarningDialogView), new PropertyMetadata(string.Empty));
		public string Title
		{
			get => (string)GetValue(TitleProperty);
			set => SetValue(TitleProperty, value);
		}

		public static readonly DependencyProperty TitleProperty =
			DependencyProperty.Register(nameof(Title), typeof(string), typeof(WarningDialogView), new PropertyMetadata(string.Empty));

		private async void Button_Click(object sender, RoutedEventArgs e)
		{
			var dialog = ((DependencyObject)sender).TryFindParent<BaseMetroDialog>();
			var tcs = dialog?.Tag as TaskCompletionSource<bool>;
			tcs?.TrySetResult(true);
			if (dialog != null)
			{
				var window = Window.GetWindow(dialog) as MetroWindow;
				if (window != null)
					await window.HideMetroDialogAsync(dialog);
			}
		}

		private async void Button_Click_1(object sender, RoutedEventArgs e)
		{
			var dialog = ((DependencyObject)sender).TryFindParent<BaseMetroDialog>();
			var tcs = dialog?.Tag as TaskCompletionSource<bool>;
			tcs?.TrySetResult(false);
			if (dialog != null)
			{
				var window = Window.GetWindow(dialog) as MetroWindow;
				if (window != null)
					await window.HideMetroDialogAsync(dialog);
			}
		}
	}
}
