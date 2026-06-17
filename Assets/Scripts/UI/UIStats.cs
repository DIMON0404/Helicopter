using System.Globalization;
using TMPro;
using UnityEngine;

namespace UI
{
    public sealed class UIStats : MonoBehaviour
    {
        [SerializeField] private TMP_Text attitude;
        
        [SerializeField] private TMP_Text pitchAngle;
        [SerializeField] private TMP_Text yawAngle;
        [SerializeField] private TMP_Text rollAngle;

        public void UpdateStats(Stats stats)
        {
            attitude.text = stats.Attitude.ToString("F1", CultureInfo.InvariantCulture);
            pitchAngle.text = stats.PitchAngle.ToString("F1", CultureInfo.InvariantCulture) + "°";
            yawAngle.text = stats.YawAngle.ToString("F1", CultureInfo.InvariantCulture) + "°";
            rollAngle.text = stats.RollAngle.ToString("F1", CultureInfo.InvariantCulture) + "°";
        }

        public sealed record Stats(
            float Attitude,
            float PitchAngle,
            float YawAngle,
            float RollAngle
        );
    }
}