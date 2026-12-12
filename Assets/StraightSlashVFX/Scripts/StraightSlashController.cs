using UnityEngine;

namespace StraightSlashVFX
{
    [ExecuteAlways]
    [RequireComponent(typeof(ParticleSystem))]
    public class StraightSlashController : MonoBehaviour
    {
        [Header("Color & HDR Glow (Unity 6 URP 2D Ready)")]
        [ColorUsage(true, true)]
        public Color slashColor = new Color(1f, 0.1f, 0.16f, 1f);

        [ColorUsage(true, true)]
        public Color fadeOutColor = new Color(0.55f, 0.01f, 0.04f, 0f);

        [Tooltip("Multiplier for URP Bloom glow intensity (1 = normal, >1 = HDR glow).")]
        [Range(0.5f, 5.0f)]
        public float hdrIntensity = 1.8f;

        [Header("Multi-Slash Pattern")]
        [Tooltip("Number of straight slash lines per activation.")]
        [Range(1, 40)]
        public int slashCount = 14;

        [Tooltip("Total duration of the rapid slash flurry.")]
        [Range(0.05f, 2.0f)]
        public float slashDuration = 0.32f;

        [Tooltip("How long each individual slash mark remains visible.")]
        [Range(0.05f, 1.5f)]
        public float slashLifetime = 0.24f;

        [Header("2D Straight Line Geometry")]
        [Tooltip("Min and Max length of each straight slash line.")]
        public Vector2 lengthRange = new Vector2(4.8f, 8.0f);

        [Tooltip("Min and Max thickness of each straight slash line.")]
        public Vector2 thicknessRange = new Vector2(0.14f, 0.30f);

        [Tooltip("2D radius in which slashes crisscross.")]
        [Range(0f, 5f)]
        public float spreadRadius = 1.15f;

        [Header("Finish Slash (Optional Final Cut)")]
        public bool enableFinishSlash = true;
        public ParticleSystem finishSlashSystem;

        [Range(0.5f, 3.0f)]
        public float finishSlashScale = 1.35f;

        [Header("2D Rendering & Playback")]
        public bool loop = false;
        public string sortingLayerName = "Default";
        public int sortingOrder = 10;

        private ParticleSystem _ps;

        private void Awake()
        {
            ApplySettings();
        }

        private void OnValidate()
        {
            ApplySettings();
        }

        public void ApplySettings()
        {
            if (_ps == null) _ps = GetComponent<ParticleSystem>();
            if (_ps == null) return;

            Color boostedMain = new Color(
                slashColor.r * hdrIntensity,
                slashColor.g * hdrIntensity,
                slashColor.b * hdrIntensity,
                slashColor.a
            );

            Color boostedFade = new Color(
                fadeOutColor.r * hdrIntensity,
                fadeOutColor.g * hdrIntensity,
                fadeOutColor.b * hdrIntensity,
                fadeOutColor.a
            );

            ConfigureParticleSystem(
                _ps,
                duration: slashDuration,
                delay: 0f,
                isLoop: loop,
                lifetime: slashLifetime,
                count: slashCount,
                isBurst: false,
                lenMin: lengthRange.x,
                lenMax: lengthRange.y,
                thickMin: thicknessRange.x,
                thickMax: thicknessRange.y,
                radius: spreadRadius,
                mainCol: boostedMain,
                fadeCol: boostedFade
            );

            if (finishSlashSystem != null)
            {
                finishSlashSystem.gameObject.SetActive(enableFinishSlash);
                if (enableFinishSlash)
                {
                    ConfigureParticleSystem(
                        finishSlashSystem,
                        duration: slashDuration + 0.15f,
                        delay: slashDuration * 0.85f,
                        isLoop: loop,
                        lifetime: slashLifetime * 1.25f,
                        count: 1,
                        isBurst: true,
                        lenMin: lengthRange.y * finishSlashScale,
                        lenMax: lengthRange.y * finishSlashScale * 1.1f,
                        thickMin: thicknessRange.y * 1.35f,
                        thickMax: thicknessRange.y * 1.55f,
                        radius: spreadRadius * 0.25f,
                        mainCol: boostedMain,
                        fadeCol: boostedFade
                    );
                }
            }
        }

        private void ConfigureParticleSystem(
            ParticleSystem ps,
            float duration,
            float delay,
            bool isLoop,
            float lifetime,
            int count,
            bool isBurst,
            float lenMin,
            float lenMax,
            float thickMin,
            float thickMax,
            float radius,
            Color mainCol,
            Color fadeCol)
        {
            var main = ps.main;
            main.duration = Mathf.Max(duration, 0.05f);
            main.startDelay = delay;
            main.loop = isLoop;
            main.startLifetime = lifetime;
            main.startSpeed = 0f;
            main.startSize3D = true;
            main.startSizeX = new ParticleSystem.MinMaxCurve(lenMin, lenMax);
            main.startSizeY = new ParticleSystem.MinMaxCurve(thickMin, thickMax);
            main.startSizeZ = 1f;
            main.startRotation3D = true;
            main.startRotationX = 0f;
            main.startRotationY = 0f;
            main.startRotationZ = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.startColor = mainCol;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.maxParticles = Mathf.Max(count * 3, 30);

            var emission = ps.emission;
            emission.enabled = true;
            if (isBurst)
            {
                emission.rateOverTime = 0f;
                emission.SetBursts(new ParticleSystem.Burst[]
                {
                    new ParticleSystem.Burst(0f, (short)count)
                });
            }
            else
            {
                emission.SetBursts(System.Array.Empty<ParticleSystem.Burst>());
                emission.rateOverTime = count / Mathf.Max(duration, 0.01f);
            }

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = radius;
            shape.radiusThickness = 1f;

            var col = ps.colorOverLifetime;
            col.enabled = true;
            Gradient grad = new Gradient();
            grad.SetKeys(
                new GradientColorKey[]
                {
                    new GradientColorKey(Color.white * hdrIntensity, 0.0f),
                    new GradientColorKey(mainCol, 0.22f),
                    new GradientColorKey(fadeCol, 1.0f)
                },
                new GradientAlphaKey[]
                {
                    new GradientAlphaKey(1.0f, 0.0f),
                    new GradientAlphaKey(1.0f, 0.45f),
                    new GradientAlphaKey(0.0f, 1.0f)
                }
            );
            col.color = grad;

            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.separateAxes = true;

            AnimationCurve curveX = new AnimationCurve(
                new Keyframe(0.0f, 0.55f),
                new Keyframe(0.12f, 1.05f),
                new Keyframe(1.0f, 1.15f)
            );
            AnimationCurve curveY = new AnimationCurve(
                new Keyframe(0.0f, 1.25f),
                new Keyframe(0.25f, 0.85f),
                new Keyframe(1.0f, 0.04f)
            );
            sol.x = new ParticleSystem.MinMaxCurve(1f, curveX);
            sol.y = new ParticleSystem.MinMaxCurve(1f, curveY);
            sol.z = new ParticleSystem.MinMaxCurve(1f);

            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            if (renderer != null)
            {
                renderer.renderMode = ParticleSystemRenderMode.Billboard;
                renderer.sortingLayerName = sortingLayerName;
                renderer.sortingOrder = sortingOrder;
            }
        }

        public void PlaySlash()
        {
            if (_ps == null) _ps = GetComponent<ParticleSystem>();
            if (_ps == null) return;

            ApplySettings();
            _ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            _ps.Play(true);
        }
    }
}
