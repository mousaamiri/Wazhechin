using System.Collections.ObjectModel;
using Moq;
using Wazhechin.Model;
using Wazhechin.Model.Dto;
using Wazhechin.Service.Interface;
using Wazhechin.ViewModel.ViewModels.DashboardVm;
using Xunit;

namespace Wazhechin.ViewModelTests.ViewModels.Dashboard;

public class DashboardViewModelTest
{
    private readonly DashboardViewModel _viewModel;
    private readonly Mock<IDashboardService> _dataProviderMoq;
    private List<Book> _booksList;
    private List<Member> _memberList;
    private List<BookCategoryDto> _bookCategoriesList;
    private List<DashboardDto> _lentBookList;


    public DashboardViewModelTest()
    {
        _dataProviderMoq = new Mock<IDashboardService>();
        Setups(_dataProviderMoq);
        _viewModel = new DashboardViewModel(_dataProviderMoq.Object);
    }

    private void Setups(Mock<IDashboardService> dataProviderMoq)
    {
        var category1 = new BookCategory { Id = 23, Title = "رمان خارجی" };
        var category2 = new BookCategory { Id = 24, Title = "ادبیات کلاسیک فارسی" };
        var category3 = new BookCategory { Id = 25, Title = "داستان مدرن ایرانی" };

        _bookCategoriesList =
        [
            new BookCategoryDto(category1),
            new BookCategoryDto(category2),
            new BookCategoryDto(category3)
        ];

        _booksList =
        [
            new Book { Title = "شازده کوچولو", Id = 5, BookCategoryId = category1.Id },
            new Book { Title = "کیمیاگر", Id = 6, BookCategoryId = category1.Id },
            new Book { Title = "سووشون", Id = 7, BookCategoryId = category3.Id },
            new Book { Title = "بوف کور", Id = 8, BookCategoryId = category2.Id },
            new Book { Title = "سمفونی مردگان", Id = 9, BookCategoryId = category3.Id },

            // کتاب‌های بدون امانت
            new Book { Title = "قلعه حیوانات", Id = 10, BookCategoryId = category1.Id },
            new Book { Title = "شاهنامه فردوسی", Id = 11, BookCategoryId = category2.Id }
        ];

        _memberList =
        [
            new Member
            {
                Id = 20,
                FirstName = "مینا",
                LastName = "احمدی",
            },
            new Member
            {
                Id = 21,
                FirstName = "رضا",
                LastName = "نوری",
            },
            new Member
            {
                Id = 22,
                FirstName = "الهه",
                LastName = "کریمی",
            },

            // عضو بدون کتاب
            new Member
            {
                Id = 23,
                FirstName = "فرهاد",
                LastName = "صادقی",
            }
        ];

        // ساخت لیست داشبورد
        _lentBookList = _memberList
            .Select(member =>
            {
                var dto = new DashboardDto(member.FullName, member.Loans.Count, 56);
                dto.LentBooks = member.Loans
                    .Select(l =>
                    {
                        var book = _booksList.FirstOrDefault(b => b.Id == l.BookId);
                        return new LookupItem(book?.Title ?? "نامشخص", book?.Id ?? 0);
                    }).ToList();
                return dto;
            }).ToList();
        
        dataProviderMoq.Setup(dp => dp.AllBooksCountAsync())
            .ReturnsAsync(_booksList.Count);

        dataProviderMoq.Setup(dp => dp.AllCategoriesCountAsync())
            .ReturnsAsync(_bookCategoriesList.Count);

        var bookscount = _memberList
            .SelectMany(m => m.Loans)
            .Select(l => l.BookId)
            .Distinct()
            .Count();

        dataProviderMoq.Setup(dp => dp.AllBooksOnLoanCountAsync())
            .ReturnsAsync(bookscount);

        dataProviderMoq.Setup(dp => dp.AllMembersCountAsync())
            .ReturnsAsync(_memberList.Count);


        dataProviderMoq.Setup(dp => dp.MembersWithLendingsAsync())
            .ReturnsAsync(_lentBookList);
    }

    [Fact]
    public async Task Should_LoadPropertiesOnLoadMethod()
    {
        // Arrange
        var bookscount = _memberList
            .SelectMany(m => m.Loans)
            .Select(l => l.BookId)
            .Distinct()
            .Count();

        // Act
        await _viewModel.LoadAsync();

        // Assert
        Assert.NotNull(_viewModel.MembersWithLendings);
        Assert.Equal(_lentBookList.Count, _viewModel.MembersWithLendings.Count());
        Assert.Equal(bookscount, _viewModel.LentBooksCount);
        Assert.Equal(_bookCategoriesList.Count, _viewModel.LibraryCategoriesCount);
        Assert.Equal(_booksList.Count, _viewModel.LibraryBooksCount);
        Assert.Equal(_memberList.Count, _viewModel.LibraryMembersCount);
    }

    [Fact]
    public async Task Should_FillCollectionJustOneTime()
    {
        //Act
        await _viewModel.LoadAsync();
        await _viewModel.LoadAsync();
        //Assert
        Assert.Equal(_lentBookList.Count, _viewModel.MembersWithLendings.Count());
    }
    [Theory]
    [InlineData("LibraryBooksCount")]
    [InlineData("LibraryMembersCount")]
    [InlineData("LibraryCategoriesCount")]
    [InlineData("LentBooksCount")]
    [InlineData("MembersWithLendings")]
    public void Should_Raise_PropertyChanged_When_Property_Is_Changed(string propertyName)
    {
        // Arrange
        var viewModel = new DashboardViewModel(Mock.Of<IDashboardService>());
        var changedProperties = new List<string>();

        viewModel.PropertyChanged += (s, e) => changedProperties.Add(e.PropertyName);

        // Act
        switch (propertyName)
        {
            case "LibraryBooksCount":
                viewModel.LibraryBooksCount = 10;
                break;
            case "LibraryMembersCount":
                viewModel.LibraryMembersCount = 5;
                break;
            case "LibraryCategoriesCount":
                viewModel.LibraryCategoriesCount = 3;
                break;
            case "LentBooksCount":
                viewModel.LentBooksCount = 7;
                break;
            case "MembersWithLendings":
                viewModel.MembersWithLendings = new ObservableCollection<DashboardDto>();
                break;
        }

        // Assert
        Assert.Contains(propertyName, changedProperties);
    }


}