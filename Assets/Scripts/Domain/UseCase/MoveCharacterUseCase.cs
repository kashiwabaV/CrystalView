using System;
using CrystalView.Domain.Model;
using CrystalView.Infrastructure;
using R3;
using VContainer.Unity;

namespace CrystalView.Domain.UseCase
{
    /// <summary>BackendClientが受信したstate_updateをCharacterStateModelへ反映する。</summary>
    public class MoveCharacterUseCase : IStartable, IDisposable
    {
        private readonly BackendClient _backendClient;
        private readonly CharacterStateModel _model;
        private IDisposable _subscription;

        public MoveCharacterUseCase(BackendClient backendClient, CharacterStateModel model)
        {
            _backendClient = backendClient;
            _model = model;
        }

        public void Start()
        {
            _subscription = _backendClient.OnStateUpdate.Subscribe(OnStateUpdate);
        }

        private void OnStateUpdate(StateUpdateMessage message)
        {
            _model.CurrentRoom.Value = message.room;
            _model.CurrentAction.Value = message.action;
            _model.ActionText.Value = message.action_text;
            _model.Params.Value = message.@params;
            _model.Expression.Value = message.expression;
        }

        public void Dispose()
        {
            _subscription?.Dispose();
        }
    }
}
