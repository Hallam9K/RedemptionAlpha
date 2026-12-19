using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Furniture.Kingdom
{
    public class CogRailSmall_Proj : ModProjectile
    {
        public override string Texture => "Redemption/Tiles/Furniture/Kingdom/EvergoldCogBig";
        public Tile Parent;

        protected int SecondFrame = 18;
        protected bool Big = false;

        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Ancient Buzzsaw Cog");
            ProjectileID.Sets.DontAttachHideToAlpha[Projectile.type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 72;
            Projectile.height = 72;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.ignoreWater = true;
            Projectile.hide = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.Redemption().ParryBlacklist = true;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }
        public override bool? CanCutTiles() => false;

        private static bool IsTileRail(Point pos)
        {
            return Framing.GetTileSafely(pos).TileType == TileType<CogRailTile>() || Framing.GetTileSafely(pos).TileType == TileType<CogOriginRailTile>();
        }

        public override void AI()
        {
            if (!Parent.HasTile || (Parent.type != TileType<CogOriginRailTile>()))
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 10;
            if (Parent.type == TileType<CogOriginRailTile>())
            {
                Projectile.extraUpdates = 2;
                if ((Big ? Parent.TileFrameX < 36 : Parent.TileFrameX >= 36) || !IsTileRail(Projectile.Center.ToTileCoordinates()))
                {
                    Projectile.Kill();
                    return;
                }

                if (Projectile.ai[0] == 0 && Parent.TileFrameX >= SecondFrame)
                {
                    Projectile.velocity *= -1;
                    Projectile.ai[0] = 1;
                    Projectile.netUpdate = true;
                }
                else if (Projectile.ai[0] == 1 && Parent.TileFrameX < SecondFrame)
                {
                    Projectile.velocity *= -1;
                    Projectile.ai[0] = 1;
                    Projectile.netUpdate = true;
                }

                Projectile.rotation += Parent.TileFrameX >= SecondFrame ? -MathHelper.ToRadians(1.5f) : MathHelper.ToRadians(1.5f);
                bool nextTile = IsTileRail((Projectile.Center + RedeHelper.PolarVector(16, Projectile.velocity.ToRotation())).ToTileCoordinates());

                if (Projectile.velocity == Vector2.Zero)
                {
                    // Start Moving
                    bool aboveTile = IsTileRail(Projectile.Center.ToTileCoordinates() + new Point(0, -1));
                    bool rightTile = IsTileRail(Projectile.Center.ToTileCoordinates() + new Point(1, 0));
                    bool downTile = IsTileRail(Projectile.Center.ToTileCoordinates() + new Point(0, 1));
                    bool leftTile = IsTileRail(Projectile.Center.ToTileCoordinates() + new Point(-1, 0));

                    if (Parent.TileFrameX < SecondFrame)
                    {
                        if (aboveTile)
                            Projectile.velocity.Y = 1;
                        else if (rightTile)
                            Projectile.velocity.X = 1;
                        else if (downTile)
                            Projectile.velocity.Y = -1;
                        else if (leftTile)
                            Projectile.velocity.X = -1;
                    }
                    else
                    {
                        if (leftTile)
                            Projectile.velocity.X = -1;
                        else if (downTile)
                            Projectile.velocity.Y = -1;
                        else if (rightTile)
                            Projectile.velocity.X = 1;
                        else if (aboveTile)
                            Projectile.velocity.Y = 1;
                    }
                }
                else
                {
                    if (!nextTile)
                    {
                        bool rightTile = IsTileRail((Projectile.Center + RedeHelper.PolarVector(16, Projectile.velocity.ToRotation() + MathHelper.PiOver2)).ToTileCoordinates());
                        bool leftTile = IsTileRail((Projectile.Center + RedeHelper.PolarVector(16, Projectile.velocity.ToRotation() - MathHelper.PiOver2)).ToTileCoordinates());
                        bool downTile = IsTileRail((Projectile.Center + RedeHelper.PolarVector(16, Projectile.velocity.ToRotation() + MathHelper.Pi)).ToTileCoordinates());

                        if (Parent.TileFrameX < SecondFrame)
                        {
                            if (rightTile)
                            {
                                Projectile.velocity = Projectile.velocity.RotatedBy(MathHelper.PiOver2);
                                Projectile.Center = Projectile.Center.ToTileCoordinates().ToWorldCoordinates();
                            }
                            else if (leftTile)
                            {
                                Projectile.velocity = Projectile.velocity.RotatedBy(-MathHelper.PiOver2);
                                Projectile.Center = Projectile.Center.ToTileCoordinates().ToWorldCoordinates();
                            }
                            else if (!leftTile && !rightTile && downTile)
                            {
                                Projectile.velocity *= -1;
                                Projectile.Center = Projectile.Center.ToTileCoordinates().ToWorldCoordinates();
                            }
                            else
                            {
                                Projectile.velocity *= 0;
                                Projectile.Center = Projectile.Center.ToTileCoordinates().ToWorldCoordinates();
                            }
                        }
                        else
                        {
                            if (leftTile)
                            {
                                Projectile.velocity = Projectile.velocity.RotatedBy(-MathHelper.PiOver2);
                                Projectile.Center = Projectile.Center.ToTileCoordinates().ToWorldCoordinates();
                            }
                            else if (rightTile)
                            {
                                Projectile.velocity = Projectile.velocity.RotatedBy(MathHelper.PiOver2);
                                Projectile.Center = Projectile.Center.ToTileCoordinates().ToWorldCoordinates();
                            }
                            else if (!leftTile && !rightTile && downTile)
                            {
                                Projectile.velocity *= -1;
                                Projectile.Center = Projectile.Center.ToTileCoordinates().ToWorldCoordinates();
                            }
                            else
                            {
                                Projectile.velocity *= 0;
                                Projectile.Center = Projectile.Center.ToTileCoordinates().ToWorldCoordinates();
                            }
                        }
                    }
                }
            }
            else
            {
                Projectile.rotation += Parent.TileFrameX == 0 ? MathHelper.ToRadians(3) : -MathHelper.ToRadians(3);
                bool despawn = true;
                foreach (Player player in Main.ActivePlayers)
                {
                    if (player.DistanceSQ(Projectile.Center) < 2000 * 2000)
                    {
                        despawn = false;
                        break;
                    }
                }
                if (despawn)
                {
                    Projectile.Kill();
                }
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            if (!TileDrawing.IsVisible(Parent))
                return false;

            Texture2D sawText = TextureAssets.Projectile[Type].Value;
            Rectangle rect = sawText.Frame(1, 2, 0, 0, 0, -2);
            Main.EntitySpriteDraw(sawText, Projectile.Center - Main.screenPosition, rect, lightColor, Projectile.rotation, rect.Size() / 2, 1f, Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 0f);
            return false;
        }
    }
}