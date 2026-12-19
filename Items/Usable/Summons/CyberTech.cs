using Redemption.Items.Materials.HM;
using Redemption.NPCs.Bosses.KSIII;
using Redemption.NPCs.Bosses.KSIII.Friendly;
using Redemption.Tiles.Furniture.SlayerShip;
using Redemption.WorldGeneration.Soulless;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Usable.Summons
{
    public class CyberTech : ModItem
    {
        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(4, 4));
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.SortingPriorityBossSpawns[Type] = 13;
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 42;
            Item.maxStack = 1;
            Item.rare = ItemRarityID.LightPurple;
            Item.value = Item.sellPrice(0, 25, 0, 0);
            Item.useAnimation = 45;
            Item.useTime = 45;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.UseSound = SoundID.Item44;
            Item.noUseGraphic = true;
            Item.consumable = false;
        }

        public override bool CanUseItem(Player player)
        {
            return !SoullessSub.IsAnySoullessSubActive() && !NPC.AnyNPCs(NPCType<KS3>()) && !NPC.AnyNPCs(NPCType<KS3_Clone>()) && !NPC.AnyNPCs(NPCType<KS3_ScannerDrone>()) && !NPC.AnyNPCs(NPCType<KS3_Start>()) && !NPC.AnyNPCs(NPCType<KS3_Friendly>()) && NPC.MoonLordCountdown <= 0;
        }

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
            {
                int type = NPCType<KS3_Start>();

                if (Main.netMode != NetmodeID.MultiplayerClient)
                    NPC.NewNPC(new EntitySource_BossSpawn(player), (int)player.position.X + 200, (int)player.position.Y - 500, type);
                else
                    NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
            }
            return true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient<BustedCyberTech>()
            .AddIngredient<Cyberscrap>(8)
            .AddIngredient<Capacitor>(2)
            .AddTile<SlayerFabricatorTile>()
            .Register();
        }
    }
}