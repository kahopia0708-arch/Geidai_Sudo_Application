using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Geidai.Foundation
{
    /// <summary>共通ピルボタン用のタップ SE（指をおした瞬間に鳴らす）。</summary>
    [DisallowMultipleComponent]
    public sealed class GeidaiUiButtonClickSound : MonoBehaviour, IPointerDownHandler
    {
        private Button _button;

        private void Awake()
        {
            _button = GetComponent<Button>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_button != null && !_button.interactable)
                return;
            GeidaiUiSfx.PlayClick();
        }
    }
}