using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Projectiles;
using Redemption.Items.Materials.PostML;
using Redemption.Projectiles.Melee;
using Redemption.Rarities;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Ranged
{
    public class VesselDagger : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.FireS, ElementID.ArcaneS);
        public override void SetStaticDefaults()
        {
            ItemID.Sets.IsRangedSpecialistWeapon[Type] = true;
            ElementID.ItemShadow[Type] = true;
            ElementID.ItemFire[Type] = true;
            ElementID.ItemArcane[Type] = true;
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.DamageType = DamageClass.Ranged;
            Item.shootSpeed = 15f;
            Item.damage = 100;
            Item.knockBack = 5f;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useAnimation = 7;
            Item.useTime = 7;
            Item.width = 18;
            Item.height = 46;
            Item.rare = RarityType<SoullessRarity>();
            Item.noUseGraphic = true;
            Item.noMelee = true;
            Item.autoReuse = true;

            Item.UseSound = SoundID.Item1;
            Item.value = Item.sellPrice(0, 10, 0, 0);
            Item.shoot = ProjectileType<VesselDagger_Proj>();

            Item.Redemption().HideElementTooltip[ElementID.Fire] = true;
            Item.Redemption().HideElementTooltip[ElementID.Arcane] = true;
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<BlackenedHeartDebuff>());
        }
    }
    public class VesselDagger_Proj : ModProjectile
    {
        public override string Texture => "Redemption/Items/Weapons/PostML/Ranged/VesselDagger";

        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Vessel Dagger");
            ElementID.ProjShadow[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.alpha = 255;
            Projectile.hide = true;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.extraUpdates = 1;
        }
        private Vector2[] oldPos = new Vector2[6];
        private float[] oldRot = new float[6];
        public override void OnSpawn(IEntitySource source)
        {
            for (int k = oldPos.Length - 1; k >= 0; k--)
            {
                oldPos[k] = Projectile.Center;
                oldRot[k] = Projectile.rotation;
            }
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            if (stab)
            {
                if (stabbed != null && stabbed.active)
                {
                    if (stabbed.behindTiles)
                        behindNPCsAndTiles.Add(index);
                    else
                        behindNPCs.Add(index);
                    return;
                }
            }
            behindProjectiles.Add(index);
        }
        public float oldDir;
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (++Projectile.ai[0] >= 25 * Projectile.MaxUpdates && !stab)
            {
                SoundEngine.PlaySound(SoundID.NPCDeath39 with { Volume = .5f }, Projectile.position);
                if (Projectile.OwnedLocally)
                {
                    for (int i = 0; i < Main.rand.Next(1, 3); i++)
                    {
                        int p = Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, RedeHelper.Spread(8), ProjectileType<CandleLight_Proj>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                        Main.projectile[p].DamageType = DamageClass.Ranged;
                    }
                }
                Projectile.Kill();
            }

            if (stab)
            {
                Projectile.rotation = oldDir;
                Projectile.friendly = false;
                Projectile.Center += stabbed.velocity;
                if (Projectile.ai[1]++ % (30 * Projectile.MaxUpdates) == 0)
                {
                    int p = Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, oldDir.ToRotationVector2(), ProjectileType<CandleLight_Proj>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                    Main.projectile[p].DamageType = DamageClass.Ranged;
                }
                if (Projectile.ai[1] >= 61 * Projectile.MaxUpdates || !stabbed.active)
                    Projectile.Kill();
            }
            for (int k = oldPos.Length - 1; k > 0; k--)
            {
                oldPos[k] = oldPos[k - 1];
                oldRot[k] = oldRot[k - 1];
            }
            oldPos[0] = Projectile.Center;
            oldRot[0] = Projectile.rotation;

            if (Projectile.ai[0] == 5)
                Projectile.alpha = 0;
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = height = 10;
            return true;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (targetHitbox.Width > 8 && targetHitbox.Height > 8)
                targetHitbox.Inflate(-targetHitbox.Width / 8, -targetHitbox.Height / 8);
            return projHitbox.Intersects(targetHitbox);
        }

        public bool stab;
        NPC stabbed;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            oldDir = Projectile.rotation;
            Projectile.velocity *= 0;
            stab = true;
            stabbed = target;
        }
        public override void OnKill(int timeLeft)
        {
            Vector2 usePos = Projectile.position;
            Vector2 rotVector = (Projectile.rotation - MathHelper.ToRadians(90f)).ToRotationVector2();
            usePos += rotVector * 16f;
            for (int i = 0; i < 20; i++)
            {
                Dust dust = Dust.NewDustDirect(usePos, Projectile.width, Projectile.height, DustID.AncientLight);
                dust.position = (dust.position + Projectile.Center) / 2f;
                dust.velocity += rotVector * 2f;
                dust.velocity *= 0.5f;
                dust.noGravity = true;
                usePos -= rotVector * 8f;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            var effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            if (!stab)
            {
                for (int k = 0; k < oldPos.Length; k++)
                {
                    Color color = Projectile.GetAlpha(Color.White) * ((oldPos.Length - k) / (float)oldPos.Length);
                    color.A = 0;
                    Main.EntitySpriteDraw(texture, oldPos[k] - Main.screenPosition, null, color, oldRot[k], drawOrigin, Projectile.scale, effects, 0);
                }
            }
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            return false;
        }
    }
}
