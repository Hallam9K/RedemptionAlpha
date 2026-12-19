using Microsoft.Xna.Framework.Graphics;
using Redemption.NPCs.Bosses.Neb;
using Redemption.NPCs.Bosses.Neb.Phase2;
using Redemption.Textures;
using Redemption.WorldGeneration;
using SubworldLibrary;
using Terraria;
using Terraria.DataStructures;
using Terraria.Map;
using Terraria.ModLoader;
using Terraria.UI;

namespace Redemption.Globals
{
    public class SurfacePortalMapLayer : ModMapLayer
    {
        public override void Draw(ref MapOverlayDrawContext context, ref string text)
        {
            if (SubworldSystem.Current != null)
                return;
            const float scaleIfNotSelected = 1f;
            const float scaleIfSelected = scaleIfNotSelected * 1.2f;
            if (((RedeQuest.wayfarerVars[0] == 1 && !Main.hardMode) || (RedeQuest.ragnosVar == 1 && !Terraria.NPC.downedGolemBoss)) && RedeGen.newbCavePoint.X != -1)
            {
                Vector2 pos = new(RedeGen.newbCavePoint.X + 35, RedeGen.newbCavePoint.Y + 6);
                context.Draw(CommonTextures.PortalIcon.Value, pos, Color.White, new SpriteFrame(1, 1, 0, 0), scaleIfNotSelected, scaleIfSelected, Alignment.Center);
                context.Draw(CommonTextures.PortalIcon2.Value, pos, Color.LightGreen, new SpriteFrame(1, 1, 0, 0), scaleIfNotSelected, scaleIfSelected, Alignment.Center);
            }
            if (!RedeBossDowned.foundNewb && Main.hardMode && RedeGen.newbCavePoint.X != -1)
            {
                Vector2 pos = new(RedeGen.newbCavePoint.X + 34, RedeGen.newbCavePoint.Y + 63);
                context.Draw(CommonTextures.HintIcon.Value, pos, Color.White, new SpriteFrame(1, 1, 0, 0), scaleIfNotSelected, scaleIfSelected, Alignment.Center);
            }
        }
    }
    public class GGPortalMapLayer : ModMapLayer
    {
        public override void Draw(ref MapOverlayDrawContext context, ref string text)
        {
            if (SubworldSystem.Current != null)
                return;
            if (RedeBossDowned.GoldenGateway && !RedeWorld.cosmicLocketCutscene)
            {
                const float scaleIfNotSelected = 1f;
                const float scaleIfSelected = scaleIfNotSelected * 1.2f;

                Vector2 pos = new(RedeGen.GoldenGatewayPoint.X + 75, RedeGen.GoldenGatewayPoint.Y + 25);
                context.Draw(CommonTextures.HintIcon.Value, pos, Color.White, new SpriteFrame(1, 1, 0, 0), scaleIfNotSelected, scaleIfSelected, Alignment.Center);
            }
        }
    }
    public class UGPortalMapLayer : ModMapLayer
    {
        public override void Draw(ref MapOverlayDrawContext context, ref string text)
        {
            if (SubworldSystem.Current != null)
                return;
            if ((RedeQuest.calaviaVar == 1 && RedeGen.gathicPortalPoint.X != 0) || (RedeQuest.shadesoulVar == 1 && RedeGen.gathicPortalPoint.X != 0))
            {
                const float scaleIfNotSelected = 1f;
                const float scaleIfSelected = scaleIfNotSelected * 1.2f;

                Vector2 pos = new(RedeGen.gathicPortalPoint.X + 57, RedeGen.gathicPortalPoint.Y + 17);
                context.Draw(CommonTextures.PortalIcon.Value, pos, Color.White, new SpriteFrame(1, 1, 0, 0), scaleIfNotSelected, scaleIfSelected, Alignment.Center);
                context.Draw(CommonTextures.PortalIcon2.Value, pos, Color.LightBlue, new SpriteFrame(1, 1, 0, 0), scaleIfNotSelected, scaleIfSelected, Alignment.Center);
            }
        }
    }
    public class DemonFortMapLayer : ModMapLayer
    {
        public override void Draw(ref MapOverlayDrawContext context, ref string text)
        {
            if (SubworldSystem.Current != null)
                return;
            if (RedeQuest.demonSpiritVar == 0 && RedeQuest.adviceSeen[(int)RedeQuest.Advice.DemonFort] && RedeGen.DemonFortPoint.X != 0)
            {
                const float scaleIfNotSelected = 1f;
                const float scaleIfSelected = scaleIfNotSelected * 1.2f;
                var hintTexture = Request<Texture2D>("Redemption/Items/HintIcon").Value;

                Vector2 pos = new(RedeGen.DemonFortPoint.X + 31, RedeGen.DemonFortPoint.Y + 21);
                context.Draw(hintTexture, pos, Color.Orange, new SpriteFrame(1, 1, 0, 0), scaleIfNotSelected, scaleIfSelected, Alignment.Center);
            }
        }
    }
    public class NebHallMapLayer : ModMapLayer
    {
        public override void Draw(ref MapOverlayDrawContext context, ref string text)
        {
            if (SubworldSystem.Current != null)
                return;
            if (RedeGen.HallOfHeroesPoint.X != -1 && RedeQuest.nebVar == 0 && RedeBossDowned.downedNebuleus && RedeBossDowned.nebDeath < 7)
            {
                const float scaleIfNotSelected = 1f;
                const float scaleIfSelected = scaleIfNotSelected * 1.2f;

                Vector2 pos = new(RedeGen.HallOfHeroesPoint.X + 60.5f, RedeGen.HallOfHeroesPoint.Y + 35);
                context.Draw(CommonTextures.NebHintIcon.Value, pos, Color.White, new SpriteFrame(1, 1, 0, 0), scaleIfNotSelected, scaleIfSelected, Alignment.Center);
            }
        }
    }
}