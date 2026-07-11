using CrystalView.Presentation.Presenter;
using R3;
using TMPro;
using UnityEngine;
using VContainer;

namespace CrystalView.Presentation.View
{
    public class ObserverView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI roomNameText;
        [SerializeField] private TextMeshProUGUI actionText;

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
