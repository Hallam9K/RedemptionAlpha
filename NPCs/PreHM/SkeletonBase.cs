using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.CrossMod;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.NPCs.Kingdom;
using ReLogic.Content;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.Utilities;

namespace Redemption.NPCs.PreHM
{
    public abstract class SkeletonBase : ModRedeNPC
    {
        public static Asset<Texture2D> head;
        public static Asset<Texture2D> SlashAni;
        public static Asset<Texture2D> SlashGlow;
        public static Asset<Texture2D> head2;
        public static Asset<Texture2D> NobleSlashAni;
        public static Asset<Texture2D> NobleSlashGlow;
        public override void Load()
        {
            if (Main.dedServ)
                return;
            head = Request<Texture2D>("Redemption/NPCs/PreHM/Skeleton_Heads");
            SlashAni = Request<Texture2D>("Redemption/NPCs/PreHM/SkeletonDuelist_Slashes");
            SlashGlow = Request<Texture2D>("Redemption/NPCs/PreHM/SkeletonDuelist_Slashes_Glow");
            head2 = Request<Texture2D>("Redemption/NPCs/PreHM/Skeleton_Heads2");
            NobleSlashAni = Request<Texture2D>("Redemption/NPCs/PreHM/SkeletonNoble_HalberdSlash");
            NobleSlashGlow = Request<Texture2D>("Redemption/NPCs/PreHM/SkeletonNoble_HalberdSlash_Glow");
        }
        public override void Unload()
        {
            head = null;
            SlashAni = null;
            SlashGlow = null;
            head2 = null;
            NobleSlashAni = null;
            NobleSlashGlow = null;
        }

        public enum PersonalityState
        {
            Normal, Aggressive, Calm, Greedy, Soulful
        }

        public bool HasEyes;
        public int HeadType;
        public int HeadX;
        public int HeadOffset;
        public int CoinsDropped;
        public SoundStyle AmbientSound = CustomSounds.SkeletonAmbient;
        public SoundStyle NoticeSound = CustomSounds.SkeletonNotice;

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(HasEyes);
            writer.Write(HeadType);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            HasEyes = reader.ReadBoolean();
            HeadType = reader.ReadInt32();
        }

        public ref float AITimer => ref NPC.ai[1];

        public ref float TimerRand => ref NPC.ai[2];

        public PersonalityState Personality
        {
            get => (PersonalityState)NPC.ai[3];
            set => NPC.ai[3] = (int)value;
        }

        public float[] doorVars = new float[3];

        public virtual void SetSafeStaticDefaults() { }
        public override void SetStaticDefaults()
        {
            NPCID.Sets.UsesNewTargetting[Type] = true;

            SpiritHelper.AddUndead(Type);

            SetSafeStaticDefaults();
        }

        public bool AttackerIsUndead()
        {
            if (NPC.HasNPCTarget && (NPCLists.Undead.Contains(Main.npc[NPC.TranslatedTargetIndex].type) || NPCLists.Skeleton.Contains(Main.npc[NPC.TranslatedTargetIndex].type)))
                return true;

            return false;
        }
        public virtual int SetHeadOffset(ref int frameHeight)
        {
            return (NPC.frame.Y / frameHeight) switch
            {
                1 => -2,
                2 => -2,
                3 => -2,
                4 => 2,
                5 => -2,
                9 => -2,
                14 => -2,
                _ => 0,
            };
        }
        public override void ModifyTypeName(ref string typeName)
        {
            if (Personality is PersonalityState.Soulful)
                typeName = Language.GetTextValue("Mods.Redemption.NPCs.EpidotrianSkeleton.SoulfulPrefix") + Lang.GetNPCNameValue(Type);
            else if (Personality is PersonalityState.Greedy)
                typeName = Language.GetTextValue("Mods.Redemption.NPCs.EpidotrianSkeleton.GreedyPrefix") + Lang.GetNPCNameValue(Type);
        }
        public override bool PreAI()
        {
            if (NPC.Redemption().spiritSummon)
                return true;

            if (Main.LocalPlayer.RedemptionPlayerBuff().skeletonFriendly)
                NPC.friendly = true;
            else
                NPC.friendly = false;

            if (NPC.type == NPCType<RaveyardSkeleton>() && Main.rand.NextBool(900))
            {
                switch (Main.rand.Next(4))
                {
                    case 0:
                        EmoteBubble.NewBubble(15, new WorldUIAnchor(NPC), 120);
                        break;
                    case 1:
                        EmoteBubble.NewBubble(136, new WorldUIAnchor(NPC), 120);
                        break;
                    case 2:
                        EmoteBubble.NewBubble(139, new WorldUIAnchor(NPC), 120);
                        break;
                    case 3:
                        EmoteBubble.NewBubble(17, new WorldUIAnchor(NPC), 120);
                        break;
                }
            }
            if (NPC.type == NPCType<BloodSkeleton>())
                return true;
            if (Main.rand.NextBool(2000) && NPC.alpha <= 10 && NPC.type != NPCType<DancingSkeleton>() && !NPC.HasValidTarget)
            {
                WeightedRandom<int> emoteID = new(Main.rand);
                switch (Personality)
                {
                    case PersonalityState.Aggressive:
                        emoteID.Add(87);
                        emoteID.Add(93);
                        emoteID.Add(138);
                        emoteID.Add(135);
                        break;
                    case PersonalityState.Calm:
                        emoteID.Add(10);
                        emoteID.Add(16);
                        break;
                    case PersonalityState.Greedy:
                        emoteID.Add(85);
                        break;
                }
                emoteID.Add(94, 0.5);
                emoteID.Add(134, 0.5);
                emoteID.Add(85, 0.3);
                emoteID.Add(90, 0.3);
                emoteID.Add(30, 0.4);
                emoteID.Add(124, 0.3);
                emoteID.Add(67, 0.4);
                emoteID.Add(69, 0.4);
                emoteID.Add(72, 0.4);
                EmoteBubble.NewBubble(emoteID, new WorldUIAnchor(NPC), 120);
            }
            return true;
        }
        public virtual void SetStats()
        {
            switch (HeadType)
            {
                case 3:
                    NPC.lifeMax = (int)(NPC.lifeMax * 0.9f);
                    NPC.life = (int)(NPC.life * 0.9f);
                    break;
                case 4:
                    NPC.lifeMax = (int)(NPC.lifeMax * 0.9f);
                    NPC.life = (int)(NPC.life * 0.9f);
                    break;
                case 5:
                    NPC.defense += 2;
                    break;
                case 6:
                    NPC.defense += 3;
                    break;
                case 7:
                    NPC.value = (int)(NPC.value * 1.25f);
                    break;
                case 12:
                    if (NPC.type == NPCType<SkeletonDuelist>())
                    {
                        NPC.defense += 8;
                        NPC.lifeMax += (int)(NPC.lifeMax * 2f);
                        NPC.life += (int)(NPC.life * 2f);
                        NPC.damage = (int)(NPC.damage * 1.25f);
                        BaseSpeedMultiplier = 1.6f;
                        NPC.value *= 10;
                        break;
                    }
                    NPC.defense += 4;
                    break;
                case 13:
                    NPC.defense += 4;
                    break;
            }
            int VisionIncrease = 0;
            if (!NPC.Redemption().spiritSummon)
            {
                switch (Personality)
                {
                    case PersonalityState.Calm:
                        NPC.lifeMax = (int)(NPC.lifeMax * 0.9f);
                        NPC.life = (int)(NPC.life * 0.9f);
                        NPC.damage = (int)(NPC.damage * 0.8f);
                        BaseSpeedMultiplier = 0.8f;
                        break;
                    case PersonalityState.Aggressive:
                        NPC.lifeMax = (int)(NPC.lifeMax * 1.05f);
                        NPC.life = (int)(NPC.life * 1.05f);
                        NPC.damage = (int)(NPC.damage * 1.05f);
                        NPC.value = (int)(NPC.value * 1.25f);
                        VisionIncrease = 100;
                        BaseSpeedMultiplier = 1.1f;
                        break;
                    case PersonalityState.Soulful:
                        NPC.lifeMax = (int)(NPC.lifeMax * 1.4f);
                        NPC.life = (int)(NPC.life * 1.4f);
                        NPC.defense = (int)(NPC.defense * 1.15f);
                        NPC.damage = (int)(NPC.damage * 1.25f);
                        NPC.value *= 2;
                        VisionIncrease = 300;
                        BaseSpeedMultiplier = 1.3f;
                        break;
                    case PersonalityState.Greedy:
                        NPC.lifeMax = (int)(NPC.lifeMax * 1.2f);
                        NPC.life = (int)(NPC.life * 1.2f);
                        NPC.defense = (int)(NPC.defense * 1.25f);
                        NPC.damage = (int)(NPC.damage * 0.6f);
                        NPC.value *= 4;
                        BaseSpeedMultiplier = 1.8f;
                        break;
                }
            }
            if (HasEyes)
            {
                NPC.lifeMax = (int)(NPC.lifeMax * 1.1f);
                NPC.life = (int)(NPC.life * 1.1f);
                NPC.defense = (int)(NPC.defense * 1.05f);
                NPC.damage = (int)(NPC.damage * 1.05f);
                NPC.value = (int)(NPC.value * 1.1f);
                NPC.Redemption().visionRange += VisionIncrease;
            }
            else
            {
                NPC.Redemption().visionRange -= 400 - VisionIncrease;
            }

            if (Personality is PersonalityState.Greedy)
            {
                AmbientSound = CustomSounds.GreedySkeletonAmbient;
                NoticeSound = CustomSounds.GreedySkeletonNotice;
            }
            else if (Personality is PersonalityState.Soulful)
            {
                AmbientSound = CustomSounds.SoulfulSkeletonAmbient;
                NoticeSound = CustomSounds.SoulfulSkeletonNotice;
            }

            NPC.defDefense = NPC.defense;
            NPC.defDamage = NPC.damage;
            NPC.netUpdate = true;
        }
    }
}