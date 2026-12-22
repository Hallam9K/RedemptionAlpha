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
    public class StardashSoul : ModNPC
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public ref float AITimer => ref NPC.ai[0];
        public ref float TimerRand => ref NPC.ai[1];
        public override void SetStaticDefaults()
        {
            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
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
            NPC.lavaImmune = true;
            NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.alpha = 200;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
        }
        public override bool CheckActive()
        {
            return false;
        }
        private Player player;
        public override void AI()
        {
            Dust dust = Main.dust[Dust.NewDust(NPC.Center, 2, 2, DustType<GlowDust>())];
            dust.noGravity = true;
            dust.noLight = true;
            Color dustColor2 = new(Main.DiscoR, Main.DiscoG, Main.DiscoB) { A = 0 };
            dust.color = dustColor2;
            if (Main.rand.NextBool(10))
                RedeParticleManager.CreateRainbowParticle(NPC.Center, RedeHelper.Spread(2), .4f);

            if (NPC.ai[2] is -1)
            {
                if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                    NPC.TargetClosest();

                player = Main.player[NPC.target];
            }
            else
                player = Main.player[(int)NPC.ai[2]];
            RedeSystem.Silence = true;
            switch (TimerRand)
            {
                case 0:
                    ScreenPlayer.CutsceneLock(player, NPC, ScreenPlayer.CutscenePriority.Max, 0, 0, 0);
                    if (AITimer++ == 0)
                        NPC.velocity.Y = -6;

                    NPC.velocity *= 0.98f;
                    if (AITimer >= 120)
                    {
                        NPC.Move(player.Center, AITimer - 120);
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
                        SoundEngine.PlaySound(CustomSounds.EnergyCharge with { Pitch = .5f }, player.position);

                    if (AITimer >= 60)
                    {
                        player.RedemptionScreen().ScreenShakeIntensity = MathHelper.Max(player.RedemptionScreen().ScreenShakeIntensity, AITimer / 30);
                        for (int k = 0; k < 3; k++)
                        {
                            Vector2 vector;
                            double angle = Main.rand.NextDouble() * 2d * Math.PI;
                            vector.X = (float)(Math.Sin(angle) * 1000);
                            vector.Y = (float)(Math.Cos(angle) * 1000);
                            Dust dust2 = Main.dust[Dust.NewDust(player.Center + vector, 2, 2, DustType<GlowDust>(), Scale: 4)];
                            dust2.noGravity = true;
                            dust2.noLight = true;
                            Color dustColor = new(Main.DiscoR, Main.DiscoG, Main.DiscoB) { A = 0 };
                            dust2.color = dustColor;
                            dust2.velocity = dust2.position.DirectionTo(player.Center) * 40f;
                        }
                    }
                    if (AITimer >= 210)
                    {
                        if (!Main.dedServ)
                        {
                            TitleCard.DisplayTitle(Language.GetTextValue("Mods.Redemption.UI.Stardash.Name"), 300, 90, 1f, Color.White, Language.GetTextValue("Mods.Redemption.UI.Stardash.Keybind"));
                            SoundEngine.PlaySound(CustomSounds.NewLocation, player.position);
                        }
                        player.RedemptionAbility().Stardash = true;
                        player.RedemptionAbility().StardashOff = false;

                        NPC.Shoot(player.Center, ProjectileType<StardashIconFade>(), 0, Vector2.Zero, player.whoAmI);
                        for (int i = 0; i < 40; i++)
                            RedeParticleManager.CreateRainbowParticle(player.Center, RedeHelper.Spread(10), Main.rand.NextFloat(1, 2), 1, Main.rand.Next(160, 200));
                        NPC.active = false;
                    }
                    break;
            }
        }
        public override bool CanHitNPC(NPC target) => false;
    }
    public class StardashIconFade : SpiritwalkerIconFade
    {
        public override string Texture => "Redemption/Textures/Abilities/Stardash";
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, Projectile.height / 2);

            float fluctuate = (float)Math.Abs(Math.Sin(Main.GlobalTimeWrappedHourly * 4.5f)) * 0.1f;
            float modifiedScale = Projectile.scale * (1 + fluctuate);

            Color godrayColor = Color.Lerp(Main.DiscoColor, Color.White * Projectile.Opacity, 0.5f);
            godrayColor.A = 0;
            RedeDraw.DrawGodrays(Main.spriteBatch, Projectile.Center - Main.screenPosition, godrayColor, 100 * modifiedScale * Projectile.Opacity, 30 * modifiedScale * Projectile.Opacity, 16);

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.White), Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }
}
