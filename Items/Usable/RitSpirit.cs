using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Particles;
using Redemption.Projectiles.Ritualist;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class RitSpirit : ModItem
    {
        protected bool shadeSpirit;
        public override void SetStaticDefaults()
        {
            ItemID.Sets.IgnoresEncumberingStone[Type] = true;
            ItemID.Sets.ItemNoGravity[Item.type] = true;
            ItemID.Sets.IsAPickup[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 10;
            Item.height = 10;
            Item.maxStack = 1;
            Item.rare = ItemRarityID.White;
        }
        public override bool OnPickup(Player player)
        {
            SoundEngine.PlaySound(SoundID.Grab.WithVolumeScale(.3f), player.position);

            player.GetModPlayer<RitualistPlayer>().SpiritGauge += 100 * Item.scale;
            float particleScale = MathF.Pow(Item.scale, 0.25f);

            for (int i = 0; i < 4; i++)
            {
                if (!shadeSpirit)
                    RedeParticleManager.CreateSpiritParticle(RedeHelper.RandAreaInEntity(Item), RedeHelper.SpreadUp(1), 0.2f + (particleScale / 6), Main.rand.Next(20, 30));
                else
                    RedeParticleManager.CreateSoullessParticle(RedeHelper.RandAreaInEntity(Item), RedeHelper.Spread(2), 0.2f + (particleScale / 6));
            }

            if (player.GetModPlayer<RitualistPlayer>().spiritualRemedy)
                player.Heal(1);

            return false;
        }
        public int rangeBonus;
        public int grabSpeed;
        public override void GrabRange(Player player, ref int grabRange)
        {
            grabRange += 125;
            grabSpeed = 10;
            if (player.GetModPlayer<RitualistPlayer>().shadowflameTalisman)
            {
                grabRange += 50;
                grabSpeed += 5;
            }
            if (player.GetModPlayer<RitualistPlayer>().thermalBattery)
            {
                grabRange += 75;
                grabSpeed += 5;
            }
            if (player.GetModPlayer<RitualistPlayer>().soulStealer)
            {
                grabRange += 50;
                grabSpeed += 5;
            }
            if (player.GetModPlayer<RitualistPlayer>().transcendentBinds)
            {
                grabRange += 100;
                grabSpeed += 5;
            }
            if (player.GetModPlayer<RitualistPlayer>().wanderingSoulBonus)
            {
                grabRange += 100;
                grabSpeed += 5;
            }
            if (player.GetModPlayer<RitualistPlayer>().blackholeEffect)
            {
                grabRange += 300;
                grabSpeed += 15;
            }
            rangeBonus += grabRange;
        }
        public override bool GrabStyle(Player player)
        {
            Rectangle hitbox = Item.Hitbox;
            if (new Rectangle((int)player.position.X - rangeBonus, (int)player.position.Y - rangeBonus, player.width + rangeBonus * 2, player.height + rangeBonus * 2).Intersects(hitbox))
            {
                Item.beingGrabbed = true;
                PullItem_Pickup(player, Item, grabSpeed * 2, 5);
            }
            else
                Item.beingGrabbed = false;
            return true;
        }
        private static void PullItem_Pickup(Player player, Item itemToPickUp, float speed, int acc)
        {
            Vector2 vector = new Vector2(itemToPickUp.position.X + (float)(itemToPickUp.width / 2), itemToPickUp.position.Y + (float)(itemToPickUp.height / 2));
            float num = player.Center.X - vector.X;
            float num2 = player.Center.Y - vector.Y;
            float num3 = (float)Math.Sqrt(num * num + num2 * num2);
            num3 = speed / num3;
            num *= num3;
            num2 *= num3;
            itemToPickUp.velocity.X = (itemToPickUp.velocity.X * (float)(acc - 1) + num) / (float)acc;
            itemToPickUp.velocity.Y = (itemToPickUp.velocity.Y * (float)(acc - 1) + num2) / (float)acc;
        }
        public override void PostUpdate()
        {
            if (Item.scale <= 0)
                Item.active = false;

            Lighting.AddLight(Item.Center, Color.GhostWhite.ToVector3() * 0.6f * Main.essScale);

            float particleScale = MathF.Pow(Item.scale, 0.25f);

            if (!shadeSpirit)
                RedeParticleManager.CreateSpiritParticle(RedeHelper.RandAreaInEntity(Item), RedeHelper.SpreadUp(1), particleScale, Main.rand.Next(20, 30), opacityScale: .2f);
            else
                RedeParticleManager.CreateSoullessParticle(RedeHelper.RandAreaInEntity(Item), Vector2.Zero, particleScale);

            if (Item.timeSinceItemSpawned >= 600)
            {
                for (int i = 0; i < 14; i++)
                {
                    if (!shadeSpirit)
                        RedeParticleManager.CreateSpiritParticle(RedeHelper.RandAreaInEntity(Item), RedeHelper.SpreadUp(1), particleScale, Main.rand.Next(20, 30));
                    else
                        RedeParticleManager.CreateSoullessParticle(RedeHelper.RandAreaInEntity(Item), RedeHelper.Spread(2), particleScale);
                }
                Item.active = false;
                NetMessage.SendData(MessageID.SyncItem, -1, -1, null, Item.whoAmI);
            }

            if (shadeSpirit)
            {
                if ((Main.rand.NextBool(300) || Main.LocalPlayer.GetModPlayer<RitualistPlayer>().shadeConverter) && Item.active)
                {
                    Projectile.NewProjectile(Item.GetSource_FromAI(), Item.Center, Vector2.UnitX.RotatedByRandom(3.14f) * 4, ProjectileType<AggressiveShadeSoul>(), 300, 5, Main.myPlayer, Item.scale);
                    for (int i = 0; i < 14; i++)
                        RedeParticleManager.CreateSoullessParticle(RedeHelper.RandAreaInEntity(Item), RedeHelper.Spread(3), particleScale);
                    Item.active = false;
                    NetMessage.SendData(MessageID.SyncItem, -1, -1, null, Item.whoAmI);
                }
            }
        }
        public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
        {
            return false;
        }
    }
}
