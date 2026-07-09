using CrystalView.Presentation.Presenter;
using R3;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace CrystalView.Presentation.View
{
    public class ObserverView : MonoBehaviour
    {
        [SerializeField] private Text roomNameText;
        [SerializeField] private Text actionText;

        [Inject]
        public void Construct(ObserverPresenter presenter)
        {
            presenter.CurrentRoomName
                .Subscribe(name => roomNameText.text = name)
                .RegisterTo(destroyCancellationToken);

            presenter.CurrentActionText
                .Subscribe(text => actionText.text = text)
                .RegisterTo(destroyCancellationToken);
        }
    }
}
