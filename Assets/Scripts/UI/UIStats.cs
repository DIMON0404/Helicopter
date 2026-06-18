using System.Globalization;
using TMPro;
using UnityEngine;

namespace UI
{
    public sealed class UIStats : MonoBehaviour
    {
        [SerializeField] private TMP_Text x;
        [SerializeField] private TMP_Text y;
        [SerializeField] private TMP_Text attitude;

        [SerializeField] private TMP_Text attitudeSpeed;
        [SerializeField] private TMP_Text forwardSpeed;
        [SerializeField] private TMP_Text sideSpeed;

        [SerializeField] private TMP_Text pitchAngle;
        [SerializeField] private TMP_Text yawAngle;
        [SerializeField] private TMP_Text rollAngle;
        
        [SerializeField] private TMP_Text pitchAngleSpeed;
        [SerializeField] private TMP_Text yawAngleSpeed;
        [SerializeField] private TMP_Text rollAngleSpeed;
        
        public void UpdateStats(Stats stats)
        {
            x.text = stats.XPose.ToString("F2", CultureInfo.InvariantCulture);
            y.text = stats.YPose.ToString("F2", CultureInfo.InvariantCulture);
            attitude.text = stats.Attitude.ToString("F1", CultureInfo.InvariantCulture);
            
            attitudeSpeed.text = stats.AttitudeSpeed.ToString("F1", CultureInfo.InvariantCulture) + "/s";
            forwardSpeed.text = stats.ForwardSpeed.ToString("F1", CultureInfo.InvariantCulture) + "/s";
            sideSpeed.text = stats.SideSpeed.ToString("F1", CultureInfo.InvariantCulture) + "/s";
            
            pitchAngle.text = stats.PitchAngle.ToString("F1", CultureInfo.InvariantCulture) + "°";
            yawAngle.text = stats.YawAngle.ToString("F1", CultureInfo.InvariantCulture) + "°";
            rollAngle.text = stats.RollAngle.ToString("F1", CultureInfo.InvariantCulture) + "°";
            
            pitchAngleSpeed.text = stats.PitchAngleSpeed.ToString("F1", CultureInfo.InvariantCulture) + "°/s";
            yawAngleSpeed.text = stats.YawAngleSpeed.ToString("F1", CultureInfo.InvariantCulture) + "°/s";
            rollAngleSpeed.text = stats.RollAngleSpeed.ToString("F1", CultureInfo.InvariantCulture) + "°/s";
        }

        public sealed record Stats(
            float XPose,
            float YPose,
            float Attitude,
            float AttitudeSpeed,
            float ForwardSpeed,
            float SideSpeed,
            float PitchAngle,
            float YawAngle,
            float RollAngle,
            float PitchAngleSpeed,
            float YawAngleSpeed,
            float RollAngleSpeed
        );
    }
}