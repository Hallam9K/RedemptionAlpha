using BetterDialogue.UI;
using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Items.Weapons.PreHM.Summon;
using Redemption.UI.Dialect;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Friendly
{
    public class CloakedSpectre : ModRedeNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 4;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.ActsLikeTownNPC[Type] = true;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;

            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new();
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.friendly = true;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.width = 52;
            NPC.height = 64;
            NPC.lifeMax = 250;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0f;
            SpawnModBiomes = new int[1] { GetInstance<SpiritRealmBiome>().Type };

            DialogueBoxStyle = CAVERN;
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.UIInfoProvider = new TownNPCUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[Type]);
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Caverns,
                new FlavorTextBestiaryInfoElement(Mod.GetLocalization("Bestiary.CloakedSpectre").Value)
            });
        }

        public override bool HasLeftHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override HangingButtonParams LeftHangingButton(Player player) => new(5);
        public override string HasPortrait(Player player) => "Spirit";

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CanHitNPC(NPC target) => false;
        public override bool CheckActive() => false;
        public override void AI()
        {
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Player player = Main.player[NPC.target];

            if (!Main.LocalPlayer.RedemptionAbility().SpiritwalkerActive)
            {
                NPC.alpha += 10;
                if (NPC.alpha >= 255)
                {
                    bool oneActive = false;
                    for (int i = 0; i < Main.maxPlayers; i++)
                    {
                        Player player2 = Main.player[i];
                        if (!player2.active || player2.dead || !player2.RedemptionAbility().SpiritwalkerActive)
                            continue;

                        oneActive = true;
                    }
                    if (!oneActive)
                        NPC.active = false;
                }
                return;
            }
            else
            {
                if (NPC.ai[0] >= 2 && NPC.alpha > 0)
                    NPC.alpha -= 10;
            }

            NPC.LookAtEntity(player);

            NPC.alpha += Main.rand.Next(-10, 11);
            NPC.alpha = (int)MathHelper.Clamp(NPC.alpha, 40, 60);
            NPC.position.Y += (float)Math.Sin(NPC.localAI[0]++ / 15) / 3;
        }
        public override void FindFrame(int frameHeight)
        {
            NPC.frameCounter++;
            if (NPC.frameCounter >= 10)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y >= 4 * frameHeight)
                    NPC.frame.Y = 0;
            }
        }
        public static bool request;
        public override bool CanChat() => true;
        public override string GetChat()
        {
            return Language.GetTextValue("Mods.Redemption.Dialogue.CloakedSpectre." + (Main.rand.Next(9) + 1));
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White with { A = 100 }), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);
            return false;
        }
        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (NPC.AnyNPCs(NPC.type))
                return 0;

            if (spawnInfo.Player.RedemptionAbility().SpiritwalkerActive && !spawnInfo.Player.ZoneTowerNebula && !spawnInfo.Player.ZoneTowerSolar && !spawnInfo.Player.ZoneTowerStardust && !spawnInfo.Player.ZoneTowerVortex)
                return 0.3f;
            return 0;
        }
    }
    public class CruxButton_CloakedSpectre : ChatButton
    {
        public override double Priority => 90.0;
        private readonly int[] cruxCards = new int[5] { ItemType<CruxCardAnglonSkeletons>(), ItemType<CruxCardGathicSkeletons>(), ItemType<CruxCardSkeleton>(), ItemType<CruxCardSkeletonAssassin>(), ItemType<CruxCardTied>() };
        public override string Text(NPC npc, Player player)
        {
            if (!Main.LocalPlayer.RedemptionAbility().SpiritwalkerActive)
                return "???";
            bool offering = true;
            for (int i = 0; i < cruxCards.Length; i++)
            {
                if (!player.HasItem(cruxCards[i]))
                {
                    offering = false;
                    break;
                }
            }
            return CloakedSpectre.request && offering ? Language.GetTextValue("Mods.Redemption.DialogueBox.CloakedSpectre.Offer") : Language.GetTextValue("Mods.Redemption.DialogueBox.Crux");
        }
        public override string Description(NPC npc, Player player) => string.Empty;
        public override bool IsActive(NPC npc, Player player) => !RedeGlobalButton.talkActive && npc.type == NPCType<CloakedSpectre>() && !Main.LocalPlayer.HasItem(ItemType<CruxCardRaveyard>());
        public override Color? OverrideColor(NPC npc, Player player)
        {
            if (!Main.LocalPlayer.RedemptionAbility().SpiritwalkerActive)
                return Color.Gray;

            float mouseTextColorFactor = Main.mouseTextColor / 255f;
            return new((byte)(180 * mouseTextColorFactor), (byte)(255 * mouseTextColorFactor), (byte)(255 * mouseTextColorFactor), Main.mouseTextColor);
        }
        public override void OnClick(NPC npc, Player player)
        {
            if (!Main.LocalPlayer.RedemptionAbility().SpiritwalkerActive)
                return;
            SoundEngine.PlaySound(SoundID.Chat);

            bool hasCrux = true;
            for (int i = 0; i < cruxCards.Length; i++)
            {
                if (!player.HasItem(cruxCards[i]))
                {
                    hasCrux = false;
                    break;
                }
            }
            if (CloakedSpectre.request && hasCrux)
            {
                if (player.ConsumeItem(cruxCards[0]) && player.ConsumeItem(cruxCards[1]) && player.ConsumeItem(cruxCards[2]) && player.ConsumeItem(cruxCards[3]) && player.ConsumeItem(cruxCards[4]))
                {
                    Main.LocalPlayer.QuickSpawnItem(npc.GetSource_Loot(), ItemType<CruxCardRaveyard>());
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.CloakedSpectre.CruxDialogue");
                    Main.npcChatCornerItem = ItemType<CruxCardRaveyard>();
                }
            }
            else
                Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.CloakedSpectre.OfferCruxDialogue");
            CloakedSpectre.request = true;
        }
    }
    public class HintButton_CloakedSpectre : ChatButton
    {
        public override string Text(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.CloakedSpectre.Hint");
        public override bool IsActive(NPC npc, Player player) => !RedeGlobalButton.talkActive && npc.type == NPCType<CloakedSpectre>() && !Main.LocalPlayer.HasItem(ItemType<CruxCardRaveyard>());
        public override double Priority => 6.0;
        public override void OnClick(NPC npc, Player player)
        {
            Main.npcChatCornerItem = 0;
            RedeGlobalButton.talkActive = true;
            SoundEngine.PlaySound(SoundID.MenuTick);
        }
    }
    public class Hint0Button_CloakedSpectre : ChatButton
    {
        public override double Priority => 200.0;
        public override void ModifyPosition(NPC npc, Player player, ref Vector2 position)
        {
            int textLength = (int)FontAssets.MouseText.Value.MeasureString(ChatButtonLoader.GetText(this, npc, player)).X;
            position.X = (Main.screenWidth / 2) - 150 - (textLength / 2);
            position.Y += 56;
        }
        public override string Text(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.CloakedSpectre.Hint0");
        public override bool IsActive(NPC npc, Player player) => RedeGlobalButton.talkActive && npc.type == NPCType<CloakedSpectre>();
        public override void OnClick(NPC npc, Player player)
        {
            SoundEngine.PlaySound(SoundID.Chat);
            Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.CloakedSpectre.HintDuo");
        }
    }
    public class Hint1Button_CloakedSpectre : ChatButton
    {
        public override double Priority => 200.0;
        public override void ModifyPosition(NPC npc, Player player, ref Vector2 position)
        {
            int textLength = (int)FontAssets.MouseText.Value.MeasureString(ChatButtonLoader.GetText(this, npc, player)).X;
            position.X = (Main.screenWidth / 2) - 150 - (textLength / 2);
            position.Y += 56 + 46;
        }
        public override string Text(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.CloakedSpectre.Hint1");
        public override bool IsActive(NPC npc, Player player) => RedeGlobalButton.talkActive && npc.type == NPCType<CloakedSpectre>();
        public override void OnClick(NPC npc, Player player)
        {
            SoundEngine.PlaySound(SoundID.Chat);
            Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.CloakedSpectre.HintAnglic");
        }
    }
    public class Hint2Button_CloakedSpectre : ChatButton
    {
        public override double Priority => 200.0;
        public override void ModifyPosition(NPC npc, Player player, ref Vector2 position)
        {
            int textLength = (int)FontAssets.MouseText.Value.MeasureString(ChatButtonLoader.GetText(this, npc, player)).X;
            position.X = (Main.screenWidth / 2) - 150 - (textLength / 2);
            position.Y += 56 + (46 * 2);
        }
        public override string Text(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.CloakedSpectre.Hint2");
        public override bool IsActive(NPC npc, Player player) => RedeGlobalButton.talkActive && npc.type == NPCType<CloakedSpectre>();
        public override void OnClick(NPC npc, Player player)
        {
            SoundEngine.PlaySound(SoundID.Chat);
            Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.CloakedSpectre.HintGathic");
        }
    }
    public class Hint3Button_CloakedSpectre : ChatButton
    {
        public override double Priority => 200.0;
        public override void ModifyPosition(NPC npc, Player player, ref Vector2 position)
        {
            int textLength = (int)FontAssets.MouseText.Value.MeasureString(ChatButtonLoader.GetText(this, npc, player)).X;
            position.X = (Main.screenWidth / 2) - 150 - (textLength / 2);
            position.Y += 56 + (46 * 3);
        }
        public override string Text(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.CloakedSpectre.Hint3");
        public override bool IsActive(NPC npc, Player player) => RedeGlobalButton.talkActive && npc.type == NPCType<CloakedSpectre>();
        public override void OnClick(NPC npc, Player player)
        {
            SoundEngine.PlaySound(SoundID.Chat);
            Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.CloakedSpectre.HintAssassin");
        }
    }
    public class Hint4Button_CloakedSpectre : ChatButton
    {
        public override double Priority => 200.0;
        public override void ModifyPosition(NPC npc, Player player, ref Vector2 position)
        {
            int textLength = (int)FontAssets.MouseText.Value.MeasureString(ChatButtonLoader.GetText(this, npc, player)).X;
            position.X = (Main.screenWidth / 2) - 150 - (textLength / 2);
            position.Y += 56 + (46 * 4);
        }
        public override string Text(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.CloakedSpectre.Hint4");
        public override bool IsActive(NPC npc, Player player) => RedeGlobalButton.talkActive && npc.type == NPCType<CloakedSpectre>();
        public override void OnClick(NPC npc, Player player)
        {
            SoundEngine.PlaySound(SoundID.Chat);
            Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.CloakedSpectre.HintAsher");
        }
    }
}