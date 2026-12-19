using BetterDialogue.UI;
using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Globals.Players;
using Redemption.Globals.UI;
using Redemption.Textures;
using Redemption.UI.CookingMinigame;
using Redemption.UI.Dialect;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using static Redemption.UI.CookingMinigame.CookingMinigameNPC;

namespace Redemption.NPCs.Templar
{
    [AutoloadHead]
    public class TemplarChef : AnglonTemplar_DHN
    {
        public static int HeadIndex2;
        public override void Load()
        {
            // Adds our Shimmer Head to the NPCHeadLoader.
            HeadIndex2 = Mod.AddNPCHeadTexture(Type, Texture + "_Head2");
        }

        public override string Texture => "Redemption/NPCs/Templar/TemplarChef_DHN";
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 17;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.UsesNewTargetting[Type] = true;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;
            NPCID.Sets.AllowDoorInteraction[Type] = true;

            NPCID.Sets.DangerDetectRange[Type] = 200;
            NPCID.Sets.TrailCacheLength[NPC.type] = 6;
            NPCID.Sets.TrailingMode[NPC.type] = 1;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Velocity = 1 };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.townNPC = true;
            if (RedeWorld.templarChefMovedIn)
                TownNPCStayingHomeless = false;
            else
                TownNPCStayingHomeless = true;
            NPC.friendly = true;
            NPC.width = 32;
            NPC.height = 48;
            NPC.damage = 100;
            NPC.defense = 80;
            NPC.lifeMax = 8000;
            NPC.knockBackResist = 0.3f;
            NPC.npcSlots = 0;
            NPC.aiStyle = NPCAIStyleID.Passive;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.PlayerKilled with { Pitch = .1f };
            AnimationType = NPCID.Guide;
            NPC.dontTakeDamage = true;
            SpawnModBiomes = new int[1] { GetInstance<TemplarCampBiome>().Type };

            DialogueBoxStyle = EPIDOTRA;

            NPC.Redemption().visionRange = 1400;

            SetFrameCounts(14, 3, 3, 3);
            SetOrigins(new(0, 5), new(0, 10), new(0, -12), new(0, -12)); // Weapon Held Position - (4, 20) (-2, 20)
        }
        public override bool HasTalkButton() => RedeWorld.GetAlignment() >= 0;
        public override bool HasLeftHangingButton(Player player) => RedeGlobalButton.talkActive;
        public override HangingButtonParams LeftHangingButton(Player player) => new(RedeWorld.templarChefMovedIn ? 1 : 2);

        // Town NPC
        public override ITownNPCProfile TownNPCProfile() => new TemplarChefProfile();
        public override bool CanTownNPCSpawn(int numTownNPCs)
        {
            return RedeWorld.templarChefMovedIn;
        }
        public override bool CheckConditions(int left, int right, int top, int bottom)
        {
            for (int x = left; x <= right; x++)
            {
                for (int y = top; y <= bottom; y++)
                {
                    int type = Main.tile[x, y].TileType;
                    if (type == TileID.CookingPots)
                        return true;
                }
            }
            return false;
        }
        public override int? PickEmote(Player closestPlayer, List<int> emoteList, WorldUIAnchor otherAnchor)
        {
            emoteList.Add(EmoteID.EmoteScowl);
            emoteList.Add(EmoteID.Peckish);
            emoteList.Add(EmoteID.ItemSoup);
            emoteList.Add(EmoteID.ItemCookedFish);
            emoteList.Add(EmoteID.ItemBeer);
            emoteList.Add(EmoteID.ItemAle);
            emoteList.Add(EmoteID.PartyCake);
            emoteList.Add(EmoteID.CritterMouse);
            return base.PickEmote(closestPlayer, emoteList, otherAnchor);
        }
        //

        public override bool CanChat() => !RedeQuest.BastionDefendEvent && !UISystem.IsActive<CookingMinigameUI>();
        public override bool CheckActive()
        {
            return false;
        }
        public override List<string> SetNPCNameList()
        {
            return new List<string> { "Jacob" };
        }

        public override bool PreAI()
        {
            if (RedeBossDowned.downedEymen)
            {
                NPC.active = false;
                return false;
            }
            TownNPCStayingHomeless = !RedeWorld.templarChefMovedIn;
            return base.PreAI();
        }

        public static int TalkID;
        public static int CurrentTalk;
        public override string GetChat()
        {
            if (savedLineTimer <= 0)
            {
                TalkID = 0;
                savedLine = string.Empty;
            }
            if (TalkID <= 0)
                CurrentTalk = 0;

            if (!string.IsNullOrEmpty(savedLine))
                return savedLine;

            Player player = Main.LocalPlayer;
            if (RedeWorld.GetAlignment() < 0)
            {
                if (DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.EymenSpoken))
                    return Mod.GetLocalization("Dialogue.TemplarChef.Chat0BadB").Value;
                else
                    return Mod.GetLocalization("Dialogue.TemplarChef.Chat0Bad").Value;
            }

            if (!DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.TemplarChefSpoken))
            {
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.TemplarChefSpoken);
                if (RedeQuest.AfterSewers)
                    return Language.GetTextValue("Mods.Redemption.Dialogue.TemplarChef.Chat0Late");
                return Language.GetTextValue("Mods.Redemption.Dialogue.TemplarChef.Chat0");
            }

            // Finished Meal Prep
            if (player.RedemptionQuest().mealPrepVar == 4)
            {
                player.RedemptionQuest().mealPrepVar = 5;

                string s = Language.GetTextValue("Mods.Redemption.Dialogue.TemplarChef.CookFinishGood");
                if (player.RedemptionQuest().mealPrepScore >= 0.9f)
                    s = Language.GetTextValue("Mods.Redemption.Dialogue.TemplarChef.CookFinishGreat");
                else if (player.RedemptionQuest().mealPrepScore <= 0.3f)
                    s = Language.GetTextValue("Mods.Redemption.Dialogue.TemplarChef.CookFinishBad");

                player.RedemptionQuest().mealPrepScore = 1;
                return s;
            }
            if (player.RedemptionQuest().mealPrepVar == 3 && ExclaimMarkNPC.HasMealItem(player))
            {
                string s = Language.GetTextValue("Mods.Redemption.Dialogue.TemplarChef.CookFail" + Main.rand.Next(3));
                if (player.RedemptionQuest().mealPrepScore2 >= 0.9f)
                    s = Language.GetTextValue("Mods.Redemption.Dialogue.TemplarChef.CookWin" + Main.rand.Next(3));
                else if (player.RedemptionQuest().mealPrepScore2 >= 0.5f && player.RedemptionQuest().mealPrepScore2 < 0.9f)
                    s = Language.GetTextValue("Mods.Redemption.Dialogue.TemplarChef.CookGood" + Main.rand.Next(3));
                else if (player.RedemptionQuest().mealPrepScore2 >= 0.3f && player.RedemptionQuest().mealPrepScore2 < 0.5f)
                    s = Language.GetTextValue("Mods.Redemption.Dialogue.TemplarChef.CookBad" + Main.rand.Next(3));
                return s;
            }
            if (RedeQuest.AfterSewers)
            {
                if (RedeWorld.templarChefMovedIn && NPC.homeless)
                    return Language.GetTextValue("Mods.Redemption.Dialogue.TemplarChef.Chat5");

                if (!RedeWorld.templarChefMovedIn && Main.rand.NextBool(2))
                    return Language.GetTextValue("Mods.Redemption.Dialogue.TemplarChef.Chat6");
                if (Main.rand.NextBool(3))
                    return Language.GetTextValue("Mods.Redemption.Dialogue.TemplarChef.Chat4");
                return Language.GetTextValue("Mods.Redemption.Dialogue.TemplarChef.Chat3");
            }
            if (player.RedemptionQuest().mealPrepCount >= 2)
                return Language.GetTextValue("Mods.Redemption.Dialogue.TemplarChef.Chat2");
            return Language.GetTextValue("Mods.Redemption.Dialogue.TemplarChef.Chat1");
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,

                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.TemplarChef")),
            });
        }
        protected override void SetHeldOffset()
        {
            HeldOffset[0] = ArmsFrame[0] switch
            {
                1 => new(2, 0),
                2 => new(2, -4),
                _ => Vector2.Zero,
            };
            HeldOffset[1] = ArmsFrame[1] switch
            {
                1 => new(4, 0),
                2 => new(8, -4),
                _ => Vector2.Zero,
            };
        }
        protected override void SetTiltedBodyOffset()
        {
            _tiltedBodyOffset = BodyFrame switch
            {
                0 => 4,
                2 => -4,
                _ => 0,
            };
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            SpriteEffects effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Vector2 pos = NPC.Center + new Vector2(0, 2) - screenPos;
            if (AIState is ActionState.KnockedDown)
            {
                Asset<Texture2D> stars = CommonTextures.StunVisual;
                Rectangle starsRect = stars.Frame(1, 4, 0, starsFrame);
                Vector2 starsOrigin = starsRect.Size() / 2;

                pos = NPC.Center + new Vector2(0, 16) - screenPos;

                spriteBatch.Draw(stars.Value, NPC.Center - new Vector2(-24 * NPC.spriteDirection, 10) - screenPos, starsRect, NPC.GetAlpha(drawColor), 0, starsOrigin, NPC.scale, effects, 0);
            }

            if (NPC.frame.Y == 504 && NPC.velocity.X == 0)
            {
                NPC.SitDown(NPC.Bottom.ToTileCoordinates(), out int _, out Vector2 bottom);
                pos = bottom + new Vector2(0, -NPC.height + 4 + 2) - screenPos;
            }

            int bobOffset = LegsFrame switch
            {
                6 or 7 or 8 or 13 or 14 or 15 => -2,
                _ => 0,
            };
            SetTiltedBodyOffset();
            SetHeldOffset();
            SetHeldRotationOffset();
            SetBodyParams(new Vector2(0, bobOffset), new Rectangle(0, (BodyFrame * 24) + 176, 56, 24));
            SetHeadParams(new Vector2(0, -19), new Rectangle(0, HeadFrame * 20, 56, 20));
            SetLegsParams(texture.Frame(2, 17, 1, LegsFrame));
            SetArmsParams(
                new Vector2(6, -16), new Rectangle(0, (ArmsFrame[0] * 32) + 80, 28, 32),
                new Vector2(-8, -16), new Rectangle(28, (ArmsFrame[1] * 32) + 80, 28, 32));

            if (AfterimageOpacity > 0)
            {
                for (int i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
                {
                    DrawDynamicNPC(spriteBatch, texture, screenPos, NPC.GetAlpha(drawColor) * AfterimageOpacity * ((NPC.oldPos.Length - i) / (float)NPC.oldPos.Length), oldPos[i] + new Vector2(0, 2) - screenPos, oldRot[i]);
                }
            }
            DrawDynamicNPC(spriteBatch, texture, screenPos, NPC.ColorTintedAndOpacity(drawColor), pos, NPC.rotation);

            // Hat
            Rectangle frame = new(0, (HatFrame * 22) + 248, 56, 22);
            Vector2 origin = frame.Size() / 2 + new Vector2(-2 * NPC.spriteDirection, 18);
            spriteBatch.Draw(texture.Value, pos + HeadPos, frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation + HeadRotation, origin, NPC.scale, effects, 0);

            //spriteBatch.Draw(TextureAssets.BlackTile.Value, new Vector2(Weapon[1].Left(), Weapon[1].Top()) - Main.screenPosition, new Rectangle((int)Weapon[1].Left(), (int)Weapon[1].Top(), Weapon[1].Hitbox.X, Weapon[1].Hitbox.Y), Color.Red * .5f);
            return false;
        }

        #region Buttons
        public sealed class Button0_TemplarChef : HangingButtonBase
        {
            public override int NPCType => NPCType<TemplarChef>();
            public override int YOffset => 0;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive;
            public override bool DisableText(NPC npc) => CurrentTalk != 0 && CurrentTalk != 1;

            public override string NewText(NPC npc, Player player)
            {
                if (RedeWorld.templarChefMovedIn)
                    return Mod.GetLocalization("DialogueBox.TemplarChef.C0").Value;

                if (RedeQuest.AfterSewers && TalkID == 1)
                    return Mod.GetLocalization("DialogueBox.TemplarChef.A1B").Value;

                return Mod.GetLocalization("DialogueBox.TemplarChef.A" + TalkID).Value;
            }
            public override Color? NewColor(NPC npc, Player player)
            {
                if (RedeWorld.templarChefMovedIn)
                    return DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.TemplarChef2) ? Color.Gray : null;

                return DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.TemplarChef0) ? Color.Gray : null;
            }

            public override void NewOnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                if (RedeWorld.templarChefMovedIn)
                {
                    Main.npcChatText = Mod.GetLocalization("Dialogue.TemplarChef.C0").Value;
                    SaveLine(npc, Main.npcChatText);
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.TemplarChef0);
                    return;
                }
                CurrentTalk = 1;
                int maxLines = 2;
                string s = "Dialogue.TemplarChef.A" + TalkID;
                if (RedeQuest.AfterSewers)
                    s += "B";

                Main.npcChatText = Mod.GetLocalization(s).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.TemplarChef0);
                    CurrentTalk = 0;
                    TalkID = 0;
                }
            }
        }
        public sealed class Button1_TemplarChef : HangingButtonBase
        {
            public override int NPCType => NPCType<TemplarChef>();
            public override int YOffset => 1;
            public override bool ActiveRequirements(NPC npc) => RedeGlobalButton.talkActive && !RedeWorld.templarChefMovedIn;
            public override bool DisableText(NPC npc) => CurrentTalk != 0 && CurrentTalk != 2;

            public override string NewText(NPC npc, Player player) => Mod.GetLocalization("DialogueBox.TemplarChef.B" + TalkID).Value;
            public override Color? NewColor(NPC npc, Player player) => DialoguePlayer.GetTalkStateLocal(DialoguePlayer.TalkType.TemplarChef1) ? Color.Gray : null;

            public override void NewOnClick(NPC npc, Player player)
            {
                CurrentTalk = 2;
                SoundEngine.PlaySound(SoundID.Chat);
                int maxLines = 2;
                Main.npcChatText = Mod.GetLocalization("Dialogue.TemplarChef.B" + TalkID).Value;
                SaveLine(npc, Main.npcChatText);
                TalkID++;
                if (TalkID >= maxLines)
                {
                    DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.TemplarChef1);
                    CurrentTalk = 0;
                    TalkID = 0;
                }
            }
        }
        public sealed class HomeButton_TemplarChef : ChatButton
        {
            public override double Priority => 120.0;
            public override string Text(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.OfferHome");
            public override string Description(NPC npc, Player player) => Language.GetTextValue("Mods.Redemption.DialogueBox.OfferHomeDesc");
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<TemplarChef>() && RedeQuest.TemplarsLeft && !RedeGlobalButton.talkActive && !RedeWorld.templarChefMovedIn;

            public override Color? OverrideColor(NPC npc, Player player) => RedeColor.TextCaution;

            public override void OnClick(NPC npc, Player player)
            {
                SoundEngine.PlaySound(SoundID.Chat);
                Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.TemplarChef.Home");

                if (!RedeWorld.templarChefMovedIn)
                {
                    npc.homeless = true;
                    npc.homeTileX = -1;
                    npc.homeTileY = -1;
                    npc.ModNPC.TownNPCStayingHomeless = false;
                    npc.netUpdate = true;

                    RedeWorld.templarChefMovedIn = true;
                    RedeWorld.SyncData();
                }
            }
        }
        public sealed class CookButton : ChatButton
        {
            public override double Priority => 110.0;
            public override string Text(NPC npc, Player player)
            {
                if (player.RedemptionQuest().mealPrepVar > 2)
                    return Language.GetTextValue("Mods.Redemption.DialogueBox.TemplarChef.Cook");
                if (player.RedemptionQuest().mealPrepVar == 2)
                    return Language.GetTextValue("Mods.Redemption.DialogueBox.TemplarChef.Cook3");
                return AskedTemplarCount() > 0 ? Language.GetTextValue("Mods.Redemption.DialogueBox.TemplarChef.Cook2") : Language.GetTextValue("Mods.Redemption.DialogueBox.TemplarChef.Cook");
            }
            public override string Description(NPC npc, Player player) => string.Empty;
            public override bool IsActive(NPC npc, Player player) => npc.type == NPCType<TemplarChef>() && !RedeGlobalButton.talkActive && RedeWorld.GetAlignment() >= 0 && ((!RedeQuest.TemplarsLeft && NPC.AnyNPCs(NPCType<AnglonTemplar_DHN>())) || RedeWorld.templarChefMovedIn);
            public override Color? OverrideColor(NPC npc, Player player) => (!Main.dayTime && player.RedemptionQuest().mealPrepVar < 2) || RedeQuest.BastionRaidEvent || player.RedemptionQuest().mealPrepVar >= 3 ? Color.Gray :
                (player.RedemptionQuest().mealPrepVar < 1 || !AskedAllTemplars() ? null : RedeColor.QuestMarkerColour);

            public static int AskedTemplarCount()
            {
                int count = 0;
                foreach (NPC npc in Main.ActiveNPCs)
                {
                    if (npc.TryGetGlobalNPC(out CookingMinigameNPC cookingNPC) && cookingNPC.askedFood)
                    {
                        count++;
                        continue;
                    }
                }
                return count;
            }
            public static bool AskedAllTemplars()
            {
                if (RedeQuest.TemplarsLeft && RedeWorld.templarChefMovedIn)
                    return true;

                int maxCount = NPC.CountNPCS(NPCType<AnglonTemplar_DHN>()) + NPC.CountNPCS(NPCType<TemplarSmith>()) + NPC.CountNPCS(NPCType<TemplarPriest>());
                return AskedTemplarCount() >= maxCount;
            }

            public override void OnClick(NPC npc, Player player)
            {
                // After moving in
                #region Moved In
                if (RedeQuest.TemplarsLeft && RedeWorld.templarChefMovedIn)
                {
                    if (player.RedemptionQuest().mealPrepVar >= 3)
                    {
                        SoundEngine.PlaySound(SoundID.Chat);
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.TemplarChef.CookHelpedAlready");
                        return;
                    }
                    if (player.RedemptionQuest().mealPrepVar == 2)
                    {
                        if (UISystem.IsActive<CookingMinigameUI>())
                            return;
                        Main.CloseNPCChatOrSign();
                        Main.playerInventory = false;
                        FadeEffect.StartFadeIn(.098, true);

                        // Do Minigame
                        if (!Main.dedServ)
                            UISystem.GetState<CookingMinigameUI>().DisplayCookingMinigame(player.RedemptionQuest().mealPrepFoodType);
                        return;
                    }
                    SoundEngine.PlaySound(SoundID.Chat);
                    if (!Main.dayTime)
                    {
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.TemplarChef.CookNight2");
                        return;
                    }
                    if (player.RedemptionQuest().mealPrepVar < 2)
                    {
                        player.RedemptionQuest().mealPrepVar = 2;
                        player.RedemptionQuest().mealPrepFoodType = (byte)Main.rand.Next(3);
                    }

                    bool foundOrder = false;
                    foreach (NPC townNPC in Main.ActiveNPCs)
                    {
                        if (!townNPC.townNPC || townNPC.aiStyle != NPCAIStyleID.Passive || NPCID.Sets.IsTownPet[townNPC.type] || townNPC.type == NPCType<TemplarChef>() || NPCSets.NoChefOrder[townNPC.type])
                            continue;

                        if (!townNPC.Hitbox.Intersects(new Rectangle((int)player.Center.X - (240 / 2 * 16), (int)player.Center.Y - (135 / 2 * 16), 240 * 16, 135 * 16)))
                            continue;

                        if (!townNPC.TryGetGlobalNPC(out CookingMinigameNPC cookingNPC))
                            continue;

                        cookingNPC.wantedIngredients.Clear();
                        cookingNPC.askedFood = true;

                        Ingredients firstIngredient;
                        Ingredients lastIngredient;
                        switch (player.RedemptionQuest().mealPrepFoodType)
                        {
                            default:
                                firstIngredient = Ingredients.Mutton;
                                lastIngredient = Ingredients.Celery;
                                break;
                            case 1:
                                firstIngredient = Ingredients.Cheese;
                                lastIngredient = Ingredients.Bacon;
                                break;
                            case 2:
                                firstIngredient = Ingredients.Lettuce2;
                                lastIngredient = Ingredients.DriedBerries;
                                break;
                        }

                        int amt = Main.rand.Next(3, 5);
                        if (Main.rand.NextBool(5))
                            amt = Main.rand.Next(1, 3);
                        else if (Main.rand.NextBool(5))
                            amt = 5;

                        for (int i = 0; i < amt; i++)
                        {
                            Ingredients choice;
                            choice = (Ingredients)Main.rand.Next((int)firstIngredient, (int)(lastIngredient + 1));
                            cookingNPC.wantedIngredients.Add(choice);
                        }

                        foundOrder = true;

                        player.RedemptionQuest().mealPrepScore = 1;
                        player.RedemptionQuest().mealPrepScore2 = 1;
                        cookingNPC.foodScore = 1;
                        cookingNPC.recievedIngredients.Clear();
                    }
                    if (!foundOrder)
                    {
                        player.RedemptionQuest().mealPrepVar = 0;

                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.TemplarChef.CookNoNPCs");
                        return;
                    }

                    string mealtime2 = Mod.GetLocalization("Dialogue.TemplarChef.CookBreakfast").Value;
                    if (Main.time < 54000 * .75f && Main.time > 54000 * .25f)
                        mealtime2 = Mod.GetLocalization("Dialogue.TemplarChef.CookLunch").Value;
                    else if (Main.time >= 54000 * .75f)
                        mealtime2 = Mod.GetLocalization("Dialogue.TemplarChef.CookDinner").Value;

                    Main.npcChatText = player.RedemptionQuest().mealPrepFoodType switch
                    {
                        1 => Mod.GetLocalization("Dialogue.TemplarChef.CookBread2").WithFormatArgs(mealtime2).Value,
                        2 => Mod.GetLocalization("Dialogue.TemplarChef.CookSalad2").WithFormatArgs(mealtime2).Value,
                        _ => Mod.GetLocalization("Dialogue.TemplarChef.CookStew2").WithFormatArgs(mealtime2).Value,
                    };
                    return;
                }
                #endregion
                //
                if (RedeQuest.AfterSewers)
                {
                    SoundEngine.PlaySound(SoundID.Chat);
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.TemplarChef.CookAfterSewers");
                    return;
                }
                if (RedeQuest.BastionRaid || RedeQuest.BastionDefendEvent)
                {
                    SoundEngine.PlaySound(SoundID.Chat);
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.TemplarChef.CookRaid");
                    return;
                }
                if (player.RedemptionQuest().mealPrepVar >= 3)
                {
                    SoundEngine.PlaySound(SoundID.Chat);
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.TemplarChef.CookHelpedAlready");
                    return;
                }
                if (player.RedemptionQuest().mealPrepVar == 2)
                {
                    if (UISystem.IsActive<CookingMinigameUI>())
                        return;
                    Main.CloseNPCChatOrSign();
                    Main.playerInventory = false;
                    FadeEffect.StartFadeIn(.098, true);

                    // Do Minigame
                    if (!Main.dedServ)
                        UISystem.GetState<CookingMinigameUI>().DisplayCookingMinigame(player.RedemptionQuest().mealPrepFoodType);
                    return;
                }
                SoundEngine.PlaySound(SoundID.Chat);
                if (AskedAllTemplars())
                {
                    if (player.RedemptionQuest().mealPrepVar < 2)
                        player.RedemptionQuest().mealPrepVar = 2;

                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.TemplarChef.CookExplain");
                    return;
                }
                if (!Main.dayTime)
                {
                    Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.TemplarChef.CookNight");
                    return;
                }
                if (AskedTemplarCount() > 0)
                {
                    if (Main.rand.NextBool())
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.TemplarChef.CookNotAskedAll0");
                    else
                        Main.npcChatText = Language.GetTextValue("Mods.Redemption.Dialogue.TemplarChef.CookNotAskedAll1");
                    return;
                }
                if (player.RedemptionQuest().mealPrepVar < 1)
                {
                    player.RedemptionQuest().mealPrepVar = 1;
                    player.RedemptionQuest().mealPrepFoodType = (byte)Main.rand.Next(3);
                }

                string mealtime = Mod.GetLocalization("Dialogue.TemplarChef.CookBreakfast").Value;
                if (Main.time < 54000 * .75f && Main.time > 54000 * .25f)
                    mealtime = Mod.GetLocalization("Dialogue.TemplarChef.CookLunch").Value;
                else if (Main.time >= 54000 * .75f)
                    mealtime = Mod.GetLocalization("Dialogue.TemplarChef.CookDinner").Value;

                if (player.RedemptionQuest().mealPrepCount > 0)
                {
                    Main.npcChatText = player.RedemptionQuest().mealPrepFoodType switch
                    {
                        1 => Mod.GetLocalization("Dialogue.TemplarChef.CookBread1").WithFormatArgs(mealtime).Value,
                        2 => Mod.GetLocalization("Dialogue.TemplarChef.CookSalad1").WithFormatArgs(mealtime).Value,
                        _ => Mod.GetLocalization("Dialogue.TemplarChef.CookStew1").WithFormatArgs(mealtime).Value,
                    };
                }
                else
                {
                    Main.npcChatText = player.RedemptionQuest().mealPrepFoodType switch
                    {
                        1 => Mod.GetLocalization("Dialogue.TemplarChef.CookBread0").WithFormatArgs(mealtime).Value,
                        2 => Mod.GetLocalization("Dialogue.TemplarChef.CookSalad0").WithFormatArgs(mealtime).Value,
                        _ => Mod.GetLocalization("Dialogue.TemplarChef.CookStew0").WithFormatArgs(mealtime).Value,
                    };
                }
            }
        }
        #endregion
    }
    public class TemplarChefProfile : ITownNPCProfile
    {
        public int RollVariation() => 0;
        public string GetNameForVariant(NPC npc) => npc.getNewNPCName();
        public Asset<Texture2D> GetTextureNPCShouldUse(NPC npc)
        {
            return Request<Texture2D>("Redemption/NPCs/Templar/TemplarChef_DHN");
        }
        public int GetHeadTextureIndex(NPC npc)
        {
            if (!npc.ModNPC.TownNPCStayingHomeless)
                return TemplarChef.HeadIndex2;
            return GetModHeadSlot("Redemption/NPCs/Templar/TemplarChef_DHN_Head");
        }
    }
}