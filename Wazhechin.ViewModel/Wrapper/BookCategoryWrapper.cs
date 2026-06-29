using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Wazhechin.Model;
using Wazhechin.Model.Dto;

namespace Wazhechin.ViewModel.Wrapper;

public class BookCategoryWrapper(BookCategory model) : ModelWrapper<BookCategory>(model)
{
    public int Id
    {
        get => GetValue<int>();
        set => SetValue(value);
    }
    public int IdOriginalValue=>GetOriginalValue<int>(nameof(Id));
    public bool IdIsChanged=>GetIsChanged(nameof(Id));

    [Required(ErrorMessage = "عنوان نمی‌تواند خالی باشد.")]
    [MaxLength(100, ErrorMessage = "عنوان نمی‌تواند بیش از {1} کاراکتر باشد.")]
    [MinLength(3, ErrorMessage = "عنوان باید حداقل {1} کاراکتر باشد.")]
    [DisplayName("عنوان")]
    public string Title
    {
        get => GetValue<string>();
        set => SetValue(value);
    }
    public string TitleOriginalValue => GetOriginalValue<string>(nameof(Title));
    public bool TitleIsChanged => GetIsChanged(nameof(Title));

    [MaxLength(500, ErrorMessage = "توضیحات نمی‌تواند بیش از {1} کاراکتر باشد.")]
    [MinLength(10, ErrorMessage = "توضیحات باید حداقل {1} کاراکتر باشد.")]
    [DisplayName("توضیحات")]
    public string Description
    {
        get => GetValue<string>();
        set => SetValue(value);
    }
    public string DescriptionOriginalValue => GetOriginalValue<string>(nameof(Description));
    public bool DescriptionIsChanged => GetIsChanged(nameof(Description));
}