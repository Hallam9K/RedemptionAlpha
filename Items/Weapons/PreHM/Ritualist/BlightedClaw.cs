using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Items.Weapons.PreHM.Summon;
using Redemption.Particles;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PreHM.Ritualist
{
    public class BlightedClaw : ModItem
    {
        public float upDown;
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<RootTendril>();
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 32;
            Item.height = 32;
            Item.rare = ItemRarityID.Green;
            Item.value = Item.sellPrice(silver: 25);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useAnimation = 18;
            Item.useTime = 18;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.damage = 17;
            Item.knockBack = 5;
            Item.noMelee = true;
            Item.noUseGraphic = false;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<BlightedClaw_Slash>();

            Item.Redemption().RitDagger = true;
            Item.Redemption().TechnicallySlash = true;
        }
        public override bool WeaponPrefix() => true;
        public override bool MeleePrefix() => false;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.GetModPlayer<RitualistPlayer>().daggerEffect > 0)
            {
                Projectile.NewProjectile(source, position, velocity, ProjectileType<BlightedClaw_ClawDance>(), damage / 2, knockback, player.whoAmI);
                player.GetModPlayer<RitualistPlayer>().daggerEffect--;
            }

            float rotation = velocity.ToRotation() + (player.direction - 1) * MathHelper.PiOver2;

            upDown = Main.rand.NextBool() ? 1 : -1;
            if (!Main.dedServ)
            {
                if (upDown is -1)
                    SoundEngine.PlaySound(CustomSounds.Slice5 with { Volume = .3f, Pitch = -.2f, PitchVariance = .2f, MaxInstances = 10 }, player.position);
                else
                    SoundEngine.PlaySound(CustomSounds.Slice5 with { Volume = .3f, PitchVariance = .2f, MaxInstances = 10 }, player.position);
            }

            Vector2 spawnPosition = new(player.direction * -120, upDown * 120);
            position = player.Center + spawnPosition.RotatedBy(rotation);

            Vector2 spawnVelocity = new(player.direction * 3, upDown * -1);
            velocity = spawnVelocity.SafeNormalize(default).RotatedBy(rotation);

            Projectile.NewProjectile(source, position, velocity * 5, type, damage, knockback, player.whoAmI, upDown);
            return false;
        }
    }
    public class BlightedClaw_Slash : ModProjectile
    {
        public float directionLock;
        public Player Player => Main.player[Projectile.owner];
        public override string Texture => "Redemption/NPCs/Bosses/Thorn/Thorn_ClawSlash";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 6;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 10;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjNature[Type] = true;
            ElementID.ProjBlood[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.Redemption().RitDagger = true;
            Projectile.Redemption().TechnicallyMelee = true;

            Projectile.tileCollide = false;
            Projectile.ownerHitCheck = true;

            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.width = 46;
            Projectile.height = 46;
            Projectile.scale = 0.75f;

            Projectile.penetrate = 3;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }
        public override void AI()
        {
            if (directionLock == 0)
                directionLock = Player.direction;

            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 6)
                    Projectile.Kill();
            }
            if (Projectile.frame < 2)
            {
                Projectile.velocity *= 1.2f;
                Projectile.scale *= 1.1f;
            }
            else if (Projectile.frame > 2)
            {
                Projectile.velocity *= .85f;
                Projectile.scale *= .9f;
                Projectile.alpha += 10;
            }
            float curvature = 0.025f * Projectile.frame;
            Projectile.velocity = Projectile.velocity.RotatedBy(curvature * Projectile.ai[0] * directionLock * -1);
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.Pi;
        }
        public override bool CanHitPlayer(Player target) => Projectile.frame < 3;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Rectangle rect = texture.Frame(1, Main.projFrames[Projectile.type], 0, Projectile.frame);
            Vector2 origin = rect.Size() / 2;

            bool dance = Projectile.ai[1] != 0;
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k];
                Color color = Projectile.GetAlpha(Color.LightCyan with { A = 0 }) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                float scale = ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);

                Main.EntitySpriteDraw(texture, drawPos + Projectile.Size / 2f - Main.screenPosition, new Rectangle?(rect), color, Projectile.rotation + MathHelper.PiOver4, origin, Projectile.scale * scale, 0, 0f);

                if (dance)
                    color = Projectile.GetAlpha(Color.Purple with { A = 0 }) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);

                Main.EntitySpriteDraw(texture, drawPos + Projectile.Size / 2f - Main.screenPosition, new Rectangle?(rect), color, Projectile.rotation + MathHelper.PiOver4, origin, Projectile.scale * scale, 0, 0f);
            }
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.Slash2 with { Volume = .5f }, Projectile.position);

            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);

            Vector2 velocity = Projectile.velocity.SafeNormalize(default) * 1;
            for (int i = 0; i < 4; i++)
            {
                RedeParticleManager.CreateSpeedParticle(Main.rand.NextVector2FromRectangle(target.Hitbox), velocity * 15, 1f, Color.DarkRed, 0.91f, 21, 16);
            }
            for (int i = 0; i < 16; i++)
            {
                Dust.NewDustPerfect(Main.rand.NextVector2FromRectangle(target.Hitbox), DustID.Blood, velocity * 4, 0, Scale: Main.rand.NextFloat(1f, 2f));
            }
        }
    }
    public class BlightedClaw_ClawDance : ModProjectile
    {
        public float directionLock;
        public Player Player => Main.player[Projectile.owner];
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.tileCollide = false;
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.timeLeft = 60;
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
        }
        public override void AI()
        {
            if (directionLock == 0)
                directionLock = Player.direction;

            Vector2 originPos = Player.Center + new Vector2(150 * directionLock, 0);
            Vector2 pos = Player.Center + new Vector2(Main.rand.Next(100, 201) * Player.direction, 200 * (Main.rand.NextBool() ? -1 : 1));

            if (Projectile.ai[0]++ % 8 == 0)
            {
                SoundEngine.PlaySound(CustomSounds.Slice5 with { Volume = .5f, Pitch = .3f, MaxInstances = 10 }, Player.position);

                if (Projectile.OwnedLocally)
                {
                    int p = Projectile.NewProjectile(Projectile.GetSource_FromAI(), pos, originPos.DirectionFrom(pos) * 7, ProjectileType<BlightedClaw_Slash>(), Projectile.damage, Projectile.knockBack, Projectile.owner, Main.rand.NextBool() ? -1 : 1, 1);
                    Main.projectile[p].Redemption().SpiritScaleMult = 0.5f;
                }
            }
        }
    }
}
