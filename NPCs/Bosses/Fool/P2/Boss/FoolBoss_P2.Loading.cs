using Microsoft.Xna.Framework.Graphics;
using Redemption.Buffs.Debuffs;
using Redemption.Globals.NPCs;
using ReLogic.Content;
using Terraria;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.Fool.P2
{
    public partial class FoolBoss_P2
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 20;
            NPCID.Sets.UsesNewTargetting[Type] = true;
            NPCSets.UsesGuardPoints[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);

            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffType<TimeFrozenDebuff>()] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffType<Stunned2Debuff>()] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffType<StunnedDebuff>()] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Hide = true
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        #region Texture
        private static Asset<Texture2D> P2_Intro;

        private static Asset<Texture2D> P2_ChargeSlash;
        private static Asset<Texture2D> P2_ChargeSlash_SFX;
        private static Asset<Texture2D> P2_DrillRush;
        private static Asset<Texture2D> P2_DrillRush_FX1;
        private static Asset<Texture2D> P2_DrillRush_FX2;
        private static Asset<Texture2D> P2_DrillRush_FX2_Back;
        private static Asset<Texture2D> P2_RapidStabs1;
        private static Asset<Texture2D> P2_RapidStabs2;
        private static Asset<Texture2D> P2_SlashEffect_RapidStabs;
        private static Asset<Texture2D> P2_Wall_DrillRush;
        private static Asset<Texture2D> P2_Wall_Idle;
        private static Asset<Texture2D> P2_ForwardSpike;
        private static Asset<Texture2D> P2_ForwardSpike_SFX;
        private static Asset<Texture2D> P2_DownwardThrust;
        private static Asset<Texture2D> P2_Grounded;
        private static Asset<Texture2D> P2_Grab;
        private static Asset<Texture2D> P2_Jump;
        public static Asset<Texture2D> P2_Kick;
        private static Asset<Texture2D> P2_Stomp;
        public static Asset<Texture2D> P2_ConjureBlade;

        public static Asset<Texture2D> P2_SideSpell;
        public static Asset<Texture2D> P2_DownSpell;
        public static Asset<Texture2D> P2_UpSpell;
        private static Asset<Texture2D> P2_MidAirSpell;
        private static Asset<Texture2D> P2_Wall_Cast;
        public static Asset<Texture2D> P2_DownSpell_Glow;
        public static Asset<Texture2D> P2_SideSpell_Glow;
        public static Asset<Texture2D> P2_UpSpell_Glow;
        public static Asset<Texture2D> P2_MidAirSpell_Glow;
        public static Asset<Texture2D> P2_Wall_Cast_Glow;

        private static Asset<Texture2D> P2_SwordSparks_SFX;
        private static Asset<Texture2D> P2_Defeated;

        public override void Load()
        {
            if (Main.dedServ)
                return;
            P2_Intro = Request<Texture2D>(Texture + "_Intro");

            P2_ChargeSlash = Request<Texture2D>(Texture + "_ChargeSlash");
            P2_ChargeSlash_SFX = Request<Texture2D>(Texture + "_ChargeSlash_SFX");
            P2_DrillRush = Request<Texture2D>(Texture + "_DrillRush");
            P2_DrillRush_FX1 = Request<Texture2D>(Texture + "_DrillRush_FX1");
            P2_DrillRush_FX2 = Request<Texture2D>(Texture + "_DrillRush_FX2");
            P2_DrillRush_FX2_Back = Request<Texture2D>(Texture + "_DrillRush_FX2_Back");
            P2_RapidStabs1 = Request<Texture2D>(Texture + "_RapidStabs1");
            P2_RapidStabs2 = Request<Texture2D>(Texture + "_RapidStabs2");
            P2_SlashEffect_RapidStabs = Request<Texture2D>(Texture + "_SlashEffect_RapidStabs");
            P2_Wall_DrillRush = Request<Texture2D>(Texture + "_Wall_DrillRush");
            P2_Wall_Idle = Request<Texture2D>(Texture + "_Wall_Idle");
            P2_ForwardSpike = Request<Texture2D>(Texture + "_ForwardSpike");
            P2_ForwardSpike_SFX = Request<Texture2D>(Texture + "_ForwardSpike_SFX");
            P2_DownwardThrust = Request<Texture2D>(Texture + "_DownwardThrust");
            P2_Grounded = Request<Texture2D>(Texture + "_Grounded");
            P2_Grab = Request<Texture2D>(Texture + "_Charge");
            P2_Jump = Request<Texture2D>(Texture + "_Jump");
            P2_Kick = Request<Texture2D>(Texture + "_Kick");
            P2_Stomp = Request<Texture2D>(Texture + "_Stomp");
            P2_ConjureBlade = Request<Texture2D>(Texture + "_ConjureBlade");

            P2_SideSpell = Request<Texture2D>(Texture + "_SideSpell");
            P2_DownSpell = Request<Texture2D>(Texture + "_DownSpell");
            P2_UpSpell = Request<Texture2D>(Texture + "_UpSpell");
            P2_MidAirSpell = Request<Texture2D>(Texture + "_MidAirSpell");
            P2_Wall_Cast = Request<Texture2D>(Texture + "_Wall_Cast");
            P2_SideSpell_Glow = Request<Texture2D>(Texture + "_SideSpell_Glow");
            P2_DownSpell_Glow = Request<Texture2D>(Texture + "_DownSpell_Glow");
            P2_UpSpell_Glow = Request<Texture2D>(Texture + "_UpSpell_Glow");
            P2_MidAirSpell_Glow = Request<Texture2D>(Texture + "_MidAirSpell_Glow");
            P2_Wall_Cast_Glow = Request<Texture2D>(Texture + "_Wall_Cast_Glow");

            P2_SwordSparks_SFX = Request<Texture2D>(Texture + "_SwordSparks_SFX");
            P2_Defeated = Request<Texture2D>(Texture + "_Defeated");
        }
        public override void Unload()
        {
            P2_Intro = null;

            P2_ChargeSlash = null;
            P2_ChargeSlash_SFX = null;
            P2_DrillRush = null;
            P2_DrillRush_FX1 = null;
            P2_DrillRush_FX2 = null;
            P2_DrillRush_FX2_Back = null;
            P2_RapidStabs1 = null;
            P2_RapidStabs2 = null;
            P2_SlashEffect_RapidStabs = null;
            P2_Wall_DrillRush = null;
            P2_Wall_Idle = null;
            P2_ForwardSpike = null;
            P2_ForwardSpike_SFX = null;
            P2_DownwardThrust = null;
            P2_Grounded = null;
            P2_Grab = null;
            P2_Jump = null;
            P2_Kick = null;
            P2_Stomp = null;
            P2_ConjureBlade = null;

            P2_SideSpell = null;
            P2_DownSpell = null;
            P2_UpSpell = null;
            P2_MidAirSpell = null;
            P2_Wall_Cast = null;
            P2_SideSpell_Glow = null;
            P2_DownSpell_Glow = null;
            P2_UpSpell_Glow = null;
            P2_MidAirSpell_Glow = null;
            P2_Wall_Cast_Glow = null;

            P2_SwordSparks_SFX = null;
            P2_Defeated = null;
        }
        #endregion
    }
}