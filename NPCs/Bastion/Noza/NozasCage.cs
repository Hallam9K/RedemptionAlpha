using BetterDialogue.UI;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.UI.Dialect;
using ReLogic.Content;
using Steamworks;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace Redemption.NPCs.Bastion.Noza
{
    public class NozasCage : ModRedeNPC
    {
        public ref float AIState => ref NPC.ai[0];

        public override void SetStaticDefaults()
        {
            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.ActsLikeTownNPC[Type] = true;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Hide = true
            };

            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.friendly = true;
            NPC.dontTakeDamage = true;
            NPC.width = 274;
            NPC.height = 106;
            NPC.lifeMax = 250;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 0;

            DialogueBoxStyle = DEMON;
        }
        public override bool HasTalkButton() => true;
        public override bool HasLeftHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override HangingButtonParams LeftHangingButton(Player player) => new(1);

        public override bool UsesPartyHat() => false;
        public override bool CanTownNPCSpawn(int numTownNPCs) => false;
        public override bool CanChat() => RedeQuest.TemplarsLeft && !NPC.AnyNPCs(NPCType<Noza>());

        public override void AI()
        {
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            if (RedeBossDowned.downedNoza)
                NPC.behindTiles = true;
            else
                NPC.behindTiles = false;

            switch (AIState)
            {
                case -1:
                    if (NPC.ai[1]++ > 20 && NPC.velocity.Y == 0)
                    {
                        if (!Main.dedServ)
                            Main.musicFade[MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossNoza")] = 0f;

                        SoundEngine.PlaySound(CustomSounds.Slam1, NPC.position);
                        SoundEngine.PlaySound(CustomSounds.MetalClank.WithVolume(0.5f), NPC.position);

                        for (int i = 0; i < 60; i++)
                        {
                            int d = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustType<ShinkiteDust>(), 0, -4, Scale: 2);
                            Main.dust[d].fadeIn = 120;

                            Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Smoke, 0, -4);
                        }
                        PunchCameraModifier camPunch = new(NPC.Center, new Vector2(0f, 1f * RedeConfigClient.Instance.ShakeIntensity), 30f, 6f, 30, 1000f, "Noza");
                        Main.instance.CameraModifiers.Add(camPunch);

                        Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 40;

                        AIState = 0;
                        NPC.netUpdate = true;
                    }
                    break;
                case 1:
                    NPC.behindTiles = false;
                    NPC.velocity.Y = -10;

                    SoundEngine.PlaySound(CustomSounds.ChainHit, NPC.Center);
                    if (!NPC.AnyNPCs(NPCType<Noza>()))
                        RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<Noza>());
                    AIState = 2;
                    break;
                case 2:
                    if (NPC.velocity.Y < 0)
                        NPC.behindTiles = false;

                    if (NPC.velocity.Y == 0 || BaseAI.HitTileOnSide(NPC, 3, false))
                    {
                        SoundEngine.PlaySound(CustomSounds.Slam1, NPC.position);

                        for (int i = 0; i < 60; i++)
                        {
                            int d = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustType<ShinkiteDust>(), 0, -4, Scale: 2);
                            Main.dust[d].fadeIn = 120;

                            Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Smoke, 0, -4);
                        }

                        Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 10;

                        AIState = 0;
                        NPC.netUpdate = true;
                    }
                    break;
            }

            Player player = Main.player[NPC.target];

            if (player.InModBiome<BlazingBastionBiome>())
                NPC.DiscourageDespawn(60);
        }
        public override void DrawBehind(int index)
        {
            int noza = NPC.FindFirstNPC(NPCType<Noza>());
            if (noza >= 0 && !Main.npc[noza].behindTiles && NPC.behindTiles)
            {
                NPC.hide = true;
                Main.instance.DrawCacheNPCsBehindNonSolidTiles.Add(index);
            }
            else
            {
                NPC.hide = false;
            }
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            Vector2 origin = texture.Size() / 2;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            spriteBatch.Draw(texture.Value, NPC.Center + new Vector2(0, -11) - screenPos, null, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
            return false;
        }

        public static int TalkID;
        public override string GetChat()
        {
            if (savedLineTimer <= 0)
            {
                TalkID = 0;
                savedLine = string.Empty;
            }

            if (!string.IsNullOrEmpty(savedLine))
                return savedLine;

            Player player = Main.LocalPlayer;
            WeightedRandom<string> chat = new(Main.rand);

            chat.Add(Mod.GetLocalization("Dialogue.Noza.Cage0").Value);
            chat.Add(Mod.GetLocalization("Dialogue.Noza.Cage1").Value);
            chat.Add(Mod.GetLocalization("Dialogue.Noza.Cage2").Value);
            return chat;
        }

        public sealed class RematchButton_NozasCage : ChatButton
        {
            public override double Priority => 110.0;
            public override string Text(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Rematch").Value;
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<NozasCage>() && !RedeGlobalButton.talkActive && RedeWorld.GetAlignment() >= 0;
            public override Color? OverrideColor(NPC npc, Player player) => RedeColor.TextCaution;

            public override void OnClick(NPC npc, Player player)
            {
                Main.CloseNPCChatOrSign();
                npc.ai[0] = 1;
                npc.ai[1] = 0;
                npc.netUpdate = true;
            }
        }
        public sealed class Button0_NozasCage : HangingButtonBase
        {
            public override int NPCType => NPCType<NozasCage>();
            public override int YOffset => 0;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.Noza.CageA0").Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.NozasCage0) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Mod.GetLocalization("Dialogue.Noza.CageA0").Value;
                SaveLine(npc, Main.npcChatText);
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.NozasCage0);
            }
        }
    }
}