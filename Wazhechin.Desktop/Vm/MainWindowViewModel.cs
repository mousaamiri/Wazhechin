using CommunityToolkit.Mvvm.ComponentModel;
using ControlzEx.Theming;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Wazhechin.Service.Interface;
using Wazhechin.ViewModel.Interfaces;

namespace Wazhechin.Desktop.Vm;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly IDashboardService _dashboardService;
    private readonly IAuthService _authService;

    [ObservableProperty]
    private ObservableCollection<AccentColorMenuData> _accentColors = [];
    [ObservableProperty]
    public bool _isLoading = false;
    [ObservableProperty]
    private int _booksCount;
    [ObservableProperty]
    private int _membersCount;
    [ObservableProperty]
    private int _categoriesCount;
    [ObservableProperty]
    private int _authorsCount;
    [ObservableProperty]
    private int _usersCount;
    [ObservableProperty]
    private int _lentBooksCount;

    public MainWindowViewModel(
        IMainViewModel mainViewModel,
        IDashboardService dashboardService,
        IAuthService authService)
    {
        _dashboardService = dashboardService;
        _authService = authService;
        // create accent color menu items for the demo
        var accents = ThemeManager.Current.Themes
        .GroupBy(x => x.ColorScheme)
        .OrderBy(a => a.Key)
        .Select(a => new AccentColorMenuData { Name = a.Key, ColorBrush = a.First().ShowcaseBrush })
        .ToList();
        AccentColors = new ObservableCollection<AccentColorMenuData>(accents);

        // create metro theme color menu items for the demo
        var themes = ThemeManager.Current.Themes
            .GroupBy(x => x.BaseColorScheme)
            .Select(x => x.First())
            .Select(a => new AppThemeMenuData { Name = a.BaseColorScheme, BorderColorBrush = a.Resources["MahApps.Brushes.ThemeForeground"] as Brush, ColorBrush = a.Resources["MahApps.Brushes.ThemeBackground"] as Brush });

        AppThemes = new ObservableCollection<AppThemeMenuData>(themes);
        MainViewModel = mainViewModel;
    }
    [ObservableProperty]
    public ObservableCollection<AppThemeMenuData> _appThemes = [];
    [ObservableProperty]
    private bool _quitConfirmationEnabled = true;

    public IMainViewModel MainViewModel { get; }

    public async Task LoadEntityStatsAsync()
    {
        BooksCount = await _dashboardService.AllBooksCountAsync();
        MembersCount = await _dashboardService.AllMembersCountAsync();
        CategoriesCount = await _dashboardService.AllCategoriesCountAsync();
        AuthorsCount = await _dashboardService.AllAuthorsCountAsync();
        LentBooksCount = await _dashboardService.AllBooksOnLoanCountAsync();
        UsersCount = await _authService.UsersCountAsync();
    }

    partial void OnAccentColorsChanging(ObservableCollection<AccentColorMenuData> value)
    {

    }
}
public class AppThemeMenuData : AccentColorMenuData
{
    protected override void DoChangeTheme(string? name)
    {
        if (name is not null)
        {
            ThemeManager.Current.ChangeThemeBaseColor(Application.Current, name);
        }
    }
}
public class AccentColorMenuData
{
    public string? Name { get; set; }

    public Brush? BorderColorBrush { get; set; }

    public Brush? ColorBrush { get; set; }

    public AccentColorMenuData()
    {
        this.ChangeAccentCommand = new SimpleCommand<string?>(o => true, this.DoChangeTheme);
    }

    public ICommand ChangeAccentCommand { get; }

    protected virtual void DoChangeTheme(string? name)
    {
        if (name is not null)
        {
            ThemeManager.Current.ChangeThemeColorScheme(Application.Current, name);
        }
    }
}
public class SimpleCommand<T> : ICommand
{
    public SimpleCommand(Func<T?, bool>? canExecute = null, Action<T?>? execute = null)
    {
        this.CanExecuteDelegate = canExecute;
        this.ExecuteDelegate = execute;
    }

    public Func<T?, bool>? CanExecuteDelegate { get; }

    public Action<T?>? ExecuteDelegate { get; }

#if NET5_0_OR_GREATER
    public bool CanExecute(object? parameter)
#else
        public bool CanExecute(object parameter)
#endif
    {
        var canExecute = this.CanExecuteDelegate;
#pragma warning disable CS8604 // Possible null reference argument.
        return canExecute is null || canExecute(parameter is T t ? t : default);
#pragma warning restore CS8604 // Possible null reference argument.
    }

#if NET5_0_OR_GREATER
    public event EventHandler? CanExecuteChanged
#else
        public event EventHandler CanExecuteChanged
#endif
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

#if NET5_0_OR_GREATER
    public void Execute(object? parameter)
#else
        public void Execute(object parameter)
#endif
    {
#pragma warning disable CS8604 // Possible null reference argument.
        this.ExecuteDelegate?.Invoke(parameter is T t ? t : default);
#pragma warning restore CS8604 // Possible null reference argument.
    }
}