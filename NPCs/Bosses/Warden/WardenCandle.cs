using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using ReLogic.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI.Chat;

namespace Redemption.NPCs.Bosses.Warden
{
    public class WardenCandle : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 9;
        }
        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
        }

        public bool text;
        Vector2 oldPlayerPos;
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];

            Projectile.Center = new Vector2(player.Center.X, player.Center.Y - 80);
            Projectile.timeLeft = 10;
            if (player.dead || !player.active || (!SoullessArea.PlayerInCandleZone(player) && !NPC.AnyNPCs(NPCType<Warden>()) && !NPC.AnyNPCs(NPCType<Warden_Echo>())))
            {
                player.RedemptionSubworld().candleDie = false;
                Projectile.Kill();
                return;
            }
            if (Projectile.localAI[0] > 0)
                Projectile.localAI[0]--;
            for (int p = 0; p < Main.maxProjectiles; p++)
            {
                Projectile proj = Main.projectile[p];
                if (!proj.active || Projectile.localAI[0] > 0 || Projectile.frame >= 8 || Projectile == proj || (proj.type != ProjectileType<Warden_SwingHitbox>() && (proj.type != ProjectileType<Warden_CandleHitbox>() || proj.owner != player.whoAmI)))
                    continue;

                if (!proj.Hitbox.Intersects(Projectile.Hitbox))
                    continue;

                LoseLevelEffect(player);
                Projectile.localAI[0] = 50;
                Projectile.frame++;
                if (Projectile.frame < 8 && proj.ai[1] is 1)
                    Projectile.frame++;
            }
            if (Projectile.frame >= 8)
            {
                if (!text)
                {
                    Main.NewText(Language.GetTextValue("Mods.Redemption.StatusMessage.Other.WardenCandle"), Color.LightGray);
                    text = true;
                }
                player.RedemptionSubworld().candleDie = true;
                if (player.Hitbox.Intersects(SoullessArea.candleZoneAqua))
                    player.AddBuff(BuffID.Blackout, 20);
                else
                    player.AddBuff(BuffID.Obstructed, 20);

                if (player.statLife > 1 && ArenaSystem.ArenaActive && ArenaSystem.ArenaBoss == ArenaBoss.Warden)
                    player.statLife = 1;
            }
            else
            {
                if (player.RedemptionSubworld().candleDie)
                {
                    LoseLevelEffect(player);
                    Projectile.frame = 8;
                }

                if (Projectile.ai[1]++ % 60 == 0 || oldPlayerPos == Vector2.Zero)
                {
                    if (player.velocity.Y == 0 && !player.wet)
                        oldPlayerPos = player.position;
                }

                if (player.wet && !player.lavaWet)
                {
                    int waterTimer = 1;
                    Point water = player.Bottom.ToTileCoordinates() - new Point(0, 1);
                    Point water2 = water - new Point(0, 1);
                    Point water3 = water2 - new Point(0, 1);
                    if (Framing.GetTileSafely(water3.X, water3.Y).LiquidAmount <= 0)
                        waterTimer = (int)MathHelper.Lerp(120, 5, (Framing.GetTileSafely(water.X, water.Y).LiquidAmount + Framing.GetTileSafely(water2.X, water2.Y).LiquidAmount) / 510f);
                    if (Projectile.frame < 7 && waterTimer <= 5 && oldPlayerPos != Vector2.Zero)
                    {
                        FadeEffect.StartFadeIn(.01, true);
                        player.position = oldPlayerPos - new Vector2(0, 2);
                        player.velocity *= 0;
                        player.AddBuff(BuffType<StunnedDebuff>(), 60);
                        LoseLevelEffect(player);
                        Projectile.frame++;
                    }
                    if (Projectile.localAI[1]++ % waterTimer == 0)
                    {
                        LoseLevelEffect(player);
                        Projectile.frame++;
                    }
                }

                flareScale += Main.rand.NextFloat(-.02f, .02f);
                flareScale = MathHelper.Clamp(flareScale, .9f, 1.1f);
                flareOpacity += Main.rand.NextFloat(-.1f, .1f);
                flareOpacity = MathHelper.Clamp(flareOpacity, 0.6f, 0.8f) - (Projectile.frame / 10);
                player.RedemptionSubworld().candleDie = false;
            }
            player.RedemptionSubworld().candleVigRadius -= Projectile.frame / 10f;
        }
        void LoseLevelEffect(Player player)
        {
            for (int i = 0; i < 10; i++)
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.AncientLight, 0f, 0f, 100, default, 1);
                dust.velocity = -Projectile.DirectionTo(dust.position);
            }
            for (int i = 0; i < 20; i++)
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.AncientLight, 0f, 0f, 100, default, 2);
                dust.velocity.Y -= 8;
                dust.velocity.X = 0;
                dust.noGravity = true;
            }
            SoundEngine.PlaySound(SoundID.Zombie82 with { Volume = 2 }, Projectile.position);
            player.AddBuff(BuffID.Darkness, 120);
        }
        private float flareScale;
        private float flareOpacity;
        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.ai[0] != -1 && (NPC.AnyNPCs(NPCType<Warden>()) || NPC.AnyNPCs(NPCType<Warden_Echo>())))
            {
                NPC boss = Main.npc[(int)Projectile.ai[0]];
                if (boss.ai[0] != 3 && Projectile.frame < 8)
                {
                    float dist = Projectile.Distance(boss.Center);
                    float distOpacity = 2000f / dist;
                    distOpacity = MathHelper.Clamp(distOpacity, .5f, 2f);
                    Color c = BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, Color.GhostWhite * .75f, Color.GhostWhite * .25f, Color.GhostWhite * .75f);
                    Main.EntitySpriteDraw(Request<Texture2D>("Redemption/Textures/FadeTelegraph").Value, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 64, 128), c * 0.25f * MathHelper.Lerp(.25f, 1f, distOpacity), (boss.Center - Projectile.Center).ToRotation(), new Vector2(0, 64), new Vector2(4 - (Projectile.frame / 2), Projectile.width / 128f), 0, 0f);
                    Main.EntitySpriteDraw(Request<Texture2D>("Redemption/Textures/FadeTelegraphCap").Value, Projectile.Center - Main.screenPosition, new Rectangle(0, 0, 64, 128), c * 0.25f * MathHelper.Lerp(.25f, 1f, distOpacity), (Projectile.Center - boss.Center).ToRotation(), new Vector2(0, 64), new Vector2(Projectile.width / 128f, Projectile.width / 128f), 0, 0f);
                }
            }
            return true;
        }
        private int SetOffset()
        {
            return Projectile.frame switch
            {
                2 => 2,
                3 => 2,
                4 => 6,
                5 => 6,
                6 => 10,
                7 => 10,
                _ => 0,
            };
        }
        public override void PostDraw(Color lightColor)
        {
            if (Projectile.frame >= 8)
                return;
            Texture2D texture = Request<Texture2D>("Redemption/Textures/WhiteFlare").Value;
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            Vector2 flarePosition = Projectile.Center + new Vector2(0, -11 + SetOffset());

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Main.EntitySpriteDraw(texture, flarePosition + new Vector2(Main.rand.NextFloat(-0.2f, 0.2f)) - Main.screenPosition, null, Color.White * flareOpacity, 0f, drawOrigin, flareScale, SpriteEffects.None, 0f);
            Main.EntitySpriteDraw(texture, flarePosition + new Vector2(Main.rand.NextFloat(-0.2f, 0.2f)) - Main.screenPosition, null, Color.White * flareOpacity, 0f, drawOrigin, flareScale, SpriteEffects.None, 0f);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            if (Projectile.OwnedLocally && Main.MouseWorld.DistanceSQ(flarePosition) < 80 * 80)
            {
                string s = (8 - Projectile.frame).ToString();
                DynamicSpriteFont font = FontAssets.MouseText.Value;
                int textLength = (int)font.MeasureString(s).X;
                ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, FontAssets.MouseText.Value, s, flarePosition - new Vector2(textLength / 2, 8) - Main.screenPosition, new Color(255, 255, 255), 0, Vector2.Zero, Vector2.One);
            }
        }
    }
}