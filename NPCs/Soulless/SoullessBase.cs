using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.UI.ChatUI;
using Terraria;
using Terraria.ID;
using Terraria.Localization;

namespace Redemption.NPCs.Soulless
{
    public abstract class SoullessBase : ModRedeNPC
    {
        public enum MaskState
        {
            Normal, Angry, Happy
        }

        public bool HasEyes;
        public int HeadY;
        public int HeadX;
        public int HeadOffsetX;
        public int HeadOffsetY;

        public ref float AITimer => ref NPC.ai[1];
        public ref float TimerRand => ref NPC.ai[2];
        public MaskState MaskType
        {
            get => (MaskState)NPC.ai[3];
            set => NPC.ai[3] = (int)value;
        }

        public int VisionRange;
        public float[] doorVars = new float[3];

        public virtual void SetSafeStaticDefaults() { }
        public override void SetStaticDefaults()
        {
            NPCID.Sets.UsesNewTargetting[Type] = true;
            SetSafeStaticDefaults();
            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Inorganic);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffType<BlackenedHeartDebuff>()] = true;
            ElementID.NPCShadow[Type] = true;
        }
        private static Texture2D Bubble => !Main.dedServ ? Request<Texture2D>(Redemption.EMPTY_TEXTURE).Value : null;
        public override bool PreAI()
        {
            NPC.noTileCollide = false;

            if (NPC.ai[0] is 0 && NPC.type != NPCType<TwinfaceSoulless>() && Main.rand.NextBool(3000) && NPC.alpha <= 10)
            {
                bool trueSight = Main.LocalPlayer.RedemptionAbility().Truesight;
                string s = Main.rand.Next(10) switch
                {
                    1 => Language.GetTextValue("Mods.Redemption.Cutscene.Soulless.1"),
                    2 => Language.GetTextValue("Mods.Redemption.Cutscene.Soulless.2"),
                    3 => Language.GetTextValue("Mods.Redemption.Cutscene.Soulless.3"),
                    4 => Language.GetTextValue("Mods.Redemption.Cutscene.Soulless.4"),
                    5 => Language.GetTextValue("Mods.Redemption.Cutscene.Soulless.5" + (trueSight ? "B" : "")),
                    6 => Language.GetTextValue("Mods.Redemption.Cutscene.Soulless.6" + (trueSight ? "B" : "")),
                    7 => Language.GetTextValue("Mods.Redemption.Cutscene.Soulless.7" + (trueSight ? "B" : "")),
                    8 => Language.GetTextValue("Mods.Redemption.Cutscene.Soulless.8" + (trueSight ? "B" : "")),
                    9 => Language.GetTextValue("Mods.Redemption.Cutscene.Soulless.9" + (trueSight ? "B" : "")),
                    _ => Language.GetTextValue("Mods.Redemption.Cutscene.Soulless.0"),
                };
                if (HasEyes)
                {
                    s += Main.rand.Next(4) switch
                    {
                        1 => Language.GetTextValue("Mods.Redemption.Cutscene.Soulless.11"),
                        2 => Language.GetTextValue("Mods.Redemption.Cutscene.Soulless.12"),
                        3 => Language.GetTextValue("Mods.Redemption.Cutscene.Soulless.13"),
                        _ => Language.GetTextValue("Mods.Redemption.Cutscene.Soulless.10"),
                    };
                }
                Dialogue d = new(NPC, s + "...", Color.GhostWhite * .6f, Color.Black * 0f, SoundID.Item1 with { Volume = 0 }, .06f, 0.5f, 2f, true, bubble: Bubble);
                ChatUI.Display();
                ChatUI.Add(d);
                NPC.ai[1] = 0;
            }
            return true;
        }
        public bool AttackerIsSoulless()
        {
            if (NPC.HasNPCTarget && NPCLists.Soulless.Contains(Main.npc[NPC.TranslatedTargetIndex].type))
                return true;

            return false;
        }
        public virtual int SetHeadOffsetY(ref int frameHeight)
        {
            return 0;
        }
        public virtual int SetHeadOffsetX(ref int frameHeight)
        {
            return 0;
        }
        public virtual void SetStats()
        {
            int VisionIncrease = 0;
            switch (MaskType)
            {
                case MaskState.Happy:
                    NPC.lifeMax = (int)(NPC.lifeMax * 0.9f);
                    NPC.life = (int)(NPC.life * 0.9f);
                    NPC.damage = (int)(NPC.damage * 0.8f);
                    BaseSpeedMultiplier = 1.3f;
                    break;
                case MaskState.Angry:
                    NPC.lifeMax = (int)(NPC.lifeMax * 1.05f);
                    NPC.life = (int)(NPC.life * 1.05f);
                    NPC.damage = (int)(NPC.damage * 1.05f);
                    NPC.value = (int)(NPC.value * 1.25f);
                    VisionIncrease = 100;
                    BaseSpeedMultiplier = 1.1f;
                    break;
            }
            if (HasEyes)
            {
                NPC.lifeMax = (int)(NPC.lifeMax * 1.5f);
                NPC.life = (int)(NPC.life * 1.5f);
                NPC.defense = (int)(NPC.defense * 1.05f);
                NPC.damage = (int)(NPC.damage * 1.05f);
                NPC.value = (int)(NPC.value * 2f);
                NPC.Redemption().visionRange += VisionIncrease;
            }
            else
                NPC.Redemption().visionRange -= 400 - VisionIncrease;
        }
    }
}