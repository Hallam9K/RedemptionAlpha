using Redemption.Globals;
using Redemption.Projectiles.Misc;
using SubworldLibrary;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Usable.Summons
{
    public class SpookyPopper : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.SortingPriorityBossSpawns[Type] = 12;
        }

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 40;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = 50000;
            Item.rare = ItemRarityID.Green;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.noMelee = true;
            Item.consumable = true;
            Item.autoReuse = false;
            Item.UseSound = SoundID.ScaryScream.WithPitchOffset(.5f);
        }

        public override bool CanUseItem(Player player)
        {
            if (player.ZoneTowerNebula || player.ZoneTowerSolar || player.ZoneTowerStardust || player.ZoneTowerVortex || RedeWorld.spawnSkeletonInvasion || RedeWorld.SkeletonInvasion || Main.dayTime || Main.time >= Main.nightLength / 2f || SubworldSystem.AnyActive<Redemption>())
                return false;
            return true;
        }
        public override bool? UseItem(Player player)
        {
            if (RedeWorld.SkeletonInvasion)
                return false;

            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                if (Main.rand.NextBool())
                {
                    var type = Main.rand.Next(3) switch
                    {
                        1 => ProjectileType<ScarySoulless>(),
                        2 => ProjectileType<ScaryFool>(),
                        _ => ProjectileType<ScaryLuigi>(),
                    };
                    Projectile.NewProjectile(player.GetProjectileSource_Item(Item), player.Center - new Vector2(100, 400), Vector2.Zero, type, 0, 0, player.whoAmI);
                }

                RedeWorld.SkeletonInvasion = true;
                RedeWorld.SyncData();
            }

            for (int i = 0; i < 20; i++)
            {
                int dust = Dust.NewDust(player.position, player.width, player.height, DustID.Confetti_Blue, player.velocity.X, player.velocity.Y, Scale: 1f);
                Main.dust[dust].velocity.Y = -Main.rand.Next(5, 7);
                dust = Dust.NewDust(player.position, player.width, player.height, DustID.Confetti_Green, player.velocity.X, player.velocity.Y, Scale: 1f);
                Main.dust[dust].velocity.Y = -Main.rand.Next(6, 8);
                dust = Dust.NewDust(player.position, player.width, player.height, DustID.Confetti_Pink, player.velocity.X, player.velocity.Y, Scale: 1f);
                Main.dust[dust].velocity.Y = -Main.rand.Next(4, 6);
                dust = Dust.NewDust(player.position, player.width, player.height, DustID.Confetti_Yellow, player.velocity.X, player.velocity.Y, Scale: 1f);
                Main.dust[dust].velocity.Y = -Main.rand.Next(7, 9);
            }

            string status = Language.GetTextValue("Mods.Redemption.StatusMessage.Event.SkeletonParty2");
            if (Main.netMode == NetmodeID.Server)
                ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(status), new Color(175, 75, 255));
            else if (Main.netMode == NetmodeID.SinglePlayer)
                Main.NewText(Language.GetTextValue(status), new Color(175, 75, 255));
            return true;
        }
    }
}