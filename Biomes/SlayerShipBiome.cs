using Redemption.Globals;
using Terraria;
using Terraria.ModLoader;
namespace Redemption.Biomes
{
    public class SlayerShipBiome : ModBiome
    {
        public override int Music => RedeBossDowned.downedSlayer ? MusicLoader.GetMusicSlot(Mod, "Sounds/Music/SlayerShipMusic") : -1;

        public override string BestiaryIcon => base.BestiaryIcon;
        public override string BackgroundPath => base.BackgroundPath;
        public override Color? BackgroundColor => base.BackgroundColor;
        public override SceneEffectPriority Priority => SceneEffectPriority.BiomeHigh;

        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Slayer's Crashed Cruiser");
        }

        public override bool IsBiomeActive(Player player)
        {
            return GetInstance<RedeTileCount>().SlayerShipTileCount >= 75;
        }
    }
}