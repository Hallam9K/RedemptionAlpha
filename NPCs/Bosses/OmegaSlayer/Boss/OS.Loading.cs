using System.Collections.Generic;
using System.Net.NetworkInformation;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;

namespace Redemption.NPCs.Bosses.OmegaSlayer;

public partial class OS
{
    public override void SetStaticDefaults()
    {
        Main.npcFrameCount[Type] = 7;
        NPCID.Sets.UsesNewTargetting[Type] = true;
        NPCID.Sets.MPAllowedEnemies[Type] = true;
        NPCID.Sets.BossBestiaryPriority.Add(Type);

        BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Inorganic);
        NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
        NPCID.Sets.SpecificDebuffImmunity[Type][BuffType<TimeFrozenDebuff>()] = true;

        NPCID.Sets.TrailCacheLength[Type] = 5;
        NPCID.Sets.TrailingMode[Type] = 1;

        NPCID.Sets.NPCBestiaryDrawModifiers value = new()
        {
            Position = new Vector2(0, 36),
            PortraitPositionYOverride = 8
        };
        NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
    }

    public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
    {
        bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
            new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.OS")),
        });
    }

    #region Textures    
    private readonly string TexturePath = "Redemption/NPCs/Bosses/OmegaSlayer/OS";
    private readonly string GlowTexturePath = "Redemption/NPCs/Bosses/OmegaSlayer/Glowmasks/OS";

    private static Asset<Texture2D> GlowTex;
    private static Asset<Texture2D> BodyTex;
    private static Asset<Texture2D> BodyGlow;
    private static Asset<Texture2D> SpinTex;
    private static Asset<Texture2D> SpinGlow;
    private static Asset<Texture2D> HeadTex;
    private static Asset<Texture2D> HeadGlow;
    private static Asset<Texture2D> WheelkickTex;
    private static Asset<Texture2D> WheelkickGlow;
    public static Asset<Texture2D> WheelkickBlade;
    private static Asset<Texture2D> KneeSmashTex;
    private static Asset<Texture2D> KneeSmashGlow;
    private static Asset<Texture2D> KneeSmashHeadTex;
    private static Asset<Texture2D> KneeSmashHeadGlow;
    private static Asset<Texture2D> DropkickTex;
    private static Asset<Texture2D> DropkickGlow;
    private static Asset<Texture2D> ChargeTex;
    private static Asset<Texture2D> ChargePrepTex;
    private static Asset<Texture2D> ChargeGlow;
    private static Asset<Texture2D> ChargePrepGlow;

    private static Asset<Texture2D> ChargeP3Tex;
    private static Asset<Texture2D> ChargeP3Glow;
    private static Asset<Texture2D> DropkickP3Tex;
    private static Asset<Texture2D> DropkickP3Glow;
    private static Asset<Texture2D> KneeSmashP3Tex;
    private static Asset<Texture2D> KneeSmashP3Glow;
    private static Asset<Texture2D> KneeSmashP3HeadTex;
    private static Asset<Texture2D> KneeSmashP3HeadGlow;

    private static Asset<Texture2D> HeadP3IntroTex;
    private static Asset<Texture2D> LegsP3IntroTex;
    private static Asset<Texture2D> FrontArmP3IntroTex;
    private static Asset<Texture2D> BackArmP3IntroTex;
    private static Asset<Texture2D> RadianHeadTex;
    private static Asset<Texture2D> DefeatTex;

    private static Asset<Texture2D> HeadP3IntroGlow;
    private static Asset<Texture2D> LegsP3IntroGlow;
    private static Asset<Texture2D> FrontArmP3IntroGlow;
    private static Asset<Texture2D> BackArmP3IntroGlow;
    private static Asset<Texture2D> RadianHeadGlow;
    private static Asset<Texture2D> DefeatGlow;

    private static Asset<Texture2D> ArmBackTex;
    private static Asset<Texture2D> ArmBackGlow;
    private static Asset<Texture2D> ArmFrontTex;
    private static Asset<Texture2D> ArmFrontGlow;
    private static Asset<Texture2D> ArmBigGunTex;
    private static Asset<Texture2D> ArmBigGunGlow;
    private static Asset<Texture2D> ArmGrenadeLauncherTex;
    private static Asset<Texture2D> ArmGrenadeLauncherGlow;
    private static Asset<Texture2D> ArmHyperCleaverTex;
    private static Asset<Texture2D> ArmHyperCleaverGlow;
    private static Asset<Texture2D> ArmHyperCleaver2Tex;
    private static Asset<Texture2D> ArmHyperCleaver2Glow;

    public static int HeadSlot = -1;
    public static int HeadSlot2 = -1;
    public override void Load()
    {
        if (Main.dedServ)
            return;

        HeadSlot = Mod.AddBossHeadTexture(TexturePath + "_Head_Boss2", -1);
        HeadSlot2 = Mod.AddBossHeadTexture(TexturePath + "_Head_Boss3", -1);

        GlowTex = Request<Texture2D>(GlowTexturePath + "_Glow");
        BodyTex = Request<Texture2D>(TexturePath + "_Body");
        BodyGlow = Request<Texture2D>(GlowTexturePath + "_Body_Glow");
        SpinTex = Request<Texture2D>(TexturePath + "_Spin");
        SpinGlow = Request<Texture2D>(GlowTexturePath + "_Spin_Glow");
        HeadTex = Request<Texture2D>(TexturePath + "_Head");
        HeadGlow = Request<Texture2D>(GlowTexturePath + "_Head_Glow");
        WheelkickTex = Request<Texture2D>(TexturePath + "_Wheelkick");
        WheelkickGlow = Request<Texture2D>(GlowTexturePath + "_Wheelkick_Glow");
        WheelkickBlade = Request<Texture2D>(TexturePath + "_Wheelkick_Blade");
        KneeSmashTex = Request<Texture2D>(TexturePath + "_KneeSmash");
        KneeSmashGlow = Request<Texture2D>(GlowTexturePath + "_KneeSmash_Glow");
        KneeSmashHeadTex = Request<Texture2D>(TexturePath + "_KneeSmash_Head");
        KneeSmashHeadGlow = Request<Texture2D>(GlowTexturePath + "_KneeSmash_Head_Glow");
        DropkickTex = Request<Texture2D>(TexturePath + "_Dropkick");
        DropkickGlow = Request<Texture2D>(GlowTexturePath + "_Dropkick_Glow");
        ChargeTex = Request<Texture2D>(TexturePath + "_Charge");
        ChargePrepTex = Request<Texture2D>(TexturePath + "_ChargePrep");
        ChargeGlow = Request<Texture2D>(GlowTexturePath + "_Charge_Glow");
        ChargePrepGlow = Request<Texture2D>(GlowTexturePath + "_ChargePrep_Glow");

        ChargeP3Tex = Request<Texture2D>(TexturePath + "_Charge_P3");
        ChargeP3Glow = Request<Texture2D>(GlowTexturePath + "_Charge_P3_Glow");
        DropkickP3Tex = Request<Texture2D>(TexturePath + "_Dropkick_P3");
        DropkickP3Glow = Request<Texture2D>(GlowTexturePath + "_Dropkick_P3_Glow");
        KneeSmashP3Tex = Request<Texture2D>(TexturePath + "_KneeSmash_P3");
        KneeSmashP3Glow = Request<Texture2D>(GlowTexturePath + "_KneeSmash_P3_Glow");
        KneeSmashP3HeadTex = Request<Texture2D>(TexturePath + "_KneeSmash_Head_P3");
        KneeSmashP3HeadGlow = Request<Texture2D>(GlowTexturePath + "_KneeSmash_Head_P3_Glow");

        HeadP3IntroTex = Request<Texture2D>(TexturePath + "_Head_P3Intro");
        LegsP3IntroTex = Request<Texture2D>(TexturePath + "_Legs_P3Intro");
        FrontArmP3IntroTex = Request<Texture2D>(TexturePath + "_FrontArm_P3Intro");
        BackArmP3IntroTex = Request<Texture2D>(TexturePath + "_BackArm_P3Intro");
        RadianHeadTex = Request<Texture2D>(TexturePath + "_Radian_Head");
        DefeatTex = Request<Texture2D>(TexturePath + "_Defeat");

        HeadP3IntroGlow = Request<Texture2D>(GlowTexturePath + "_Head_P3Intro_Glow");
        LegsP3IntroGlow = Request<Texture2D>(GlowTexturePath + "_Legs_P3Intro_Glow");
        FrontArmP3IntroGlow = Request<Texture2D>(GlowTexturePath + "_FrontArm_P3Intro_Glow");
        BackArmP3IntroGlow = Request<Texture2D>(GlowTexturePath + "_BackArm_P3Intro_Glow");
        RadianHeadGlow = Request<Texture2D>(GlowTexturePath + "_Radian_Head_Glow");
        DefeatGlow = Request<Texture2D>(GlowTexturePath + "_Defeat_Glow");

        ArmBackTex = Request<Texture2D>(TexturePath + "_Arm_Back");
        ArmBackGlow = Request<Texture2D>(GlowTexturePath + "_Arm_Back_Glow");
        ArmFrontTex = Request<Texture2D>(TexturePath + "_Arm_Front");
        ArmFrontGlow = Request<Texture2D>(GlowTexturePath + "_Arm_Front_Glow");
        ArmBigGunTex = Request<Texture2D>(TexturePath + "_Arm_BigGun");
        ArmBigGunGlow = Request<Texture2D>(GlowTexturePath + "_Arm_BigGun_Glow");
        ArmGrenadeLauncherTex = Request<Texture2D>(TexturePath + "_Arm_GrenadeLauncher");
        ArmGrenadeLauncherGlow = Request<Texture2D>(GlowTexturePath + "_Arm_GrenadeLauncher_Glow");
        ArmHyperCleaverTex = Request<Texture2D>(TexturePath + "_Arm_HyperCleaver");
        ArmHyperCleaverGlow = Request<Texture2D>(GlowTexturePath + "_Arm_HyperCleaver_Glow");
        ArmHyperCleaver2Tex = Request<Texture2D>(TexturePath + "_Arm_HyperCleaver2");
        ArmHyperCleaver2Glow = Request<Texture2D>(GlowTexturePath + "_Arm_HyperCleaver2_Glow");
    }
    public override void Unload()
    {
        GlowTex = null;
        BodyTex = null;
        BodyGlow = null;
        HeadTex = null;
        HeadGlow = null;
        SpinTex = null;
        SpinGlow = null;
        WheelkickTex = null;
        WheelkickGlow = null;
        WheelkickBlade = null;
        KneeSmashTex = null;
        KneeSmashGlow = null;
        KneeSmashHeadTex = null;
        KneeSmashHeadGlow = null;
        DropkickTex = null;
        DropkickGlow = null;
        ChargeTex = null;
        ChargePrepTex = null;
        ChargeGlow = null;
        ChargePrepGlow = null;

        ChargeP3Tex = null;
        ChargeP3Glow = null;
        DropkickP3Tex = null;
        DropkickP3Glow = null;
        KneeSmashP3Tex = null;
        KneeSmashP3Glow = null;
        KneeSmashP3HeadTex = null;
        KneeSmashP3HeadGlow = null;

        HeadP3IntroTex = null;
        LegsP3IntroTex = null;
        FrontArmP3IntroTex = null;
        BackArmP3IntroTex = null;
        RadianHeadTex = null;
        DefeatTex = null;

        HeadP3IntroGlow = null;
        LegsP3IntroGlow = null;
        FrontArmP3IntroGlow = null;
        BackArmP3IntroGlow = null;
        RadianHeadGlow = null;
        DefeatGlow = null;

        ArmBackTex = null;
        ArmBackGlow = null;
        ArmFrontTex = null;
        ArmFrontGlow = null;
        ArmBigGunTex = null;
        ArmBigGunGlow = null;
        ArmGrenadeLauncherTex = null;
        ArmGrenadeLauncherGlow = null;
        ArmHyperCleaverTex = null;
        ArmHyperCleaverGlow = null;
        ArmHyperCleaver2Tex = null;
        ArmHyperCleaver2Glow = null;
    }
    #endregion

    public override void BossHeadSlot(ref int index)
    {
        int slot = HeadSlot;
        int slot2 = HeadSlot2;
        if (phase >= 2 && slot2 != -1)
        {
            index = slot2;
            return;
        }
        if ((AIState != 0 || RedeBossDowned.omega4Death > 0) && slot != -1)
        {
            index = slot;
        }
    }

    public override LocalizedText DeathMessage => RedeBossDowned.omega4Death >= 4 ? Language.GetText("Announcement.HasBeenDefeated_Single").WithFormatArgs(Language.GetText("Mods.Redemption.NPCs.OS.CloneName")) : null;

    public override bool ModifyDeathMessage(ref NetworkText customText, ref Color color)
    {
        if (RedeBossDowned.omega4Death < 4)
        {
            customText = NetworkText.FromKey(Mod.GetLocalizationKey("StatusMessage.Other.Slain"), NPC.GetFullNetName());
            color = Color.Red;
        }
        return true;
    }

    public override void ModifyTypeName(ref string typeName)
    {
        if (phase >= 2 || RedeBossDowned.omega4Death >= 4)
        {
            typeName = Language.GetTextValue("Mods.Redemption.NPCs.OS.P3Name");
            return;
        }

        if (AIState != 0 || RedeBossDowned.omega4Death > 0)
            typeName = Language.GetTextValue("Mods.Redemption.NPCs.OS.TrueName");
    }
}