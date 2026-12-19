using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Items.Materials.PreHM;
using Redemption.Items.Usable.Potions;
using Redemption.Items.Weapons.HM.Ritualist;
using Redemption.NPCs.Friendly;
using Redemption.NPCs.PreHM;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.Utilities;

namespace Redemption.NPCs.HM
{
    public class VagrantSpirit_Ferryman : VagrantSpirit
    {
        private static new Asset<Texture2D> back;
        private static new Asset<Texture2D> trail;
        public override void Load()
        {
            if (Main.dedServ)
                return;
            back = Request<Texture2D>(Texture + "_Back");
            trail = Request<Texture2D>(Texture + "_Trail");
        }
        public override void Unload()
        {
            back = null;
            trail = null;
        }

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 4;
            NPCID.Sets.TrailCacheLength[NPC.type] = 10;
            NPCID.Sets.TrailingMode[NPC.type] = 1;

            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Position = new Vector2(20, 10),
                PortraitPositionYOverride = 0,
                PortraitPositionXOverride = 0,
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);

            ElementID.NPCArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.lifeMax = 500;

            HasMask = false;
            HasCloth = false;
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 30; i++)
                {
                    int dust = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.InfernoFork,
                        NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f, Scale: 3);
                    Main.dust[dust].velocity *= 5f;
                    Main.dust[dust].noGravity = true;
                }
            }

            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.InfernoFork,
                NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);
        }

        public override void OnKill()
        {
            RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<LostSoulNPC>(), Main.rand.NextFloat(1.5f, 3f));
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.ByCondition(new LostSoulCondition(), ItemType<LostSoul>()));
            npcLoot.Add(ItemDropRule.Food(ItemType<Soulshake>(), 20));
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.UIInfoProvider = new CustomCollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[Type], false, 5);
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Caverns,

                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.VagrantSpirit_Ferryman"))
            });
        }

        Asset<Texture2D> highlightTex;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            if (!NPC.IsABestiaryIconDummy)
            {
                for (int i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
                {
                    Vector2 oldPos = NPC.oldPos[i];
                    spriteBatch.Draw(trail.Value, oldPos + NPC.Size / 2f - screenPos + new Vector2(0, NPC.gfxOffY), NPC.frame, NPC.GetAlpha(Color.White with { A = 0 }) * 0.1f, oldrot[i], NPC.frame.Size() / 2, NPC.scale, effects, 0);
                }
            }

            Asset<Texture2D> ferryLantern = TextureAssets.Item[ItemType<FerrymansLantern>()];
            spriteBatch.Draw(ferryLantern.Value, LanternPos2() - screenPos, null, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation + (.2f * NPC.spriteDirection) + (float)(Math.Sin((NPC.localAI[0] - 15) / 30) / 4), ferryLantern.Size() / 2 - new Vector2(0, 14), NPC.scale, effects, 0);

            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White with { A = 220 }), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);

            if (showHighlight)
            {
                highlightTex ??= Request<Texture2D>("Redemption/NPCs/PreHM/VagrantSpirit_Highlight");
                spriteBatch.Draw(highlightTex.Value, NPC.Center - screenPos, NPC.frame, NPC.GetAlpha(Color.Yellow), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);

                showHighlight = false;
            }

            if (HasCloth)
                spriteBatch.Draw(back.Value, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White with { A = 200 }), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
            return false;
        }
        public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (!NPC.IsABestiaryIconDummy)
            {
                Texture2D LightGlow = Request<Texture2D>("Redemption/Textures/WhiteFlare").Value;
                float scale = BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, 1.5f, 1.3f, 1.5f);
                Color color = BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, new Color(249, 185, 255), new Color(146, 180, 255), new Color(249, 185, 255));

                Main.spriteBatch.End();
                Main.spriteBatch.BeginAdditive();

                spriteBatch.Draw(LightGlow, LanternPos2() + new Vector2(-4 * NPC.spriteDirection - (float)(Math.Sin((NPC.localAI[0] - 15) / 30) * 4), 19) - screenPos, null, NPC.GetAlpha(color) * 1f, MathHelper.PiOver2, LightGlow.Size() / 2, scale, SpriteEffects.None, 0);

                Main.spriteBatch.End();
                Main.spriteBatch.BeginDefault();
            }
        }
        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (!Main.hardMode)
                return 0f;

            if (spawnInfo.Player.RedemptionAbility().SpiritwalkerActive && !spawnInfo.Player.ZoneTowerNebula && !spawnInfo.Player.ZoneTowerSolar && !spawnInfo.Player.ZoneTowerStardust && !spawnInfo.Player.ZoneTowerVortex)
                return 0.1f;

            if (spawnInfo.PlayerSafe)
                return 0;
            return SpawnCondition.Cavern.Chance * 0.001f;
        }
    }
}