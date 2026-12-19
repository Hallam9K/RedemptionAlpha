using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Projectiles;
using Redemption.WorldGeneration.Soulless;
using ReLogic.Content;
using SubworldLibrary;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;

namespace Redemption.NPCs.Kingdom
{
    public class CoffinSkeleton_RibHook : ModRedeProjectile
    {
        protected static Asset<Texture2D> chainTexture;
        public override void Load()
        {
            if (Main.dedServ)
                return;
            chainTexture = Request<Texture2D>("Redemption/NPCs/Kingdom/CoffinSkeleton_RibHook_Chain");
        }
        public override void Unload()
        {
            chainTexture = null;
        }

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.tileCollide = true;
            Projectile.penetrate = -1;
            Projectile.ignoreWater = true;
            Projectile.hide = true;
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.Redemption().ParryBlacklist = true;
            Projectile.Redemption().friendlyHostile = true;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            overPlayers.Add(index);
        }

        Vector2 attackerPos;
        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || host.ai[0] != 2 || host.type != NPCType<CoffinSkeleton>())
            {
                Projectile.Kill();
                return;
            }

            Vector2 originPos = host.Center + new Vector2(0, -2);

            Projectile.timeLeft = 10;
            if (host.HasValidTarget)
                attackerPos = HostAttacker().Center;

            switch (Projectile.ai[1])
            {
                case 0:
                    Projectile.velocity = RedeHelper.PolarVector(12 + (Projectile.Distance(attackerPos) / 30), (attackerPos - Projectile.Center).ToRotation());
                    Projectile.ai[1] = 1;
                    break;
                case 1:
                    if (host.HasPlayerTarget)
                    {
                        if (SubworldSystem.IsActive<SoullessSub_AutomatonQuest>() && Main.player[host.target].Center.X > (144 + SoullessArea.Offset.X) * 16)
                        {
                            Projectile.Move(Main.player[host.target].Center, 30);
                            Projectile.tileCollide = false;
                        }
                        if (Projectile.Hitbox.Intersects(Main.player[host.target].Hitbox))
                        {
                            Projectile.velocity *= 0f;
                            Main.player[host.target].position = Projectile.Center + Projectile.velocity - (Main.player[host.target].Size / 2);
                        }
                    }
                    Projectile.velocity *= 0.96f;
                    if (Projectile.velocity.Length() < 5)
                    {
                        Projectile.ai[1] = 2;
                        Projectile.netUpdate = true;
                    }
                    break;
                case 2:
                    Projectile.tileCollide = false;
                    if (host.HasPlayerTarget && Projectile.Hitbox.Intersects(Main.player[host.target].Hitbox))
                        Main.player[host.target].position = Projectile.Center + Projectile.velocity - (Main.player[host.target].Size / 2);
                    Projectile.Move(originPos, 14, 10);
                    if (Projectile.DistanceSQ(originPos) < 20 * 20)
                    {
                        Projectile.Kill();
                    }
                    break;
            }
            Vector2 position = Projectile.Center;
            Vector2 mountedCenter = originPos;
            Vector2 vector2_4 = mountedCenter - position;
            Projectile.rotation = (float)Math.Atan2(vector2_4.Y, vector2_4.X);
            Projectile.alpha = host.alpha;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Collision.HitTiles(Projectile.position, oldVelocity, Projectile.width, Projectile.height);
            if (Projectile.velocity.X != oldVelocity.X)
            {
                Projectile.velocity.X = -oldVelocity.X;
            }
            if (Projectile.velocity.Y != oldVelocity.Y)
            {
                Projectile.velocity.Y = -oldVelocity.Y;
            }
            Projectile.velocity *= 0.9f;
            return false;
        }
        public override bool CanHitPlayer(Player target) => false;

        public override bool PreDraw(ref Color lightColor)
        {
            NPC host = Main.npc[(int)Projectile.ai[2]];
            Asset<Texture2D> ballTexture = TextureAssets.Projectile[Type];
            Vector2 anchorPos = Projectile.Center;
            Vector2 HeadPos = host.Center + new Vector2(0 * host.spriteDirection, -2);
            Vector2 HeadPosStatic = HeadPos;
            Rectangle rect1 = new(0, 0, chainTexture.Width(), 12);
            Rectangle rect2 = new(0, 12, chainTexture.Width(), 14);
            Vector2 origin = rect1.Size() / 2;
            Vector2 origin2 = rect2.Size() / 2;
            float num1 = 12;
            Vector2 vector2_4 = anchorPos - HeadPos;
            var effects = host.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            float rotation = (float)Math.Atan2(vector2_4.Y, vector2_4.X) - 1.57f;
            bool flag = true;
            if (float.IsNaN(HeadPos.X) && float.IsNaN(HeadPos.Y))
                flag = false;
            if (float.IsNaN(vector2_4.X) && float.IsNaN(vector2_4.Y))
                flag = false;
            while (flag)
            {
                if (vector2_4.Length() < num1 + 1.0)
                    flag = false;
                else
                {
                    Vector2 vector2_1 = vector2_4;
                    vector2_1.Normalize();
                    HeadPos += vector2_1 * num1;
                    vector2_4 = anchorPos - HeadPos;
                    Color color2 = Lighting.GetColor((int)HeadPos.X / 16, (int)(HeadPos.Y / 16));

                    Main.EntitySpriteDraw(chainTexture.Value, HeadPos - Main.screenPosition, new Rectangle?(rect1), Projectile.GetAlpha(color2), rotation, origin, 1, SpriteEffects.None, 0);
                }
            }
            Vector2 position = Projectile.Center - Main.screenPosition;
            Vector2 origin3 = ballTexture.Size() / 2;
            Color color = Lighting.GetColor((int)HeadPos.X / 16, (int)(HeadPos.Y / 16));
            Color color3 = Lighting.GetColor((int)Projectile.Center.X / 16, (int)(Projectile.Center.Y / 16));

            Main.EntitySpriteDraw(ballTexture.Value, position, null, Projectile.GetAlpha(color), Projectile.rotation, origin3, Projectile.scale, 0, 0);
            Main.EntitySpriteDraw(chainTexture.Value, HeadPosStatic - Main.screenPosition, new Rectangle?(rect2), Projectile.GetAlpha(color3), Projectile.rotation, origin2, Projectile.scale, 0, 0);
            return false;
        }
    }
}