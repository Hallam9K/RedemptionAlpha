using Redemption.Globals;
using Redemption.NPCs.Bastion;
using Redemption.NPCs.Templar.Eymen;
using Redemption.WorldGeneration;
using SubworldLibrary;
using Terraria;
using Terraria.ModLoader;
namespace Redemption.Biomes
{
    public class TemplarCampBiome : ModBiome
    {
        public override string BestiaryIcon => "Redemption/Textures/Bestiary/TemplarCamp";
        public override string BackgroundPath => base.BackgroundPath;
        public override Color? BackgroundColor => base.BackgroundColor;

        private int MusicCondition()
        {
            if (RedeQuest.TemplarsLeft)
                return -1;

            if (RedeBossDowned.downedEymen)
                return MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence");

            if (RedeQuest.AfterSewers && Eymen_NPC.TalkID > 1)
            {
                int n = NPC.FindFirstNPC(NPCType<Eymen_NPC>());
                if (n >= 0 && Main.LocalPlayer.talkNPC == n)
                {
                    return MusicLoader.GetMusicSlot(Mod, "Sounds/Music/DemonMural");
                }
            }
            if (RedeQuest.templarsDistracted)
                return MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossForest1");
            return MusicLoader.GetMusicSlot(Mod, "Sounds/Music/TemplarCamp");
        }

        public override int Music => MusicCondition();
        public override SceneEffectPriority Priority => SceneEffectPriority.Environment;
        public override bool IsBiomeActive(Player player)
        {
            if (SubworldSystem.Current != null || !RedeBossDowned.GoldenGateway)
                return false;
            return player.ZoneOverworldHeight && player.Center.X > (RedeGen.TemplarPoint.X - 250) * 16 && player.Center.X < (RedeGen.TemplarPoint.X + 250) * 16;
        }
        public override void OnInBiome(Player player)
        {
            if (RedeQuest.templarsDistracted)
            {
                bool b = false;
                foreach (NPC npc in Main.ActiveNPCs)
                {
                    if (npc.type == NPCType<BalvathBouncer>() && npc.ai[0] >= (int)BalvathBouncer.ActionState.Quest && npc.ai[0] <= (int)BalvathBouncer.ActionState.Recall)
                    {
                        b = true;
                        break;
                    }
                }
                if (!b)
                {
                    RedeQuest.templarsDistracted = false;
                    RedeQuest.SyncData();
                }
            }
        }
    }
}