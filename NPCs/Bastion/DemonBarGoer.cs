using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Globals;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.UI.Chat;
using Terraria.Utilities;
using static Redemption.NPCs.Bastion.DemonBartender;

namespace Redemption.NPCs.Bastion
{
    public class DemonBarGoer : ModRedeNPC
    {
        private short HornType;
        private short ClothType;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 9;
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
            NPC.noGravity = true;
            NPC.width = 50;
            NPC.height = 72;
            NPC.lifeMax = 250;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 0;

            HornType = (short)Main.rand.Next(4);
            ClothType = (short)Main.rand.Next(5);

            DialogueBoxStyle = DEMON;
        }

        public override bool UsesPartyHat() => false;
        public override bool CanTownNPCSpawn(int numTownNPCs) => false;
        public override bool CanChat() => true;

        public int DemonType
        {
            get => (int)NPC.ai[0];
            set => NPC.ai[0] = value;
        }
        public override void ModifyTypeName(ref string typeName)
        {
            if (DemonType == 7)
                typeName = Mod.GetLocalization("NPCs.DemonBarGoer.DisplayName2").Value;
        }
        public override void AI()
        {
            if (DemonType == 4)
                Lighting.AddLight(NPC.Center, .8f, .4f, 0f);

            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Player player = Main.player[NPC.target];

            if (player.InModBiome<BlazingBastionBiome>())
                NPC.DiscourageDespawn(60);

            NPC host = Main.npc[(int)NPC.ai[3]];
            if (host == null || !host.active || host.type != NPCType<DemonBartender>())
            {
                NPC.active = false;
            }
        }

        string chatLine = "...";
        public override string GetChat()
        {
            Player player = Main.LocalPlayer;
            WeightedRandom<string> chat = new(Main.rand);

            if (DemonType == 6)
                return Mod.GetLocalization("Dialogue.DemonBarGoer.Imp0").Value;
            else if (DemonType == 7)
            {
                chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.Reid0").Value);
                chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.Reid1").Value);
                return chat;
            }
            if (NPC.ai[1] == 0)
            {
                if (DemonType == 0)
                {
                    chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.Balvath.0").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.Balvath.1").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.Balvath.2").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.Balvath.3").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.Balvath.4").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.Balvath.5").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.Balvath.6").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.Balvath.7").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.Balvath.8").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.Balvath.9").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.Balvath.10").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.Balvath.11").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.Balvath.12").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.Balvath.13").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.Balvath.14").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.Balvath.15").Value);
                    int bartenderID = NPC.FindFirstNPC(NPCType<DemonBartender>());
                    if (bartenderID >= 0)
                    {
                        if (Main.npc[bartenderID].ai[3] == (float)Bartender.Whiskey)
                        {
                            chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.Balvath.16").Value);
                            chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.Balvath.17").Value);
                            chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.Balvath.18").Value);
                        }
                        else
                        {
                            if (!RedeQuest.TemplarsLeft)
                                chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.Balvath.19").Value);
                            chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.Balvath.20").Value);
                            chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.Balvath.21").Value);
                        }
                    }
                }
                else
                {
                    chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.0").Value);
                    if (player.RedemptionPlayerBuff().ChickenForm)
                        chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.1").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.2").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.3").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.4").Value);
                    chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.5").Value);
                    int bartenderID = NPC.FindFirstNPC(NPCType<DemonBartender>());
                    if (bartenderID >= 0)
                    {
                        if (Main.npc[bartenderID].ai[3] == (float)Bartender.Whiskey)
                        {
                            if (!RedeQuest.TemplarsLeft)
                            {
                                chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.6").Value);
                                chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.7").Value);
                            }
                        }
                        else
                        {
                            chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.8").Value);
                            chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.9").Value);
                        }
                    }
                    if (DemonType == 5)
                        chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.Skele0").Value);
                    if (DemonType == 4)
                        chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.Fire0").Value);
                    if (DemonType != 4)
                        chat.Add(Mod.GetLocalization("Dialogue.DemonBarGoer.Horned0").Value);
                }

                chatLine = chat;
                NPC.ai[1] = 1;
                NPC.netUpdate = true;
            }

            return chatLine;
        }

        public override void FindFrame(int frameHeight)
        {
            NPC.frame.X = DemonType;
            switch (DemonType)
            {
                default:
                    int maxFrames = 4;
                    if (DemonType == 0)
                        maxFrames = 8;

                    if (NPC.frame.Y > 0 || DemonType == 4)
                    {
                        if (++NPC.frameCounter >= 10)
                        {
                            NPC.frameCounter = 0;
                            if (++NPC.frame.Y > maxFrames)
                                NPC.frame.Y = 0;
                        }
                    }
                    else
                    {
                        if (++NPC.frameCounter >= 30)
                        {
                            NPC.frameCounter = 0;
                            if (Main.rand.NextBool(6))
                                NPC.frame.Y = 1;
                        }
                    }
                    break;
                case 7:
                    break;
            }
        }

        public override void ModifyHoverBoundingBox(ref Rectangle boundingBox)
        {
            boundingBox = NPC.Hitbox;
        }

        Asset<Texture2D> clothTex;
        Asset<Texture2D> hornsTex;
        Asset<Texture2D> glowTex;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            glowTex ??= Request<Texture2D>(Texture + "_Glow");

            Rectangle frame = texture.Frame(8, 9, NPC.frame.X, NPC.frame.Y);
            Vector2 origin = frame.Size() / 2;
            Vector2 pos = NPC.Center - new Vector2(0, -1);
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            spriteBatch.Draw(texture.Value, pos - screenPos, frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
            spriteBatch.Draw(glowTex.Value, pos - screenPos, frame, Color.White, NPC.rotation, origin, NPC.scale, effects, 0);
            if (NPC.frame.X == 0)
            {
                clothTex ??= Request<Texture2D>(Texture + "_Cloth");
                hornsTex ??= Request<Texture2D>(Texture + "_Horns");

                frame = clothTex.Frame(1, 3, 0, ClothType);
                origin = frame.Size() / 2;
                spriteBatch.Draw(clothTex.Value, pos + new Vector2(0, -5) - screenPos, frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);

                frame = hornsTex.Frame(1, 4, 0, HornType);
                origin = frame.Size() / 2;
                spriteBatch.Draw(hornsTex.Value, pos + new Vector2(0, -35) - screenPos, frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
            }
            return false;
        }
    }
}