using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using MonoMod.Cil;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.ModLoader;

namespace Redemption.Globals.Tiles;

public class MultiTileVineDrawing : ModSystem
{
    public delegate void DrawWithinLoop(Vector2 position, Vector2 origin, float rotation, ushort type, int i, int j, int topLeftX, int topLeftY, int sizeX, int sizeY);

    public delegate void DrawAfterLoop(int topLeftX, int topLeftY, int type);

    public static event DrawWithinLoop OnDrawWithinLoop;
    public static event DrawAfterLoop OnDrawAfterLoop;

    public override void Load() => IL_TileDrawing.DrawMultiTileVinesInWind += IL_DrawMultiTileVinesInWind;

    private void IL_DrawMultiTileVinesInWind(ILContext il)
    {
        var c = new ILCursor(il);

        var positionIndex = -1;
        var originIndex = -1;
        var rotationIndex = -1;
        var typeIndex = -1;
        var iIndex = -1;
        var jIndex = -1;

        var topLeftXIndex = -1;
        var topLeftYIndex = -1;
        var sizeXIndex = -1;
        var sizeYIndex = -1;

        // Go to 2nd draw call (the one that would draw the tile itself)
        for (var k = 0; k < 2; k++)
            c.GotoNext(MoveType.After, i => i.MatchCallvirt<SpriteBatch>(nameof(SpriteBatch.Draw)));
        var drawCallPosition = c.Index;

        // Locate the position and origin locals
        c.GotoPrev(MoveType.After, i => i.MatchLdsfld(out _)); // SpriteBatch instance
        c.GotoNext(MoveType.After, i => i.MatchLdloc(out _)); // Texture
        c.GotoNext(MoveType.After, i => i.MatchLdloc(out positionIndex));
        c.GotoNext(MoveType.After, i => i.MatchLdcR4(out _)); // Scale
        c.GotoPrev(MoveType.After, i => i.MatchLdloc(out originIndex));
        c.GotoPrev(MoveType.After, i => i.MatchLdloc(out rotationIndex));

        // Locate tile type and position locals 
        c.GotoPrev(MoveType.After, i => i.MatchCall<TileDrawing>(nameof(TileDrawing.GetTileDrawData)));
        c.GotoPrev(MoveType.After, i => i.MatchLdarg0());
        c.GotoNext(MoveType.After, i => i.MatchLdloc(out iIndex));
        c.GotoNext(MoveType.After, i => i.MatchLdloc(out jIndex));
        c.GotoNext(MoveType.After, i => i.MatchLdloc(out _)); // Tile instance
        c.GotoNext(MoveType.After, i => i.MatchLdloc(out typeIndex));

        // Locate args
        c.GotoPrev(MoveType.Before, i => i.MatchCall<TileDrawing>(nameof(TileDrawing.InAPlaceWithWind)));
        c.GotoPrev(MoveType.After, i => i.MatchLdarg0());
        c.GotoNext(MoveType.After, i => i.MatchLdarg(out topLeftXIndex));
        c.GotoNext(MoveType.After, i => i.MatchLdarg(out topLeftYIndex));
        c.GotoNext(MoveType.After, i => i.MatchLdarg(out sizeXIndex));
        c.GotoNext(MoveType.After, i => i.MatchLdarg(out sizeYIndex));

        // Jump back
        c.Goto(drawCallPosition);

        // Draw
        c.EmitLdloc(positionIndex);
        c.EmitLdloc(originIndex);
        c.EmitLdloc(rotationIndex);
        c.EmitLdloc(typeIndex);
        c.EmitLdloc(iIndex);
        c.EmitLdloc(jIndex);
        c.EmitLdarg(topLeftXIndex);
        c.EmitLdarg(topLeftYIndex);
        c.EmitLdarg(sizeXIndex);
        c.EmitLdarg(sizeYIndex);
        c.EmitDelegate(InternalDrawWithinLoop);

        c.Goto(c.Instrs.Count - 1);
        c.EmitLdarg(topLeftXIndex);
        c.EmitLdarg(topLeftYIndex);
        c.EmitDelegate(InternalDrawAfterLoop);
    }

    private void InternalDrawWithinLoop(Vector2 position, Vector2 origin, float rotation, ushort type, int i, int j, int topLeftX, int topLeftY, int sizeX, int sizeY)
    {
        OnDrawWithinLoop?.Invoke(position, origin, rotation, type, i, j, topLeftX, topLeftY, sizeX, sizeY);
    }

    private void InternalDrawAfterLoop(int topLeftX, int topLeftY)
    {
        var type = Main.tile[topLeftX, topLeftY].type;
        OnDrawAfterLoop?.Invoke(topLeftX, topLeftY, type);
    }
}