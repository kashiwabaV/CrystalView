using CrystalView.Infrastructure;
using CrystalView.Presentation.Presenter;
using R3;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace CrystalView.Presentation.View
{
    public class StatusBarView : MonoBehaviour
    {
        [SerializeField] private Text hungerText;
        [SerializeField] private Text fatigueText;
        [SerializeField] private Text hygieneText;
        [SerializeField] private Text focusText;

        [Inject]
        public void Construct(ObserverPresenter presenter)
        {
            presenter.Params
                .Subscribe(UpdateParams)
                .RegisterTo(destroyCancellationToken);
        }

        private void UpdateParams(CharacterParams p)
        {
            hungerText.text  = $"空腹 {p.hunger:0}";
            fatigueText.text = $"疲労 {p.fatigue:0}";
            hygieneText.text = $"清潔 {p.hygiene:0}";
            focusText.text   = $"集中 {p.focus:0}";
        }
    }
}
