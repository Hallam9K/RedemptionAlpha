using Redemption.Base;
using Redemption.Items.Usable.Summons;
using Redemption.NPCs.Bosses.Neb;
using Redemption.NPCs.Bosses.Neb.Clone;
using Redemption.WorldGeneration;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using static Terraria.ModLoader.BackupIO;

namespace Redemption.Globals
{
    public class ShrineArea : ModSystem
    {
        public static int locketTimer;
        public override void PreUpdateWorld()
        {
            bool active = Main.LocalPlayer.ZoneOverworldHeight && Main.LocalPlayer.DistanceSQ((RedeGen.JoShrinePoint.ToVector2() + new Vector2(20.5f, 10)) * 16) < 300 * 300;
            if (!active || Main.LocalPlayer.dead || Main.netMode == NetmodeID.MultiplayerClient)
            {
                locketTimer--;
                locketTimer = (int)MathHelper.Max(locketTimer, 0);
                return;
            }

            if (!Main.dayTime && BasePlayer.HasAccessory(Main.LocalPlayer, ItemType<CosmicLocket>(), true, true) && !RedeHelper.BossActive() && !NPC.AnyNPCs(NPCType<Neb_Start>()))
            {
                ScreenPlayer.CutsceneLock(Main.LocalPlayer, (RedeGen.JoShrinePoint.ToVector2() + new Vector2(20.5f, 10)) * 16, ScreenPlayer.CutscenePriority.None);

                if (locketTimer++ >= 600)
                {
                    int type = NPCType<Neb_Start>();
                    if (RedeBossDowned.nebDeath < 7)
                    {
                        if (Main.netMode != NetmodeID.MultiplayerClient)
                            NPC.NewNPC(new EntitySource_BossSpawn(Main.LocalPlayer), (int)Main.LocalPlayer.position.X + 200, (int)Main.LocalPlayer.position.Y - 200, type);
                        else
                            NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: Main.LocalPlayer.whoAmI, number2: type);
                    }
                    else
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Teleport1, Main.LocalPlayer.position);

                        Main.NewText("Nebuleus is nowhere to be found...", Color.MediumPurple.R, Color.MediumPurple.G, Color.MediumPurple.B);
                        type = NPCType<Nebuleus_Clone>();

                        if (Main.netMode != NetmodeID.MultiplayerClient)
                            NPC.NewNPC(new EntitySource_BossSpawn(Main.LocalPlayer), (int)Main.LocalPlayer.position.X + 200, (int)Main.LocalPlayer.position.Y - 200, type);
                        else
                            NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: Main.LocalPlayer.whoAmI, number2: type);
                    }
                    locketTimer = 0;
                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.WorldData);
                }
            }
        }
    }
}