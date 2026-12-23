using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlockJam
{
    /// <summary>Makes a button give way a little while a finger is on it.</summary>
    [RequireComponent(typeof(Button))]
    public sealed class PressEffect : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        private const float PressedScale = 0.93f;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (GetComponent<Button>().IsInteractable())
                transform.localScale = Vector3.one * PressedScale;
        }

        public void OnPointerUp(PointerEventData eventData) => transform.localScale = Vector3.one;

        private void OnDisable() => transform.localScale = Vector3.one;
    }
}
