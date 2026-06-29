using Wazhechin.Model.Base;
using Wazhechin.Service.Base;
using Wazhechin.ViewModel.Base;
using Wazhechin.ViewModel.Service;
using Wazhechin.ViewModel.ViewModels.Options;
using Wazhechin.ViewModel.Wrapper;

namespace Wazhechin.ViewModelTests.Helper;
using Moq;
using System;

public static class TestViewModelFactory
{
    public class Dependencies<TServiceBase,TSelectEntity>
        where TServiceBase : class
        where TSelectEntity:BaseEntity,new()
    {
        public Mock<IMessageService> Message { get; set; }
        public Mock<IWindowDialogService> Dialog { get; set; }
        public Mock<ISelectItemsViewModel<TSelectEntity>> Chooser { get; set; }
        public Mock<TServiceBase> Service { get; set; }
    }

    public class ViewModelTestContext<TEntity, TWrapper, TViewModel>
        where TEntity : BaseEntity, new()
        where TWrapper : ModelWrapper<TEntity>
        where TViewModel : DetailViewModelBase<TEntity, TWrapper>
    {
        public TEntity Entity { get; set; }
        public TViewModel ViewModel { get; set; }
        public Mock<IServiceBase<TEntity>> ServiceBaseMock { get; set; }
        public Dependencies<IServiceBase<TEntity>,TEntity> Dependencies { get; set; }
    }

    public static ViewModelTestContext<TSelectEntity, TWrapper, TViewModel> 
        Create<TSelectEntity, TWrapper, TViewModel>
        (Func<TSelectEntity> createEntity, Func<IServiceBase<TSelectEntity>, 
            Dependencies<IServiceBase<TSelectEntity>,TSelectEntity>, TViewModel> createViewModel)
        where TSelectEntity : BaseEntity, new()
        where TWrapper : ModelWrapper<TSelectEntity>
        where TViewModel : DetailViewModelBase<TSelectEntity, TWrapper>
    {
        var entity = createEntity();

        var dialogMoq = new Mock<IWindowDialogService>();
        var messageMoq = new Mock<IMessageService>();
        var chooserMoq = new Mock<ISelectItemsViewModel<TSelectEntity>>();
        var serviceMoq = new Mock<IServiceBase<TSelectEntity>>();

        // Sample setup (optional)
        serviceMoq.Setup(s => s.GetByIdAsync(entity.Id)).ReturnsAsync(entity);

        var dependencies = new Dependencies<IServiceBase<TSelectEntity>,TSelectEntity>
        {
            Dialog = dialogMoq,
            Message = messageMoq,
            Chooser = chooserMoq,
            Service = serviceMoq
        };

        var viewModel = createViewModel(serviceMoq.Object, dependencies);

        return new ViewModelTestContext<TSelectEntity, TWrapper, TViewModel>
        {
            Entity = entity,
            ViewModel = viewModel,
            ServiceBaseMock = serviceMoq,
            Dependencies = dependencies
        };
    }
}
