using BunnyLoader;
using LumiworldReborn.Effects;
using Terraria;
using Terraria.ModLoader;

namespace LumiworldReborn;

// Keeps one full-screen effect alive while a world is open.
public class LumiSystem : ModSystem
{
    const string Key = "LumiworldReborn:main";

    public override void PostUpdateEverything()
    {
        if (Main.dedServ || Main.gameMenu) return;

        bool wanted = ModContent.GetInstance<LumiConfig>().Enabled;
        bool running = ScreenEffects.Find(Key) != null;

        if (wanted && !running) ScreenEffects.Spawn<LumiEffect>(fx => fx.Key = Key);
        else if (!wanted && running) ScreenEffects.Kill(Key);
    }

    public override void OnWorldUnload() => ScreenEffects.Kill(Key);
}
