using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace Wazhechin.Desktop.Controls
{
    public partial class InfoCard : UserControl
    {
        public static readonly DependencyProperty ImageSourceProperty = DependencyProperty.Register(nameof(ImageSource), typeof(ImageSource), typeof(InfoCard), new PropertyMetadata(null));
        public static readonly DependencyProperty CardTitleProperty = DependencyProperty.Register(nameof(CardTitle), typeof(string), typeof(InfoCard), new PropertyMetadata(null));
        public static readonly DependencyProperty CardDescriptionProperty = DependencyProperty.Register(nameof(CardDescription), typeof(string), typeof(InfoCard), new PropertyMetadata(null));
        public InfoCard()
        {
            InitializeComponent();
        }
        public ImageSource ImageSource
        {
            get => (ImageSource)GetValue(ImageSourceProperty);
            set => SetValue(ImageSourceProperty, value);
        }
        public string CardTitle
        {
            get => (string)GetValue(CardTitleProperty);
            set => SetValue(CardTitleProperty, value);
        }
        public string CardDescription
        {
            get => (string)GetValue(CardDescriptionProperty);
            set => SetValue(CardDescriptionProperty, value);
        }
        
    }
}