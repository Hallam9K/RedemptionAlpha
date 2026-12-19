using Redemption.Globals;
using Terraria;
using Terraria.ModLoader;
namespace Redemption.Biomes
{
    public class TemplarDemonInvasionScene : ModSceneEffect
    {
        public override SceneEffectPriority Priority => SceneEffectPriority.Event;
        public override int Music => MusicLoader.GetMusicSlot(Mod, "Sounds/Music/HikariteAmbush");
        public override bool IsSceneEffectActive(Player player)
        {
            return player.ZoneUnderworldHeight && (RedeQuest.BastionRaidEvent || RedeQuest.BastionDefendEvent) && RedeQuest.nozaVar < 9;
        }
    }
}