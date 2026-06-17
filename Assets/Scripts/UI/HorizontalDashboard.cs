using UnityEngine;

namespace UI
{
    public sealed class HorizontalDashboard : MonoBehaviour
    {
        [SerializeField] private RectTransform parentRT;
        [SerializeField] private RectTransform arrow;

        public void SetValue(float value)
        {
            float size = parentRT.sizeDelta.x;
            float newX = size / 2f * value;
            Vector2 anchoredPosition = arrow.anchoredPosition;
            anchoredPosition.x = newX;
            arrow.anchoredPosition = anchoredPosition;
        }
    }
}