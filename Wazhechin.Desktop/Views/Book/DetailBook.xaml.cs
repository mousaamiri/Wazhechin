using System.Windows;
using System.Windows.Controls;

namespace Wazhechin.Desktop.Views.Book;

public partial class DetailBook : UserControl
{
    public DetailBook()
    {
        InitializeComponent();
    }


    private void Close_OnClick(object sender, RoutedEventArgs e)
    {
        var parentWindow = Window.GetWindow(this);
        if (parentWindow != null)
        {
            parentWindow.DialogResult = false;
            parentWindow.Close();
        }
    }

    private void SaveButton_OnClick(object sender, RoutedEventArgs e)
    {
        var parentWindow = Window.GetWindow(this);
        if (parentWindow != null)
        {
            parentWindow.DialogResult = true;
            parentWindow.Close();
        }
    }
}