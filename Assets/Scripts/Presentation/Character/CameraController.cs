using UnityEngine;
using UnityEngine.InputSystem;

namespace CrystalView.Presentation.Character
{
    /// <summary>追従モード / スクロールモードの切り替え。仕様: docs/unity/app1_observer.md</summary>
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private float followSpeed = 5f;
        [SerializeField] private float dragSpeed = 0.02f;
        [SerializeField] private float scrollSpeed = 0.05f;

        private bool _followMode = true;

        private void Update()
        {
            var mouse = Mouse.current;
            if (mouse == null || target == null) return;

            var dragging = mouse.leftButton.isPressed;
            var scroll = mouse.scroll.ReadValue().y;

            if (_followMode && (dragging || Mathf.Abs(scroll) > 0.01f))
            {
                _followMode = false;
            }

            if (_followMode)
            {
                var followTarget = new Vector3(target.position.x, transform.position.y, transform.position.z);
                transform.position = Vector3.Lerp(transform.position, followTarget, followSpeed * Time.deltaTime);
                return;
            }

            if (dragging)
            {
                var deltaX = -mouse.delta.ReadValue().x * dragSpeed;
                transform.position += new Vector3(deltaX, 0f, 0f);
            }
            if (Mathf.Abs(scroll) > 0.01f)
            {
                transform.position += new Vector3(-scroll * scrollSpeed, 0f, 0f);
            }
        }

        /// <summary>「追従に戻る」ボタンから呼び出す。</summary>
        public void ReturnToFollow()
        {
            _followMode = true;
        }
    }
}
