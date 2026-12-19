using System;
using Microsoft.Xna.Framework.Graphics;
using MonoMod.Cil;
using Redemption.Globals;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Redemption.Backgrounds;

public class SlicedMountainBackgroundReplacement : ModSystem
{
    private static bool ShouldReplace(int bgTextureIndex) => !Main.gameMenu && RedeWorld.slicedMountain && replaceableBgIndices.Contains(bgTextureIndex);

    // Update for 1.4.5, code found in WorldGen.SetForestBGSet - mountainSet[0]
    private static readonly int[] replaceableBgIndices = [7, 93, 168, 169, 170, 171, 176, 179, 277, 280];

    // The ice background the sliced variant is based on
    private const int original_background_index = 101;

    public static Asset<Texture2D> SlicedMountain;

    public override void Load()
    {
        SlicedMountain = Request<Texture2D>("Redemption/Backgrounds/SlicedMountains");

        IL_Main.DrawSurfaceBG_DrawBackMountainsLayer += ReplaceMountains;
    }

    private static void ReplaceMountains(ILContext il)
    {
        var c = new ILCursor(il);

        c.GotoNext(MoveType.After, i => i.MatchCall<Main>(nameof(Main.DrawSurfaceBG_GetLayerYOffset)));

        c.EmitPop();
        c.EmitLdarg1();

        c.EmitDelegate(ReplaceBgTopYOffset);

        c.GotoNext(MoveType.Before, i => i.MatchCallvirt<SpriteBatch>(nameof(SpriteBatch.Draw)));
        c.GotoPrev(MoveType.After, i => i.MatchCallvirt(out _)); // Match Texture2D.get_Value() 

        c.EmitPop();
        c.EmitLdarg1();

        c.EmitDelegate(ReplaceBgTexture);

        c.GotoNext(MoveType.After, i => i.MatchCall<Main>(nameof(Main.GetBackgroundRect)));

        c.EmitPop();
        c.EmitLdarg1();

        c.EmitDelegate(ReplaceBgRectangle);
    }

    private static int ReplaceBgTopYOffset(int bgTextureIndex) => Main.instance.DrawSurfaceBG_GetLayerYOffset(ShouldReplace(bgTextureIndex) ? original_background_index : bgTextureIndex);
    private static Texture2D ReplaceBgTexture(int bgTextureIndex) => (ShouldReplace(bgTextureIndex) ? SlicedMountain : TextureAssets.Background[bgTextureIndex]).Value;
    private static Rectangle? ReplaceBgRectangle(int bgTextureIndex) => Main.instance.GetBackgroundRect(ShouldReplace(bgTextureIndex) ? original_background_index : bgTextureIndex);
}