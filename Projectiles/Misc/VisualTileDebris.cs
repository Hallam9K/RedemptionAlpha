using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Utilities;

namespace Redemption.Projectiles.Misc;

public class VisualTileDebris : ModRedeProjectile
{
    public override string Texture => Redemption.EMPTY_TEXTURE;

    public override void SetDefaults()
    {
        Projectile.Size = new Vector2(16);
        Projectile.tileCollide = false;
        Projectile.aiStyle = -1;
        Projectile.hostile = false;
        Projectile.friendly = false;
        Projectile.ignoreWater = true;
        Projectile.light = 0;

        Projectile.timeLeft = 60;
    }

    public Rectangle Frame;
    private int seed;
    private ushort type;

    public override bool? CanDamage()
    {
        return false;
    }

    public override void OnSpawn(IEntitySource source)
    {
        var x = Projectile.Center.ToTileCoordinates().X;
        var y = Projectile.Center.ToTileCoordinates().Y;
        var tile = Main.tile[x, y];

        // Ref'd Spirit Reforged

        if (!tile.HasTile || Main.tileFrameImportant[tile.TileType] || TileID.Sets.NotReallySolid[tile.TileType] || !Main.tileSolid[tile.TileType] || TileID.Sets.Platforms[tile.TileType])
        {
            Projectile.ai[2] = 1;
            return;
        }

        var xFrame = (short)(162 + Main.rand.Next(3) * 18);
        var yFrame = (short)54;

        Main.instance.TilesRenderer.GetTileDrawData(x, y, tile, tile.type, ref xFrame, ref yFrame, out _, out _, out _, out _, out var addedX, out var addedY, out _, out _, out _, out _);

        Frame = new Rectangle(xFrame + addedX, yFrame + addedY, 16, 16);
        seed = Main.rand.Next(ushort.MaxValue);

        type = tile.TileType;
    }

    public override void AI()
    {
        if (Projectile.ai[2] > 0)
        {
            Projectile.Kill();
            return;
        }

        if (!Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height))
            Lighting.AddLight(Projectile.Center, 0.5f, 0.5f, 0.5f);

        var rand = new UnifiedRandom(seed);

        if (Projectile.velocity.Y < rand.NextFloat(10, 20))
            Projectile.velocity.Y += rand.NextFloat(0.5f, 1.5f);

        if (Projectile.velocity.Y > rand.NextFloat(5, 7) && Projectile.scale > 0 && Projectile.timeLeft < 40)
            Projectile.scale -= rand.NextFloat(0.01f, 0.025f);

        Projectile.rotation += MathF.Abs(Projectile.velocity.Y) * 0.1f;
    }

    public override bool PreDraw(ref Color lightColor)
    {
        if (Projectile.ai[2] > 0)
            return false;

        var texture = TextureAssets.Tile[type].Value;

        Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, Frame, lightColor, Projectile.rotation, Frame.Size() / 2f, Projectile.scale, SpriteEffects.None);

        return false;
    }
}