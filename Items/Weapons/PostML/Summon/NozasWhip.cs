using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Buffs.NPCBuffs;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Rarities;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Summon
{
    public class NozasWhip : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 34;
            Item.DefaultToWhip(ProjectileType<NozasWhip_Proj>(), 250, 6, 12, 30);
            Item.rare = RarityType<TurquoiseRarity>();
            Item.value = Item.sellPrice(0, 1, 26, 0);
        }
        public override bool MeleePrefix() => true;
        public int altSwing = -1;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            altSwing *= -1;
            float numberProjectiles = 3;
            float rotation = MathHelper.ToRadians(5);
            for (int i = 0; i < numberProjectiles; i++)
            {
                float spread = Main.rand.NextFloat(-MathHelper.ToRadians(1), MathHelper.ToRadians(1));
                Vector2 perturbedSpeed = velocity.RotatedBy(MathHelper.Lerp(-rotation - spread, rotation + spread, i / (numberProjectiles - 1)));
                Projectile.NewProjectileDirect(source, position + velocity.SafeNormalize(default) * 2, perturbedSpeed, type, damage, knockback, player.whoAmI, 0, altSwing);
            }
            return false;
        }
        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[Item.shoot] <= 0;
        }
    }
    public class NozasWhip_Proj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.IsAWhip[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DefaultToWhip();

            Projectile.aiStyle = 0;
            Projectile.WhipSettings.Segments = 34;
            Projectile.WhipSettings.RangeMultiplier = .8f;
            Projectile.Redemption().TechnicallyMelee = true;
        }
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            Projectile.rotation = Projectile.velocity.ToRotation() + MathF.PI / 2f;
            Projectile.ai[0]++;
            Projectile.GetWhipSettings(Projectile, out var timeToFlyOut, out var _, out var _);

            Projectile.Center = player.RotatedRelativePoint(player.MountedCenter) + Projectile.velocity * (Projectile.ai[0] - 1f);
            Projectile.spriteDirection = Projectile.velocity.X * Projectile.ai[1] >= 0f ? 1 : -1;
            if (Projectile.ai[0] >= timeToFlyOut)
            {
                Projectile.Kill();
                return;
            }

            player.heldProj = Projectile.whoAmI;
            player.MatchItemTimeToItemAnimation();
            if (Projectile.ai[0] == (int)(timeToFlyOut / 2f))
            {
                Projectile.WhipPointsForCollision.Clear();
                Projectile.FillWhipControlPoints(Projectile, Projectile.WhipPointsForCollision);
                Vector2 vector = Projectile.WhipPointsForCollision[^1];
                SoundEngine.PlaySound(SoundID.Item153, vector);
            }

            float t3 = Projectile.ai[0] / timeToFlyOut;
            float num5 = Utils.GetLerpValue(0.1f, 0.7f, t3, clamped: true) * Utils.GetLerpValue(0.9f, 0.7f, t3, clamped: true);
            if (num5 > 0.1f && Main.rand.NextFloat() < num5 / 2f)
            {
                Projectile.WhipPointsForCollision.Clear();
                Projectile.FillWhipControlPoints(Projectile, Projectile.WhipPointsForCollision);
            }
            if (num5 >= 0.5f)
            {
                Lighting.AddLight(Projectile.WhipPointsForCollision[^1], 0.6f, 0, 0);

                int d = Dust.NewDust(Projectile.WhipPointsForCollision[^1], 2, 2, DustID.Clentaminator_Red);
                Main.dust[d].noGravity = true;
            }
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            Player player = Main.player[Projectile.owner];
            Rectangle hitbox1 = target.Hitbox;
            Rectangle hitbox2 = new((int)Projectile.WhipPointsForCollision[^1].X - 32, (int)Projectile.WhipPointsForCollision[^1].Y - 32, 64, 64);
            player.MinionAttackTargetNPC = target.whoAmI;

            if (hitbox1.Intersects(hitbox2))
            {
                Vector2 dir = Projectile.Center.DirectionFrom(target.Center).RotatedByRandom(0.4f);
                for (int i = 0; i < 3; i++)
                {
                    float randomRotation = Main.rand.NextFloat(-0.2f, 0.2f);
                    float randomVel = Main.rand.NextFloat(2f, 4f);
                    Vector2 direction = dir.RotatedBy(randomRotation);
                    Vector2 velocity = direction.RotatedBy(0.3f * Projectile.velocity.X * Projectile.ai[1]) * randomVel * 16;
                    RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(target.Hitbox), velocity, 0.75f, Color.Salmon.WithAlpha(0), 0.8f, 10);
                }
                modifiers.SetCrit();
                modifiers.FinalDamage *= 1.15f;
            }
        }
        private static void DrawLine(List<Vector2> list)
        {
            Texture2D texture = TextureAssets.FishingLine.Value;
            Rectangle frame = texture.Frame();
            Vector2 origin = new(frame.Width / 2, 2);

            Vector2 pos = list[0];
            for (int i = 0; i < list.Count - 1; i++)
            {
                Vector2 element = list[i];
                Vector2 diff = list[i + 1] - element;

                float rotation = diff.ToRotation() - MathHelper.PiOver2;
                Color color = Lighting.GetColor(element.ToTileCoordinates(), Color.DarkRed);
                Vector2 scale = new(1, (diff.Length() + 2) / frame.Height);

                Main.EntitySpriteDraw(texture, pos - Main.screenPosition, frame, color, rotation, origin, scale, SpriteEffects.None, 0);

                pos += diff;
            }
        }
        List<Vector2> copyList = new();
        public override bool PreDraw(ref Color lightColor)
        {
            List<Vector2> list = new();
            copyList = list;
            Projectile.FillWhipControlPoints(Projectile, list);

            DrawLine(list);

            SpriteEffects flip = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Main.instance.LoadProjectile(Type);
            Texture2D texture = TextureAssets.Projectile[Type].Value;

            Vector2 pos = list[0];

            for (int i = 0; i < list.Count - 1; i++)
            {
                Rectangle frame = new(0, 0, 30, 32);
                Vector2 origin = Projectile.spriteDirection == -1 ? new(10, 8) : new(20, 8);
                float scale = 1;

                if (i == list.Count - 2)
                {
                    frame.Y = 58;
                    frame.Height = 24;
                }
                else if (i % 2 == 1)
                {
                    frame.Y = 46;
                    frame.Height = 10;
                }
                else if (i % 2 == 0)
                {
                    frame.Y = 34;
                    frame.Height = 10;
                }
                if (i == 0)
                {
                    frame.Y = 0;
                    frame.Height = 32;
                }

                Vector2 element = list[i];
                Vector2 diff = list[i + 1] - element;

                float rotation = diff.ToRotation() - MathHelper.PiOver2;
                Color color = Lighting.GetColor(element.ToTileCoordinates());
                if (i == 1)
                    color *= 0;

                Main.EntitySpriteDraw(texture, pos - Main.screenPosition, frame, color, rotation, origin, scale, flip, 0);

                pos += diff;
            }
            return false;
        }
    }
    public class NozasWhip_Ember : ModProjectile
    {
        public override string Texture => Redemption.PLACEHOLDER_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjFire[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Summon;
            Projectile.Redemption().ParryBlacklist = true;
            Projectile.height = 10;
            Projectile.width = 10;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 30;
            Projectile.alpha = 255;
            Projectile.penetrate = -1;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 10;
        }
        public override bool? CanCutTiles() => false;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<DemonFlameDebuff>(), 120);
        }
        public override void AI()
        {
            NPC target = Main.npc[(int)Projectile.ai[0]];
            if (!RedeHelper.AttachToNPC(target))
            {
                Projectile.Kill();
                return;
            }
            Projectile.Center = target.Center;

            if ((int)Projectile.ai[1] % 2 == 0)
            {
                Color c = BaseUtility.MultiLerpColor(Main.rand.NextFloat(), Color.PaleVioletRed, Color.Red);
                float scale = MathF.Max(MathF.Max(target.Hitbox.Width, target.Hitbox.Height), 40);
                Vector2 pos = Vector2.Lerp(target.Center, target.Bottom, 0.75f);
                Vector2 vel = Vector2.UnitY.RotateRandom(.25f) * -scale * 0.05f;
                ParticleSystem.NewParticle(pos, vel, new FlameParticle3(target, 30, 1, 0.75f), c, scale * 0.0005f);
            }

            if ((int)Projectile.ai[1] % 30 == 0)
                RedeParticleManager.CreateEmberParticle(Projectile.Center, RedeHelper.SpreadUp(2), .6f, Main.rand.Next(90, 121));

            Projectile.ai[1]++;
        }
    }
}