using Microsoft.Xna.Framework.Graphics;
using Redemption.Buffs.Debuffs;
using Redemption.Buffs.Minions;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Projectiles.Misc;
using Redemption.Textures;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Minions
{
    public class ClockworkClock : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Cuckoo Clock");
            Main.projFrames[Type] = 3;
            ProjectileID.Sets.MinionSacrificable[Projectile.type] = true;
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;
            ElementID.ProjPsychic[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 94;
            Projectile.height = 142;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = Projectile.SentryLifeTime;
            Projectile.sentry = true;
            Projectile.DamageType = DamageClass.Summon;
        }
        public override bool? CanDamage() => false;

        private ref float Timer => ref Projectile.ai[0];
        private ref float HitCount => ref Projectile.ai[1];
        private ref float HitCountTimer => ref Projectile.ai[2];
        float glowOpacity;
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (!CheckActive(player))
                return;

            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 3)
                    Projectile.frame = 0;
            }
            Timer++;
            Projectile.rotation = MathHelper.Lerp(0, MathHelper.PiOver2, Timer / 3600);
            if (Timer % 25 == 0 && !Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.ClockTicking, Projectile.position);
            if (Timer % 1200 == 0)
            {
                if (Projectile.OwnedLocally)
                {
                    int succ = Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 60f, 80f, Projectile.whoAmI);

                    Scream succModProj = (Scream)Main.projectile[succ].ModProjectile;
                    succModProj.effectColor = Color.Gold;

                    Projectile.NewProjectile(Terraria.Entity.InheritSource(player), Projectile.Center, Vector2.Zero, ProjectileType<ClockworkClock_Wave>(), Projectile.damage * 3, Projectile.knockBack, player.whoAmI);
                }

                SoundEngine.PlaySound(CustomSounds.ClockRing with { MaxInstances = 4 }, Projectile.position);
            }
            else if (Timer % 100 == 0)
            {
                if (Projectile.OwnedLocally)
                {
                    int succ = Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 30f, 40f, Projectile.whoAmI);

                    Scream succModProj = (Scream)Main.projectile[succ].ModProjectile;
                    succModProj.effectColor = Color.Gold;

                    Projectile.NewProjectile(Terraria.Entity.InheritSource(player), Projectile.Center, Vector2.Zero, ProjectileType<ClockworkClock_Wave>(), Projectile.damage, Projectile.knockBack, player.whoAmI, 1);
                }
                SoundEngine.PlaySound(CustomSounds.ClockRing with { MaxInstances = 4, Volume = .2f, Pitch = -1f }, Projectile.position);
            }
            if (glowOpacity > 0)
                glowOpacity -= .01f;
            HitCountTimer -= 1f / Projectile.extraUpdates;
            if (HitCount > 0)
            {
                if (HitCountTimer <= 0)
                {
                    HitCount--;
                    if (HitCount > 0)
                        HitCountTimer = 60;
                }
                Projectile.extraUpdates = (int)MathHelper.Max(1, (int)(HitCount / 3));
            }
            else
                Projectile.extraUpdates = 0;

            if (HitCountTimer > 50)
                return;
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile proj = Main.projectile[i];

                if (proj == null || !proj.active || proj.damage == 0 || !ProjectileID.Sets.IsAWhip[proj.type])
                    continue;

                bool colliding = false;

                for (int n = 0; n < proj.WhipPointsForCollision.Count; n++)
                {
                    var point = proj.WhipPointsForCollision[n].ToPoint();
                    var myRect = new Rectangle(0, 0, proj.width, proj.height);
                    myRect.Location = new Point(point.X - myRect.Width / 2, point.Y - myRect.Height / 2);

                    if (myRect.Intersects(Projectile.Hitbox))
                    {
                        colliding = true;
                        break;
                    }
                }
                if (colliding)
                {
                    SoundEngine.PlaySound(CustomSounds.WindUpShort.WithVolumeScale(.5f), Projectile.position);
                    HitCount++;
                    HitCountTimer = 60;
                    glowOpacity = 1;
                    if (HitCount > 10)
                    {
                        HitCount = 10;
                    }
                }
            }
        }
        private bool CheckActive(Player owner)
        {
            if (owner.dead || !owner.active)
            {
                owner.ClearBuff(BuffType<ClockworkClockBuff>());
                return false;
            }

            if (!owner.HasBuff(BuffType<ClockworkClockBuff>()))
                Projectile.Kill();

            return true;
        }

        Asset<Texture2D> handMinute;
        Asset<Texture2D> handHour;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            handMinute ??= Request<Texture2D>(Texture + "_Hand1");
            handHour ??= Request<Texture2D>(Texture + "_Hand2");

            int height = texture.Height() / 3;
            int y = height * Projectile.frame;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Rectangle rect = new(0, y, texture.Width(), height);
            Vector2 origin = new(texture.Width() / 2f, height / 2f);

            Vector2 positionHand = Projectile.Center + new Vector2(0, -20) - Main.screenPosition;
            Vector2 originM = handMinute.Size() / 2;
            Vector2 originH = handHour.Size() / 2;

            Main.EntitySpriteDraw(texture.Value, position, new Rectangle?(rect), Projectile.GetAlpha(lightColor), 0, origin, Projectile.scale, 0, 0);
            Main.EntitySpriteDraw(handMinute.Value, positionHand, null, Projectile.GetAlpha(lightColor), Projectile.rotation * 12, originM, Projectile.scale, 0, 0);
            Main.EntitySpriteDraw(handHour.Value, positionHand, null, Projectile.GetAlpha(lightColor), Projectile.rotation, originH, Projectile.scale, 0, 0);
            if (glowOpacity > 0)
                Main.EntitySpriteDraw(texture.Value, position, new Rectangle?(rect), Projectile.GetAlpha(Color.White with { A = 0 }) * glowOpacity, 0, origin, Projectile.scale, 0, 0);
            return false;
        }
        public override void PostDraw(Color lightColor)
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Asset<Texture2D> radius = CommonTextures.Shockwave;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Vector2 originR = radius.Size() / 2;
            Main.EntitySpriteDraw(radius.Value, position, null, RedeColor.AncientColour * 0.25f, Projectile.rotation, originR, 8f, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
    }
}