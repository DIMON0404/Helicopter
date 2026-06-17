using UnityEngine;

namespace UI
{
    public sealed class VerticalDashboard : MonoBehaviour
    {
        [SerializeField] private RectTransform parentRT;
        [SerializeField] private RectTransform arrow;

        public void SetValue(float value)
        {
            float size = parentRT.sizeDelta.y;
            float newY = size / 2f * value;
            Vector2 anchoredPosition = arrow.anchoredPosition;
            anchoredPosition.y = newY;
            arrow.anchoredPosition = anchoredPosition;
        }
    }
}