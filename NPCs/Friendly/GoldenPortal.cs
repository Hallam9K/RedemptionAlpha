using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Items.Usable.Summons;
using Redemption.Particles;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Friendly
{
    public class GoldenPortal : ModNPC
    {
        public override string Texture => "Redemption/Textures/PortalTex";
        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.friendly = true;
            NPC.width = 188;
            NPC.height = 188;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.aiStyle = -1;
            NPC.lifeMax = 999;
            NPC.damage = 0;
            NPC.defense = 0;
            NPC.knockBackResist = 0;
            NPC.noTileCollide = true;
            NPC.alpha = 255;
            NPC.npcSlots = 0;
            NPC.hide = true;
            NPC.behindTiles = true;
        }

        public override void DrawBehind(int index)
        {
            Main.instance.DrawCacheNPCsBehindNonSolidTiles.Add(index);
        }
        public override bool CheckActive() => false;
        public override bool UsesPartyHat() => false;
        private float RotTime;
        public override void AI()
        {
            Player player = Main.player[NPC.target];
            if (NPC.target < 0 || NPC.target >= 255 || player.dead || !player.active)
                NPC.TargetClosest();

            if (!RedeWorld.cosmicLocketCutscene && player.active && !player.dead && NPC.DistanceSQ(player.Center) < 500 * 500 && !NPC.AnyNPCs(NPCType<Chalice_GG>()))
            {
                if (!RedeHelper.BossActive() && !RedeHelper.AnyProjectiles(ProjectileType<Neb_GG>()))
                {
                    SoundEngine.PlaySound(SoundID.DD2_EtherianPortalSpawnEnemy, NPC.position);
                    NPC.Shoot(NPC.Center, ProjectileType<Neb_GG>(), 0, new Vector2(player.Center.X < NPC.Center.X ? -60 : 60, -2));
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        RedeWorld.cosmicLocketCutscene = true;
                        RedeWorld.SyncData();
                    }
                }
            }

            NPC.dontTakeDamage = true;
            NPC.rotation += .02f;
            Lighting.AddLight(NPC.Center, 1f * NPC.Opacity, 1f * NPC.Opacity, .5f * NPC.Opacity);
            switch (NPC.ai[0])
            {
                case 0:
                    NPC.scale = 0.1f;
                    NPC.ai[0] = 1;
                    break;
                case 1:
                    if (NPC.scale < 1)
                        NPC.scale += 0.02f;
                    NPC.alpha -= 3;
                    if (NPC.alpha <= 20)
                    {
                        NPC.ai[0] = 2;
                        NPC.scale = 1;
                        NPC.alpha = 20;
                    }
                    break;
            }
            if (NPC.alpha < 255)
            {
                if (Vector2.Distance(Main.screenPosition + new Vector2(Main.screenWidth / 2, Main.screenHeight / 2), NPC.Center) <= Main.screenWidth / 2 + 100)
                {
                    RotTime += (float)Math.PI / 120;
                    RotTime *= 1.01f;
                    if (RotTime >= Math.PI) RotTime = 0;
                    float timer = RotTime;
                    Terraria.Graphics.Effects.Filters.Scene.Activate("MoR:Shockwave", NPC.Center)?.GetShader().UseProgress(timer).UseOpacity(100f * (1 - timer / 1.3f)).UseColor(2, 8, 5).UseTargetPosition(NPC.Center);

                    if (RotTime > 0.5 && RotTime < 0.6 && !Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.PortalWub, NPC.position);
                }
            }
            if (bigFlareOpacity2 < 2)
                bigFlareOpacity2 += .1f;
            bigFlareOpacity += Main.rand.NextFloat(-.02f, .02f);
            bigFlareOpacity = MathHelper.Clamp(bigFlareOpacity, .9f, 1.1f);
        }

        public override bool CanChat() => false;
        public float bigFlareOpacity;
        public float bigFlareOpacity2;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = TextureAssets.Npc[NPC.type].Value;
            const float TwoPi = (float)Math.PI * 2f;
            float offset = (float)Math.Sin(Main.GlobalTimeWrappedHourly * TwoPi / 5f);
            int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.NegativeDye);
            Color color = BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, new Color(255, 195, 0), new Color(255, 195, 0) * 0.5f, new Color(255, 195, 0));
            Vector2 pos = NPC.Center - screenPos + new Vector2(0f, offset * 4f);

            spriteBatch.End();
            spriteBatch.BeginAdditive(true);
            GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);

            spriteBatch.Draw(texture, pos, NPC.frame, NPC.GetAlpha(new Color(255, 195, 0)) * 0.4f, -NPC.rotation, NPC.frame.Size() / 2, NPC.scale * 2.6f, SpriteEffects.None, 0f);
            spriteBatch.Draw(texture, pos, NPC.frame, NPC.GetAlpha(new Color(255, 195, 0)) * 0.4f, NPC.rotation, NPC.frame.Size() / 2, NPC.scale * 2.9f, SpriteEffects.None, 0f);

            spriteBatch.Draw(texture, pos, NPC.frame, NPC.GetAlpha(color), NPC.rotation, NPC.frame.Size() / 2, NPC.scale * 1.8f, SpriteEffects.None, 0f);

            spriteBatch.End();
            spriteBatch.BeginAdditive();

            if (bigFlareOpacity2 > 0)
            {
                Texture2D bigFlareAni = Request<Texture2D>("Redemption/Textures/BigFlare").Value;
                Vector2 origin2 = new(bigFlareAni.Width / 2f, bigFlareAni.Height / 2f);
                spriteBatch.Draw(bigFlareAni, pos, null, NPC.GetAlpha(Color.Yellow) * bigFlareOpacity * bigFlareOpacity2, 0, origin2, NPC.scale * bigFlareOpacity * bigFlareOpacity2, 0, 0);
                spriteBatch.Draw(bigFlareAni, pos, null, NPC.GetAlpha(Color.LightGoldenrodYellow) * bigFlareOpacity * bigFlareOpacity2 * .7f, 0, origin2, NPC.scale * bigFlareOpacity * bigFlareOpacity2 * 1.5f, 0, 0);
                spriteBatch.Draw(bigFlareAni, pos, null, NPC.GetAlpha(Color.White) * bigFlareOpacity * bigFlareOpacity2 * .5f, 0, origin2, NPC.scale * bigFlareOpacity * bigFlareOpacity2 * 2, 0, 0);
            }
            Texture2D extra = Request<Texture2D>("Redemption/Textures/SpiritPortalTex").Value;
            spriteBatch.Draw(extra, pos, null, Color.White * NPC.Opacity * .8f, -NPC.rotation * 1.5f, new Vector2(extra.Width / 2, extra.Height / 2), NPC.scale * 1.8f, 0, 0f);
            spriteBatch.Draw(extra, pos, null, Color.White * NPC.Opacity * .5f, -NPC.rotation * 2f, new Vector2(extra.Width / 2, extra.Height / 2), NPC.scale * 1.5f, 0, 0f);
            spriteBatch.Draw(extra, pos, null, Color.White * NPC.Opacity * .3f, -NPC.rotation * 2.5f, new Vector2(extra.Width / 2, extra.Height / 2), NPC.scale * 1.3f, 0, 0f);

            spriteBatch.End();
            spriteBatch.BeginDefault();
            return false;
        }
    }
    public class Neb_GG : ModProjectile
    {
        public override string Texture => "Redemption/NPCs/Bosses/Neb/Nebuleus";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }
        public override void SetDefaults()
        {
            Projectile.width = 62;
            Projectile.height = 84;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
        }
        Vector2 focus;
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, .8f, .6f, 1);
            Projectile.rotation = Projectile.velocity.ToRotation() + 1.57f;
            if (Projectile.velocity.X < 0)
                Projectile.spriteDirection = -1;
            else
                Projectile.spriteDirection = 1;

            if (Projectile.ai[0]++ == 0)
            {
                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20;

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    for (int d = 0; d < 16; d++)
                        RedeParticleManager.CreateRainbowParticle(Projectile.Center, RedeHelper.Spread(6), Main.rand.NextFloat(1f, 1.4f), 1, Main.rand.Next(20, 40));

                    DustHelper.DrawParticleStar(Projectile.Center, Color.IndianRed, 5, 0.75f, 3, 0.7f, 2, 0, ai1: Main.rand.Next(50, 60));
                    DustHelper.DrawParticleStar(Projectile.Center, Color.Pink, 5, 1.5f, 3, 0.7f, 2, 0, ai1: Main.rand.Next(50, 60));
                    DustHelper.DrawParticleStar(Projectile.Center, Color.Purple, 5, 2.25f, 3, 0.7f, 2, 0, ai1: Main.rand.Next(50, 60));
                    DustHelper.DrawParticleStar(Projectile.Center, Color.Blue, 5, 3f, 3, 0.7f, 2, 0, ai1: Main.rand.Next(50, 60));
                }
                SoundEngine.PlaySound(SoundID.Item74, Projectile.position);
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.Teleport1, Projectile.position);
            }
            for (int i = 0; i < 2; i++)
                RedeParticleManager.CreateRainbowParticle(Projectile.Center + Projectile.velocity, RedeHelper.Spread(3), Main.rand.NextFloat(.4f, .8f), 1, Main.rand.Next(20, 40));
            for (int i = 0; i < 5; i++)
            {
                Dust dust = Main.dust[Dust.NewDust(Projectile.Center, 2, 2, DustType<GlowDust>(), Scale: 2)];
                dust.noGravity = true;
                dust.noLight = true;
                Color dustColor = new(Main.DiscoR, Main.DiscoG, Main.DiscoB) { A = 0 };
                dust.color = dustColor * .5f;
            }

            if (Projectile.ai[0] == 6 && Projectile.OwnedLocally)
            {
                focus = Projectile.Center + new Vector2(40 * Projectile.spriteDirection, 200);
                int item = Item.NewItem(Projectile.GetSource_DropAsItem(), Projectile.getRect(), ItemType<CosmicLocket>());
                if (Main.netMode == NetmodeID.MultiplayerClient && item >= 0)
                    NetMessage.SendData(MessageID.SyncItem, -1, -1, null, item, 1f);
            }
            if (Projectile.ai[0] > 6 && Projectile.ai[0] < 186)
            {
                ScreenPlayer.CutsceneLock(Main.LocalPlayer, focus, ScreenPlayer.CutscenePriority.None, 1200, 2400, 1200);
            }
            if (Projectile.timeLeft <= 80)
                Projectile.alpha += 5;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Texture2D wings = Request<Texture2D>(Texture + "_Wings").Value;
            Vector2 drawOrigin = new(texture.Width / 2, Projectile.height / 2);
            Rectangle frame = texture.Frame(1, 5, 0, 4);
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.HallowBossDye);
            for (int k = Projectile.oldPos.Length - 1; k >= 0; k -= 1)
            {
                float alpha = 1f - (k + 1) / (float)(Projectile.oldPos.Length + 2);
                Main.EntitySpriteDraw(texture, Projectile.oldPos[k] + drawOrigin - Main.screenPosition, frame, Main.DiscoColor * (0.5f * alpha), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive(true);
            GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);

            Main.EntitySpriteDraw(wings, Projectile.Center - Main.screenPosition, frame, Projectile.GetAlpha(Color.White), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, frame, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            return false;
        }
    }
}