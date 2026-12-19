using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Buffs.NPCBuffs;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Items.Materials.HM;
using Redemption.Particles;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Ritualist
{
    public class AccretionBlade : ModItem
    {
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 50;
            Item.height = 50;
            Item.rare = ItemRarityID.Red;
            Item.value = Item.sellPrice(gold: 10);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 34;
            Item.useTime = 34;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            // Weapon Properties
            Item.damage = 80;
            Item.knockBack = 3;
            Item.noUseGraphic = true;
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 60;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<AccretionBlade_Slash>();

            Item.Redemption().TechnicallySlash = true;
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<Dilation>());
        }
        public override bool WeaponPrefix() => true;
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<BlackholeFragment>(), 18)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
    public class AccretionBlade_Slash : RitDaggerProjectile
    {
        private Player Player => Main.player[Projectile.owner];
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
            ElementID.ProjShadow[Type] = true;
            ElementID.ProjCelestial[Type] = true;
        }
        public override void SetSafeDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.scale = 3;
            slicePitch = -.1f;
            slashLength = 300;
        }
        public override void OnSpawnLocal()
        {
            Owner.itemRotation = MathHelper.ToRadians(-90f * Owner.direction);
            Projectile.rotation = Projectile.velocity.ToRotation();
            SoundEngine.PlaySound(CustomSounds.Slice3 with { Volume = 0.2f, Pitch = slicePitch, MaxInstances = 0 }, Projectile.position);
        }
        public override void AI()
        {
            if (Player.noItems || Player.CCed || Player.dead || !Player.active)
                Projectile.Kill();

            Player.direction = directionLock;
            Player.itemRotation -= MathHelper.ToRadians(-15f * Player.direction);

            if (++Projectile.frameCounter >= 3)
            {
                Player.direction = directionLock;
                Projectile.frameCounter = 0;
                if (Projectile.ai[0] == 0 && Projectile.frame <= 3)
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Projectile.velocity, ProjectileType<AccretionBlade_Slash>(), Projectile.damage, Projectile.knockBack, Player.whoAmI, 1);
                if (Projectile.frame > 1)
                    Projectile.friendly = false;
                if (Projectile.frame++ >= maxFrames)
                    Projectile.Kill();
            }

            Projectile.spriteDirection = directionLock;
            Projectile.rotation = Projectile.velocity.ToRotation();
            squish += 0.02f;

            Vector2 playerCenter = Player.RotatedRelativePoint(Player.MountedCenter);
            Vector2 positionVector = Vector2.Normalize(Projectile.velocity) * slashLength;
            Projectile.Center = playerCenter + positionVector;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);
            target.AddBuff(BuffType<Dilation>(), 600);
        }
        public override bool DaggerCollision(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            Vector2 lineStart = Vector2.Lerp(Player.Center, Projectile.Center, 0);
            Vector2 lineEnd = Vector2.Lerp(Player.Center, Projectile.Center, 1.1f);
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, Projectile.height * Projectile.scale, ref point))
            {
                Vector2 drawPos = lineStart + lineStart.DirectionTo(lineEnd) * (point + 10);
                Vector2 direction = lineStart.DirectionTo(lineEnd);
                float angle = MathHelper.Lerp(0, 0.4f, point / 360);
                float rotation = angle * Player.direction;
                Vector2 randVel = direction.RotatedBy(rotation + Main.rand.NextFloat(-0.1f, 0.1f));
                Color color = new Color(255, 180, 150, 0);
                RedeParticleManager.CreateSlashParticle(drawPos, randVel * 80, 0.5f, Color.Black, 8, 255);
                RedeParticleManager.CreateDevilsPactParticle(drawPos, Vector2.Zero, 1.75f, Color.Black);
                RedeParticleManager.CreateSlashParticle(drawPos, randVel * 120, 1.5f, color, 8);
                RedeParticleManager.CreateDevilsPactParticle(drawPos, Vector2.Zero, 2.5f, color);
                for (float num4 = 0f; num4 < 3f; num4++)
                {
                    Vector2 vector2 = (MathHelper.PiOver4 + MathHelper.PiOver4 * num4).ToRotationVector2() * 4f;
                    Dust dust = Dust.NewDustPerfect(drawPos + vector2 * 4, DustID.OrangeTorch, vector2.RotatedBy(Main.rand.NextFloatDirection() * (MathHelper.Pi * 2f) * 0.025f) * Main.rand.NextFloat(), newColor: Color.White);
                    dust.noGravity = true;
                    dust = Dust.NewDustPerfect(drawPos - vector2 * 4, DustID.OrangeTorch, -vector2.RotatedBy(Main.rand.NextFloatDirection() * (MathHelper.Pi * 2f) * 0.025f) * Main.rand.NextFloat(), newColor: Color.White);
                    dust.noGravity = true;
                }
                return true;
            }
            return false;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipVertically;
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Rectangle rect = texture.Frame(1, 5, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() / 2f;
            Vector2 scale = new Vector2(1 - squish, 0.4f - squish) * Projectile.scale;
            Vector2 scale2 = new Vector2(0.8f - squish, 0.25f - squish) * Projectile.scale;
            Vector2 drawPos = Projectile.Center - Vector2.Normalize(Projectile.velocity) * rect.Size().X / 2f * scale2.X - Main.screenPosition;
            Vector2 drawPos2 = Projectile.Center - Vector2.Normalize(Projectile.velocity) * rect.Size().X / 2f * scale2.X - Main.screenPosition;
            Main.EntitySpriteDraw(texture.Value, drawPos, new Rectangle?(rect), Projectile.GetAlpha(Color.White with { A = 0 }), Projectile.rotation, drawOrigin, scale, spriteEffects, 0);
            Main.EntitySpriteDraw(texture.Value, drawPos2, new Rectangle?(rect), Projectile.GetAlpha(Color.Black with { A = 255 }), Projectile.rotation, drawOrigin, scale2, spriteEffects, 0);
            return false;
        }
    }
}

