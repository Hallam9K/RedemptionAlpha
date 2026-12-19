using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Helpers;
using Redemption.Items.Placeable.Trophies;
using Redemption.Items.Usable.Potions;
using Redemption.NPCs.DHN;
using Redemption.Textures;
using Redemption.Tiles.Furniture.Templar;
using Redemption.UI.ChatUI;
using Redemption.WorldGeneration;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace Redemption.NPCs.Templar
{
    public class TemplarSmith_DHN : AnglonTemplar_DHN
    {
        public override string Texture => "Redemption/NPCs/Templar/TemplarSmith_DHN";
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 8;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            NPCID.Sets.UsesNewTargetting[Type] = true;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;

            NPCID.Sets.DangerDetectRange[Type] = 200;
            NPCID.Sets.TrailCacheLength[NPC.type] = 6;
            NPCID.Sets.TrailingMode[NPC.type] = 1;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.aiStyle = -1;
            NPC.dontTakeDamage = true;

            DialogueBoxStyle = EPIDOTRA;

            NPC.Redemption().visionRange = 1400;

            SetFrameCounts(14, 3, 3, 3);
            SetOrigins(new(0, 7), new(2, 6), new(-1, -6), new(2, -15));

            ChooseWeapon();
        }
        public override bool CanChat() => false;
        public override bool CheckActive()
        {
            return false;
        }
        public override List<string> SetNPCNameList()
        {
            return new List<string> { "Erthel" };
        }
        public override string GetChat()
        {
            WeightedRandom<string> chat = new(Main.rand);
            chat.Add(Language.GetTextValue("Mods.Redemption.Dialogue.AnglonTemplar.Chat0"));
            return chat;
        }

        readonly DialogueChain chain = new();
        private static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_Epidotra.Value : null;
        private static readonly SoundStyle voice = CustomSounds.Voice.WithPitchOffset(-0.3f);

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ItemType<ErthelFigurine>()));
        }

        public override void OnKill()
        {
            if (RedeQuest.templarSmithVar < 11 && Main.netMode != NetmodeID.MultiplayerClient)
            {
                RedeQuest.templarSmithVar = 11;
                RedeQuest.SyncData();
            }
        }

        private int runCooldown;
        public override bool PreAI()
        {
            if (RedeQuest.DownedTemplarSmith || (RedeQuest.nozaVar != 2 && AIState != ActionState.SmithFindTemplars))
            {
                NPC.active = false;
                return false;
            }

            if (Weapon[0] == null || Weapon[1] == null)
                ChooseWeapon();

            NPC.LookByVelocity();
            NPC.spriteDirection = NPC.direction;
            switch (AIState)
            {
                default:
                    //SightCheck();

                    break;
                case ActionState.Alert:
                    Entity attacker = Attacker();

                    SightCheck(10);
                    if (NPC.ThreatenedCheck(ref runCooldown, 300, 4, 1800))
                    {
                        if (NPC.friendly)
                        {
                            runCooldown = 0;
                            AITimer = 0;
                            TimerRand = 0;
                            AIState = ActionState.TownNPC;
                            NPC.netUpdate = true;
                            break;
                        }
                        else
                        {
                            TargetPlayer();
                            if (NPC.ThreatenedCheck(ref runCooldown, 600, 4, 1800))
                            {
                                ChatUI.Remove(chain);
                                chain.Dialogue.Clear();
                                //UISystem.SetInactive<ChatUI>();

                                DefaultHeadFrame = 0;
                                HeadRotation = 0;

                                AddWeaponToFrontHand(NPCWeaponManager.CreateWeapon<RecallPotion_DNW>(), new(0, 10));
                                ChooseMoveForFrontWeapon(null, new Drink_DNM(Weapon[1], ItemID.RecallPotion));

                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.RecallPotion;
                                NPC.netUpdate = true;
                                break;
                            }
                        }
                    }
                    NPC.LookAtEntity(attacker);

                    BaseAI.AttemptOpenDoor(NPC, ref doorVars[0], ref doorVars[1], ref doorVars[2], 80, 1, 10, interactDoorStyle: 2);

                    if (!NPC.Sight(attacker, NPC.GetVisionRange(), false, true, false))
                        runCooldown++;
                    else if (runCooldown > 0)
                        runCooldown -= 2;

                    if (MiscHelper.CheckCircularCollision(NPC.Center, NPCID.Sets.DangerDetectRange[Type], attacker.Hitbox))
                    {
                        NPC.LookAtEntity(attacker);
                        ChooseMoveForBackWeapon(attacker);
                    }

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, attacker.Center.Y);
                    NPCHelper.HorizontallyMove(NPC, attacker.Center + new Vector2(((attacker.width / 2) + Weapon[0].AttackDistance) * NPC.RightOfDir(attacker), 0), 0.2f, 5f * GetMoveSpeed(), 16, 16, NPC.Center.Y > attacker.Center.Y, attacker);
                    break;
                case ActionState.SmithMoveToTent:
                    NPC.aiStyle = -1;
                    if (AITimer++ == 15)
                    {
                        AddWeaponToFrontHand(NPCWeaponManager.CreateWeapon<TeleportationPotion_DNW>(), new(0, 10));
                        ChooseMoveForFrontWeapon(null, new Drink_DNM(Weapon[1], ItemID.TeleportationPotion));
                    }
                    if (AITimer > 15 && Weapon[1].CurrentMove == null)
                    {
                        Point tentPoint = NPC.position.ToTileCoordinates();
                        for (int x = 0; x < Main.maxTilesX; x++)
                        {
                            for (int y = 0; y < Main.worldSurface; y++)
                            {
                                Tile tile = Framing.GetTileSafely(x, y);
                                if (!tile.HasTile || tile.TileType != TileType<CommandTentTile>())
                                    continue;
                                tentPoint = new Point(x + 11, y + 5);
                                break;
                            }
                            if (tentPoint != NPC.position.ToTileCoordinates())
                                break;
                        }

                        NPC.position = tentPoint.ToWorldCoordinates() + new Vector2(12, 0);
                        NPC.velocity *= 0.1f;

                        for (int i = 0; i < 30; i++)
                            Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.TeleportationPotion);

                        RemoveWeaponFromFrontHand();

                        AITimer = 0;
                        AIState = ActionState.SmithPreFight;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.SmithPreFight:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0.4f;

                    switch (TimerRand)
                    {
                        default:
                            NPC.alpha = 255;
                            NPC.ShowNameOnHover = false;

                            int nearestPlayer = NPC.FindClosestPlayer();
                            if (RedeQuest.templarsDistracted && nearestPlayer >= 0 && Main.player[nearestPlayer].active && NPC.Sight(Main.player[nearestPlayer], 200, false, true))
                            {
                                TargetPlayer();

                                NPC.ShowNameOnHover = true;
                                TimerRand = 1;
                                AITimer = 0;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 1:
                            NPC.alpha -= 15;
                            if (NPC.alpha <= 0)
                            {
                                NPC.alpha = 0;
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            TargetPlayer();
                            Player player = Main.player[NPC.target];

                            NPC.LookAtEntity(player);

                            if (AITimer++ == 5)
                            {
                                if (RedeQuest.templarSmithVar < 10)
                                {
                                    NPC.velocity = new Vector2(-3 * NPC.spriteDirection, -3);
                                    EmoteBubble.NewBubble(EmoteID.EmotionAlert, new WorldUIAnchor(NPC), 60);

                                    string s1 = Mod.GetLocalization("Cutscene.TemplarSmith.Fight0").Value;
                                    string s2 = Mod.GetLocalization("Cutscene.TemplarSmith.Fight1").Value;
                                    string s3 = Mod.GetLocalization("Cutscene.TemplarSmith.Fight2").Value;

                                    chain.Add(new(NPC, s1, Color.White, Color.Gray, voice, .03f, 2f, 0, false, bubble: Bubble))
                                         .Add(new(NPC, s2, Color.White, Color.Gray, voice, .03f, 2f, 0, false, bubble: Bubble))
                                         .Add(new(NPC, s3, Color.White, Color.Gray, voice, .03f, 2f, 0.5f, true, bubble: Bubble, endID: 1));
                                    chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                    chain.OnEndTrigger += Chain_OnEndTrigger;
                                    ChatUI.Display();
                                    ChatUI.Add(chain);
                                }
                                else
                                {
                                    EmoteBubble.NewBubble(EmoteID.EmotionAnger, new WorldUIAnchor(NPC), 60);

                                    string s1 = Mod.GetLocalization("Cutscene.TemplarSmith.Fight0B").Value;

                                    chain.Add(new(NPC, s1, Color.White, Color.Gray, voice, .03f, 2f, 0, false, bubble: Bubble, endID: 1));
                                    chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                    chain.OnEndTrigger += Chain_OnEndTrigger;
                                    ChatUI.Display();
                                    ChatUI.Add(chain);
                                }
                            }
                            if (AITimer >= 10000)
                            {
                                if (RedeQuest.templarSmithVar < 10 && Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    RedeQuest.templarSmithVar = 10;
                                    RedeQuest.SyncData();
                                }

                                NPC.dontTakeDamage = false;
                                NPC.friendly = false;
                                NPC.lifeMax *= 10;
                                NPC.life *= 10;
                                NPC.damage = (int)(NPC.damage * 1.6f);

                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.Alert;
                                NPC.netUpdate = true;
                            }
                            if (AITimer >= 5 && !RedeHelper.BossActive())
                            {
                                ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC, ScreenPlayer.CutscenePriority.None, 800, 1200, 800);
                            }

                            nearestPlayer = NPC.GetNearestAlivePlayer();
                            if (!RedeQuest.templarsDistracted || (nearestPlayer >= 0 && Main.player[nearestPlayer].DistanceSQ(NPC.Center) > 2000 * 2000))
                            {
                                ChatUI.Remove(chain);
                                chain.Dialogue.Clear();
                                //UISystem.SetInactive<ChatUI>();

                                DefaultHeadFrame = 0;
                                HeadRotation = 0;

                                AddWeaponToFrontHand(NPCWeaponManager.CreateWeapon<RecallPotion_DNW>(), new(0, 10));
                                ChooseMoveForFrontWeapon(null, new Drink_DNM(Weapon[1], ItemID.RecallPotion));

                                AITimer = 0;
                                TimerRand = 0;
                                AIState = ActionState.RecallPotion;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.RecallPotion:
                    if (Weapon[1].CurrentMove == null)
                        NPC.active = false;
                    break;
                case ActionState.SmithFindTemplars:
                    NPC.target = -1;
                    if (AITimer++ == 0)
                    {
                        AddWeaponToFrontHand(NPCWeaponManager.CreateWeapon<TeleportationPotion_DNW>(), new(0, 10));
                        ChooseMoveForFrontWeapon(null, new Drink_DNM(Weapon[1], ItemID.TeleportationPotion));
                    }
                    if (AITimer > 5 && Weapon[1].CurrentMove == null)
                    {
                        NPC.alpha = 255;
                        NPC.ShowNameOnHover = false;
                    }
                    if (AITimer >= 1800)
                    {
                        if (!HikariteGem.LandedActive())
                        {
                            NPC.active = false;
                            break;
                        }
                        bool showMessage = false;
                        int templarCount = NPC.CountNPCS(NPCType<AnglonTemplar_DHN>());
                        while (templarCount < 5)
                        {
                            showMessage = true;

                            Vector2 anglonPortalPos = new(((RedeGen.newbCavePoint.X + 35) * 16) - 8, ((RedeGen.newbCavePoint.Y + 6) * 16) - 4);
                            SoundEngine.PlaySound(SoundID.DD2_EtherianPortalSpawnEnemy, anglonPortalPos);
                            for (int i = 0; i < 30; i++)
                            {
                                int dust = Dust.NewDust(anglonPortalPos, 24, 48, DustType<GlowDust>(), 1, 0, 0, default, 0.5f);
                                Main.dust[dust].noGravity = true;
                                Color dustColor = new(Color.DarkOliveGreen.R, Color.DarkOliveGreen.G, Color.DarkOliveGreen.B) { A = 0 };
                                Main.dust[dust].color = dustColor;
                                Main.dust[dust].velocity *= 3f;
                            }
                            NPC.NewNPC(new EntitySource_WorldEvent(), (int)anglonPortalPos.X, (int)anglonPortalPos.Y, NPCType<AnglonTemplar_DHN>());
                            templarCount++;
                        }
                        if (showMessage)
                        {
                            string status = Language.GetTextValue("Mods.Redemption.StatusMessage.Other.NewTemplars2");
                            if (Main.netMode == NetmodeID.Server)
                                ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(status), new Color(50, 125, 255));
                            else if (Main.netMode == NetmodeID.SinglePlayer)
                                Main.NewText(Language.GetTextValue(status), new Color(50, 125, 255));
                        }

                        SoundEngine.PlaySound(SoundID.Item6, NPC.position);
                        for (int i = 0; i < 30; i++)
                            Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.TeleportationPotion);

                        NPC.active = false;
                    }
                    break;
            }
            return base.PreAI();
        }
        private void Chain_OnSymbolTrigger(Dialogue dialogue, string signature)
        {
            switch (signature)
            {
                case "a":
                    DefaultHeadFrame = 0;
                    break;
                case "b": // Angry
                    DefaultHeadFrame = 2;
                    break;
                case "c": // Closed Eyes
                    DefaultHeadFrame = 1;
                    break;
            }
        }
        private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
        {
            if (AIState is ActionState.Alert)
                return;
            NPC.ai[1] = 10000;
        }
        public override bool CheckDead()
        {
            if (RedeQuest.nozaVar == 2 && !NPC.friendly)
                return true;
            if (AIState is ActionState.KnockedDown)
            {
                if (NPC.life < 1)
                    NPC.life = 1;
                NPC.netUpdate = true;
                return true;
            }
            NPC.life = 1;
            NPC.dontTakeDamage = true;
            AIState = ActionState.KnockedDown;
            NPC.netUpdate = true;
            return false;
        }
    }
}