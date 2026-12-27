using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace LumiworldReborn;

public class LumiConfig : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ClientSide;

    [DefaultValue(true)] public bool Enabled;

    [Header("Light")]
    [Range(0f, 2f)] [Increment(0.1f)] [DefaultValue(1f)] public float GodRays;
    [Range(0f, 1f)] [Increment(0.05f)] [DefaultValue(0.6f)] public float Shadows;
    [Range(0f, 1f)] [Increment(0.05f)] [DefaultValue(0.75f)] public float AmbientOcclusion;
    [Range(0f, 2f)] [Increment(0.1f)] [DefaultValue(1f)] public float Relief;
    [Range(0f, 2f)] [Increment(0.1f)] [DefaultValue(0.8f)] public float Glow;
    [Range(-300, 300)] [Increment(20)] [DefaultValue(0)] public int SunHeight;

    [Header("Color")]
    [DefaultValue(true)] public bool FilmicToneMapping;
    [Range(1.5f, 5f)] [Increment(0.1f)] [DefaultValue(2.5f)] public float Exposure;
    [Range(-0.2f, 0.2f)] [Increment(0.02f)] [DefaultValue(0.14f)] public float Vibrance;
    [Range(0f, 1f)] [Increment(0.05f)] [DefaultValue(0.8f)] public float SunsetColors;
    [Range(0f, 1f)] [Increment(0.05f)] [DefaultValue(0.3f)] public float Vignette;

    [Header("Rain")]
    [Range(0f, 2f)] [Increment(0.1f)] [DefaultValue(1.4f)] public float RainDistort;
    [Range(0f, 2f)] [Increment(0.1f)] [DefaultValue(1f)] public float RainStreaks;
    [Range(0f, 1f)] [Increment(0.05f)] [DefaultValue(0.6f)] public float RainGloom;
    [Range(0f, 2f)] [Increment(0.1f)] [DefaultValue(0.6f)] public float RainShake;
    [DefaultValue(false)] public bool TestRain;
}
