using Microsoft.Xna.Framework.Graphics;
using Redemption.Buffs.Debuffs;
using Redemption.Globals.NPCs;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;

namespace Redemption.NPCs.Bosses.Fool
{
    public partial class FoolBoss
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 22;
            NPCID.Sets.UsesNewTargetting[Type] = true;
            NPCSets.UsesGuardPoints[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);

            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffType<TimeFrozenDebuff>()] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Velocity = 1 };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.Dylith")),
            });
        }

        #region Texture
        private static Asset<Texture2D> Charge;
        private static Asset<Texture2D> DualSlash1;
        private static Asset<Texture2D> DualSlash2;
        private static Asset<Texture2D> ShovelSlash1;
        private static Asset<Texture2D> ShovelSlash2;
        private static Asset<Texture2D> SidewaysSlash;
        private static Asset<Texture2D> MiscFrames;
        private static Asset<Texture2D> Corkscrew;
        private static Asset<Texture2D> SprintWindup;
        private static Asset<Texture2D> SprintSlash;
        private static Asset<Texture2D> Parry;
        private static Asset<Texture2D> P2Intro;
        private static Asset<Texture2D> P2;

        // Javelin
        private static Asset<Texture2D> JavelinPrepare;
        private static Asset<Texture2D> JavelinIdle;
        private static Asset<Texture2D> JavelinSlamJump;
        private static Asset<Texture2D> JavelinSlamJumpToFall;
        private static Asset<Texture2D> JavelinSlamFall;
        private static Asset<Texture2D> JavelinSlamGrounded;
        private static Asset<Texture2D> Backflip;

        // Spells
        private static Asset<Texture2D> DownSpell;
        private static Asset<Texture2D> SideSpell;
        private static Asset<Texture2D> UpSpell;
        private static Asset<Texture2D> DownSpell_Glow;
        private static Asset<Texture2D> SideSpell_Glow;
        private static Asset<Texture2D> UpSpell_Glow;

        // Slash Effects
        private static Asset<Texture2D> SlashEffect_Charge;
        private static Asset<Texture2D> SlashEffect_Down;
        private static Asset<Texture2D> SlashEffect_Shovel;
        private static Asset<Texture2D> SlashEffect_Side;
        private static Asset<Texture2D> SlashEffect_Sprint;

        public override void Load()
        {
            if (Main.dedServ)
                return;
            Charge = Request<Texture2D>(Texture + "_Charge");
            DualSlash1 = Request<Texture2D>(Texture + "_DualSlash1");
            DualSlash2 = Request<Texture2D>(Texture + "_DualSlash2");
            ShovelSlash1 = Request<Texture2D>(Texture + "_ShovelSlash1");
            ShovelSlash2 = Request<Texture2D>(Texture + "_ShovelSlash2");
            SidewaysSlash = Request<Texture2D>(Texture + "_SidewaysSlash");
            MiscFrames = Request<Texture2D>(Texture + "_MiscFrames");
            Corkscrew = Request<Texture2D>(Texture + "_Corkscrew");
            SprintWindup = Request<Texture2D>(Texture + "_Sprint_WindUp");
            SprintSlash = Request<Texture2D>(Texture + "_Sprint_Slash");
            Parry = Request<Texture2D>(Texture + "_Parry");
            P2Intro = Request<Texture2D>("Redemption/NPCs/Bosses/Fool/P2/FoolBoss_P2_Intro");
            P2 = Request<Texture2D>("Redemption/NPCs/Bosses/Fool/P2/FoolBoss_P2");

            JavelinPrepare = Request<Texture2D>(Texture + "_Javelin_Prepare");
            JavelinIdle = Request<Texture2D>(Texture + "_Javelin_Idle");
            JavelinSlamJump = Request<Texture2D>(Texture + "_Javelin_Slam_Jump");
            JavelinSlamJumpToFall = Request<Texture2D>(Texture + "_Javelin_Slam_JumpToFall");
            JavelinSlamFall = Request<Texture2D>(Texture + "_Javelin_Slam_Fall");
            JavelinSlamGrounded = Request<Texture2D>(Texture + "_Javelin_Slam_Grounded");
            Backflip = Request<Texture2D>(Texture + "_Javelin_Slam_Backflip");

            DownSpell = Request<Texture2D>(Texture + "_DownSpell");
            SideSpell = Request<Texture2D>(Texture + "_SideSpell");
            UpSpell = Request<Texture2D>(Texture + "_UpSpell");
            DownSpell_Glow = Request<Texture2D>(Texture + "_DownSpell_Glow");
            SideSpell_Glow = Request<Texture2D>(Texture + "_SideSpell_Glow");
            UpSpell_Glow = Request<Texture2D>(Texture + "_UpSpell_Glow");

            SlashEffect_Charge = Request<Texture2D>(Texture + "_SlashEffect_Charge");
            SlashEffect_Down = Request<Texture2D>(Texture + "_SlashEffect_Down");
            SlashEffect_Shovel = Request<Texture2D>(Texture + "_SlashEffect_Shovel");
            SlashEffect_Side = Request<Texture2D>(Texture + "_SlashEffect_Side");
            SlashEffect_Sprint = Request<Texture2D>(Texture + "_SlashEffect_Sprint");
        }
        public override void Unload()
        {
            Charge = null;
            DualSlash1 = null;
            DualSlash2 = null;
            ShovelSlash1 = null;
            ShovelSlash2 = null;
            SidewaysSlash = null;
            MiscFrames = null;
            Corkscrew = null;
            SprintWindup = null;
            SprintSlash = null;
            Parry = null;
            P2Intro = null;
            P2 = null;

            JavelinPrepare = null;
            JavelinIdle = null;
            JavelinSlamJump = null;
            JavelinSlamJumpToFall = null;
            JavelinSlamFall = null;
            JavelinSlamGrounded = null;
            Backflip = null;

            DownSpell = null;
            SideSpell = null;
            UpSpell = null;
            DownSpell_Glow = null;
            SideSpell_Glow = null;
            UpSpell_Glow = null;

            SlashEffect_Charge = null;
            SlashEffect_Down = null;
            SlashEffect_Shovel = null;
            SlashEffect_Side = null;
            SlashEffect_Sprint = null;
        }
        #endregion
    }
}