using UnityEngine;

namespace UI
{
    public class ThrustView : MonoBehaviour
    {
        [SerializeField] private RectTransform maskTransform;
        [SerializeField] private RectTransform targetValueArea;
        [SerializeField] private RectTransform targetValueHandler;

        public void SetTargetValue(float value)
        {
            if (value < 0f || value > 1f)
            {
                Debug.LogError($"Target value out of range: {value}");
                value = Mathf.Clamp01(value);
            }

            Vector2 targetPosition = Vector2.Lerp(Vector2.zero, targetValueArea.sizeDelta, value);
            targetPosition.x = targetValueArea.sizeDelta.x - targetPosition.x;
            targetValueHandler.anchoredPosition = targetPosition;
        }

        public void SetCurrentValue(float value)
        {
            if (value < 0f || value > 1f)
            {
                Debug.LogError($"Current value out of range: {value}");
                value = Mathf.Clamp01(value);
            }
            
            Vector2 anchorMax = maskTransform.anchorMax;
            anchorMax.y = value;
            maskTransform.anchorMax = anchorMax;
        }
    }
}
