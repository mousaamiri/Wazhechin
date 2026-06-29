using System.Windows.Input;

namespace Wazhechin.ViewModel.Interfaces;

public interface IUserViewModel
{
    ICommand LoginCommand { get; }
    ICommand RegisterCommand { get; }

    string Username { get; set; }
    string Password { get; set; }
    string ConfirmPassword { get; set; }
    string Email { get; set; }
    string ErrorMessage { get; set; }

}