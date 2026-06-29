namespace Wazhechin.ViewModel.Interfaces;

public interface IDetailViewModel
{
    public event Action<bool> OnRequestClose;
    Task LoadAsync(int id,bool? isEditMode=null);
}