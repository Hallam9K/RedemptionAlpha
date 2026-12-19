using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.UI;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Friendly
{
    public class TruesightSoul : ModNPC
    {
        public override string Texture => "Redemption/NPCs/Friendly/LostSoulNPC";
        public ref float AITimer => ref NPC.ai[0];
        public ref float TimerRand => ref NPC.ai[1];
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Lost Soul");
            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Hide = true
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.width = 10;
            NPC.height = 10;
            NPC.friendly = true;
            NPC.dontTakeDamage = true;
            NPC.immortal = true;
            NPC.damage = 0;
            NPC.defense = 0;
            NPC.lifeMax = 1;
            NPC.HitSound = SoundID.NPCHit36;
            NPC.DeathSound = SoundID.NPCDeath39;
            NPC.lavaImmune = true;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.alpha = 200;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
        }
        public override void AI()
        {
            RedeParticleManager.CreateSpiritParticle(NPC.RandAreaInEntity() + (NPC.velocity * 2), Vector2.Zero, 0.8f * NPC.scale, Main.rand.Next(20, 30));
            if (Main.rand.NextBool(3))
                RedeParticleManager.CreateSpiritParticle(NPC.Center, RedeHelper.Spread(2), 1, Main.rand.Next(90, 121));

            NPC.rotation = NPC.velocity.ToRotation() + MathHelper.Pi;
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Player player = Main.player[NPC.target];

            RedeSystem.Silence = true;
            switch (TimerRand)
            {
                case 0:
                    if (AITimer++ == 0)
                        NPC.velocity.Y = -6;

                    NPC.velocity *= 0.98f;
                    if (AITimer >= 240)
                    {
                        NPC.MoveToVector2(player.Center, 10);
                        if (NPC.Hitbox.Intersects(player.Hitbox))
                        {
                            AITimer = 0;
                            TimerRand = 1;
                            NPC.velocity *= 0;
                        }
                    }
                    break;
                case 1:
                    player.RedemptionScreen().cutscene = true;
                    NPC.MoveToVector2(player.Center, 10);
                    player.position = player.oldPosition;
                    player.velocity *= 0;

                    if (AITimer++ == 60 && !Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.EnergyCharge, player.position);

                    if (AITimer >= 60)
                    {
                        player.RedemptionScreen().ScreenShakeIntensity = MathHelper.Max(player.RedemptionScreen().ScreenShakeIntensity, AITimer / 30);
                        for (int k = 0; k < 3; k++)
                        {
                            Vector2 vector;
                            double angle = Main.rand.NextDouble() * 2d * Math.PI;
                            vector.X = (float)(Math.Sin(angle) * 1000);
                            vector.Y = (float)(Math.Cos(angle) * 1000);
                            Dust dust2 = Main.dust[Dust.NewDust(player.Center + vector, 2, 2, DustType<GlowDust>())];
                            dust2.noGravity = true;
                            dust2.noLight = true;
                            Color dustColor = new(227, 225, 254) { A = 0 };
                            dust2.color = dustColor;
                            dust2.velocity = dust2.position.DirectionTo(player.Center) * 40f;
                        }
                        player.RedemptionAbility().SpiritwalkerActive = true;
                    }
                    if (AITimer >= 260)
                    {
                        string s = Language.GetTextValue("Mods.Redemption.UI.Truesight.Keybind");
                        if (!Main.dedServ)
                        {
                            TitleCard.DisplayTitle(Language.GetTextValue("Mods.Redemption.UI.Truesight.Name"), 300, 90, 1f, Color.White, s);
                            SoundEngine.PlaySound(CustomSounds.NewLocation, player.position);
                        }
                        player.RedemptionAbility().Truesight = true;
                        player.RedemptionAbility().Spiritwalker = true;
                        player.RedemptionAbility().SpiritwalkerActive = false;

                        NPC.Shoot(player.Center, ProjectileType<TruesightIconFade>(), 0, Vector2.Zero, player.whoAmI);
                        for (int i = 0; i < 20; i++)
                        {
                            RedeParticleManager.CreateSpiritParticle(player.Center, RedeHelper.Spread(10), 2, Main.rand.Next(90, 121));

                            int dust2 = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.DungeonSpirit,
                                NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f, Scale: 2);
                            Main.dust[dust2].velocity *= 10f;
                            Main.dust[dust2].noGravity = true;
                        }
                        NPC.active = false;
                    }
                    break;
            }
        }
        public override bool CanHitNPC(NPC target) => false;
    }
    public class TruesightIconFade : SpiritwalkerIconFade
    {
        public override string Texture => "Redemption/Textures/Abilities/Truesight";
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, Projectile.height / 2);

            float fluctuate = (float)Math.Abs(Math.Sin(Main.GlobalTimeWrappedHourly * 4.5f)) * 0.1f;
            float modifiedScale = Projectile.scale * (1 + fluctuate);

            Color godrayColor = Color.Lerp(new Color(129, 96, 230), Color.White * Projectile.Opacity, 0.5f);
            godrayColor.A = 0;
            RedeDraw.DrawGodrays(Main.spriteBatch, Projectile.Center - Main.screenPosition, godrayColor, 100 * modifiedScale * Projectile.Opacity, 30 * modifiedScale * Projectile.Opacity, 16);

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.White), Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }
}