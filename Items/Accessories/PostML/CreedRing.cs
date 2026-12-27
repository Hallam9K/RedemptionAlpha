using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Particles;
using Redemption.Rarities;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PostML
{
    public class CreedRing : ModItem
    {
        public override void SetStaticDefaults()
        {
            RedeGlowmask.AddGlowMask(Type, Texture + "_Glow");
        }
        public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI) => GlowmaskPlayer.DrawItemGlowMaskWorld(spriteBatch, Item, Request<Texture2D>(Texture + "_Glow").Value, rotation, scale);
        public override void SetDefaults()
        {
            Item.damage = 2000;
            Item.width = 32;
            Item.height = 34;
            Item.value = Item.buyPrice(0, 15, 0, 0);
            Item.rare = RarityType<TurquoiseRarity>();
            Item.accessory = true;
        }
        public override bool ReforgePrice(ref int reforgePrice, ref bool canApplyDiscount)
        {
            reforgePrice = Item.value / 3;
            return true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<CreedRing_Player>().equipped = true;
        }
    }
    public class CreedRing_Player : ModPlayer
    {
        public bool equipped;
        public bool consumed;
        public int potionDelayMax;
        public override void ResetEffects()
        {
            if (Player.potionDelay <= 0)
            {
                potionDelayMax = 0;
                consumed = false;
            }
            if (!equipped)
                consumed = false;
            equipped = false;
        }
        public override void UpdateEquips()
        {
            if (equipped && consumed)
            {
                if (Player.potionDelay > 0 && Player.potionDelay % (potionDelayMax / 60) == 0)
                {
                    float maxResist = Player.RedemptionPlayerBuff().ElementalResistance.Max();
                    int maxIndex = 0;
                    for (int k = 0; k < 15; k++)
                    {
                        if (Player.RedemptionPlayerBuff().ElementalResistance[k] > Player.RedemptionPlayerBuff().ElementalResistance[maxIndex])
                        {
                            maxIndex = k;
                        }
                    }
                    Vector2 pos = Player.Center + Vector2.UnitX * Main.rand.NextFloat(-1200, 1200) + Vector2.UnitY * -800;
                    Projectile.NewProjectile(Player.GetSource_FromThis(), pos, Vector2.UnitY * 32, ProjectileType<CreedRing_Laser>(), 2000, 0, Player.whoAmI, maxResist, maxIndex);
                }
            }
        }
        public override void GetHealLife(Item item, bool quickHeal, ref int healValue)
        {
            potionDelayMax = (int)MathF.Max(Player.potionDelay, potionDelayMax);
            if (equipped && !consumed && potionDelayMax == Player.potionDelay)
                consumed = true;
        }
    }
    public class CreedRing_Laser : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Generic;
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.timeLeft = Main.rand.Next(60, 120);
            Projectile.penetrate = -1;
        }
        public override bool ShouldUpdatePosition() => Projectile.timeLeft <= 60;
        public Color col;
        public ref float Scale => ref Projectile.ai[2];
        public ref float Element => ref Projectile.ai[1];
        public override void OnSpawn(IEntitySource source)
        {
            Scale = Main.rand.NextFloat(4, 6);
            col = Element switch
            {
                2 => Color.Orange,
                3 => Color.SkyBlue,
                4 => Color.LightCyan,
                5 => Color.SandyBrown,
                6 => Color.LightGray,
                7 => Color.LightYellow,
                8 => Color.LightGoldenrodYellow,
                9 => Color.MediumSlateBlue,
                10 => Color.LawnGreen,
                11 => Color.MediumPurple,
                12 => Color.IndianRed,
                13 => Color.LightPink,
                14 => Color.Pink,
                _ => Color.White,
            };
            Projectile.GetGlobalProjectile<ElementalProjectile>().OverrideElement[(int)Element] = 1;
            Projectile.netUpdate = true;
        }
        public override void AI()
        {
            if (Projectile.timeLeft == 60)
            {
                NPC target = null;
                if (RedeHelper.ClosestNPC(ref target, 300, Projectile.Center + Vector2.UnitY * 800, true))
                    Projectile.Center = Vector2.Lerp(target.Left, target.Right, Main.rand.NextFloat()) + Vector2.UnitY * -800;
            }
            if (Projectile.timeLeft < 60)
            {
                Projectile.extraUpdates = 100;
                Projectile.friendly = true;
                Vector2 pos = Projectile.Center;
                Vector2 vel = Projectile.velocity;
                Color c = col;
                RedeParticleManager.CreateLaserParticle(pos, vel, Scale, c, 18, 6);
            }
        }
        private Player Owner => Main.player[Projectile.owner];
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            List<float> classList =
            [
                Owner.GetTotalDamage(DamageClass.Melee).Additive * Owner.GetTotalDamage(DamageClass.Melee).Multiplicative,
                Owner.GetTotalDamage(DamageClass.Ranged).Additive * Owner.GetTotalDamage(DamageClass.Ranged).Multiplicative,
                Owner.GetTotalDamage(DamageClass.Magic).Additive * Owner.GetTotalDamage(DamageClass.Magic).Multiplicative,
                Owner.GetTotalDamage(DamageClass.Summon).Additive * Owner.GetTotalDamage(DamageClass.Summon).Multiplicative,
                Owner.GetTotalDamage(GetInstance<RitualistClass>()).Additive * Owner.GetTotalDamage(GetInstance<RitualistClass>()).Multiplicative
            ];
            float maxBonus = classList.Max();
            modifiers.FinalDamage.Base *= maxBonus;
            modifiers.FinalDamage.Base *= 1 + Projectile.ai[0];
        }
    }
}
