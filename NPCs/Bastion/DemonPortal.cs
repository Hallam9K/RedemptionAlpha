using BetterDialogue.UI;
using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.NPCs.Bastion.Balvath;
using Redemption.NPCs.Bastion.Hollowfire;
using Redemption.NPCs.Templar;
using Redemption.UI.ChatUI;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.Localization;

namespace Redemption.NPCs.Bastion
{
    public class DemonPortal : ModRedeNPC
    {
        public override string Texture => "Redemption/Textures/PortalTex";
        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.friendly = false;
            NPC.width = 188;
            NPC.height = 188;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.aiStyle = -1;
            NPC.lifeMax = 999;
            NPC.damage = 0;
            NPC.defense = 0;
            NPC.knockBackResist = 0;
            NPC.noTileCollide = true;
            NPC.alpha = 255;
            NPC.npcSlots = 0;
            NPC.hide = true;
            NPC.behindTiles = true;
            NPC.ShowNameOnHover = false;
        }

        public override void DrawBehind(int index)
        {
            Main.instance.DrawCacheNPCsBehindNonSolidTiles.Add(index);
        }
        public override bool CheckActive() => false;

        bool hasSpawned;
        public override void AI()
        {
            NPC.dontTakeDamage = true;
            NPC.rotation += .03f;
            NPC.velocity *= 0f;
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Player player = Main.player[NPC.target];

            switch (NPC.ai[0])
            {
                default:
                    if (scale < 1)
                        scale += 0.02f;
                    NPC.alpha -= 3;
                    NPC.velocity.Y = -0.3f;
                    if (NPC.alpha <= 0)
                    {
                        NPC.ai[0] = 1;
                        NPC.scale = 1;
                        NPC.alpha = 0;
                        NPC.netUpdate = true;
                    }
                    break;
                case 1:
                    scale = 1;
                    NPC.alpha = 0;
                    NPC.ai[1]++;

                    if (NPC.ai[1] > 1800 || (NPC.ai[3] >= 0 && (!Main.npc[(int)NPC.ai[3]].active || Main.npc[(int)NPC.ai[3]].ai[1] == 0)))
                    {
                        NPC.ai[0] = 2;
                        NPC.ai[1] = 0;
                        NPC.netUpdate = true;
                        break;
                    }

                    #region Pre-Bastion Defending
                    if (RedeQuest.nozaVar == 7 && NPC.ai[1] == 1800 - 90)
                    {
                        SoundEngine.PlaySound(SoundID.DD2_EtherianPortalSpawnEnemy, NPC.position);
                        for (int i = 0; i < 30; i++)
                        {
                            int dust = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<GlowDust>(), 1, 0, 0, default, 0.5f);
                            Main.dust[dust].noGravity = true;
                            Color dustColor = new(Color.OrangeRed.R, Color.OrangeRed.G, Color.OrangeRed.B) { A = 0 };
                            Main.dust[dust].color = dustColor;
                            Main.dust[dust].velocity *= 3f;
                        }
                        for (int i = 0; i < 30; i++)
                        {
                            int dust = Dust.NewDust(NPC.Center - new Vector2(40), 80, 80, DustType<GlowDust>(), 1, 0, 0, default, 2f);
                            Main.dust[dust].noGravity = true;
                            Color dustColor = new(Color.OrangeRed.R, Color.OrangeRed.G, Color.OrangeRed.B) { A = 0 };
                            Main.dust[dust].color = dustColor;
                            Main.dust[dust].velocity *= .5f;
                        }

                        int npc = RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<WarImp>(), 20);
                        (Main.npc[npc].ModNPC as WarImp).Hired = true;
                        Main.npc[npc].netUpdate = true;

                        npc = RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<HollowfireDemon>(), 20);
                        (Main.npc[npc].ModNPC as HollowfireDemon).Hired = true;
                        Main.npc[npc].netUpdate = true;

                        npc = RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<Balvath_DHN>(), 20);
                        (Main.npc[npc].ModNPC as Balvath_DHN).Hired = true;
                        Main.npc[npc].netUpdate = true;

                        for (int i = 0; i < 3; i++)
                        {
                            switch (Main.rand.Next(5))
                            {
                                default:
                                    npc = RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<WarImp>(), 20);
                                    (Main.npc[npc].ModNPC as WarImp).Hired = true;
                                    Main.npc[npc].netUpdate = true;
                                    break;
                                case 1:
                                    npc = RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<HollowfireDemon>(), 20);
                                    (Main.npc[npc].ModNPC as HollowfireDemon).Hired = true;
                                    Main.npc[npc].netUpdate = true;
                                    break;
                                case 2:
                                    npc = RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<Balvath_DHN>(), 20);
                                    (Main.npc[npc].ModNPC as Balvath_DHN).Hired = true;
                                    Main.npc[npc].netUpdate = true;
                                    break;
                                case 3:
                                    npc = RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<ElderBalvath_DHN>(), 20);
                                    (Main.npc[npc].ModNPC as ElderBalvath_DHN).Hired = true;
                                    Main.npc[npc].netUpdate = true;
                                    break;
                                case 4:
                                    if (NPC.AnyNPCs(NPCType<CinderWitness>()))
                                        goto case 3;
                                    npc = RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<CinderWitness>(), 20);
                                    (Main.npc[npc].ModNPC as CinderWitness).Hired = true;
                                    Main.npc[npc].netUpdate = true;
                                    break;
                            }
                        }
                        break;
                    }
                    #endregion

                    if (RedeQuest.eymenVar >= 8 && NPC.ai[1] % 120 == 0 && (RedeQuest.BastionRaidEvent || Main.rand.NextBool(3) || (!hasSpawned && NPC.ai[1] >= 300)))
                    {
                        hasSpawned = true;
                        SoundEngine.PlaySound(SoundID.DD2_EtherianPortalSpawnEnemy, NPC.position);
                        for (int i = 0; i < 30; i++)
                        {
                            int dust = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<GlowDust>(), 1, 0, 0, default, 0.5f);
                            Main.dust[dust].noGravity = true;
                            Color dustColor = new(Color.OrangeRed.R, Color.OrangeRed.G, Color.OrangeRed.B) { A = 0 };
                            Main.dust[dust].color = dustColor;
                            Main.dust[dust].velocity *= 3f;
                        }
                        for (int i = 0; i < 30; i++)
                        {
                            int dust = Dust.NewDust(NPC.Center - new Vector2(40), 80, 80, DustType<GlowDust>(), 1, 0, 0, default, 2f);
                            Main.dust[dust].noGravity = true;
                            Color dustColor = new(Color.OrangeRed.R, Color.OrangeRed.G, Color.OrangeRed.B) { A = 0 };
                            Main.dust[dust].color = dustColor;
                            Main.dust[dust].velocity *= .5f;
                        }

                        if (RedeQuest.BastionRaidEvent)
                        {
                            int groundY = BaseWorldGen.GetFirstTileFloor((int)NPC.Center.X / 16, (int)NPC.Center.Y / 16);
                            Tile tile = Framing.GetTileSafely((int)NPC.Center.X / 16, groundY - 1);
                            if (tile.LiquidAmount > 100)
                            {
                                if (NPC.CountNPCS(NPCType<WarImp>()) < 4)
                                    RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<WarImp>());
                                break;
                            }
                        }

                        switch (Main.rand.Next(5))
                        {
                            default:
                                if (NPC.CountNPCS(NPCType<WarImp>()) < 4)
                                {
                                    RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<WarImp>());
                                    break;
                                }
                                goto case 1;
                            case 1:
                                if (NPC.CountNPCS(NPCType<HollowfireDemon>()) < 1)
                                {
                                    RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<HollowfireDemon>());
                                    break;
                                }
                                goto case 2;
                            case 2:
                                if (NPC.CountNPCS(NPCType<Balvath_DHN>()) < 2)
                                {
                                    RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<Balvath_DHN>());
                                    break;
                                }
                                goto case 3;
                            case 3:
                                if (NPC.CountNPCS(NPCType<ElderBalvath_DHN>()) < 1)
                                {
                                    RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<ElderBalvath_DHN>());
                                }
                                break;
                            case 4:
                                if (Main.rand.NextBool(2))
                                    goto default;
                                if (!NPC.AnyNPCs(NPCType<CinderWitness>()))
                                {
                                    RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<CinderWitness>());
                                }
                                break;
                        }
                    }
                    break;
                case 2:
                    if (scale > 0)
                        scale -= 0.02f;
                    NPC.alpha += 5;
                    NPC.velocity.Y = 0.1f;
                    if (NPC.alpha >= 255 || scale <= 0)
                        NPC.active = false;
                    break;
            }
        }

        protected float scale = .1f;
        Asset<Texture2D> extra;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[NPC.type];

            float scaleScaleForTheScale = 0.9f;
            Color color = Color.Orange;
            if (NPC.ai[2] == 1)
            {
                scaleScaleForTheScale = 0.6f;
                color = Color.DarkRed;
            }

            float scale2 = (NPC.scale + scale) * scaleScaleForTheScale;
            int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.NegativeDye);

            spriteBatch.End();
            spriteBatch.BeginAdditive(true);
            GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);

            spriteBatch.Draw(texture.Value, NPC.Center - Main.screenPosition, NPC.frame, NPC.GetAlpha(color) * .5f, -NPC.rotation, NPC.frame.Size() / 2, scale2 * 1.3f, 0, 0f);

            spriteBatch.Draw(texture.Value, NPC.Center - Main.screenPosition, NPC.frame, NPC.GetAlpha(color), NPC.rotation, NPC.frame.Size() / 2, scale2 * 1.1f, 0, 0f);

            spriteBatch.End();
            spriteBatch.BeginDefault();

            spriteBatch.Draw(texture.Value, NPC.Center - Main.screenPosition, NPC.frame, NPC.GetAlpha(Color.Black), -NPC.rotation, NPC.frame.Size() / 2, scale2 * 0.9f, 0, 0f);

            extra ??= Request<Texture2D>("Redemption/Textures/SpiritPortalTex");
            spriteBatch.Draw(extra.Value, NPC.Center - screenPos, null, Color.OrangeRed.WithAlpha(0) * NPC.Opacity * .4f, NPC.rotation * .8f, extra.Size() / 2, scale2 * 2f, 0, 0f);
            spriteBatch.Draw(extra.Value, NPC.Center - screenPos, null, Color.OrangeRed.WithAlpha(0) * NPC.Opacity * .8f, -NPC.rotation, extra.Size() / 2, scale2 * 1.5f, 0, 0f);
            spriteBatch.Draw(extra.Value, NPC.Center - screenPos, null, Color.OrangeRed.WithAlpha(0) * NPC.Opacity * .8f, -NPC.rotation * 1.5f, extra.Size() / 2, scale2, 0, 0f);
            spriteBatch.Draw(extra.Value, NPC.Center - screenPos, null, Color.OrangeRed.WithAlpha(0) * NPC.Opacity * .6f, -NPC.rotation * 2f, extra.Size() / 2, scale2 * .7f, 0, 0f);
            spriteBatch.Draw(extra.Value, NPC.Center - screenPos, null, Color.OrangeRed.WithAlpha(0) * NPC.Opacity * .4f, -NPC.rotation * 2.5f, extra.Size() / 2, scale2 * .5f, 0, 0f);

            return false;
        }
    }
    public class DemonPortal2 : DemonPortal
    {
        public override string Texture => "Redemption/Textures/PortalTex";
        public override void SetStaticDefaults()
        {
            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.friendly = true;
            NPC.ShowNameOnHover = true;

            DialogueBoxStyle = BLACK;
        }

        public override bool CheckActive() => false;
        public override bool CanChat() => true;

        public override string GetChat()
        {
            return Mod.GetLocalization("Dialogue.DemonPortal").Value;
        }

        public override void AI()
        {
            NPC.dontTakeDamage = true;
            NPC.rotation += .03f;
            NPC.velocity *= 0f;
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            switch (NPC.ai[0])
            {
                default:
                    if (scale < 1)
                        scale += 0.02f;
                    NPC.alpha -= 3;
                    NPC.velocity.Y = -0.3f;
                    if (NPC.alpha <= 0)
                    {
                        NPC.ai[0] = 1;
                        NPC.scale = 1;
                        NPC.alpha = 0;
                        NPC.netUpdate = true;
                    }
                    break;
                case 1:
                    scale = 1;
                    NPC.alpha = 0;
                    NPC.ai[1]++;

                    if (!RedeQuest.DemonHireable)
                    {
                        NPC.ai[0] = 2;
                        NPC.ai[1] = 0;
                        NPC.netUpdate = true;
                    }
                    break;
                case 2:
                    if (scale > 0)
                        scale -= 0.02f;
                    NPC.alpha += 5;
                    NPC.velocity.Y = 0.1f;
                    if (NPC.alpha >= 255 || scale <= 0)
                        NPC.active = false;
                    break;
            }
        }
        public sealed class BeginAmbushButton_DemonPortal : ChatButton
        {
            static bool NotEnoughTemplars => NPC.CountNPCS(NPCType<AnglonTemplar_DHN>()) < 5;

            public override double Priority => 1.0;
            public override string Text(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.BeginAmbush").Value;
            public override string Description(NPC npc, Player player) => NotEnoughTemplars ? Mod.GetLocalization("DialogueBox.NoEnoughTemplars").Value : string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<DemonPortal2>();
            public override Color? OverrideColor(NPC npc, Player player)
            {
                return NotEnoughTemplars ? Color.Gray : RedeColor.QuestMarkerColour;
            }
            public override void OnClick(NPC npc, Player player)
            {
                if (NotEnoughTemplars)
                    return;

                int gemWhoAmI = NPC.FindFirstNPC(NPCType<HikariteGem>());
                if (gemWhoAmI < 0 || !HikariteGem.LandedActive())
                {
                    Main.npcChatText = Mod.GetLocalization("Dialogue.DemonPortalNoGem").Value;
                    return;
                }

                Main.CloseNPCChatOrSign();
                SoundEngine.PlaySound(SoundID.DD2_EtherianPortalSpawnEnemy);

                Main.BlackFadeIn = 255;

                NPC gem = Main.npc[gemWhoAmI];

                Point16 point = gem.Center.ToTileCoordinates16();
                int attempts = 0;
                bool set = false;
                while (attempts++ < 10000 && !set)
                {
                    Point16 offset = RedeHelper.PolarVector(Main.rand.Next(50, 81), Main.rand.NextBool() ? Main.rand.NextFloat(MathHelper.Pi, MathHelper.Pi + MathHelper.PiOver4) : Main.rand.NextFloat(0, -MathHelper.PiOver4)).ToPoint16();
                    if (WorldGen.InWorld((point + offset).X, (point + offset).Y) && !Collision.SolidCollision(new Vector2(((point + offset).X * 16) - 50, ((point + offset).Y * 16) - 50), 100, 100) && (point + offset).Y * 16 < gem.Center.Y)
                    {
                        point += offset;
                        set = true;
                    }
                }

                SoundEngine.PlaySound(SoundID.DD2_EtherianPortalOpen, point.ToWorldCoordinates());
                RedeHelper.SpawnNPC(gem.GetSource_FromAI(), point.X * 16, point.Y * 16, NPCType<DemonPortal>(), ai3: gem.whoAmI);

                player.position = point.ToWorldCoordinates() - (player.Size / 2);

                if (gem.ai[1] == (int)HikariteGem.ActionState.Event)
                    return;

                gem.ai[1] = (int)HikariteGem.ActionState.Event;
                gem.netUpdate = true;

                foreach (NPC demon in Main.ActiveNPCs)
                {
                    if (demon.ModNPC == null)
                        continue;

                    bool hired = false;
                    if (demon.ModNPC is Balvath_DHN balvath && balvath.Hired)
                        hired = true;

                    if (demon.ModNPC is ElderBalvath_DHN elderBalvath && elderBalvath.Hired)
                        hired = true;

                    if (demon.ModNPC is HollowfireDemon hollowfire && hollowfire.Hired)
                        hired = true;

                    if (demon.ModNPC is WarImp warImp && warImp.Hired)
                        hired = true;

                    if (demon.ModNPC is CinderWitness cinderWitness && cinderWitness.Hired)
                        hired = true;

                    if (!hired)
                        continue;

                    demon.position = point.ToWorldCoordinates() - (demon.Size / 2);
                    demon.dontTakeDamage = false;
                    demon.netUpdate = true;
                }
                int minerCount = 0;
                foreach (NPC templar in Main.ActiveNPCs)
                {
                    if (templar.type != NPCType<AnglonTemplar_DHN>())
                        continue;

                    if (templar.ModNPC is AnglonTemplar_DHN templarNPC && templarNPC.SpecialID <= 0 && minerCount++ < 2)
                        templarNPC.IsMiner = true;

                    templar.localAI[0] = (int)AnglonTemplar_DHN.ActionState.MoveToHikarite;
                    templar.netUpdate = true;
                }
                // Random Templar says "HERE THEY COME!!!!"
                List<int> templars = new();
                foreach (NPC templarNPC in Main.ActiveNPCs)
                {
                    if (templarNPC.type == NPCType<AnglonTemplar_DHN>())
                        templars.Add(templarNPC.whoAmI);
                }
                if (templars.Count > 0)
                {
                    int chosenTemplar = Utils.Next(Main.rand, templars);

                    if (Main.npc[chosenTemplar].ModNPC is AnglonTemplar_DHN anglonTemplar)
                    {
                        string specialName = anglonTemplar.SpecialID switch
                        {
                            1 => "Bobert",
                            2 => "David",
                            3 => "Reid",
                            _ => "",
                        };

                        string s1 = Mod.GetLocalization("Cutscene.AnglonicTemplar." + specialName + "HereTheyCome").Value;

                        DialogueChain chain = new();
                        chain.Add(new(Main.npc[chosenTemplar], s1, Color.White, Color.Gray, Buck.voice, .04f, 2f, 1f, true, bubble: Buck.Bubble));
                        ChatUI.Display();
                        ChatUI.Add(chain);
                    }
                }
                //

            }
        }
    }
}