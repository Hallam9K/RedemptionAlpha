using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs;
using Redemption.Buffs.Debuffs;
using Redemption.Buffs.NPCBuffs;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Items.Materials.PostML;
using Redemption.Rarities;
using Redemption.Textures;
using Redemption.Tiles.Furniture.Shade;
using Redemption.WorldGeneration.Soulless;
using SubworldLibrary;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PostML
{
    public class CelestineDreamsong : ModItem
    {
        public override void SetStaticDefaults()
        {
            /* Tooltip.SetDefault("Increases vision within the Soulless Caverns" +
                "\nImmunity to the 'Soulless' debuff" +
                "\nAn aura of light surrounds you, damaging soulless enemies\n" +
                "'Those of us who hide a darkness see a different kind of light'"); */
            ItemID.Sets.DisableAutomaticPlaceableDrop[Type] = true;
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 42;
            Item.value = Item.sellPrice(0, 15, 50, 0);
            Item.accessory = true;
            Item.rare = RarityType<SoullessRarity>();
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.useAnimation = 15;
            Item.useTime = 10;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.consumable = true;
            Item.createTile = TileType<CelestineDreamsongTile>();
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<DreamsongBuff>());
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<ArtifactFragment5>())
                .AddIngredient(ItemType<VesselFragment>(), 4)
                .AddCondition(RedeConditions.RepairedByFallen)
                .DisableDecraft()
                .Register();
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            if (!SoullessArea.PlayerInForest(player))
            {
                if (player.InModBiome<SoullessBiome>())
                    Lighting.AddLight(player.Center, 1.1f, 1.1f, 1f);
                else
                    Lighting.AddLight(player.Center, .6f, .6f, .5f);
            }
            player.buffImmune[BuffType<BlackenedHeartDebuff>()] = true;
            player.AddBuff(BuffType<DreamsongBuff>(), 10);
            player.RedemptionPlayerBuff().dreamsongMusic = true;
            if (Math.Abs(player.velocity.X) + Math.Abs(player.velocity.Y) > 1f && !player.rocketFrame)
            {
                int index = Dust.NewDust(new Vector2(player.position.X - player.velocity.X * 2f, player.position.Y - 2f - player.velocity.Y * 2f), player.width, player.height, DustID.AncientLight);
                Main.dust[index].noGravity = true;
                Dust dust = Main.dust[index];
                dust.velocity.X -= player.velocity.X * 0.5f;
                dust.velocity.Y -= player.velocity.Y * 0.5f;
            }

            int radius = 300;
            if (SubworldSystem.IsActive<SoullessSub>() && SoullessArea.PlayerInForest(player))
                radius = 150;
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (npc.immortal || npc.dontTakeDamage || npc.friendly || player.DistanceSQ(npc.Center) > radius * radius)
                    continue;

                if (!NPCLists.Soulless.Contains(npc.type))
                    continue;

                npc.AddBuff(BuffType<DreamsongBuff>(), 10, false);
            }

            if (!hideVisual && player.ownedProjectileCounts[ProjectileType<DreamsongLight_Visual>()] == 0)
                Projectile.NewProjectile(player.GetSource_Accessory(Item), player.position, Vector2.Zero, ProjectileType<DreamsongLight_Visual>(), 0, 0, player.whoAmI);
        }
    }
}