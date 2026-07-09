using CrystalView.Infrastructure;
using R3;
using UnityEngine;

namespace CrystalView.Domain.Model
{
    [CreateAssetMenu(fileName = "CharacterStateModel", menuName = "CrystalView/CharacterStateModel")]
    public class CharacterStateModel : ScriptableObject
    {
        public readonly ReactiveProperty<string> CurrentRoom = new(string.Empty);
        public readonly ReactiveProperty<string> CurrentAction = new(string.Empty);
        public readonly ReactiveProperty<string> ActionText = new(string.Empty);
        public readonly ReactiveProperty<CharacterParams> Params = new(new CharacterParams());
        public readonly ReactiveProperty<string> Expression = new("neutral");
    }
}
