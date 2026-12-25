using Microsoft.Xna.Framework.Graphics;
using Redemption.Buffs.Pets;
using Redemption.Globals;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Pets
{
    public class HauntedChains_Proj : ModProjectile
    {
        public override string Texture => "Redemption/NPCs/Kingdom/Alrok/EmeraldKnight_Head_Boss";
        public Vector2[] oldPos = new Vector2[4];
        public override void SetStaticDefaults()
        {
            Main.projPet[Projectile.type] = true;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 4;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ProjectileID.Sets.CharacterPreviewAnimations[Projectile.type] = ProjectileID.Sets.SimpleLoop(0, 1, 4)
                .WithOffset(2, -20f).WithSpriteDirection(-1).WithCode(DelegateMethods.CharacterPreview.Float);
        }

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 30;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            magicChain = new HauntedChainsPetPhys();
            magicChain2 = new HauntedChainsPetPhys();
            magicChain3 = new HauntedChainsPetPhys();
            magicChain4 = new HauntedChainsPetPhys();
        }
        private static IPhysChain magicChain;
        private static IPhysChain magicChain2;
        private static IPhysChain magicChain3;
        private static IPhysChain magicChain4;

        public override void AI()
        {
            ProjPhysChain chains = Projectile.GetGlobalProjectile<ProjPhysChain>();

            chains.projPhysChain[0] = magicChain;
            chains.projPhysChain[1] = magicChain2;
            chains.projPhysChain[2] = magicChain3;
            chains.projPhysChain[3] = magicChain4;

            chains.projPhysChainDir[0] = 1;
            chains.projPhysChainDir[1] = 1;
            chains.projPhysChainDir[2] = -1;
            chains.projPhysChainDir[3] = -1;

            chains.projPhysChainOffset[0] = new Vector2(0, 16f);
            chains.projPhysChainOffset[1] = new Vector2(0, 16f);
            chains.projPhysChainOffset[2] = new Vector2(0, 16f);
            chains.projPhysChainOffset[3] = new Vector2(0, 16f);

            ProjPhysChain.ModifyChainPhysics(Projectile, magicChain, ref chains.bodyPhysChainPositions[0], ProjectileChainHelper.GetProjDrawAnchor(chains.projPhysChainOffset[0], Projectile), new Vector2(-10f, -10f) - Projectile.velocity);
            ProjPhysChain.ModifyChainPhysics(Projectile, magicChain2, ref chains.bodyPhysChainPositions[1], ProjectileChainHelper.GetProjDrawAnchor(chains.projPhysChainOffset[0], Projectile), new Vector2(-10f, 10f) - Projectile.velocity);
            ProjPhysChain.ModifyChainPhysics(Projectile, magicChain3, ref chains.bodyPhysChainPositions[2], ProjectileChainHelper.GetProjDrawAnchor(chains.projPhysChainOffset[0], Projectile), new Vector2(10f, -10f) - Projectile.velocity);
            ProjPhysChain.ModifyChainPhysics(Projectile, magicChain4, ref chains.bodyPhysChainPositions[3], ProjectileChainHelper.GetProjDrawAnchor(chains.projPhysChainOffset[0], Projectile), new Vector2(10f, 10f) - Projectile.velocity);

            Player player = Main.player[Projectile.owner];
            CheckActive(player);

            Projectile.rotation = Projectile.velocity.X * 0.05f;

            Vector2 pos = new(player.Center.X, player.Center.Y - 100);
            if (Projectile.DistanceSQ(pos) > 100 * 100)
                Projectile.Move(pos, 10, 80);
            else
                Projectile.velocity *= .96f;

            if (Main.myPlayer == player.whoAmI && Projectile.DistanceSQ(player.Center) > 2000 * 2000)
            {
                Projectile.position = player.Center;
                Projectile.velocity *= 0.1f;
                Projectile.netUpdate = true;
            }
            for (int k = oldPos.Length - 1; k > 0; k--)
            {
                oldPos[k] = oldPos[k - 1];
            }
            oldPos[0] = Projectile.Center;
        }

        private void CheckActive(Player player)
        {
            if (!player.dead && player.HasBuff(BuffType<HauntedChainsPetBuff>()))
                Projectile.timeLeft = 2;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2 / 4);
            Color color = Color.LightGreen with { A = 0 };
            if (!Projectile.isAPreviewDummy)
            {
                for (int k = oldPos.Length - 1; k >= 0; k -= 1)
                {
                    Vector2 drawPos = oldPos[k] - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY);
                    float alpha = 1f - (k + 1) / (float)(oldPos.Length + 2);
                    Main.EntitySpriteDraw(texture, drawPos, null, color * alpha * Projectile.Opacity, Projectile.rotation, drawOrigin, Projectile.scale, 0, 0);
                }
            }
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), null, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, 0, 0);
            return false;
        }
    }
    internal class HauntedChainsPetPhys : IPhysChain
    {
        public Texture2D GetTexture()
        {
            return Request<Texture2D>("Redemption/NPCs/Kingdom/Alrok/MagicChain_Chain").Value;
        }
        public Texture2D GetGlowmaskTexture() => null;

        public int NumberOfSegments => 5;
        public int MaxFrames => 1;
        public int FrameCounterMax => 0;
        public bool Glow => true;
        public bool HasGlowmask => false;
        public int Shader => 0;
        public int GlowmaskShader => 0;

        public Color GetColor(PlayerDrawSet drawInfo, Color baseColour)
        {
            return Color.White with { A = 0 };
        }

        public Vector2 AnchorOffset => new(-2, 0);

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
                _ => 12,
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
                Player.defaultGravity * (0.5f + NumberOfSegments * NumberOfSegments * 0.5f / (1 + index))
                );

            if (!Main.gameMenu)
            {
                float windPower = 0.5f * dir * -10;

                force.Y += (float)(Math.Sin(time * 1f * windPower - index * Math.Sign(force.X)) * 0.25f * windPower) * 6f * dir;
            }
            return force;
        }
    }
}