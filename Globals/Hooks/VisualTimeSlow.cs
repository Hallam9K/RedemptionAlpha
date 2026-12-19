using System;
using MonoMod.Cil;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.Liquid;
using Terraria.GameContent.Shaders;
using Terraria.Graphics.Capture;
using Terraria.ModLoader;

namespace Redemption.Globals.Hooks;

public class VisualTimeSlow : ModSystem
{
    /// <summary>
    /// Factor is not to be set directly, use <see cref="SetFactor"/>
    /// </summary>
    public static float Factor = 1f;

    private static byte framesWithABrokenFactor;

    public override void Load()
    {
        On_Main.DoUpdate += ResetFactor;
        IL_Main.DoUpdate += SlowTimeForVisualEffects;

        On_Rain.MakeRain += PreventRainSpawn;
        IL_Rain.Update += AlterRainSpeed;

        IL_SandstormShaderData.Update += AlterShaderSpeed;
        IL_BlizzardShaderData.Update += AlterShaderSpeed;

        IL_Dust.UpdateDust += SlowDust;
        IL_Gore.Update += SlowGoreNormal;
        IL_Gore.UpdateAmbientFloorCloud += SlowGore;
        IL_Gore.UpdateAmbientAirborneCloud += SlowGore;
        IL_Gore.UpdateFogMachineCloud += SlowGore;
        IL_Gore.UpdateLightningBunnySparks += SlowGore;
        IL_Gore.Gore_UpdateLeaf += SlowLeaves;
        On_Gore.Update += SlowGoreWind;

        // TODO: Change to UpdateWorld_Gores in 1.4.5
        IL_Main.DoUpdateInWorld += _ => { };

        IL_TileDrawing.Update += SlowWindSway;

        IL_Cloud.Update += SlowClouds;
        IL_Main.DrawSurfaceBG += SlowBGClouds;
    }

    public static void SetFactor(float factor)
    {
        Factor = factor;
        framesWithABrokenFactor = 0;
    }

    private static void EmitMultBySlowFactorF(ILCursor c)
    {
        c.EmitLdsfld(typeof(VisualTimeSlow).GetField(nameof(Factor)));
        c.EmitMul();
    }

    private static void EmitMultBySlowFactorV(ILCursor c)
    {
        c.EmitLdsfld(typeof(VisualTimeSlow).GetField(nameof(Factor)));
        c.EmitCall(typeof(Vector2).GetMethod("op_" + nameof(Vector2.Multiply), [typeof(Vector2), typeof(float)]));
    }

    private static void ResetFactor(On_Main.orig_DoUpdate orig, Main self, ref GameTime gameTime)
    {
        if (!CaptureManager.Instance.IsCapturing)
            Main.GlobalTimerPaused = false;

        orig(self, ref gameTime);

        if (MathF.Abs(Factor - 1f) > float.Epsilon)
        {
            framesWithABrokenFactor++;
            if (framesWithABrokenFactor > 5)
            {
                Factor = 1f;
                framesWithABrokenFactor = 0;
            }
        }
        else
        {
            framesWithABrokenFactor = 0;
        }
    }

    private static void SlowTimeForVisualEffects(ILContext il)
    {
        var c = new ILCursor(il);

        c.GotoNext(MoveType.After, i => i.MatchLdsfld<Main>(nameof(Main.timeForVisualEffects)));
        c.GotoNext(MoveType.After, i => i.MatchLdcR8(out _));

        // Pop constant 1.0 and replace it with (double)Factor
        c.EmitPop();
        c.EmitLdsfld(typeof(VisualTimeSlow).GetField(nameof(Factor)));
        c.EmitConvR8();
    }

    private static void PreventRainSpawn(On_Rain.orig_MakeRain orig)
    {
        if (Factor <= 0f)
            return;

        orig();
    }

    private static void AlterRainSpeed(ILContext il)
    {
        var c = new ILCursor(il);

        c.GotoNext(MoveType.After, i => i.MatchLdfld<Rain>(nameof(Rain.velocity)));

        EmitMultBySlowFactorV(c);
    }

    private static void AlterShaderSpeed(ILContext il)
    {
        var c = new ILCursor(il);

        c.GotoNext(MoveType.After, i => i.MatchCall<Vector2>(nameof(Vector2.Normalize)));
        c.GotoNext(MoveType.Before, i => i.MatchStloc(out _));

        EmitMultBySlowFactorV(c);
    }

    private static void SlowDust(ILContext il)
    {
        var c = new ILCursor(il);

        c.GotoNext(MoveType.After, i => i.MatchLdfld<Dust>(nameof(Dust.position)));
        c.GotoNext(MoveType.After, i => i.MatchLdfld<Dust>(nameof(Dust.velocity)));

        EmitMultBySlowFactorV(c);

        c.Next = null;

        c.GotoPrev(MoveType.After, i => i.MatchLdfld<Dust>(nameof(Dust.rotation)));
        c.GotoNext(MoveType.After, i => i.MatchMul());

        EmitMultBySlowFactorF(c);
    }

    private static void SlowGore(ILContext il)
    {
        var c = new ILCursor(il);

        c.GotoNext(MoveType.After,
            i => i.MatchLdarg0(),
            i => i.MatchLdarg0(),
            i => i.MatchLdfld<Gore>(nameof(Gore.position)),
            i => i.MatchLdarg0(),
            i => i.MatchLdfld<Gore>(nameof(Gore.velocity)));

        EmitMultBySlowFactorV(c);
    }

    private static void SlowGoreNormal(ILContext il)
    {
        var c = new ILCursor(il);

        c.GotoNext(MoveType.After, i => i.MatchCall<Gore>(nameof(Gore.Gore_UpdateLeaf)));
        c.GotoNext(MoveType.After, i => i.MatchLdfld<Gore>(nameof(Gore.velocity)));

        EmitMultBySlowFactorV(c);
    }

    private static void SlowLeaves(ILContext il)
    {
        var c = new ILCursor(il);

        // Vector2 vector = position + new Vector2(12f) / 2f - new Vector2(4f) / 2f;
        var vectorIndex = -1;

        c.GotoNext(MoveType.After, i => i.MatchStloc(out vectorIndex));
        c.GotoNext(MoveType.After, i => i.MatchStindR4());

        // vector = Vector2.Lerp(position, vector, Factor)
        c.EmitLdarg0();
        c.EmitLdfld(typeof(Gore).GetField(nameof(Gore.position)));
        c.EmitLdloc(vectorIndex);
        c.EmitLdsfld(typeof(VisualTimeSlow).GetField(nameof(Factor)));
        c.EmitCall(typeof(Vector2).GetMethod(nameof(Vector2.Lerp), [typeof(Vector2), typeof(Vector2), typeof(float)]));
        c.EmitStloc(vectorIndex);

        c.GotoNext(MoveType.After, i => i.MatchCall<Collision>(nameof(Collision.TileCollision)));
        EmitMultBySlowFactorV(c);

        c.GotoNext(MoveType.Before, i => i.MatchCall<Collision>(nameof(Collision.TileCollision)));
        c.GotoPrev(MoveType.After, i => i.MatchStloc(out _));
        for (var k = 0; k < 2; k++)
            c.GotoNext(MoveType.After, i => i.MatchLdloc(out _));

        EmitMultBySlowFactorV(c);

        c.GotoNext(MoveType.Before, i => i.MatchCall<Collision>(nameof(Collision.SlopeCollision)));
        c.GotoPrev(MoveType.After, i => i.MatchStloc(out _));
        for (var k = 0; k < 2; k++)
            c.GotoNext(MoveType.After, i => i.MatchLdloc(out _));

        EmitMultBySlowFactorV(c);

        for (var k = 0; k < 2; k++)
        {
            c.GotoNext(MoveType.After,
                i => i.MatchLdfld<Gore>(nameof(Gore.position)),
                i => i.MatchLdloc(out _));

            EmitMultBySlowFactorV(c);
        }
    }

    private static void SlowGoreWind(On_Gore.orig_Update orig, Gore self)
    {
        var wind = Main.WindForVisuals;
        Main.windSpeedCurrent *= Factor;

        orig(self);

        Main.windSpeedCurrent = wind;
    }

    private static void SlowWindSway(ILContext il)
    {
        var c = new ILCursor(il);

        for (var k = 0; k < 4; k++)
        {
            c.GotoNext(MoveType.Before, i => i.MatchStfld(out _));
            c.GotoPrev(MoveType.Before, i => i.MatchAdd());
            EmitMultBySlowFactorF(c);
        }
    }

    private static void SlowClouds(ILContext il)
    {
        var c = new ILCursor(il);

        c.GotoNext(MoveType.After, i => i.MatchLdsfld<Main>(nameof(Main.windSpeedCurrent)));

        EmitMultBySlowFactorF(c);
    }

    private static void SlowBGClouds(ILContext il)
    {
        var c = new ILCursor(il);

        for (var k = 0; k < 2; k++)
        {
            c.GotoNext(MoveType.After, i => i.MatchLdsfld<Main>(nameof(Main.cloudBGX)));
            c.GotoNext(MoveType.After, i => i.MatchLdsfld<Main>(nameof(Main.windSpeedCurrent)));

            EmitMultBySlowFactorF(c);
        }
    }
}