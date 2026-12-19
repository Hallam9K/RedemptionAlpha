using Microsoft.Xna.Framework.Graphics;
using Redemption.Buffs.Pets;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Items.Accessories.HM;
using Redemption.Items.Armor.Vanity;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Pets
{
    public class MiniRadian_Proj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 14;
            Main.projPet[Type] = true;
            ProjectileID.Sets.CharacterPreviewAnimations[Projectile.type] = ProjectileID.Sets.SimpleLoop(0, 4, 5)
                .WithOffset(2, -20f).WithSpriteDirection(-1)
                .WithCode(DelegateMethods.CharacterPreview.Float);
        }

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 40;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            tailChain = new MiniRadianPetPhys();
        }
        private static IPhysChain tailChain;

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            overPlayers.Add(index);
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            CheckActive(player);

            Frames();

            if (Main.myPlayer == player.whoAmI && Projectile.DistanceSQ(player.Center) > 2000 * 2000)
            {
                Projectile.position = player.Center;
                Projectile.velocity *= 0.1f;
                Projectile.netUpdate = true;
            }
        }

        private void Frames()
        {
            Player player = Main.player[Projectile.owner];
            Vector2 playerCenter = player.RotatedRelativePoint(player.MountedCenter, true);

            if (Projectile.frame >= 4)
            {
                Projectile.GetGlobalProjectile<ProjPhysChain>().projPhysChain[0] = null;
            }
            else
            {
                Projectile.GetGlobalProjectile<ProjPhysChain>().projPhysChain[0] = tailChain;
                Projectile.GetGlobalProjectile<ProjPhysChain>().projPhysChainOffset[0] = new Vector2(6f * Projectile.spriteDirection, 15f);
                Projectile.GetGlobalProjectile<ProjPhysChain>().projPhysChainDir[0] = -Projectile.spriteDirection;
            }

            if (player.velocity.Length() == 0)
                Projectile.localAI[0]++;
            else
                Projectile.localAI[0] = 0;

            if (Projectile.localAI[0] >= 120)
            {
                Projectile.spriteDirection = player.direction;

                Vector2 latchPos = new(playerCenter.X + (3 * -player.direction), playerCenter.Y - 10);
                var radianMask = GetInstance<RadianMask>();
                if (player.head == EquipLoader.GetEquipSlot(Mod, radianMask.Name, EquipType.Head))
                    latchPos = new(playerCenter.X + (0 * -player.direction), playerCenter.Y - 18);

                Projectile.Move(latchPos, 10, 0);
                if (Projectile.Center == latchPos)
                {
                    Projectile.rotation = 0;
                    Projectile.velocity *= 0;

                    if (Projectile.frame < 4)
                        Projectile.frame = 4;
                    if (++Projectile.frameCounter >= 5)
                    {
                        Projectile.frameCounter = 0;
                        if (++Projectile.frame >= Main.projFrames[Type])
                            Projectile.frame = 13;
                    }
                    return;
                }
            }
            else
            {
                Projectile.Move(new Vector2(playerCenter.X + (90 * -player.direction), playerCenter.Y - 70), 10, 80);
            }

            if (Projectile.velocity.X < -1 || Projectile.velocity.X > 1)
                Projectile.LookByVelocity();

            Projectile.rotation = Projectile.velocity.X * 0.05f;

            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 4)
                    Projectile.frame = 0;
            }
        }

        private void CheckActive(Player player)
        {
            if (!player.dead && player.HasBuff(BuffType<MiniRadianPetBuff>()))
                Projectile.timeLeft = 2;
        }
        Asset<Texture2D> glow;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            glow ??= Request<Texture2D>(Texture + "_Glow");
            Rectangle rect = texture.Frame(1, Main.projFrames[Type], 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() / 2;
            var effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            Main.EntitySpriteDraw(glow.Value, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(Color.White), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            return false;
        }
    }
    internal class MiniRadianPetPhys : IPhysChain
    {
        public Texture2D GetTexture()
        {
            return Request<Texture2D>("Redemption/Projectiles/Pets/MiniRadian_Spine").Value;
        }
        public Texture2D GetGlowmaskTexture() => null;

        public int NumberOfSegments => 6;
        public int MaxFrames => 1;
        public int FrameCounterMax => 0;
        public bool Glow => false;
        public bool HasGlowmask => false;
        public int Shader => 0;
        public int GlowmaskShader => 0;

        public Color GetColor(PlayerDrawSet drawInfo, Color baseColour)
        {
            return baseColour;
        }

        public Vector2 AnchorOffset => new(0, 0);

        public Vector2 OriginOffset(int index) //padding
        {
            return index switch
            {
                _ => new Vector2(-2, 0),
            };
        }

        public int Length(int index)
        {
            return index switch
            {
                _ => 4,
            };
        }

        public Rectangle GetSourceRect(Texture2D texture, int index)
        {
            return texture.Frame(NumberOfSegments, 1, NumberOfSegments - 1 - index, 0);
        }
        public Vector2 Force(Player player, int index, int dir, float gravDir, float time, NPC npc = null, Projectile proj = null)
        {
            Vector2 force = new(
                -dir * 0.5f,
                Player.defaultGravity * (0.5f + NumberOfSegments * NumberOfSegments * 0.5f / (1 + index)) // Apply scaling gravity that weakens at the tip of the chain
                );

            if (!Main.gameMenu)
            {
                float windPower = 2f * (Main.WindForVisuals * 2);

                if (proj != null)
                {
                    Vector2 force2 = RedeHelper.OffsetWithRotation(proj.rotation, windPower, MathF.Sin(time * 2f * windPower - index * MathF.Sign(force.X)) * 0.25f * windPower * gravDir);
                    // Wave in the wind
                    force.X = force2.X;
                    force -= proj.velocity / 3;
                    force.Y += force2.Y;
                }
            }
            return force;
        }
    }
}
