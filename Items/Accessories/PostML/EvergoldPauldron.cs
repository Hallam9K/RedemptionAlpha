using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Rarities;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PostML
{
    public class EvergoldPauldron : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 28;
            Item.value = Item.sellPrice(0, 10, 0, 0);
            Item.rare = RarityType<KingdomRarity>();
            Item.accessory = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<EvergoldPauldronPlayer>().Active = true;
            player.GetModPlayer<EvergoldPauldronPlayer>().HideVanity = hideVisual;
        }
    }
    public class EvergoldPauldronPlayer : ModPlayer
    {
        public bool HideVanity;
        public bool ForceVanity;
        public bool Active;

        public override void ResetEffects()
        {
            Active = HideVanity = ForceVanity = false;
        }
        public override void UpdateVisibleVanityAccessories()
        {
            for (int n = 13; n < 18 + Player.GetAmountOfExtraAccessorySlotsToShow(); n++)
            {
                Item item = Player.armor[n];
                if (item.type == ItemType<EvergoldPauldron>())
                {
                    HideVanity = false;
                    ForceVanity = true;
                }
            }
        }

        public override void ModifyHitByNPC(NPC npc, ref Player.HurtModifiers modifiers)
        {
            if (Active)
                modifiers.FinalDamage *= 0.8f;
        }
        public override void ModifyHitByProjectile(Projectile proj, ref Player.HurtModifiers modifiers)
        {
            if (Active && proj.Redemption().TechnicallyMelee)
                modifiers.FinalDamage *= 0.8f;
        }
        public override void ModifyHitNPCWithItem(Item item, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Active && Player.parryDamageBuff && item.CountsAsClass(DamageClass.Melee))
                modifiers.ScalingBonusDamage += 2.5f;
        }
        public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Active && Player.parryDamageBuff && proj.CountsAsClass(DamageClass.Melee))
                modifiers.ScalingBonusDamage += 2.5f;
        }
    }
    class EvergoldPauldronDraw : PlayerDrawLayer
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) => (drawInfo.drawPlayer.GetModPlayer<EvergoldPauldronPlayer>().Active || drawInfo.drawPlayer.GetModPlayer<EvergoldPauldronPlayer>().ForceVanity) && !drawInfo.drawPlayer.GetModPlayer<EvergoldPauldronPlayer>().HideVanity;
        public override Position GetDefaultPosition() => new AfterParent(PlayerDrawLayers.ArmOverItem);

        Asset<Texture2D> texture;
        public override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player drawPlayer = drawInfo.drawPlayer;
            if (drawPlayer.invis)
                return;
            texture ??= Request<Texture2D>("Redemption/Items/Accessories/PostML/EvergoldPauldron_Body");

            Vector2 pos = new Vector2((int)(drawInfo.Position.X - Main.screenPosition.X - (drawPlayer.bodyFrame.Width / 2) + (drawPlayer.width / 2)), (int)(drawInfo.Position.Y - Main.screenPosition.Y + drawPlayer.height - drawPlayer.bodyFrame.Height + 2)) + drawPlayer.bodyPosition + drawInfo.rotationOrigin;
            Vector2 bobOff = Main.OffsetsPlayerHeadgear[drawPlayer.bodyFrame.Y / drawPlayer.bodyFrame.Height] * drawPlayer.gravDir;
            if (drawPlayer.gravDir == -1)
                bobOff.Y += 4;

            if (drawInfo.usesCompositeTorso)
            {
                DrawData drawData = new(texture.Value, pos + bobOff, drawInfo.compTorsoFrame, drawInfo.colorArmorBody, drawPlayer.bodyRotation, drawInfo.rotationOrigin, 1f, drawInfo.playerEffect)
                { shader = drawInfo.cBody };

                drawInfo.DrawDataCache.Add(drawData);
            }
            else
            {
                DrawData drawData = new(texture.Value, pos + bobOff, drawPlayer.bodyFrame, drawInfo.colorArmorBody, drawPlayer.bodyRotation, drawInfo.rotationOrigin, 1f, drawInfo.playerEffect, 0)
                { shader = drawInfo.cBody };

                drawInfo.DrawDataCache.Add(drawData);
            }
        }
    }
}