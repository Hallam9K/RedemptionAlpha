using Redemption.Globals;
using Redemption.NPCs.Templar.Eymen;
using Terraria;
using Terraria.ModLoader;
namespace Redemption.Biomes
{
    public class HikariteSkyScene : ModSceneEffect
    {
        public override SceneEffectPriority Priority => SceneEffectPriority.Event;
        public override void SpecialVisuals(Player player, bool isActive)
        {
            player.ManageSpecialBiomeVisuals("MoR:Hikarite", isActive);
        }
        public override bool IsSceneEffectActive(Player player)
        {
            return RedeWorld.HikariteSkyActive || Eymen.PhaseTwoVisuals;
        }
    }
}