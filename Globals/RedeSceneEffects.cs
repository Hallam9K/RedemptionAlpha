using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs;
using Redemption.Globals.Players;
using Redemption.NPCs.Bosses.ADD;
using Redemption.NPCs.Bosses.Neb;
using Redemption.NPCs.Bosses.Neb.Clone;
using Redemption.NPCs.Bosses.Neb.Phase2;
using Redemption.NPCs.Bosses.Obliterator;
using Redemption.NPCs.Bosses.OmegaSlayer;
using Redemption.NPCs.Bosses.OmegaSlayer.HK;
using Redemption.NPCs.Bosses.Thorn;
using Redemption.NPCs.Bosses.Warden;
using Redemption.NPCs.Friendly;
using Redemption.NPCs.Friendly.Ragnos;
using Redemption.NPCs.Soulless;
using Redemption.WorldGeneration.Soulless;
using ReLogic.Content;
using SubworldLibrary;
using Terraria;
using Terraria.Graphics.Effects;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Globals
{
    public class SilenceEffect : ModSceneEffect
    {
        public override int Music => MusicLoader.GetMusicSlot("Redemption/Sounds/Music/silence");
        public override SceneEffectPriority Priority => SceneEffectPriority.BossHigh;
        public override bool IsSceneEffectActive(Player player)
        {
            return RedeSystem.Silence;
        }
    }
    public class StalkerEffect : ModSceneEffect
    {
        private static int MusicChoice()
        {
            if (SoullessArea.soullessInts[2] is 1 && Main.LocalPlayer.RedemptionSubworld().inShadowForest && NPC.AnyNPCs(NPCType<ShadowBlob_Player>()))
                return MusicLoader.GetMusicSlot("Redemption/Sounds/Music/ShadowForestChase");

            return SoullessArea.soullessInts[2] is 1 ? MusicLoader.GetMusicSlot("Redemption/Sounds/Music/Stalker2") : MusicLoader.GetMusicSlot("Redemption/Sounds/Music/Stalker1");
        }

        public override int Music => MusicChoice();
        public override SceneEffectPriority Priority => SceneEffectPriority.BossHigh;
        public override bool IsSceneEffectActive(Player player)
        {
            return player.RedemptionSubworld().stalkerSilence;
        }
    }
    public class SkeletonInvasionMusic : ModSceneEffect
    {
        public override int Music => MusicLoader.GetMusicSlot("Redemption/Sounds/Music/Raveyard");
        public override SceneEffectPriority Priority => SceneEffectPriority.Event;
        public override bool IsSceneEffectActive(Player player)
        {
            return RedeWorld.SkeletonInvasion && player.ZoneOverworldHeight;
        }
    }
    /*public class KeepGauntletMusic : ModSceneEffect
    {
        public override int Music => MusicLoader.GetMusicSlot("Redemption/Sounds/Music/BossRK");
        public override SceneEffectPriority Priority => SceneEffectPriority.Event;
        public override bool IsSceneEffectActive(Player player)
        {
            return KingdomArea.gauntletID > 0;
        }
    }*/
    public class RagnosBattleMusic : ModSceneEffect
    {
        public override int Music => MusicLoader.GetMusicSlot("Redemption/Sounds/Music/RagnosBattle");
        public override SceneEffectPriority Priority => SceneEffectPriority.BossHigh;
        public override bool IsSceneEffectActive(Player player)
        {
            return NPC.AnyNPCs(NPCType<Ragnos_DHN>()) && (NPC.AnyNPCs(NPCID.Golem) || NPC.AnyNPCs(NPCID.QueenSlimeBoss));
        }
    }
    public class ChaliceIntroMusic : ModSceneEffect
    {
        public override int Music => MusicLoader.GetMusicSlot("Redemption/Sounds/Music/HallofHeroes");
        public override SceneEffectPriority Priority => SceneEffectPriority.Event;
        public override bool IsSceneEffectActive(Player player)
        {
            return NPC.AnyNPCs(NPCType<Chalice_Intro>()) || NPC.AnyNPCs(NPCType<Chalice_GG>());
        }
    }
    public class HoHMusic : ModSceneEffect
    {
        public override int Music => MusicLoader.GetMusicSlot("Redemption/Sounds/Music/HallofHeroes");
        public override SceneEffectPriority Priority => SceneEffectPriority.Event;
        public override bool IsSceneEffectActive(Player player)
        {
            return player.HasBuff<HKStatueBuff>();
        }
    }
    public class NukeMusic : ModSceneEffect
    {
        public override int Music => MusicLoader.GetMusicSlot("Redemption/Sounds/Music/Warhead");
        public override SceneEffectPriority Priority => SceneEffectPriority.BossHigh;
        public override bool IsSceneEffectActive(Player player)
        {
            return RedeWorld.nukeCountdownActive;
        }
    }
    public class Rad1Music : ModSceneEffect
    {
        public override int Music => MusicLoader.GetMusicSlot("Redemption/Sounds/Music/Rad1");
        public override SceneEffectPriority Priority => SceneEffectPriority.BossHigh;
        public override bool IsSceneEffectActive(Player player)
        {
            return player.RedemptionRad().radiationLevel is >= 2f and < 3f;
        }
    }
    public class Rad2Music : ModSceneEffect
    {
        public override int Music => MusicLoader.GetMusicSlot("Redemption/Sounds/Music/Rad2");
        public override SceneEffectPriority Priority => SceneEffectPriority.BossHigh;
        public override bool IsSceneEffectActive(Player player)
        {
            return player.RedemptionRad().radiationLevel >= 3f;
        }
    }
    public class DancingSkeletonEffect : ModSceneEffect
    {
        public override int Music => MusicLoader.GetMusicSlot("Redemption/Sounds/Music/Island");
        public override SceneEffectPriority Priority => SceneEffectPriority.BossHigh;
        public override void SpecialVisuals(Player player, bool isActive)
        {
            if (isActive)
            {
                Filters.Scene["MoR:FogOverlay"]?.GetShader().UseOpacity(1.2f).UseIntensity(1f)
                    .UseColor(Color.Black).UseImage(Request<Texture2D>("Redemption/Effects/VignetteImage").Value);
                player.ManageSpecialBiomeVisuals("MoR:FogOverlay", isActive);
            }
            player.ManageSpecialBiomeVisuals("MoR:IslandEffect", isActive);
        }
        public override bool IsSceneEffectActive(Player player)
        {
            return player.GetModPlayer<BuffPlayer>().island;
        }
    }
    public class SpiritRealmMusic : ModSceneEffect
    {
        public override int Music => MusicLoader.GetMusicSlot("Redemption/Sounds/Music/SpiritRealm");
        public override SceneEffectPriority Priority => SceneEffectPriority.Event;
        public override bool IsSceneEffectActive(Player player)
        {
            return player.RedemptionAbility().SpiritwalkerActive && !player.RedemptionAbility().SpiritwalkerWeak;
        }
    }
    public class OctaviaMusic : ModSceneEffect
    {
        public override int Music => MusicLoader.GetMusicSlot("Redemption/Sounds/Music/Octavia");
        public override SceneEffectPriority Priority => SceneEffectPriority.Event;
        public override bool IsSceneEffectActive(Player player)
        {
            return player.InModBiome<SoullessBiome>() && SubworldSystem.IsActive<SoullessSub>() && player.Hitbox.Intersects(SoullessArea.octaviaArea);
        }
    }
    public class Octavia2Music : ModSceneEffect
    {
        public override int Music => MusicLoader.GetMusicSlot("Redemption/Sounds/Music/Octavia2");
        public override SceneEffectPriority Priority => SceneEffectPriority.Event;
        public override bool IsSceneEffectActive(Player player)
        {
            return NPC.AnyNPCs(NPCType<Warden_Saved>());
        }
    }
    public class NebSkyScene : ModSceneEffect
    {
        public override SceneEffectPriority Priority => SceneEffectPriority.BossHigh;
        public override void SpecialVisuals(Player player, bool isActive)
        {
            player.ManageSpecialBiomeVisuals("MoR:NebP1", isActive);
            if (isActive)
                SkyManager.Instance.Activate("MoR:NebP1");
            else
                SkyManager.Instance.Deactivate("MoR:NebP1");
        }
        public override bool IsSceneEffectActive(Player player)
        {
            return NPC.AnyNPCs(NPCType<Nebuleus>()) || NPC.AnyNPCs(NPCType<Nebuleus_Clone>());
        }
    }
    public class OOSkyScene : ModSceneEffect
    {
        public override SceneEffectPriority Priority => SceneEffectPriority.BossHigh;
        public override void SpecialVisuals(Player player, bool isActive)
        {
            player.ManageSpecialBiomeVisuals("MoR:OOSky", isActive);
            if (isActive)
                SkyManager.Instance.Activate("MoR:OOSky");
            else
                SkyManager.Instance.Deactivate("MoR:OOSky");
        }

        public override bool IsSceneEffectActive(Player player) => NPC.AnyNPCs(NPCType<OO>()) && Redemption.grooveTimer >= 824;
    }

    public class OSSkyScene : ModSceneEffect
    {
        public override SceneEffectPriority Priority => SceneEffectPriority.BossHigh;

        public override void SpecialVisuals(Player player, bool isActive)
        {
            player.ManageSpecialBiomeVisuals("MoR:OSSky", isActive);
            if (isActive && !SkyManager.Instance["MoR:OSSky"].IsActive())
                SkyManager.Instance.Activate("MoR:OSSky");
            else if (!isActive && SkyManager.Instance["MoR:OSSky"].IsActive())
                SkyManager.Instance.Deactivate("MoR:OSSky");
        }

        public override bool IsSceneEffectActive(Player player) => NPC.AnyNPCs(NPCType<OS>());
    }
    public class NebSky2Scene : ModSceneEffect
    {
        public override SceneEffectPriority Priority => SceneEffectPriority.BossHigh;
        public override void SpecialVisuals(Player player, bool isActive)
        {
            player.ManageSpecialBiomeVisuals("MoR:NebP2", isActive);
            if (isActive)
                SkyManager.Instance.Activate("MoR:NebP2");
            else
                SkyManager.Instance.Deactivate("MoR:NebP2");
        }
        public override bool IsSceneEffectActive(Player player)
        {
            return NPC.AnyNPCs(NPCType<Nebuleus2>()) || NPC.AnyNPCs(NPCType<Nebuleus2_Clone>());
        }
    }
    public class UkkoSkyScene : ModSceneEffect
    {
        public override SceneEffectPriority Priority => SceneEffectPriority.BossHigh;
        public override void SpecialVisuals(Player player, bool isActive)
        {
            player.ManageSpecialBiomeVisuals("MoR:Ukko", isActive);
            if (isActive)
                SkyManager.Instance.Activate("MoR:Ukko");
            else
                SkyManager.Instance.Deactivate("MoR:Ukko");
        }
        public override bool IsSceneEffectActive(Player player)
        {
            return NPC.AnyNPCs(NPCType<Ukko>());
        }
    }
    public class ThornScene : ModSceneEffect
    {
        public override SceneEffectPriority Priority => SceneEffectPriority.BossHigh;
        public override void SpecialVisuals(Terraria.Player player, bool isActive)
        {
            player.ManageSpecialBiomeVisuals("MoR:ThornSky", isActive);
            if (isActive)
                Main.GraveyardVisualIntensity = .5f;
        }
        public override bool IsSceneEffectActive(Player player)
        {
            int thorn = NPC.FindFirstNPC(NPCType<Thorn>());
            return thorn > -1 && Main.npc[thorn].ModNPC is Thorn thornNPC && thornNPC.PhaseTwo;
        }
    }
}