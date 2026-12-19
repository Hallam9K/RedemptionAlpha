using Redemption.Globals;
using Redemption.Items.Materials.PreHM;
using Redemption.NPCs.Space;
using Redemption.Rarities;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class SpaceMechRadar : ModItem
    {
        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(4, 4));
        }
        public override void SetDefaults()
        {
            Item.UseSound = SoundID.Zombie67;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTurn = true;
            Item.noUseGraphic = true;
            Item.useAnimation = 50;
            Item.useTime = 50;
            Item.consumable = false;
            Item.width = 32;
            Item.height = 28;
            Item.maxStack = 1;
            Item.value = Item.buyPrice(0, 10, 0, 0);
            Item.rare = RarityType<TurquoiseRarity>();
        }
        public override bool CanUseItem(Player player)
        {
            return player.mount.Type != MountType<SpaceMech_Mount>();
        }
        public override bool? UseItem(Player player)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return true;

            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (npc.type != NPCType<SpaceMech>() || npc.ai[0] == (int)SpaceMech.ActionState.Mounted)
                    continue;

                npc.position = player.Center - new Vector2(0, 30) - (npc.Size / 2);
                npc.netUpdate = true;
                return true;
            }

            int type = NPCType<SpaceMech>();
            NPC.NewNPC(player.GetSource_ItemUse(Item), (int)player.Center.X, (int)player.Center.Y + 30, type);
            return true;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddCondition(RedeConditions.InDeepSpace)
                .Register();
        }
    }
}