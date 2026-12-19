using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Textures
{
    public class CommonTextures : ModSystem
    {
        public static Asset<Texture2D> TextBubble_Cave;
        public static Asset<Texture2D> TextBubble_Epidotra;
        public static Asset<Texture2D> TextBubble_Kingdom;
        public static Asset<Texture2D> TextBubble_Liden;
        public static Asset<Texture2D> TextBubble_Neb;
        public static Asset<Texture2D> TextBubble_Omega;
        public static Asset<Texture2D> TextBubble_Slayer;
        public static Asset<Texture2D> TextBubble_Black;
        public static Asset<Texture2D> TextBubble_Demon;
        public static Asset<Texture2D> TextBubble_HK;

        public static Asset<Texture2D> PerlinNoise;

        public static Asset<Texture2D> BigFlare;
        public static Asset<Texture2D> WhiteFlare;
        public static Asset<Texture2D> WhiteEyeFlare;
        public static Asset<Texture2D> RedEyeFlare;
        public static Asset<Texture2D> WhiteGlow;
        public static Asset<Texture2D> GunFlash;
        public static Asset<Texture2D> PixelCircle;
        public static Asset<Texture2D> EmberParticle;
        public static Asset<Texture2D> GlowParticle;
        public static Asset<Texture2D> Star;
        public static Asset<Texture2D> RainbowParticle2;
        public static Asset<Texture2D> RainbowParticle3;
        public static Asset<Texture2D> SoftGlow;
        public static Asset<Texture2D> Circle;
        public static Asset<Texture2D> WhiteOrb;
        public static Asset<Texture2D> StaticBall;
        public static Asset<Texture2D> Shockwave;
        public static Asset<Texture2D> Shockwave2;
        public static Asset<Texture2D> Shockwave3;
        public static Asset<Texture2D> HolyGlow;
        public static Asset<Texture2D> HolyGlow2;
        public static Asset<Texture2D> HolyGlow3;
        public static Asset<Texture2D> FadeTelegraph;
        public static Asset<Texture2D> FadeTelegraphCap;
        public static Asset<Texture2D> TransitionTex;
        public static Asset<Texture2D> Ray;
        public static Asset<Texture2D> RadialTelegraph1;
        public static Asset<Texture2D> magic_01;
        public static Asset<Texture2D> magic_02;
        public static Asset<Texture2D> magic_04;
        public static Asset<Texture2D> magic_hand1;
        public static Asset<Texture2D> magic_hand2;
        public static Asset<Texture2D> Shine;
        public static Asset<Texture2D> TileGlow1;
        public static Asset<Texture2D> SwordClash;
        public static Asset<Texture2D> SpiritPortalTex;
        public static Asset<Texture2D> GlassCrack;

        public static Asset<Texture2D> Trail_4;

        public static Asset<Texture2D> TinyDiamond;
        public static Asset<Texture2D> StunVisual;
        public static Asset<Texture2D> RalliedBuffIcon;
        public static Asset<Texture2D> CrownedBuffIcon;
        public static Asset<Texture2D> PortalIcon;
        public static Asset<Texture2D> PortalIcon2;
        public static Asset<Texture2D> HintIcon;
        public static Asset<Texture2D> NebHintIcon;
        public static Asset<Texture2D> MoRDialogueArrow;
        public static Asset<Texture2D> SlotGlow;

        // Cross Mod
        public static Asset<Texture2D> RitExtractScale;
        public static Asset<Texture2D> RitDamage;
        public static Asset<Texture2D> RitSpiritDamage;
        public static Asset<Texture2D> DefenseIcon;
        public static Asset<Texture2D> HealthIcon;

        public override void Load()
        {
            if (Main.dedServ)
                return;
            TextBubble_Cave = Request<Texture2D>("Redemption/UI/TextBubble_Cave");
            TextBubble_Epidotra = Request<Texture2D>("Redemption/UI/TextBubble_Epidotra");
            TextBubble_Kingdom = Request<Texture2D>("Redemption/UI/TextBubble_Kingdom");
            TextBubble_Liden = Request<Texture2D>("Redemption/UI/TextBubble_Liden");
            TextBubble_Neb = Request<Texture2D>("Redemption/UI/TextBubble_Neb");
            TextBubble_Omega = Request<Texture2D>("Redemption/UI/TextBubble_Omega");
            TextBubble_Slayer = Request<Texture2D>("Redemption/UI/TextBubble_Slayer");
            TextBubble_Black = Request<Texture2D>("Redemption/UI/TextBubble_Black");
            TextBubble_Demon = Request<Texture2D>("Redemption/UI/TextBubble_Demon");
            TextBubble_HK = Request<Texture2D>("Redemption/UI/TextBubble_HK");

            PerlinNoise = Request<Texture2D>("Redemption/Effects/Perlin");

            BigFlare = Request<Texture2D>("Redemption/Textures/BigFlare");
            WhiteFlare = Request<Texture2D>("Redemption/Textures/WhiteFlare");
            WhiteEyeFlare = Request<Texture2D>("Redemption/Textures/WhiteEyeFlare");
            RedEyeFlare = Request<Texture2D>("Redemption/Textures/RedEyeFlare");
            WhiteGlow = Request<Texture2D>("Redemption/Textures/WhiteGlow");
            GunFlash = Request<Texture2D>("Redemption/Textures/GunFlash");
            PixelCircle = Request<Texture2D>("Redemption/Particles/PixelCircle");
            EmberParticle = Request<Texture2D>("Redemption/Particles/EmberParticle");
            GlowParticle = Request<Texture2D>("Redemption/Particles/GlowParticle");
            Star = Request<Texture2D>("Redemption/Particles/Star");
            RainbowParticle2 = Request<Texture2D>("Redemption/Particles/RainbowParticle2");
            RainbowParticle3 = Request<Texture2D>("Redemption/Particles/RainbowParticle3");
            SoftGlow = Request<Texture2D>("Redemption/Textures/SoftGlow");
            Circle = Request<Texture2D>("Redemption/Textures/Circle");
            WhiteOrb = Request<Texture2D>("Redemption/Textures/WhiteOrb");
            StaticBall = Request<Texture2D>("Redemption/Textures/StaticBall");
            Shockwave = Request<Texture2D>("Redemption/Textures/Shockwave");
            Shockwave2 = Request<Texture2D>("Redemption/Textures/Shockwave2");
            Shockwave3 = Request<Texture2D>("Redemption/Textures/Shockwave3");
            HolyGlow = Request<Texture2D>("Redemption/Textures/HolyGlow");
            HolyGlow2 = Request<Texture2D>("Redemption/Textures/HolyGlow2");
            HolyGlow3 = Request<Texture2D>("Redemption/Textures/HolyGlow3");
            FadeTelegraph = Request<Texture2D>("Redemption/Textures/FadeTelegraph");
            FadeTelegraphCap = Request<Texture2D>("Redemption/Textures/FadeTelegraphCap");
            TransitionTex = Request<Texture2D>("Redemption/Textures/TransitionTex");
            Ray = Request<Texture2D>("Redemption/Textures/Ray");
            RadialTelegraph1 = Request<Texture2D>("Redemption/Textures/RadialTelegraph1");
            magic_01 = Request<Texture2D>("Redemption/Textures/magic_01");
            magic_02 = Request<Texture2D>("Redemption/Textures/magic_02");
            magic_04 = Request<Texture2D>("Redemption/Textures/magic_04");
            magic_hand1 = Request<Texture2D>("Redemption/Textures/magic_hand1");
            magic_hand2 = Request<Texture2D>("Redemption/Textures/magic_hand2");
            Shine = Request<Texture2D>("Redemption/Textures/Shine");
            TileGlow1 = Request<Texture2D>("Redemption/Textures/TileGlow1");
            SwordClash = Request<Texture2D>("Redemption/Textures/SwordClash");
            SpiritPortalTex = Request<Texture2D>("Redemption/Textures/SpiritPortalTex");
            GlassCrack = Request<Texture2D>("Redemption/Textures/GlassCrack");

            Trail_4 = Request<Texture2D>("Redemption/Textures/Trails/Trail_4");

            TinyDiamond = Request<Texture2D>("Redemption/Textures/TinyDiamond");
            StunVisual = Request<Texture2D>("Redemption/Textures/StunVisual");
            RalliedBuffIcon = Request<Texture2D>("Redemption/Buffs/NPCBuffs/FlagbearerBuff_Icon");
            CrownedBuffIcon = Request<Texture2D>("Redemption/Buffs/NPCBuffs/CrownedBuff_Icon");
            PortalIcon = Request<Texture2D>("Redemption/UI/Map/PortalIcon");
            PortalIcon2 = Request<Texture2D>("Redemption/UI/Map/PortalIcon2");
            HintIcon = Request<Texture2D>("Redemption/Items/HintIcon");
            NebHintIcon = Request<Texture2D>("Redemption/UI/Map/NebHintIcon");
            MoRDialogueArrow = Request<Texture2D>("Redemption/Textures/MoRDialogueArrow");
            SlotGlow = Request<Texture2D>("Redemption/Textures/SlotGlow");

            RitExtractScale = Request<Texture2D>("Redemption/CrossMod/TooltipIcons/RitExtractScale");
            RitDamage = Request<Texture2D>("Redemption/CrossMod/TooltipIcons/RitDamage");
            RitSpiritDamage = Request<Texture2D>("Redemption/CrossMod/TooltipIcons/RitSpiritDamage");
            DefenseIcon = Request<Texture2D>("Redemption/CrossMod/TooltipIcons/Defense");
            HealthIcon = Request<Texture2D>("Redemption/CrossMod/TooltipIcons/Health");
        }
        public override void Unload()
        {
            TextBubble_Cave = null;
            TextBubble_Epidotra = null;
            TextBubble_Kingdom = null;
            TextBubble_Liden = null;
            TextBubble_Neb = null;
            TextBubble_Omega = null;
            TextBubble_Slayer = null;
            TextBubble_Black = null;
            TextBubble_Demon = null;
            TextBubble_HK = null;

            PerlinNoise = null;

            BigFlare = null;
            WhiteFlare = null;
            WhiteEyeFlare = null;
            RedEyeFlare = null;
            WhiteGlow = null;
            GunFlash = null;
            PixelCircle = null;
            EmberParticle = null;
            GlowParticle = null;
            Star = null;
            RainbowParticle2 = null;
            RainbowParticle3 = null ;
            SoftGlow = null;
            Circle = null;
            WhiteOrb = null;
            StaticBall = null;
            Shockwave = null;
            Shockwave2 = null;
            Shockwave3 = null;
            HolyGlow = null;
            HolyGlow2 = null;
            HolyGlow3 = null;
            FadeTelegraph = null;
            FadeTelegraphCap = null;
            TransitionTex = null;
            Ray = null;
            RadialTelegraph1 = null;
            magic_01 = null;
            magic_02 = null;
            magic_04 = null;
            magic_hand1 = null;
            magic_hand2 = null;
            Shine = null;
            TileGlow1 = null;
            GlassCrack = null;

            Trail_4 = null;

            TinyDiamond = null;
            StunVisual = null;
            RalliedBuffIcon = null;
            CrownedBuffIcon = null;
            PortalIcon = null;
            PortalIcon2 = null;
            HintIcon = null;
            NebHintIcon = null;
            MoRDialogueArrow = null;
            SlotGlow = null;

            RitExtractScale = null;
            RitDamage = null;
            RitSpiritDamage = null;
            DefenseIcon = null;
            HealthIcon = null;
        }
    }
}