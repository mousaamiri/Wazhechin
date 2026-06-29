using Wazhechin.Model;
using Wazhechin.Model.Base;
using Wazhechin.ViewModel.Base;

namespace Wazhechin.ViewModel.Model
{
    public class SelectableItem<TEntity> : Observable
    where TEntity : BaseEntity, new()
    {
        public string DisplayMemberName;
        private bool _isSelected;
        public TEntity Entity { get; set; }

        public SelectableItem()
        {
            
        }
        public SelectableItem(TEntity entity, string displayMemberName)
        {
            DisplayMemberName = displayMemberName;
            Entity = entity;
        }

        public string? GetDisplayMember()
        {
            var proptery = Entity.GetType().GetProperty(DisplayMemberName);
            return proptery?.GetValue(Entity)?.ToString();
        }
        public object? DisplayMember => GetDisplayMember();
        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }
    }
}
