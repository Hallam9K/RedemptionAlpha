using Redemption.BaseExtension;
using Redemption.Globals;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class PrisonGateKey : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 14;
            Item.height = 26;
            Item.rare = ItemRarityID.Blue;
            Item.maxStack = Item.CommonMaxStack;
        }
        public override void UpdateInventory(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
            {
                Item.noGrabDelay = 100;
                player.RedemptionSubworld().prisonKeyCount++;
                Item.TurnToAir();
            }
        }
        public override void Update(ref float gravity, ref float maxFallSpeed)
        {
            int p = RedeHelper.GetNearestPlayer(Item.Center, true);
            if (p >= 0 && Main.player[p].whoAmI == Main.myPlayer)
            {
                SoundEngine.PlaySound(SoundID.Grab, Item.position);
                Item.noGrabDelay = 100;
                Main.player[p].RedemptionSubworld().prisonKeyCount++;
                Item.TurnToAir();
            }
        }
    }
    public class PrisonGateKey2 : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 32;
            Item.rare = ItemRarityID.Blue;
            Item.maxStack = Item.CommonMaxStack;
        }
        public override void UpdateInventory(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
            {
                Item.noGrabDelay = 100;
                player.RedemptionSubworld().prisonKeyCount2++;
                Item.TurnToAir();
            }
        }
        public override void Update(ref float gravity, ref float maxFallSpeed)
        {
            int p = RedeHelper.GetNearestPlayer(Item.Center, true);
            if (p >= 0 && Main.player[p].whoAmI == Main.myPlayer)
            {
                SoundEngine.PlaySound(SoundID.Grab, Item.position);
                Item.noGrabDelay = 100;
                Main.player[p].RedemptionSubworld().prisonKeyCount2++;
                Item.TurnToAir();

                if (Main.netMode == NetmodeID.MultiplayerClient)
                    return;
                if (SoullessArea.soullessInts[1] is 5)
                {
                    SoullessArea.soullessInts[1] = 6;
                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.WorldData);
                    return;
                }
                if (SoullessArea.soullessInts[1] > 1)
                    return;

                SoullessArea.soullessInts[1] = 2;

                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.WorldData);
            }
        }
        public override bool OnPickup(Player player)
        {
            if (player.whoAmI != Main.myPlayer || Main.netMode == NetmodeID.MultiplayerClient)
                return false;
            if (SoullessArea.soullessInts[1] is 5)
            {
                SoullessArea.soullessInts[1] = 6;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.WorldData);
                return true;
            }
            if (SoullessArea.soullessInts[1] > 1)
                return true;

            SoullessArea.soullessInts[1] = 2;

            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);
            return true;
        }
    }
}