using Redemption.Globals;
using SubworldLibrary;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace Redemption.Biomes
{
    public class BlazingBastionBiome : ModBiome
    {
        public override string BestiaryIcon => "Redemption/Textures/Bestiary/BlazingBastion";
        public override string BackgroundPath => base.BackgroundPath;
        public override Color? BackgroundColor => base.BackgroundColor;

        static int MusicChoice(Mod mod)
        {
            if (RedeBossDowned.downedEymen && RedeQuest.nozaVar == 9)
                return MusicLoader.GetMusicSlot(mod, "Sounds/Music/silence");

            if (RedeBossDowned.GoldenGateway && Main.LocalPlayer.Hitbox.Intersects(BastionArea.GetBastionRect()))
            {
                if (BastionArea.jukeboxCounter > 180)
                    return MusicLoader.GetMusicSlot(mod, "Sounds/Music/JukeboxMoment");
                return MusicLoader.GetMusicSlot(mod, "Sounds/Music/DevilsDen");
            }
            return MusicID.OtherworldlyUnderworld;
        }

        public override int Music => MusicChoice(Mod);
        public override SceneEffectPriority Priority => SceneEffectPriority.Environment;
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Blazing Bastion");
        }
        public override bool IsBiomeActive(Player player)
        {
            if (SubworldSystem.Current != null)
                return false;
            return player.ZoneUnderworldHeight && player.Hitbox.Intersects(BastionArea.GetExtendedBastionRect());
        }
    }
}