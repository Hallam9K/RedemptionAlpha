using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.Buffs.NPCBuffs;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Players;
using Redemption.Items.Weapons.PostML.Magic;
using Redemption.Particles;
using Redemption.Projectiles.Ritualist;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Ritualist
{
    public class OpenFacedDefibrillator : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<TeslaCoil>();
        }
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 38;
            Item.rare = ItemRarityID.Purple;
            Item.value = Item.buyPrice(0, 15, 0, 0);

            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.UseSound = null;
            Item.autoReuse = true;

            Item.DamageType = GetInstance<RitualistClass>();
            Item.damage = 700;
            Item.knockBack = 5;
            Item.noUseGraphic = true;
            Item.noMelee = true;

            Item.shootSpeed = 10;
            Item.shoot = ProjectileType<OpenFacedDefibrillator_HoldOut>();
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<ElectrifiedDebuff>());
        }
        public override bool WeaponPrefix() => true;
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            int tooltipLocation = tooltips.FindIndex(TooltipLine => TooltipLine.Name.Equals("Tooltip0"));
            if (tooltipLocation != -1)
            {
                bool shift = Main.keyState.PressingShift();
                if (!shift)
                {
                    TooltipLine line = new(Mod, "HoldShift", Language.GetTextValue("Mods.Redemption.SpecialTooltips.SpiritLevelViewer"))
                    {
                        OverrideColor = new Color(150, 170, 200),
                    };
                    tooltips.Insert(tooltipLocation + 1, line);
                }
                for (int i = 5; i >= 2; i--)
                {
                    if (shift || RitualistPlayer.SpiritLevelCheck(i + 2))
                        tooltips.Insert(tooltipLocation + 1, new(Mod, "SpiritLevelLine", RitualistPlayer.SpiritLevelString(i + 2, "OpenFacedDefibrillator")) { OverrideColor = RitualistPlayer.SpiritLineColor(i + 2) });
                }
            }
            if (Main.keyState.PressingShift())
            {
                TooltipLine line2 = new(Mod, "Lore", Language.GetTextValue("Mods.Redemption.Items.OpenFacedDefibrillator.Lore"))
                {
                    OverrideColor = Color.LightGray
                };
                tooltips.Add(line2);
            }
            else
            {
                TooltipLine line2 = new(Mod, "HoldShift", Language.GetTextValue("Mods.Redemption.Items.Hacksaw.Viewer"))
                {
                    OverrideColor = Color.Gray,
                };
                tooltips.Add(line2);
            }
        }
    }
    public class OpenFacedDefibrillator_HoldOut : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float Timer => ref Projectile.ai[0];
        private ref float Level => ref Projectile.ai[1];
        public override string Texture => "Redemption/Items/Weapons/PostML/Ritualist/OpenFacedDefibrillator_Hands";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjThunder[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 22;
            Projectile.height = 22;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.hide = true;
        }
        private int maxTime;
        public override void OnSpawn(IEntitySource source)
        {
            maxTime = (int)(Owner.HeldItem.useTime / Owner.GetWeaponAttackSpeed(Owner.HeldItem));

            Owner.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.1f);
            Level = Owner.GetModPlayer<RitualistPlayer>().SpiritLevel;

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Projectile.velocity = new Vector2(Owner.direction, 0);
            Projectile.Center = playerCenter + Projectile.velocity * 10;
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.spriteDirection = Owner.direction;
        }
        public override void AI()
        {
            if (!Owner.active || Owner.dead)
                Projectile.Kill();

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Projectile.velocity = new Vector2(Owner.direction, 0);
            Projectile.Center = playerCenter + Projectile.velocity * 10;
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.spriteDirection = Owner.direction;
            Projectile.timeLeft = 2;

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Owner.direction = Main.MouseWorld.X > playerCenter.X ? 1 : -1;
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.ThreeQuarters, Projectile.velocity.ToRotation() - 1.57f);
            Owner.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, Projectile.velocity.ToRotation() - 1.57f);

            float windUp = Level <= 4 ? maxTime * 6 : maxTime * 3;
            if (Timer == windUp)
            {
                CombatText.NewText(Owner.getRect(), Color.LightCyan, "CLEAR!", true);

                Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<OpenFacedDefibrillator_Spark>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, Level);
                if (Level >= 3)
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<OpenFacedDefibrillator_Spark>(), (int)(Projectile.damage * 1.5f), Projectile.knockBack, Projectile.owner, 1, Level);
            }
            else if (Timer * 3 % windUp == 0)
            {
                float num = 1 + Timer * 3 / windUp;
                CombatText.NewText(Owner.getRect(), Color.LightCyan, num.ToString(), true, true);
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.SparkStrike.WithVolumeScale(.5f), Owner.position);

                Projectile.frame = 1;
                Projectile.frameCounter = 0;

                Vector2 pos = Vector2.Lerp(playerCenter, Projectile.Center, 0.5f);
                ParticleSystem.NewParticle(pos, Projectile.velocity * 15, new ElectricSparkParticle(8, 12, 0.4f), Color.LightCyan, 1);
                ParticleSystem.NewParticle(pos, Projectile.velocity * 15, new ElectricSparkParticle(8, 12, 0.4f), Color.LightCyan, 1);
            }
            if (Projectile.frameCounter++ == 10)
            {
                Projectile.frame = 0;
                Vector2 pos = Vector2.Lerp(playerCenter, Projectile.Center, 0.5f);
                ParticleSystem.NewParticle(pos, Projectile.velocity * 15, new ElectricSparkParticle(8, 12, 0.4f), Color.LightCyan, 1);
                ParticleSystem.NewParticle(pos, Projectile.velocity * 15, new ElectricSparkParticle(8, 12, 0.4f), Color.LightCyan, 1);
            }
            if (Projectile.frame == 1)
            {
                Lighting.AddLight(Projectile.Center, .6f, .6f, .9f);
            }
            if (Timer++ > windUp + maxTime / 2)
            {
                Projectile.Kill();
            }
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            overPlayers.Add(index);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            SpriteEffects spriteEffects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipVertically;
            Rectangle rect = texture.Frame(1, 2, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() * 0.5f;
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, rect, lightColor, Projectile.rotation, drawOrigin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
}
