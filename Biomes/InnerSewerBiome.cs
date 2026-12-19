using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using Redemption.NPCs.Templar;
using Redemption.Particles;
using Redemption.WorldGeneration;
using SubworldLibrary;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Biomes
{
    public class InnerSewerBiome : ModBiome
    {
        public override string BestiaryIcon => base.BestiaryIcon;
        public override string BackgroundPath => base.BackgroundPath;
        public override Color? BackgroundColor => base.BackgroundColor;
        public override SceneEffectPriority Priority => SceneEffectPriority.Environment;

        bool PlayMuralTrack() => RedeQuest.eymenVar == 14 || (Main.LocalPlayer.GetModPlayer<DemonMuralCutscene_Player>().Active && Main.LocalPlayer.GetModPlayer<DemonMuralCutscene_Player>().MusicPlay);

        public override int Music => PlayMuralTrack() ? MusicLoader.GetMusicSlot(Mod, "Sounds/Music/DemonMural") : MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence");
        public override void SetStaticDefaults()
        {
        }
        public override void OnInBiome(Player player)
        {
            player.AddBuff(BuffType<ScorchedWingsDebuff>(), 10);
        }
        public override void SpecialVisuals(Player player, bool isActive)
        {
            if (isActive)
            {
                player.ZoneUnderworldHeight = true;

                if (Main.rand.NextBool(10) && Main.netMode != NetmodeID.MultiplayerClient)
                    RedeParticleManager.CreateEmberParticle(player.position + RedeHelper.Spread(1100), RedeHelper.SpreadUp(2), Main.rand.NextFloat(.5f, 1.5f), Main.rand.Next(90, 181));
            }
        }
        public override bool IsBiomeActive(Player player)
        {
            return SubworldSystem.IsActive<InnerSewerSubworld>();
        }
    }
}