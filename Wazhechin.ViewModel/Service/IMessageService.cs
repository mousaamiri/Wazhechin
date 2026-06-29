namespace Wazhechin.ViewModel.Service;

/// <summary>
/// Defines a service for displaying messages to the user.
/// </summary>
public interface IMessageService
{
    /// <summary>
    /// Displays a warning message to the user.
    /// </summary>
    /// <param name="message">The message to display.</param>
    /// <param name="caption">The caption of the message dialog.</param>
    /// <returns>The result of the message dialog.</returns>
    Task<MessageDialogResult> ShowWarning(string message, string caption);

	/// <summary>
	/// Displays an error message to the user.
	/// </summary>
	/// <param name="message">The message to display.</param>
	/// <param name="caption">The caption of the message dialog.</param>
	Task ShowError(string message, string caption);

	/// <summary>
	/// Displays an informational message to the user.
	/// </summary>
	/// <param name="message">The message to display.</param>
	/// <param name="caption">The caption of the message dialog.</param>
	/// <returns>The result of the message dialog.</returns>
	Task<MessageDialogResult> ShowInfo(string message, string caption);

    /// <summary>
    /// Displays a success message to the user.
    /// </summary>
    /// <param name="message">The message to display.</param>
    /// <param name="caption">The caption of the message dialog.</param>
    Task ShowSuccess(string message, string caption);
}