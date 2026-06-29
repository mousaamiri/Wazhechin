using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace Wazhechin.Desktop.Views.BaseView
{
    [ContentProperty("DataGridCustomColumns")]
    public partial class BaseDataGridForDetailView : UserControl
    {
        public ObservableCollection<DataGridColumn> DataGridCustomColumns { get; } = new();
        public BaseDataGridForDetailView()
        {
            InitializeComponent();
            DataGridCustomColumns.CollectionChanged += DataGridCustomColumns_CollectionChanged;
            Loaded += BaseListView_Loaded;
        }
        private void BaseListView_Loaded(object sender, RoutedEventArgs e) 
            => RebuildColumns();
        private void DataGridCustomColumns_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) 
            => RebuildColumns();
        private void RebuildColumns()
        {
            BaseDataGrid.Columns.Clear();
            foreach (var col in DataGridCustomColumns) 
                BaseDataGrid.Columns.Add(col);
            BaseDataGrid.Columns.Add(CreateActionColumn());
        }
        private DataGridTemplateColumn CreateActionColumn() 
            => (DataGridTemplateColumn)FindResource("ListDataGridActionsColumnTemplate");



        public IEnumerable ItemsSource
        {
            get => (IEnumerable)GetValue(ItemsSourceProperty);
            set => SetValue(ItemsSourceProperty, value);
        }
        
        public static readonly DependencyProperty ItemsSourceProperty =
            DependencyProperty.Register(nameof(ItemsSource), typeof(IEnumerable), typeof(BaseDataGridForDetailView), new PropertyMetadata(new ObservableCollection<object>()));


    }
}
