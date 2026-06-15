using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class ThrustGradientSetup : MonoBehaviour
    {
        [SerializeField] List<GradientGroup> gradientGroups;

        private void OnValidate()
        {
            if (gradientGroups == null)
            {
                return;
            }
            
            foreach (GradientGroup gradientGroup in gradientGroups)
            {
                gradientGroup.Apply();
            }
        }

        [Serializable]
        private sealed class GradientGroup
        {
            [SerializeField] private List<Image> images;
            [SerializeField] private Color colorFrom;
            [SerializeField] private Color colorTo;

            public void Apply()
            {
                if (images == null || images.Count == 0 || images.Any(i => i == null))
                {
                    return;
                }

                images[0].color = colorFrom;
                if (images.Count == 1)
                {
                    return;
                }
            
                int steps = images.Count - 1;
                for (int i = 1; i < steps; i++)
                {
                    Color color = Color.Lerp(colorFrom, colorTo, (float)i / steps);
                    images[i].color = color;
                }
            
                images[^1].color = colorTo;
            }
        }
    }
}
