using FluentAssertions;
using Moq;
using Wazhechin.Model;
using Wazhechin.Service.Base;
using Wazhechin.Service.Interface;
using Wazhechin.ViewModel.Base;
using Wazhechin.ViewModel.Helper;
using Wazhechin.ViewModel.Interfaces.Member;
using Wazhechin.ViewModel.ViewModels.MemberVm;
using Wazhechin.ViewModelTests.BaseTest.BaseViewModelTest;
using Xunit;

namespace Wazhechin.ViewModelTests.ViewModels.MemberTest;

public class MemberListViewModelTest : ListViewModelBaseTest<Member>
{
   #region Base Methods

   protected override Mock<IServiceBase<Member>> CreateAndSetupDataProviderMock()
   {
      var serviceMock = new Mock<IMemberService>();
      return serviceMock.As<IServiceBase<Member>>();
   }
   protected override ListViewModelBase<Member> CreateViewModel()
   {
      
      var vm = new MemberListViewModel(
         DetailViewModelFactoryMock.Object, 
         WinDialogServiceMock.Object,
         (IMemberService)ServiceMock!.Object
         ,MessageDialogServiceMock.Object);

      return vm;
   }
   protected override string GetDetailViewModelName() => nameof(MemberDetailViewModel);
   protected override List<Member> GetListOfEntityItems()
   {
      var list = new List<Member>
      {
         new Member
         {
            Id = 1,FirstName = "Mousa",LastName = "Amiri",Mobile = "09123456789",
            NationalCode = "1234567890",
            MemberAddress = new MemberAddress{City = "Tehran", Address = "Vali Asr", PostalCode = "123456"}
         },
         new Member
         {
            Id = 2,FirstName = "Ali",LastName = "Rezaei",Mobile = "09123456780",
            NationalCode = "0987654321",
            MemberAddress = new MemberAddress{City = "Mashhad", Address = "Azadi", PostalCode = "654321"}
         },
         new Member
         {
            Id = 3,FirstName = "Sara",LastName = "Mohammadi",Mobile = "09123456781",
            NationalCode = "1122334455",
            MemberAddress = new MemberAddress{City = "Isfahan", Address = "Kaveh", PostalCode = "987654"}
         }
      };
      return list;
   }
   #endregion

   #region Search Filter Tests

   [Fact]
   public async Task Should_SearchText_FilterByFirstName()
   {
      // Arrange
      await Vm.LoadAsync();

      // Act
      Vm.SearchText = "Mousa";

      // Assert
      Vm.Entities.Should().HaveCount(1);
      Vm.Entities.Should().ContainSingle(m => m.FirstName == "Mousa" && m.LastName == "Amiri");
   }

   [Fact]
   public async Task Should_SearchText_FilterByLastName()
   {
      // Arrange
      await Vm.LoadAsync();

      // Act
      Vm.SearchText = "Rezaei";

      // Assert
      Vm.Entities.Should().HaveCount(1);
      Vm.Entities.Should().ContainSingle(m => m.FirstName == "Ali" && m.LastName == "Rezaei");
   }

   [Fact]
   public async Task Should_SearchText_CaseInsensitive()
   {
      // Arrange
      await Vm.LoadAsync();

      // Act
      Vm.SearchText = "mousa"; // حروف کوچک

      // Assert
      Vm.Entities.Should().HaveCount(1);
      Vm.Entities.Should().ContainSingle(m => m.FirstName == "Mousa" && m.LastName == "Amiri");
   }

   [Fact]
   public async Task Should_EmptySearchText_ReturnAllItems()
   {
      // Arrange
      await Vm.LoadAsync();
      Vm.SearchText = "Mousa";

      // Act
      Vm.SearchText = "";

      // Assert
      Vm.Entities.Should().HaveCount(DtoList.Count);
      Vm.Entities.Should().BeEquivalentTo(DtoList);
   }

   #endregion
}