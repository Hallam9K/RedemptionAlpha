using ParticleLibrary.Core;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Buffs.NPCBuffs;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Particles;
using Redemption.Rarities;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;


namespace Redemption.Items.Accessories.PostML
{
    [AutoloadEquip(EquipType.HandsOn)]
    public class BurningEyeRing : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.FireS, ElementID.PsychicS);
        public override void SetStaticDefaults()
        {
            ArmorIDs.HandOn.Sets.UsesNewFramingCode[EquipLoader.GetEquipSlot(Mod, Name, EquipType.HandsOn)] = true;
        }
        public override void SetDefaults()
        {
            Item.damage = 500;
            Item.width = 54;
            Item.height = 44;
            Item.value = Item.buyPrice(0, 15, 0, 0);
            Item.rare = RarityType<TurquoiseRarity>();
            Item.accessory = true;
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<BurningEyeRingDebuff>());
        }
        public override bool ReforgePrice(ref int reforgePrice, ref bool canApplyDiscount)
        {
            reforgePrice = Item.value / 3;
            return true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.RedemptionPlayerBuff().burningEyeRing = true;
            player.RedemptionPlayerBuff().ElementalDamage[ElementID.Fire] += 0.1f;
            player.RedemptionPlayerBuff().ElementalDamage[ElementID.Psychic] += 0.1f;
        }
        public override void UpdateEquip(Player player)
        {
            float minDistance = 1;
            NPC npc = null;
            bool foundTarget = false;
            foreach (NPC target in Main.ActiveNPCs)
            {
                float distance = (target.Center - player.Center).Length();
                float distY = MathF.Abs(target.Center.Y - player.Center.Y);
                if (distance < minDistance || distance > Main.screenWidth / 2 || distY > Main.screenHeight / 2)
                    continue;

                if (!target.active || target.dontTakeDamage || target.friendly || target.lifeMax <= 5 || target.Redemption().invisible || target.immortal)
                    continue;

                npc = target;
                foundTarget = true;
                minDistance = (target.Center - player.Center).Length();
            }
            if (foundTarget)
                npc.AddBuff(BuffType<BurningEyeRingDebuff>(), 2);
        }
    }
    public class BurningEyeRing_Proj : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjPsychic[Type] = true;
            ElementID.ProjFire[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 48;
            Projectile.height = 48;

            Projectile.DamageType = DamageClass.Generic;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;

            Projectile.timeLeft = 600;
        }
        private Player Owner => Main.player[Projectile.owner];
        public override void AI()
        {
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Vector2 targetPos = playerCenter;
            Projectile.Move(targetPos, 6, 40);
            if (Owner.Hitbox.Intersects(Projectile.Hitbox))
                Projectile.Kill();

            Color c = BaseUtility.MultiLerpColor(Main.rand.NextFloat(), Color.PaleVioletRed, Color.Red);
            if (Projectile.timeLeft % 4 == 0)
                ParticleSystem.NewParticle(Projectile.Center, Vector2.UnitY.RotatedByRandom(6.28f) * 1, new FlameParticle3(Projectile, 30, 0.1f, 0.9f), c, 0.04f);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<DemonFlameDebuff>(), 120);
        }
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
        }
    }
}
