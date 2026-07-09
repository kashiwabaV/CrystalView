using System;
using System.Threading;
using CrystalView.Infrastructure;
using CrystalView.Presentation.Presenter;
using Cysharp.Threading.Tasks;
using R3;
using UnityEngine;
using VContainer;

namespace CrystalView.Presentation.Character
{
    /// <summary>廊下上を歩いて目的の部屋の扉位置まで移動する。仕様: docs/unity/app1_observer.md</summary>
    public class CharacterController : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private float moveSpeed = 2f;
        [SerializeField] private float unitsPerHallwayStep = 2f;
        [SerializeField] private float frontLayerZOffset = -1f;
        [SerializeField] private float backLayerZOffset = 1f;

        private static readonly int IsWalkingHash = Animator.StringToHash("IsWalking");

        private CancellationTokenSource _moveCts;

        [Inject]
        public void Construct(ObserverPresenter presenter)
        {
            presenter.MoveCommand
                .Subscribe(OnMoveCommand)
                .RegisterTo(destroyCancellationToken);
        }

        private void OnMoveCommand(RoomDefinition room)
        {
            _moveCts?.Cancel();
            _moveCts = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
            MoveToAsync(room, _moveCts.Token).Forget();
        }

        private async UniTaskVoid MoveToAsync(RoomDefinition room, CancellationToken token)
        {
            var zOffset = room.layer switch
            {
                "front" => frontLayerZOffset,
                "back" => backLayerZOffset,
                _ => transform.position.z,
            };
            var targetX = room.hallway_x * unitsPerHallwayStep;
            var target = new Vector3(targetX, transform.position.y, transform.position.z);

            try
            {
                if (animator != null) animator.SetBool(IsWalkingHash, true);

                while (Vector3.Distance(transform.position, target) > 0.01f)
                {
                    transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);
                    await UniTask.Yield(PlayerLoopTiming.Update, token);
                }
                transform.position = target;

                // 部屋レイヤー（前景/後景）を反映
                transform.position = new Vector3(transform.position.x, transform.position.y, zOffset);
            }
            catch (OperationCanceledException)
            {
                // 移動中に次のコマンドが来た場合はここに来る（正常系）
            }
            finally
            {
                if (animator != null) animator.SetBool(IsWalkingHash, false);
            }
        }
    }
}
