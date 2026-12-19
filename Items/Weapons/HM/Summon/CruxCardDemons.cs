using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Items.Weapons.PreHM.Summon;
using Redemption.NPCs.Friendly.SpiritSummons;
using Terraria;
using Terraria.ID;

namespace Redemption.Items.Weapons.HM.Summon
{
    public class CruxCardDemons : BaseCruxCard
    {
        public override void SetStaticDefaults()
        {
            ElementID.ItemFire[Type] = true;
            ElementID.ItemShadow[Type] = true;
        }
        public override void SafeSetDefaults()
        {
            Infernal = true;
            SpiritTypes = new int[2] { NPCType<Demon_SS>(), NPCType<RedDevil_SS>() };
            SoulCost = 20;
            //MoveCost = 3;
            SpiritHealth = new int[2] { 240, 1200 };
            SpiritDefense = new int[2] { 8, 40 };
            SpiritDamage = new int[2] { 32, 50 };
            Item.knockBack = 5;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(0, 4, 33, 0);
        }
        public override void SpawnSpirits(Player player)
        {
            for (int i = 0; i < 4; i++)
            {
                int randX = Main.rand.Next(-100, 101);
                int randY = Main.rand.Next(10, 61);
                for (int k = 0; k < 16; k++)
                {
                    int dust = Dust.NewDust(player.Center + new Vector2(randX, -randY) - Vector2.One, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 2f);
                    Main.dust[dust].noGravity = true;
                    Color dustColor = new(255, 162, 17) { A = 0 };
                    Main.dust[dust].color = dustColor;
                }
                if (Main.netMode != NetmodeID.MultiplayerClient)
                    NewSpirit(player, (int)player.Center.X + randX, (int)player.Center.Y - randY, 0);
                else
                    NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: SpiritTypes[0]);
            }
            for (int k = 0; k < 16; k++)
            {
                int dust = Dust.NewDust(player.Center + new Vector2(10, -100) - Vector2.One, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 2f);
                Main.dust[dust].noGravity = true;
                Color dustColor = new(255, 162, 17) { A = 0 };
                Main.dust[dust].color = dustColor;
            }
            NewSpirit(player, (int)player.Center.X + 10, (int)player.Center.Y - 100, 1);
        }
    }
}