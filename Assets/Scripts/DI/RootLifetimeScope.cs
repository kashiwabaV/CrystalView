using CrystalView.Domain.Model;
using CrystalView.Domain.UseCase;
using CrystalView.Infrastructure;
using CrystalView.Presentation.Presenter;
using CrystalView.Presentation.View;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using CharacterController = CrystalView.Presentation.Character.CharacterController;

public class RootLifetimeScope : LifetimeScope
{
    [SerializeField] private CharacterStateModel characterStateModel;

    protected override void Configure(IContainerBuilder builder)
    {
        // Infrastructure
        builder.RegisterComponentInHierarchy<BackendClient>();
        builder.Register<RoomRepository>(Lifetime.Singleton);

        // Model（SO は Inspector から注入）
        builder.RegisterInstance(characterStateModel);

        // UseCase
        builder.RegisterEntryPoint<MoveCharacterUseCase>(Lifetime.Singleton);
        // builder.Register<SendChatUseCase>(Lifetime.Singleton);  // Phase3 で追加

        // Presenter
        builder.Register<ObserverPresenter>(Lifetime.Singleton);
        // builder.Register<ChatPresenter>(Lifetime.Singleton);    // Phase3 で追加
        // builder.Register<DiaryPresenter>(Lifetime.Singleton);   // Phase4 で追加

        // View / Character（シーン上のコンポーネントへ [Inject] で配信）
        builder.RegisterComponentInHierarchy<ObserverView>();
        builder.RegisterComponentInHierarchy<StatusBarView>();
        builder.RegisterComponentInHierarchy<CharacterController>();
    }
}
