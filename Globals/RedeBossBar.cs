using Microsoft.Xna.Framework.Graphics;
using Redemption.NPCs.Bastion.Noza;
using Redemption.NPCs.Bosses.ADD;
using Redemption.NPCs.Bosses.Cleaver;
using Redemption.NPCs.Bosses.Erhan;
using Redemption.NPCs.Bosses.Fool;
using Redemption.NPCs.Bosses.Fool.P2;
using Redemption.NPCs.Bosses.Gigapora;
using Redemption.NPCs.Bosses.Keeper;
using Redemption.NPCs.Bosses.KSIII;
using Redemption.NPCs.Bosses.Neb;
using Redemption.NPCs.Bosses.Neb.Phase2;
using Redemption.NPCs.Bosses.Obliterator;
using Redemption.NPCs.Bosses.OmegaSlayer;
using Redemption.NPCs.Bosses.SeedOfInfection;
using Redemption.NPCs.Bosses.Thorn;
using Redemption.NPCs.Bosses.Warden;
using Redemption.NPCs.Kingdom.Alrok;
using Redemption.NPCs.Kingdom.AncientAutomaton;
using Redemption.NPCs.Kingdom.ChurchAutomaton;
using Redemption.NPCs.Lab;
using Redemption.NPCs.Lab.Behemoth;
using Redemption.NPCs.Lab.Blisterface;
using Redemption.NPCs.Lab.Janitor;
using Redemption.NPCs.Lab.MACE;
using Redemption.NPCs.Lab.Volt;
using Redemption.NPCs.Minibosses.Calavia;
using Redemption.NPCs.Minibosses.EaglecrestGolem;
using Redemption.NPCs.Soulless.VV;
using Redemption.NPCs.Templar;
using Redemption.NPCs.Templar.Eymen;
using ReLogic.Content;
using System.CodeDom;
using Redemption.NPCs;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Redemption.Globals
{
    public class RedeBossBar : GlobalBossBar
    {
        Asset<Texture2D> akkaBarTex;
        Asset<Texture2D> ukkoBarTex;
        Asset<Texture2D> erhanBarTex;
        Asset<Texture2D> eymenBarTex;
        Asset<Texture2D> nebBarTex;
        Asset<Texture2D> labBarTex;
        Asset<Texture2D> eaglecrestGolemBarTex;
        Asset<Texture2D> keeperBarTex;
        Asset<Texture2D> nozaBarTex;
        Asset<Texture2D> foolBarTex;
        public override bool PreDraw(SpriteBatch spriteBatch, Terraria.NPC npc, ref BossBarDrawParams drawParams)
        {
	        if (npc.ModNPC as ModRedeNPC is { HideBossBar: true })
		        return false;

	        if (npc.ModNPC == null)
                return base.PreDraw(spriteBatch, npc, ref drawParams);

            switch (npc.ModNPC)
            {
                case EaglecrestGolem or EaglecrestGolem2:
                    drawParams.BarTexture = Request<Texture2D>("Redemption/Textures/BossBars/EaglecrestGolemBossBar").Value;
                    eaglecrestGolemBarTex ??= Request<Texture2D>("Redemption/Textures/BossBars/EaglecrestGolemBossBar_Bar");
                    spriteBatch.Draw(eaglecrestGolemBarTex.Value, drawParams.BarCenter - new Vector2(6, 0), null, Color.White, 0, eaglecrestGolemBarTex.Size() / 2, 1, 0, 0);
                    break;
                case SoI:
                    drawParams.BarTexture = Request<Texture2D>("Redemption/Textures/BossBars/InfectionBossBar").Value;
                    break;
                case KS3 or KS3_Clone:
                    drawParams.BarTexture = Request<Texture2D>("Redemption/Textures/BossBars/KS3BossBar").Value;
                    break;
                case JanitorBot or IrradiatedBehemoth or Blisterface or ProtectorVolt or MACEProject or Stage3Scientist:
                    drawParams.BarTexture = Request<Texture2D>("Redemption/Textures/BossBars/LabBossBar").Value;
                    labBarTex ??= Request<Texture2D>("Redemption/Textures/BossBars/LabBossBar_Bar");
                    spriteBatch.Draw(labBarTex.Value, drawParams.BarCenter - new Vector2(8, 2), null, Color.White, 0, labBarTex.Size() / 2, 1, 0, 0);
                    break;
                case Nebuleus or Nebuleus2:
                    drawParams.BarTexture = Request<Texture2D>("Redemption/Textures/BossBars/NebBossBar").Value;
                    nebBarTex ??= Request<Texture2D>("Redemption/Textures/BossBars/NebBossBar_Bar");
                    spriteBatch.Draw(nebBarTex.Value, drawParams.BarCenter - new Vector2(8, 2), null, Color.White, 0, nebBarTex.Size() / 2, 1, 0, 0);
                    break;
                case OmegaCleaver or Wielder or Gigapora or Gigapora_ShieldCore or OO or OS:
                    drawParams.BarTexture = Request<Texture2D>("Redemption/Textures/BossBars/OmegaBossBar").Value;
                    break;
                case Thorn:
                    drawParams.BarTexture = Request<Texture2D>("Redemption/Textures/BossBars/ThornBossBar").Value;
                    break;
                case Akka:
                    drawParams.BarTexture = Request<Texture2D>("Redemption/Textures/BossBars/AkkaBossBar").Value;
                    akkaBarTex ??= Request<Texture2D>("Redemption/Textures/BossBars/AkkaBossBar_Bar");
                    spriteBatch.Draw(akkaBarTex.Value, drawParams.BarCenter - new Vector2(14, 4), null, Color.White, 0, akkaBarTex.Size() / 2, 1, 0, 0);
                    break;
                case AncientAutomaton or ChurchAutomaton or EmeraldKnight:
                    drawParams.BarTexture = Request<Texture2D>("Redemption/Textures/BossBars/AncientAutomatonBossBar").Value;
                    break;
                case Warden or VoidVentriloquist:
                    drawParams.BarTexture = Request<Texture2D>("Redemption/Textures/BossBars/WardenBossBar").Value;
                    break;
                case FoolBoss or FoolBoss_P2:
                    drawParams.BarTexture = Request<Texture2D>("Redemption/Textures/BossBars/FoolBossBar").Value;
                    foolBarTex ??= Request<Texture2D>("Redemption/Textures/BossBars/FoolBossBar_Bar");
                    spriteBatch.Draw(foolBarTex.Value, drawParams.BarCenter - new Vector2(2, 7), null, Color.White, 0, foolBarTex.Size() / 2, 1, 0, 0);
                    break;
                case Erhan:
                    drawParams.BarTexture = Request<Texture2D>("Redemption/Textures/BossBars/ErhanBossBar").Value;
                    erhanBarTex ??= Request<Texture2D>("Redemption/Textures/BossBars/ErhanBossBar_Bar");
                    spriteBatch.Draw(erhanBarTex.Value, drawParams.BarCenter - new Vector2(4, 3), null, Color.White, 0, erhanBarTex.Size() / 2, 1, 0, 0);
                    break;
                case Eymen:
                    drawParams.BarTexture = Request<Texture2D>("Redemption/Textures/BossBars/EymenBossBar").Value;
                    eymenBarTex ??= Request<Texture2D>("Redemption/Textures/BossBars/EymenBossBar_Bar");
                    spriteBatch.Draw(eymenBarTex.Value, drawParams.BarCenter - new Vector2(4, 3), null, Color.White, 0, eymenBarTex.Size() / 2, 1, 0, 0);
                    break;
                case Ukko:
                    drawParams.BarTexture = Request<Texture2D>("Redemption/Textures/BossBars/UkkoBossBar").Value;
                    ukkoBarTex ??= Request<Texture2D>("Redemption/Textures/BossBars/UkkoBossBar_Bar");
                    spriteBatch.Draw(ukkoBarTex.Value, drawParams.BarCenter - new Vector2(4, 2), null, Color.White, 0, ukkoBarTex.Size() / 2, 1, 0, 0);
                    break;
                case Keeper:
                    drawParams.BarTexture = Request<Texture2D>("Redemption/Textures/BossBars/KeeperBossBar").Value;
                    keeperBarTex ??= Request<Texture2D>("Redemption/Textures/BossBars/KeeperBossBar_Bar");
                    spriteBatch.Draw(keeperBarTex.Value, drawParams.BarCenter - new Vector2(12, -2), null, Color.White, 0, keeperBarTex.Size() / 2, 1, 0, 0);
                    break;
                case HikariteGem:
                    drawParams.BarTexture = Request<Texture2D>("Redemption/Textures/BossBars/HikariteBossBar").Value;
                    break;
                case Calavia:
                    drawParams.BarTexture = Request<Texture2D>("Redemption/Textures/BossBars/GPBossBar").Value;
                    break;
                case Noza:
                    drawParams.BarTexture = Request<Texture2D>("Redemption/Textures/BossBars/NozaBossBar").Value;
                    nozaBarTex ??= Request<Texture2D>("Redemption/Textures/BossBars/NozaBossBar_Bar");
                    spriteBatch.Draw(nozaBarTex.Value, drawParams.BarCenter - new Vector2(12, 3), null, Color.White, 0, nozaBarTex.Size() / 2, 1, 0, 0);
                    break;
            }
            return base.PreDraw(spriteBatch, npc, ref drawParams);
        }
    }
}