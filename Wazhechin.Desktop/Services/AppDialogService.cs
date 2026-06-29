using MahApps.Metro.Controls.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wazhechin.Desktop.Services
{
    public interface IAppDialogService
    {
        Task ShowMessageAsync(object context, string title, string message);
        Task<bool> ShowConfirmAsync(object context, string title, string message);
    }

    public class AppDialogService:IAppDialogService
    {
        private readonly IDialogCoordinator _dialogCordinator;
        public AppDialogService(IDialogCoordinator dialogCoordinator)
        {
            _dialogCordinator = dialogCoordinator ?? throw new ArgumentNullException(nameof(dialogCoordinator));
        }
        public async Task ShowMessageAsync(object context, string title, string message) 
            => await _dialogCordinator.ShowMessageAsync(context, title, message);

        public async Task<bool> ShowConfirmAsync(object context, string title, string message)
        {
            var result = await _dialogCordinator.ShowMessageAsync(context, title, message, MessageDialogStyle.AffirmativeAndNegative);
            return result == MessageDialogResult.Affirmative;
        }
    }
}
