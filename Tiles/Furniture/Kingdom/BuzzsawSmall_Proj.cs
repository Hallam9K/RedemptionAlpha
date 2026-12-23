using Microsoft.Build.Execution;
using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.NPCs.Kingdom.Alrok;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Tiles.Furniture.Kingdom
{
    public class BuzzsawSmall_Proj : ModProjectile // Thanks to Dan Yami for the code
    {
        public Point16 Parent;
        protected Tile GetParent => Framing.GetTileSafely(Parent);

        protected int SecondFrame = 18;
        protected bool Big = false;

        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Ancient Buzzsaw Cog");
            ProjectileID.Sets.DontAttachHideToAlpha[Projectile.type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 48;
            Projectile.height = 48;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.ignoreWater = true;
            Projectile.hide = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.Redemption().ParryBlacklist = true;
            Projectile.Redemption().TechnicallyMelee = true;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.localNPCImmunity[target.whoAmI] = 5;
            target.immune[Projectile.owner] = 0;
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.FinalDamage *= 4;
        }
        public override bool? CanHitNPC(NPC target) => target.type != NPCType<EmeraldKnight>() && target.type != NPCType<EmeraldKnight_Spirit>() ? null : false;
        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            modifiers.Knockback *= 0;
            modifiers.ScalingArmorPenetration += 0.75f;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }
        public override bool? CanCutTiles() => false;

        private static bool IsTileRail(Point pos)
        {
            return Framing.GetTileSafely(pos).TileType == TileType<BuzzsawRailTile>() || Framing.GetTileSafely(pos).TileType == TileType<BuzzsawOriginRailTile>();
        }

        public override void AI()
        {
            Tile parent = GetParent;
            if (!parent.HasTile || (parent.type != TileType<BuzzsawSmallStationaryTile>() && parent.type != TileType<BuzzsawBigStationaryTile>() && parent.type != TileType<BuzzsawOriginRailTile>()))
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 10;

            if (parent.type == TileType<BuzzsawOriginRailTile>())
            {
                Projectile.extraUpdates = 2;
                if ((Big ? parent.TileFrameX < 36 : parent.TileFrameX >= 36) || !IsTileRail(Projectile.Center.ToTileCoordinates()))
                {
                    Projectile.Kill();
                    return;
                }

                if (Projectile.ai[0] == 0 && parent.TileFrameX >= SecondFrame)
                {
                    Projectile.velocity *= -1;
                    Projectile.ai[0] = 1;
                    Projectile.netUpdate = true;
                }
                else if (Projectile.ai[0] == 1 && parent.TileFrameX < SecondFrame)
                {
                    Projectile.velocity *= -1;
                    Projectile.ai[0] = 1;
                    Projectile.netUpdate = true;
                }

                Projectile.rotation += parent.TileFrameX >= SecondFrame ? -MathHelper.ToRadians(3) : MathHelper.ToRadians(3);
                bool nextTile = IsTileRail((Projectile.Center + RedeHelper.PolarVector(16, Projectile.velocity.ToRotation())).ToTileCoordinates());

                if (Projectile.velocity == Vector2.Zero)
                {
                    // Start Moving
                    bool aboveTile = IsTileRail(Projectile.Center.ToTileCoordinates() + new Point(0, -1));
                    bool rightTile = IsTileRail(Projectile.Center.ToTileCoordinates() + new Point(1, 0));
                    bool downTile = IsTileRail(Projectile.Center.ToTileCoordinates() + new Point(0, 1));
                    bool leftTile = IsTileRail(Projectile.Center.ToTileCoordinates() + new Point(-1, 0));

                    if (parent.TileFrameX < SecondFrame)
                    {
                        if (aboveTile)
                            Projectile.velocity.Y = 2;
                        else if (rightTile)
                            Projectile.velocity.X = 2;
                        else if (downTile)
                            Projectile.velocity.Y = -2;
                        else if (leftTile)
                            Projectile.velocity.X = -2;
                    }
                    else
                    {
                        if (leftTile)
                            Projectile.velocity.X = -2;
                        else if (downTile)
                            Projectile.velocity.Y = -2;
                        else if (rightTile)
                            Projectile.velocity.X = 2;
                        else if (aboveTile)
                            Projectile.velocity.Y = 2;
                    }
                }
                else
                {
                    if (!nextTile)
                    {
                        bool rightTile = IsTileRail((Projectile.Center + RedeHelper.PolarVector(16, Projectile.velocity.ToRotation() + MathHelper.PiOver2)).ToTileCoordinates());
                        bool leftTile = IsTileRail((Projectile.Center + RedeHelper.PolarVector(16, Projectile.velocity.ToRotation() - MathHelper.PiOver2)).ToTileCoordinates());
                        bool downTile = IsTileRail((Projectile.Center + RedeHelper.PolarVector(16, Projectile.velocity.ToRotation() + MathHelper.Pi)).ToTileCoordinates());

                        if (parent.TileFrameX < SecondFrame)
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
                if (parent.TileFrameX >= 18 * 2)
                {
                    Projectile.friendly = false;
                    Projectile.hostile = false;

                    if (Projectile.ai[1] != 1)
                    {
                        Projectile.ai[1] = 1;
                        Projectile.netUpdate = true;
                    }
                }
                else
                {
                    Projectile.friendly = true;
                    Projectile.hostile = true;

                    if (Projectile.ai[1] != 0)
                    {
                        Projectile.ai[1] = 0;
                        Projectile.netUpdate = true;
                    }
                }

                if (Projectile.ai[1] != 1)
                    Projectile.rotation += parent.TileFrameX == 0 ? MathHelper.ToRadians(6) : -MathHelper.ToRadians(6);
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
            if (!TileDrawing.IsVisible(GetParent))
                return false;

            Texture2D sawText = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(sawText, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation, new Vector2(sawText.Width / 2, sawText.Height / 2), 1f, Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 0f);
            return false;
        }
    }
}