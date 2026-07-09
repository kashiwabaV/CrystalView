using CrystalView.Domain.Model;
using CrystalView.Infrastructure;
using R3;

namespace CrystalView.Presentation.Presenter
{
    public class ObserverPresenter
    {
        public Observable<string> CurrentRoomName { get; }
        public Observable<string> CurrentActionText { get; }
        public Observable<CharacterParams> Params { get; }
        public Observable<RoomDefinition> MoveCommand { get; }

        public ObserverPresenter(CharacterStateModel model, RoomRepository roomRepository)
        {
            CurrentRoomName = model.CurrentRoom.Select(roomId => roomRepository.GetRoom(roomId)?.name ?? roomId);
            CurrentActionText = model.ActionText;
            Params = model.Params;
            MoveCommand = model.CurrentRoom
                .Select(roomRepository.GetRoom)
                .Where(room => room != null);
        }
    }
}
