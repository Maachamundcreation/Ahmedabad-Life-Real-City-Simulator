using System.Collections.Generic;
using UnityEngine;

namespace AhmedabadLife.World
{
    /// <summary>
    /// Shared materials for procedurally built city geometry. Every distinct
    /// colour creates ONE material that hundreds of primitives reuse, which
    /// keeps draw calls and memory low on Android. Uses the URP Lit shader
    /// with a Standard fallback, so it works with or without URP assigned.
    /// No external assets are involved (zero budget).
    /// </summary>
    public class ProceduralMaterialCache
    {
        private readonly Dictionary<Color, Material> _plain = new Dictionary<Color, Material>();
        private readonly Dictionary<Color, Material> _emissive = new Dictionary<Color, Material>();
        private Shader _shader;

        /// <summary>Window glass; glows warm at night via SetNightMode.</summary>
        public Material WindowMaterial { get; private set; }

        /// <summary>Street-lamp heads; glow at night via SetNightMode.</summary>
        public Material LampMaterial { get; private set; }

        public ProceduralMaterialCache()
        {
            WindowMaterial = GetEmissive(new Color(0.16f, 0.24f, 0.34f), 0.15f);
            LampMaterial = GetEmissive(new Color(1f, 0.85f, 0.55f), 0.2f);
        }

        public Material Get(Color color)
        {
            if (_plain.TryGetValue(color, out Material cached))
            {
                return cached;
            }

            Material material = CreateMaterial(color);
            _plain[color] = material;
            return material;
        }

        public Material GetEmissive(Color color, float intensity)
        {
            if (_emissive.TryGetValue(color, out Material cached))
            {
                return cached;
            }

            Material material = CreateMaterial(color);
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * intensity);
            _emissive[color] = material;
            return material;
        }

        /// <summary>One global switch: windows and lamps light up at night.</summary>
        public void SetNightMode(bool night)
        {
            WindowMaterial.SetColor("_EmissionColor",
                new Color(1f, 0.72f, 0.35f) * (night ? 1.1f : 0.05f));
            LampMaterial.SetColor("_EmissionColor",
                new Color(1f, 0.82f, 0.45f) * (night ? 2.2f : 0.1f));
        }

        private Material CreateMaterial(Color color)
        {
            if (_shader == null)
            {
                _shader = Shader.Find("Universal Render Pipeline/Lit");
                if (_shader == null)
                {
                    _shader = Shader.Find("Standard");
                }
            }

            Material material = new Material(_shader);
            // URP Lit reads _BaseColor, Standard reads _Color; set both.
            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", color);
            }

            material.color = color;
            if (material.HasProperty("_Smoothness"))
            {
                material.SetFloat("_Smoothness", 0.15f);
            }

            return material;
        }
    }
}
