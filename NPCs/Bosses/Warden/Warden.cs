using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs.Debuffs;
using Redemption.CrossMod;
using Redemption.Globals;
using Redemption.Items.Accessories.PostML;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Placeable.Trophies;
using Redemption.Items.Tools.PostML;
using Redemption.Items.Usable;
using Redemption.Items.Weapons.PostML.Magic;
using Redemption.Items.Weapons.PostML.Melee;
using Redemption.Items.Weapons.PostML.Ranged;
using Redemption.Items.Weapons.PostML.Ritualist;
using Redemption.Items.Weapons.PostML.Summon;
using Redemption.NPCs.Bosses.Keeper;
using Redemption.NPCs.Friendly;
using Redemption.NPCs.Soulless;
using Redemption.Projectiles.Misc;
using Redemption.Textures;
using Redemption.Tiles.Plants;
using Redemption.Tiles.Tiles;
using Redemption.UI;
using Redemption.UI.ChatUI;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Warden
{
    [AutoloadBossHead]
    public class Warden : ModRedeNPC
    {
        public static Asset<Texture2D> faces;
        public static Asset<Texture2D> falseFaces;
        private Asset<Texture2D> candleSwingTex;
        private Asset<Texture2D> ShadeBurstTex;
        public override void Load()
        {
            if (Main.dedServ)
                return;
            faces = Request<Texture2D>("Redemption/NPCs/Bosses/Warden/Warden_Faces");
            falseFaces = Request<Texture2D>("Redemption/NPCs/Bosses/Warden/Warden_FalseFaces2");
        }
        public override void Unload()
        {
            faces = null;
            falseFaces = null;
        }

        public enum ActionState
        {
            PlayerKilled = -1,
            Begin,
            Idle,
            Attacks,
            HideAndSeek,
            PhaseTransition,
            Death,
            Teddy,
            Saved
        }

        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }
        public ref float AITimer => ref NPC.ai[1];
        public ref float TimerRand => ref NPC.ai[2];
        public ref float MaskPhase => ref NPC.ai[3];
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 4;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Position = new Vector2(0, 36),
                PortraitPositionYOverride = 8
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
            ElementID.NPCShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 134000;
            NPC.damage = 130;
            NPC.defense = 0;
            NPC.knockBackResist = 0f;
            NPC.width = 72;
            NPC.height = 102;
            NPC.value = Item.buyPrice(0, 6);
            NPC.SpawnWithHigherTime(30);
            NPC.npcSlots = 10f;
            NPC.boss = true;
            NPC.lavaImmune = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.alpha = 255;
            NPC.dontTakeDamage = true;
            NPC.netAlways = true;
            NPC.HitSound = SoundID.NPCHit49;
            NPC.DeathSound = SoundID.NPCDeath51;
            NPC.chaseable = true;
            NPC.BossBar = GetInstance<WardenHealthBar>();
            SpawnModBiomes = new int[1] { GetInstance<SoullessBiome>().Type };
            if (!Main.dedServ)
                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossSoulless");

            NPC.Redemption().EvEDamageScale = 4;

            NPC.Redemption().BlockFastForwardDialogue = true;
        }
        private static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_Black.Value : null;
        private static readonly SoundStyle voice = CustomSounds.Voice with { Volume = 0 };

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CanHitNPC(NPC target) => false;
        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.6f * balance);
            NPC.damage = (int)(NPC.damage * 0.6f);
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.Warden"))
            });
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.BossBag(ItemType<WardenBag>()));
            npcLoot.Add(ItemDropRule.Common(ItemType<WardenTrophy>(), 10));
            npcLoot.Add(ItemDropRule.ByCondition(new GoldenGatewayCondition(), ItemType<GoldenOfferingWarden>()));

            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ItemType<WardenRelic>()));

            npcLoot.Add(ItemDropRule.MasterModeDropOnAllPlayers(ItemType<BlackBouquet>(), 4));

            LeadingConditionRule notExpertRule = new(new Conditions.NotExpert());

            notExpertRule.OnSuccess(ItemDropRule.NotScalingWithLuck(ItemType<WardenMask>(), 7));

            notExpertRule.OnSuccess(ItemDropRule.FewFromOptions(2, 1, ItemType<LightOfTheAbyss>(), ItemType<Lament>(), ItemType<EchoOfDismay>(), ItemType<StaffOfShadows>(), ItemType<GrimKris>()));
            notExpertRule.OnSuccess(ItemDropRule.Common(ItemType<VesselFragment>(), 1, 24, 36));
            notExpertRule.OnSuccess(ItemDropRule.Common(ItemType<VesselPickaxeAxe>()));
            notExpertRule.OnSuccess(ItemDropRule.Common(ItemType<WardensKey>()));
            notExpertRule.OnSuccess(ItemDropRule.Common(ItemType<BlackenedHeart>()));
            notExpertRule.OnSuccess(ItemDropRule.Common(ItemType<ShadeLute>(), 10));

            npcLoot.Add(notExpertRule);
        }
        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            if (RedeBossDowned.downedGGBossFirst is 1 or 3)
                modifiers.FinalDamage *= .6f;

            if (!finalPhase)
                modifiers.FinalDamage *= 1.25f;
        }
        public override void ModifyHitByProjectile(Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            if (ProjectileID.Sets.CultistIsResistantTo[projectile.type])
                modifiers.FinalDamage *= .75f;
        }
        public override void OnKill()
        {
            for (int i = 0; i < 5; i++)
                NPC.Shoot(NPC.Center, ProjectileType<Warden_Death>(), 0, RedeHelper.PolarVector(Main.rand.Next(7, 9), Main.rand.NextFloat(0, MathHelper.TwoPi)), i);

            if (!RedeBossDowned.downedWarden)
            {
                RedeHelper.SpawnNPC(NPC.GetSource_Death(), (1478 + SoullessArea.Offset.X) * 16, (1074 + SoullessArea.Offset.Y) * 16, NPCType<LostLight>(), 10);

                SoullessArea.angelUnlock[3] = true;
                SoullessArea.angelUnlock[1] = true;

                RedeWorld.Alignment += 0;
                ChaliceAlignmentUI.BroadcastDialogue(NetworkText.FromKey("Mods.Redemption.UI.Chalice.WardenDefeat"), 400, 30, 0, Color.DarkGoldenrod);

                if (RedeBossDowned.downedGGBossFirst == 0)
                    RedeBossDowned.downedGGBossFirst = 2;

                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.WorldData);
            }
            NPC.SetEventFlagCleared(ref RedeBossDowned.downedWarden, -1);
        }
        public override void BossLoot(ref int potionType)
        {
            potionType = ItemID.SuperHealingPotion;
        }
        public bool ShouldDespawn()
        {
            Player player = Main.player[NPC.target];
            if (!player.active || player.dead)
                return true;
            else
                return NPC.DistanceSQ(player.Center) > 3000 * 3000;
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            if (Main.netMode == NetmodeID.Server || Main.dedServ)
            {
                writer.Write(repeat);
                writer.Write(ID);
                writer.Write(finalPhase);
                writer.Write(teddy);
                writer.Write(HideAndSeek);
            }
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                repeat = reader.ReadBoolean();
                ID = reader.ReadByte();
                finalPhase = reader.ReadBoolean();
                teddy = reader.ReadBoolean();
                HideAndSeek = reader.ReadByte();
            }
        }
        public Vector2 MoveVector2;
        public Vector2 vector;
        public bool teddy;
        public byte HideAndSeek;
        public bool finalPhase;
        public int aniType;
        public int floatTimer;
        bool repeat;
        public List<byte> AttackList = new() { 0, 1, 2, 3, 4, 5, 6, 7 };
        public List<byte> CopyList = null;
        public byte ID { get => (byte)NPC.localAI[1]; set => NPC.localAI[1] = value; }

        public readonly Vector2 modifier = new(0, -240);
        void AttackChoice()
        {
            Player player = Main.player[NPC.target];
            int attempts = 0;
            while (attempts == 0)
            {
                if (CopyList == null || CopyList.Count == 0)
                    CopyList = new List<byte>(AttackList);
                ID = CopyList[Main.rand.Next(0, CopyList.Count)];
                CopyList.Remove(ID);
                NPC.netUpdate = true;

                if (ID is 1 && RedeHelper.AnyProjectiles(ProjectileType<ShadeFlames>()))
                    continue;
                if (ID is 5 && RedeHelper.AnyProjectiles(ProjectileType<Warden_GiantMask>()))
                    continue;
                if (ID is 6 && (NPC.life > NPC.lifeMax / 2 || NPC.AnyNPCs(NPCType<CagedSoul>()) || !Main.rand.NextBool(3)))
                    continue;
                if (ID is 4 or 2 && player.HasBuff(BuffID.Obstructed))
                    continue;
                if (ID > 4 && !finalPhase)
                    continue;

                attempts++;
            }
        }
        public override void AI()
        {
            NPC.position.Y += (float)Math.Sin(NPC.localAI[0]++ / 15) / 3;
            if (!ShouldDespawn())
                NPC.DiscourageDespawn(60);
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest(true);

            Player player = Main.player[NPC.target];

            if (AIState is not ActionState.PlayerKilled && (!player.active || player.dead))
            {
                NPC.TargetClosest(false);
                player = Main.player[NPC.target];
                if (!player.active || player.dead)
                {
                    NPC.velocity.X = 0;
                    AIState = ActionState.PlayerKilled;
                    AITimer = 0;
                    TimerRand = 0;
                    NPC.netUpdate = true;
                }
            }
            for (int k = 0; k < Main.maxPlayers; k++)
            {
                Player player2 = Main.player[k];
                if (!player2.active || player2.dead)
                    continue;
                if (player2.HasItem(ItemType<AbandonedTeddy>()))
                    teddy = true;
            }
            if (!RedeHelper.AnyProjectiles(ProjectileType<WardenBall>()))
                Shoot(NPC.Center, ProjectileType<WardenBall>(), NPC.damage, Vector2.Zero);

            if (!finalPhase)
            {
                if (NPC.life <= (int)(NPC.lifeMax * 0.8f) && MaskPhase < 1)
                {
                    MaskPhase = 1;
                    NPC.netUpdate = true;
                }
                if (NPC.life <= (int)(NPC.lifeMax * 0.6f) && MaskPhase < 2)
                {
                    MaskPhase = 2;
                    NPC.netUpdate = true;
                }
                if (NPC.life <= (int)(NPC.lifeMax * 0.4f) && MaskPhase < 3)
                {
                    MaskPhase = 3;
                    NPC.netUpdate = true;
                }
                if (NPC.life <= (int)(NPC.lifeMax * 0.2f) && MaskPhase < 4)
                {
                    MaskPhase = 4;
                    NPC.netUpdate = true;
                }
            }
            switch (AIState)
            {
                case ActionState.PlayerKilled:
                    if (Main.LocalPlayer.dead)
                        Main.BlackFadeIn = 255;
                    NPC.active = false;
                    break;
                case ActionState.Begin:
                    switch (TimerRand)
                    {
                        default:
                            ArenaSystem.ActivateArena(ArenaBoss.Warden, SoullessArea.WardenArena.BottomLeft().ToTileCoordinates() + new Point(SoullessArea.WardenArena.Width / 2 / 16, 0));

                            NPC.position = new Vector2(SoullessArea.Offset.X + 1540, SoullessArea.Offset.Y + 1117) * 16;
                            NPC.Shoot(new Vector2(NPC.Center.X, NPC.Center.Y + 60), ProjectileType<ShadeVortex>(), 0, Vector2.Zero, CustomSounds.SpookyNoise);
                            for (int i = 0; i < 5; i++)
                                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<Warden_Faces>(), NPC.whoAmI, i);
                            player.GetModPlayer<ScreenPlayer>().Rumble(120, 1);
                            TimerRand = 1;
                            NPC.netUpdate = true;
                            break;
                        case 1:
                            if (AITimer++ > 80)
                                NPC.alpha -= 3;
                            if (NPC.alpha <= 0)
                            {
                                if (NPC.type == NPCType<Warden_Echo>())
                                    FablesHelper.DisplayBossIntroCard("Mods.Redemption.TitleCard.WardenEcho.Name", "Mods.Redemption.TitleCard.WardenEcho.Modifier", 90, false, Color.LightCyan, Color.LightCyan, Color.LightCyan, Color.LightCyan, "Crushing Emptiness", "Universe");
                                else
                                    FablesHelper.DisplayBossIntroCard("Mods.Redemption.TitleCard.Warden.Name", "Mods.Redemption.TitleCard.Warden.Modifier", 90, false, Color.GhostWhite, Color.GhostWhite, Color.GhostWhite, Color.GhostWhite, "Crushing Emptiness", "Universe");

                                for (int p = 0; p < Main.maxPlayers; p++)
                                {
                                    if (!Main.player[p].active || Main.player[p].dead)
                                        continue;
                                    if (Main.netMode != NetmodeID.MultiplayerClient)
                                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ProjectileType<WardenCandle>(), 0, 0, Main.player[p].whoAmI, NPC.whoAmI);
                                }
                                NPC.alpha = 0;
                                if (NPC.type != NPCType<Warden_Echo>() && teddy)
                                    AIState = ActionState.Teddy;
                                else
                                    AIState = ActionState.Idle;
                                TimerRand = 0;
                                AITimer = 0;
                                NPC.dontTakeDamage = false;
                                NPC.netUpdate = true;
                                if (Main.netMode == NetmodeID.Server && NPC.whoAmI < Main.maxNPCs)
                                    NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
                            }
                            break;
                    }
                    break;
                case ActionState.Idle:
                    NPC.alpha += 5;
                    NPC.velocity *= 0.98f;
                    if (NPC.alpha >= 255)
                    {
                        if (NPC.life <= (int)(NPC.lifeMax * 0.33f) && HideAndSeek is 1)
                        {
                            NPC.Shoot(NPC.Center, ProjectileType<ProjDeath>(), 0, Vector2.Zero);
                            TimerRand = 0;
                            AITimer = 0;
                            HideAndSeek = 2;
                            AIState = ActionState.HideAndSeek;
                            NPC.netUpdate = true;
                            break;
                        }
                        else if (NPC.life <= (int)(NPC.lifeMax * 0.66f) && HideAndSeek < 1)
                        {
                            NPC.Shoot(NPC.Center, ProjectileType<ProjDeath>(), 0, Vector2.Zero);
                            TimerRand = 0;
                            AITimer = 0;
                            HideAndSeek = 1;
                            AIState = ActionState.HideAndSeek;
                            NPC.netUpdate = true;
                            break;
                        }
                        else
                        {
                            AttackChoice();
                            AITimer = 0;
                            AIState = ActionState.Attacks;
                            NPC.netUpdate = true;
                        }
                    }
                    break;
                case ActionState.Attacks:
                    switch (ID)
                    {
                        #region Chain Ball Spin
                        default:
                            switch (TimerRand)
                            {
                                default:
                                    NPC.Center = PosPick();
                                    TimerRand = 1;
                                    NPC.netUpdate = true;
                                    break;
                                case 1:
                                    NPC.LookAtEntity(player);
                                    NPC.alpha -= 10;
                                    if (NPC.alpha <= 0)
                                    {
                                        TimerRand = Main.rand.NextBool() ? 5 : 2;
                                        NPC.netUpdate = true;
                                    }
                                    break;
                                case 2 or 5:
                                    NPC.LookAtEntity(player);
                                    NPC.MoveToVector2(player.Center, MaskPhase < 1 ? 1 : 2);
                                    if (++AITimer > 300)
                                    {
                                        AITimer = 0;
                                        TimerRand = TimerRand is 5 ? 6 : 3;
                                        NPC.netUpdate = true;
                                    }
                                    break;
                                case 3:
                                    NPC.LookAtEntity(player);
                                    AITimer = 0;
                                    NPC.velocity *= .98f;
                                    break;
                                case 4 or 6:
                                    NPC.velocity *= .98f;
                                    if (++AITimer > 50)
                                    {
                                        AITimer = 0;
                                        TimerRand = 0;
                                        AIState = ActionState.Idle;
                                        NPC.netUpdate = true;
                                    }
                                    break;
                            }
                            break;
                        #endregion

                        #region Shade Eruption
                        case 1:
                            switch (TimerRand)
                            {
                                case 0:
                                    NPC.velocity *= 0;
                                    NPC.Center = PosPick();
                                    TimerRand = 1;
                                    NPC.netUpdate = true;
                                    break;
                                case 1:
                                    NPC.LookAtEntity(player);
                                    NPC.alpha -= 10;
                                    if (NPC.alpha <= 0)
                                    {
                                        TimerRand = 2;
                                        NPC.netUpdate = true;
                                    }
                                    break;
                                case 2:
                                    NPC.LookAtEntity(player);
                                    if (AITimer++ == 10)
                                    {
                                        int amount = 8 + (int)MaskPhase;
                                        if (finalPhase)
                                            amount = 12;
                                        amount = Math.Min(amount, 12);
                                        for (int i = 0; i < amount; i++)
                                            Shoot(PosPick(), ProjectileType<ShadeFlames>(), NPC.damage, new Vector2(0, 5));
                                    }
                                    if (AITimer == 70)
                                    {
                                        if (Main.netMode != NetmodeID.MultiplayerClient)
                                        {
                                            int succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 60f, 1000f);

                                            Scream succModProj = (Scream)Main.projectile[succ].ModProjectile;
                                            succModProj.effectColor = Color.White;
                                        }
                                        if (!Main.dedServ)
                                            SoundEngine.PlaySound(CustomSounds.FlameRise);
                                    }
                                    if (AITimer == 125)
                                    {
                                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 40;
                                        if (!Main.dedServ)
                                            SoundEngine.PlaySound(CustomSounds.GigaFlame with { Pitch = -.1f, Volume = .5f });
                                        SoundEngine.PlaySound(SoundID.NPCDeath52);
                                    }
                                    if (AITimer > 130)
                                    {
                                        AITimer = 0;
                                        TimerRand = 0;
                                        AIState = ActionState.Idle;
                                        NPC.netUpdate = true;
                                    }
                                    break;
                            }
                            break;
                        #endregion

                        #region Candle Extinguish
                        case 2:
                            switch (TimerRand)
                            {
                                case 0:
                                    NPC.velocity *= 0;
                                    NPC.Center = PosPick();
                                    TimerRand = 1;
                                    NPC.netUpdate = true;
                                    break;
                                case 1:
                                    NPC.LookAtEntity(player);
                                    NPC.alpha -= 10;
                                    if (NPC.alpha <= 0)
                                    {
                                        TimerRand = 2;
                                        NPC.netUpdate = true;
                                    }
                                    break;
                                case 2:
                                    AITimer++;
                                    if (AITimer < 100)
                                    {
                                        if (AITimer < 40)
                                        {
                                            NPC.LookAtEntity(player);
                                            NPC.velocity *= 0.9f;
                                        }
                                        if (AITimer == 40)
                                        {
                                            SoundEngine.PlaySound(SoundID.Zombie83 with { Pitch = -.3f }, NPC.position);
                                            NPC.velocity.Y = 0;
                                            NPC.velocity.X = -6f * NPC.spriteDirection;
                                        }
                                        if (AITimer >= 40)
                                        {
                                            NPC.alpha += 30;
                                            NPC.velocity *= 0.96f;
                                        }
                                        if (NPC.alpha >= 255)
                                        {
                                            NPC.velocity *= 0f;
                                            NPC.position = new Vector2(player.Center.X + (player.velocity.X > 0 ? 140 : -140), player.Center.Y - 60);
                                            AITimer = 100;
                                        }
                                    }
                                    else
                                    {
                                        if (AITimer == 100)
                                            NPC.velocity.X = 2f * NPC.spriteDirection;
                                        if (AITimer >= 100 && AITimer < 200)
                                        {
                                            NPC.LookAtEntity(player);
                                            NPC.alpha -= 30;
                                            NPC.velocity *= 0.96f;
                                        }
                                        if (NPC.alpha <= 0 && AITimer < 200)
                                        {
                                            AITimer = 200;
                                            SwapAnimation(1);
                                        }
                                        if (NPC.frame.Y is 4 && NPC.frameCounter == 1 && Main.rand.NextBool() && !repeat)
                                        {
                                            AITimer = 39;
                                            SwapAnimation(0);
                                            repeat = true;
                                        }
                                        if (!repeat && NPC.frame.Y is 4 && NPC.frameCounter >= 4 && AITimer < 250)
                                            NPC.frameCounter = 4;
                                        if (AITimer >= 200 && NPC.frame.Y is 5)
                                        {
                                            NPC.velocity.X = 6f * NPC.spriteDirection;
                                            Shoot(NPC.Center, ProjectileType<Warden_SwingHitbox>(), 0, Vector2.Zero, CustomSounds.Swoosh1 with { Pitch = -.2f });
                                        }
                                        if (AITimer >= 260)
                                        {
                                            SwapAnimation(0);
                                            NPC.velocity *= 0f;
                                            AITimer = 0;
                                            TimerRand = 0;
                                            AIState = ActionState.Idle;
                                            NPC.netUpdate = true;
                                            repeat = false;
                                        }
                                    }
                                    break;
                            }
                            break;
                        #endregion

                        #region Shadeburst
                        case 3:
                            switch (TimerRand)
                            {
                                case 0:
                                    switch (Main.rand.Next(4))
                                    {
                                        case 0:
                                            NPC.Center = PosPick(true);
                                            TimerRand = 1;
                                            break;
                                        case 1:
                                            NPC.Center = PosPick(false, true);
                                            TimerRand = 3;
                                            break;
                                        case 2:
                                            NPC.Center = PosCenter();
                                            TimerRand = 5;
                                            break;
                                        case 3:
                                            NPC.Center = PosCenter();
                                            TimerRand = 7;
                                            break;
                                    }
                                    NPC.velocity *= 0;
                                    NPC.netUpdate = true;
                                    break;
                                case 1:
                                    NPC.spriteDirection = 1;
                                    NPC.alpha -= 10;
                                    if (NPC.alpha <= 0)
                                    {
                                        SoundEngine.PlaySound(CustomSounds.PortalWub with { Volume = 2 });
                                        Shoot(NPC.Center, ProjectileType<Shadeburst_Tele>(), 0, new Vector2(60, 0));
                                        TimerRand = 2;
                                        NPC.netUpdate = true;
                                    }
                                    break;
                                case 2:
                                    if (AITimer++ == 20)
                                    {
                                        SwapAnimation(2);
                                        NPC.netUpdate = true;
                                    }
                                    if (AITimer >= 25 && AITimer < 30)
                                    {
                                        Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20;
                                        SoundEngine.PlaySound(SoundID.NPCDeath52 with { Volume = 2 }, NPC.position);
                                        for (int i = 0; i < 10; i++)
                                        {
                                            Shoot(NPC.Center, ProjectileType<Shadeburst2_Proj>(), NPC.damage, new Vector2(Main.rand.NextFloat(-26, -14), Main.rand.NextFloat(-8, 8)));
                                        }
                                    }
                                    if (aniType == 0 && AITimer > 50)
                                    {
                                        AITimer = 0;
                                        TimerRand = 9;
                                        NPC.netUpdate = true;
                                    }
                                    break;
                                case 3:
                                    NPC.spriteDirection = -1;
                                    NPC.alpha -= 10;
                                    if (NPC.alpha <= 0)
                                    {
                                        SoundEngine.PlaySound(CustomSounds.PortalWub with { Volume = 2 });
                                        Shoot(NPC.Center, ProjectileType<Shadeburst_Tele>(), 0, new Vector2(-60, 0));
                                        TimerRand = 4;
                                        NPC.netUpdate = true;
                                    }
                                    break;
                                case 4:
                                    if (AITimer++ == 20)
                                    {
                                        SwapAnimation(2);
                                        NPC.netUpdate = true;
                                    }
                                    if (AITimer >= 25 && AITimer < 30)
                                    {
                                        Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20;
                                        SoundEngine.PlaySound(SoundID.NPCDeath52 with { Volume = 2 }, NPC.position);
                                        for (int i = 0; i < 10; i++)
                                        {
                                            Shoot(NPC.Center, ProjectileType<Shadeburst2_Proj>(), 160, new Vector2(Main.rand.NextFloat(14, 26), Main.rand.NextFloat(-8, 8)), 2);
                                        }
                                    }
                                    if (aniType == 0 && AITimer > 50)
                                    {
                                        AITimer = 0;
                                        TimerRand = 9;
                                        NPC.netUpdate = true;
                                    }
                                    break;
                                case 5:
                                    NPC.LookAtEntity(player);
                                    NPC.alpha -= 10;
                                    if (NPC.alpha <= 0)
                                    {
                                        SoundEngine.PlaySound(CustomSounds.PortalWub with { Volume = 2 });
                                        Shoot((new Vector2(1544, 1053) + SoullessArea.Offset.ToVector2()) * 16, ProjectileType<Shadeburst_Tele2>(), 0, new Vector2(0, 40));
                                        TimerRand = 6;
                                        NPC.netUpdate = true;
                                    }
                                    break;
                                case 6:
                                    NPC.LookAtEntity(player);
                                    if (finalPhase)
                                    {
                                        if (AITimer++ is 75 or 135 or 195)
                                        {
                                            SwapAnimation(2);
                                            NPC.netUpdate = true;
                                        }
                                        if (AITimer is 120)
                                        {
                                            SoundEngine.PlaySound(CustomSounds.PortalWub with { Volume = 2 });
                                            Shoot((new Vector2(1544, 1053) + SoullessArea.Offset.ToVector2()) * 16, ProjectileType<Shadeburst_Tele2>(), 0, new Vector2(0, 40));
                                        }
                                        if (AITimer is 60)
                                        {
                                            SoundEngine.PlaySound(CustomSounds.PortalWub with { Volume = 2 });
                                            Shoot((new Vector2(1481, 1213) + SoullessArea.Offset.ToVector2()) * 16, ProjectileType<Shadeburst_Tele2>(), 0, new Vector2(0, -40));
                                            Shoot((new Vector2(1609, 1213) + SoullessArea.Offset.ToVector2()) * 16, ProjectileType<Shadeburst_Tele2>(), 0, new Vector2(0, -40));
                                        }
                                        if (AITimer is 140)
                                        {
                                            Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                                            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20;
                                            SoundEngine.PlaySound(SoundID.NPCDeath52 with { Volume = 2 }, NPC.position);
                                            for (int i = 0; i < 40; i++)
                                            {
                                                Shoot((new Vector2(Main.rand.Next(1584, 1631), 1213) + SoullessArea.Offset.ToVector2()) * 16, ProjectileType<Shadeburst2_Proj>(), NPC.damage, new Vector2(Main.rand.NextFloat(-2, 2), Main.rand.NextFloat(-26, -14)), 5);
                                                Shoot((new Vector2(Main.rand.Next(1459, 1503), 1213) + SoullessArea.Offset.ToVector2()) * 16, ProjectileType<Shadeburst2_Proj>(), NPC.damage, new Vector2(Main.rand.NextFloat(-2, 2), Main.rand.NextFloat(-26, -14)), 5);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (AITimer++ is 75)
                                        {
                                            SwapAnimation(2);
                                            NPC.netUpdate = true;
                                        }
                                    }
                                    if (finalPhase ? (AITimer is 80 or 200) : (AITimer is 80))
                                    {
                                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20;
                                        SoundEngine.PlaySound(SoundID.NPCDeath52 with { Volume = 2 }, NPC.position);
                                        for (int i = 0; i < 40; i++)
                                        {
                                            Shoot((new Vector2(Main.rand.Next(1513, 1574), 1053) + SoullessArea.Offset.ToVector2()) * 16, ProjectileType<Shadeburst2_Proj>(), NPC.damage, new Vector2(Main.rand.NextFloat(-2, 2), Main.rand.NextFloat(14, 26)), 5);
                                        }
                                    }
                                    if (aniType == 0 && AITimer > (finalPhase ? 220 : 100))
                                    {
                                        AITimer = 0;
                                        TimerRand = 9;
                                        NPC.netUpdate = true;
                                    }
                                    break;
                                case 7:
                                    NPC.LookAtEntity(player);
                                    NPC.alpha -= 10;
                                    if (NPC.alpha <= 0)
                                    {
                                        SoundEngine.PlaySound(CustomSounds.PortalWub with { Volume = 2 });
                                        Shoot((new Vector2(1481, 1213) + SoullessArea.Offset.ToVector2()) * 16, ProjectileType<Shadeburst_Tele2>(), 0, new Vector2(0, -40));
                                        Shoot((new Vector2(1609, 1213) + SoullessArea.Offset.ToVector2()) * 16, ProjectileType<Shadeburst_Tele2>(), 0, new Vector2(0, -40));
                                        TimerRand = 8;
                                        NPC.netUpdate = true;
                                    }
                                    break;
                                case 8:
                                    NPC.LookAtEntity(player);
                                    if (finalPhase)
                                    {
                                        if (AITimer++ is 75 or 135 or 195)
                                        {
                                            SwapAnimation(2);
                                            NPC.netUpdate = true;
                                        }
                                        if (AITimer is 120)
                                        {
                                            SoundEngine.PlaySound(CustomSounds.PortalWub with { Volume = 2 });
                                            Shoot((new Vector2(1481, 1213) + SoullessArea.Offset.ToVector2()) * 16, ProjectileType<Shadeburst_Tele2>(), 0, new Vector2(0, -40));
                                            Shoot((new Vector2(1609, 1213) + SoullessArea.Offset.ToVector2()) * 16, ProjectileType<Shadeburst_Tele2>(), 0, new Vector2(0, -40));

                                        }
                                        if (AITimer is 60)
                                        {
                                            SoundEngine.PlaySound(CustomSounds.PortalWub with { Volume = 2 });
                                            Shoot((new Vector2(1544, 1053) + SoullessArea.Offset.ToVector2()) * 16, ProjectileType<Shadeburst_Tele2>(), 0, new Vector2(0, 40));
                                        }
                                        if (AITimer is 140)
                                        {
                                            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20;
                                            SoundEngine.PlaySound(SoundID.NPCDeath52 with { Volume = 2 }, NPC.position);
                                            for (int i = 0; i < 40; i++)
                                            {
                                                Shoot((new Vector2(Main.rand.Next(1513, 1574), 1053) + SoullessArea.Offset.ToVector2()) * 16, ProjectileType<Shadeburst2_Proj>(), NPC.damage, new Vector2(Main.rand.NextFloat(-2, 2), Main.rand.NextFloat(14, 26)), 5);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (AITimer++ is 75)
                                        {
                                            SwapAnimation(2);
                                            NPC.netUpdate = true;
                                        }
                                    }
                                    if (finalPhase ? (AITimer is 80 or 200) : (AITimer is 80))
                                    {
                                        Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20;
                                        SoundEngine.PlaySound(SoundID.NPCDeath52 with { Volume = 2 }, NPC.position);
                                        for (int i = 0; i < 40; i++)
                                        {
                                            Shoot((new Vector2(Main.rand.Next(1584, 1631), 1213) + SoullessArea.Offset.ToVector2()) * 16, ProjectileType<Shadeburst2_Proj>(), NPC.damage, new Vector2(Main.rand.NextFloat(-2, 2), Main.rand.NextFloat(-26, -14)), 5);
                                            Shoot((new Vector2(Main.rand.Next(1459, 1503), 1213) + SoullessArea.Offset.ToVector2()) * 16, ProjectileType<Shadeburst2_Proj>(), NPC.damage, new Vector2(Main.rand.NextFloat(-2, 2), Main.rand.NextFloat(-26, -14)), 5);
                                        }
                                    }
                                    if (aniType == 0 && AITimer > (finalPhase ? 220 : 100))
                                    {
                                        AITimer = 0;
                                        TimerRand = 9;
                                        NPC.netUpdate = true;
                                    }
                                    break;
                                case 9:
                                    if (!repeat)
                                    {
                                        NPC.alpha += 10;
                                        if (NPC.alpha >= 255)
                                        {
                                            AITimer = 0;
                                            TimerRand = 0;
                                            repeat = true;
                                            NPC.netUpdate = true;
                                        }
                                        break;
                                    }
                                    repeat = false;
                                    AITimer = 0;
                                    TimerRand = 0;
                                    AIState = ActionState.Idle;
                                    NPC.netUpdate = true;
                                    break;
                            }
                            break;
                        #endregion

                        #region Shade Exhalation
                        case 4:
                            switch (TimerRand)
                            {
                                default:
                                    int attempts = 0;
                                    NPC.Center = PosPick();
                                    while (attempts++ < 20 && !Collision.CanHitLine(NPC.Center - new Vector2(10, 50), 20, 20, player.position - new Vector2(10, 80), 20, 20))
                                        NPC.Center = PosPick();
                                    if (attempts >= 20)
                                        NPC.position = new Vector2(player.Center.X + (Main.rand.NextBool() ? 240 : -240), player.Center.Y - 60);
                                    TimerRand = 1;
                                    NPC.netUpdate = true;
                                    break;
                                case 1:
                                    NPC.velocity *= .98f;
                                    NPC.LookAtEntity(player);
                                    NPC.alpha -= 20;
                                    if (NPC.alpha <= 0)
                                    {
                                        SoundEngine.PlaySound(SoundID.DD2_WitherBeastAuraPulse);
                                        for (int p = 0; p < Main.maxPlayers; p++)
                                        {
                                            if (!Main.player[p].active || Main.player[p].dead)
                                                continue;
                                            if (Main.netMode != NetmodeID.MultiplayerClient)
                                                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ProjectileType<ShadeGust_Tele>(), 0, 0, Main.myPlayer, NPC.whoAmI, Main.player[p].whoAmI);
                                        }
                                        TimerRand = 2;
                                        NPC.netUpdate = true;
                                    }
                                    break;
                                case 2:
                                    NPC.velocity *= .98f;
                                    NPC.LookAtEntity(player);
                                    if (++AITimer == 160 && !Main.dedServ)
                                        SoundEngine.PlaySound(CustomSounds.WindLong with { Volume = 2 });
                                    if (AITimer > 160)
                                    {
                                        if (bigFlareOpacity2 < 2)
                                            bigFlareOpacity2 += .1f;
                                        bigFlareOpacity += Main.rand.NextFloat(-.1f, .1f);
                                        bigFlareOpacity = MathHelper.Clamp(bigFlareOpacity, .9f, 1.1f);

                                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity = MathHelper.Max(Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity, 6);
                                        if (AITimer % 30 == 0)
                                        {
                                            if (Main.netMode != NetmodeID.MultiplayerClient)
                                            {
                                                int succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center - new Vector2(0, 40), Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 30f, 2000f);

                                                Scream succModProj = (Scream)Main.projectile[succ].ModProjectile;
                                                succModProj.effectColor = Color.GhostWhite;
                                                if (finalPhase)
                                                {
                                                    succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center - new Vector2(0, 40), Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 60f, 2000f);

                                                    succModProj = (Scream)Main.projectile[succ].ModProjectile;
                                                    succModProj.effectColor = Color.MediumPurple;
                                                }
                                            }
                                            if (!Main.dedServ)
                                                SoundEngine.PlaySound(CustomSounds.PortalWub with { Pitch = -.4f });
                                            for (int p = 0; p < Main.maxPlayers; p++)
                                            {
                                                Player player2 = Main.player[p];
                                                if (!player2.active || player2.dead || !Collision.CanHitLine(NPC.Center - new Vector2(10, 50), 20, 20, player2.Center - new Vector2(10, 80), 20, 20))
                                                    continue;
                                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                                    Projectile.NewProjectile(NPC.GetSource_FromAI(), player2.Center, Vector2.Zero, ProjectileType<Warden_CandleHitbox>(), 0, 0, player2.whoAmI);
                                                if (finalPhase)
                                                {
                                                    int hitDirection = player2.RightOfDir(NPC);
                                                    BaseAI.DamagePlayer(player2, NPC.damage, 6, hitDirection, NPC);
                                                }
                                            }
                                        }
                                    }
                                    if (AITimer > 300)
                                    {
                                        AITimer = 0;
                                        TimerRand = 3;
                                        NPC.netUpdate = true;
                                    }
                                    break;
                                case 3:
                                    if (bigFlareOpacity2 > 0)
                                        bigFlareOpacity2 -= .05f;
                                    if (++AITimer > 60)
                                    {
                                        bigFlareOpacity2 = 0;

                                        AITimer = 0;
                                        TimerRand = 0;
                                        AIState = ActionState.Idle;
                                        NPC.netUpdate = true;
                                    }
                                    break;
                            }
                            break;
                        #endregion

                        #region Giant Mask
                        case 5:
                            switch (TimerRand)
                            {
                                default:
                                    NPC.velocity *= 0;
                                    NPC.Center = PosPick();
                                    TimerRand = 1;
                                    NPC.netUpdate = true;
                                    break;
                                case 1:
                                    NPC.LookAtEntity(player);
                                    NPC.alpha -= 10;
                                    if (NPC.alpha <= 0)
                                    {
                                        TimerRand = 2;
                                        NPC.netUpdate = true;
                                    }
                                    break;
                                case 2:
                                    NPC.LookAtEntity(player);
                                    NPC.velocity *= 0.96f;
                                    if (AITimer++ == 30)
                                        Shoot(NPC.Center, ProjectileType<Warden_GiantMask>(), (int)(NPC.damage * 1.5f), Vector2.Zero, HideAndSeek);
                                    if (AITimer == 35)
                                    {
                                        SwapAnimation(2);
                                        NPC.velocity.X = -7 * NPC.spriteDirection;
                                    }
                                    if (aniType == 0 && AITimer > 140)
                                    {
                                        AITimer = 0;
                                        TimerRand = 0;
                                        AIState = ActionState.Idle;
                                        NPC.netUpdate = true;
                                    }
                                    break;
                            }
                            break;
                        #endregion

                        #region Soul Cage
                        case 6:
                            player.RedemptionScreen().cutscene = true;
                            switch (TimerRand)
                            {
                                default:
                                    Teleport(true, new Vector2(player.Center.X < (1543 + SoullessArea.Offset.X) * 16 ? 100 : -100, 0));
                                    player.AddBuff(BuffType<Stunned2Debuff>(), 180);
                                    for (int k = 0; k < 40; k++)
                                    {
                                        double angle = Main.rand.NextDouble() * 2d * Math.PI;
                                        vector.X = (float)(Math.Sin(angle) * 100);
                                        vector.Y = (float)(Math.Cos(angle) * 100);
                                        Dust dust2 = Main.dust[Dust.NewDust(player.Center + vector, 2, 2, DustID.AncientLight, 0f, 0f, 100, default, 3f)];
                                        dust2.noGravity = true;
                                        dust2.velocity = -player.DirectionTo(dust2.position) * 10f;
                                    }
                                    TimerRand = 1;
                                    NPC.velocity *= 0;
                                    NPC.netUpdate = true;
                                    break;
                                case 1:
                                    NPC.LookAtEntity(player);
                                    NPC.alpha -= 10;
                                    if (NPC.alpha <= 0)
                                    {
                                        TimerRand = 2;
                                        NPC.netUpdate = true;
                                    }
                                    break;
                                case 2:
                                    NPC.LookAtEntity(player);
                                    NPC.MoveToVector2(new Vector2(player.Center.X < (1543 + SoullessArea.Offset.X) * 16 ? player.Center.X + 100 : player.Center.X - 100, player.Center.Y), 10);
                                    if (AITimer++ < 55)
                                    {
                                        int dustIndex1 = Dust.NewDust(new Vector2(NPC.Center.X, NPC.Center.Y - 34), 10, 10, DustID.AncientLight, 0f, 0f, 100, default, 2f);
                                        Dust dust = Main.dust[dustIndex1];
                                        dust.noGravity = true;
                                        dust.velocity = NPC.DirectionTo(player.Center) * 8;
                                    }
                                    if (AITimer is 50 or 55 or 60 or 65)
                                    {
                                        for (int k = 0; k < 20; k++)
                                        {
                                            double angle = Main.rand.NextDouble() * 2d * Math.PI;
                                            vector.X = (float)(Math.Sin(angle) * 60);
                                            vector.Y = (float)(Math.Cos(angle) * 60);
                                            Dust dust2 = Main.dust[Dust.NewDust(player.Center + vector, 2, 2, DustID.AncientLight, 0f, 0f, 100, default, 3f)];
                                            dust2.noGravity = true;
                                            dust2.velocity = -player.DirectionTo(dust2.position) * 5f;
                                        }
                                    }
                                    if (AITimer is 55 or 60 or 65 or 70)
                                    {
                                        CombatText.NewText(player.getRect(), Colors.RarityRed, (int)(player.statLifeMax2 * .1f), true, true);
                                        for (int i = 0; i < 20; i++)
                                        {
                                            int dustIndex = Dust.NewDust(new Vector2(player.position.X, player.position.Y), player.width, player.height, DustID.SpectreStaff, 0f, 0f, 100, default, 4f);
                                            Main.dust[dustIndex].velocity *= 10f;
                                        }
                                        RedeDraw.SpawnExplosion(player.Center, Color.GhostWhite, shakeAmount: 0, scale: Main.rand.NextFloat(1.5f, 2.5f), noDust: true, rot: Main.rand.NextFloat(MathHelper.PiOver4, 3 * MathHelper.PiOver4), tex: "Redemption/Textures/SwordClash");
                                        if (!Main.dedServ)
                                            SoundEngine.PlaySound(CustomSounds.Slash2 with { Pitch = .2f }, player.position);
                                        NPC.Shoot(player.Center, ProjectileType<PlayerSoul_Proj>(), 0, RedeHelper.PolarVector(Main.rand.Next(9, 14), RedeHelper.RandomRotation()), SoundID.NPCDeath39, ai1: player.whoAmI);
                                        player.AddBuff(BuffType<SoulSplitDebuff>(), 600);
                                    }
                                    if (AITimer > 200)
                                    {
                                        AITimer = 0;
                                        TimerRand = 0;
                                        AIState = ActionState.Idle;
                                        NPC.netUpdate = true;
                                    }
                                    break;
                            }
                            break;
                        #endregion

                        #region Spinny Giant Masks
                        case 7:
                            switch (TimerRand)
                            {
                                default:
                                    NPC.velocity *= 0;
                                    NPC.Center = PosPick();
                                    TimerRand = 1;
                                    NPC.netUpdate = true;
                                    break;
                                case 1:
                                    NPC.LookAtEntity(player);
                                    NPC.alpha -= 10;
                                    if (NPC.alpha <= 0)
                                    {
                                        TimerRand = 2;
                                        NPC.netUpdate = true;
                                    }
                                    break;
                                case 2:
                                    NPC.velocity *= .9f;

                                    int interval = HideAndSeek >= 1 ? 100 : 120;
                                    if (!Main.expertMode)
                                        interval += 10;
                                    else if (Main.getGoodWorld)
                                        interval -= 10;
                                    if (HideAndSeek > 1)
                                        interval -= 20;

                                    if (AITimer++ % interval == 0 && Main.netMode != NetmodeID.MultiplayerClient)
                                    {
                                        SoundEngine.PlaySound(SoundID.DD2_EtherianPortalSpawnEnemy with { Pitch = .5f }, player.position);
                                        int count = Main.rand.Next(2, HideAndSeek >= 1 ? 5 : 4);
                                        float randRot = RedeHelper.RandomRotation();
                                        for (int i = 0; i < count; i++)
                                        {
                                            int p = Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center, Vector2.Zero, ProjectileType<Warden_SpinningGiantMask>(), NPCHelper.HostileProjDamage(NPC.damage), 3, Main.myPlayer, i, ai2: NPC.whoAmI);
                                            Main.projectile[p].localAI[1] = randRot;
                                            (Main.projectile[p].ModProjectile as Warden_SpinningGiantMask).maskCount = count;
                                        }
                                    }

                                    if (AITimer >= 400)
                                    {
                                        AITimer = 0;
                                        TimerRand = 0;
                                        AIState = ActionState.Idle;
                                        NPC.netUpdate = true;
                                    }
                                    break;
                            }
                            break;
                            #endregion

                            #region Marionette
                            /*
                        case 7:
                            switch (TimerRand)
                            {
                                default:
                                    Teleport(true, new Vector2(player.Center.X < (1543 + SoullessArea.Offset.X) * 16 ? 100 : -100, 0));
                                    player.AddBuff(BuffType<Stunned2Debuff>(), 60);
                                    for (int k = 0; k < 40; k++)
                                    {
                                        double angle = Main.rand.NextDouble() * 2d * Math.PI;
                                        vector.X = (float)(Math.Sin(angle) * 100);
                                        vector.Y = (float)(Math.Cos(angle) * 100);
                                        Dust dust2 = Main.dust[Dust.NewDust(player.Center + vector, 2, 2, DustID.AncientLight, 0f, 0f, 100, default, 3f)];
                                        dust2.noGravity = true;
                                        dust2.velocity = -player.DirectionTo(dust2.position) * 10f;
                                    }
                                    TimerRand = 1;
                                    NPC.velocity *= 0;
                                    NPC.netUpdate = true;
                                    break;
                                case 1:
                                    NPC.LookAtEntity(player);
                                    NPC.alpha -= 10;
                                    if (NPC.alpha <= 0)
                                    {
                                        TimerRand = 2;
                                        NPC.netUpdate = true;
                                    }
                                    break;
                                case 2:
                                    NPC.LookAtEntity(player);
                                    if (AITimer++ < 60)
                                        NPC.MoveToVector2(new Vector2(player.Center.X < (1543 + SoullessArea.Offset.X) * 16 ? player.Center.X + 100 : player.Center.X - 100, player.Center.Y - 100), 10);
                                    else
                                        NPC.MoveToVector2(new Vector2(player.Center.X - 300, player.Center.Y - 100), 10);
                                    if (AITimer < 35)
                                    {
                                        int dustIndex1 = Dust.NewDust(new Vector2(NPC.Center.X, NPC.Center.Y - 34), 10, 10, DustID.AncientLight, 0f, 0f, 100, default, 2f);
                                        Dust dust = Main.dust[dustIndex1];
                                        dust.noGravity = true;
                                        dust.velocity = NPC.DirectionTo(player.Center) * 8;
                                    }
                                    if (AITimer is 30)
                                    {
                                        for (int k = 0; k < 20; k++)
                                        {
                                            double angle = Main.rand.NextDouble() * 2d * Math.PI;
                                            vector.X = (float)(Math.Sin(angle) * 60);
                                            vector.Y = (float)(Math.Cos(angle) * 60);
                                            Dust dust2 = Main.dust[Dust.NewDust(player.Center + vector, 2, 2, DustID.AncientLight, 0f, 0f, 100, default, 3f)];
                                            dust2.noGravity = true;
                                            dust2.velocity = -player.DirectionTo(dust2.position) * 5f;

                                            int dustIndex1 = Dust.NewDust(player.position, player.width, player.height, DustID.AncientLight, 0f, 0f, 100, default, 2f);
                                            Dust dust = Main.dust[dustIndex1];
                                            dust.noGravity = true;
                                            dust.velocity.Y = -15;
                                        }
                                    }
                                    if (AITimer is 35)
                                    {
                                        for (int i = 0; i < 20; i++)
                                        {
                                            int dustIndex = Dust.NewDust(player.position, player.width, player.height, DustID.PurificationPowder, 0f, 0f, 100, default, 4f);
                                            Main.dust[dustIndex].velocity *= 10f;
                                        }
                                        RedeHelper.SpawnNPC(Terraria.Entity.InheritSource(NPC), (int)player.Center.X, (int)player.Center.Y - 100, NPCType<Marionette_Player>(), player.whoAmI);
                                    }
                                    if (AITimer > 300 && !RedeHelper.AnyProjectiles(ProjectileType<ShadowMaw>()))
                                    {
                                        AITimer = 0;
                                        TimerRand = 0;
                                        AIState = ActionState.Idle;
                                        NPC.netUpdate = true;
                                    }
                                    break;
                            }
                            break;
                            */
                            #endregion
                    }
                    break;
                case ActionState.HideAndSeek:
                    switch (TimerRand)
                    {
                        case 0:
                            NPC.velocity *= 0f;
                            NPC.Center = PosPick();
                            SoundEngine.PlaySound(SoundID.Zombie83, player.position);
                            if (finalPhase)
                            {
                                MaskPhase = Warden_FacesFront2.FalseMaskChoice(true);
                                NPC.netUpdate = true;
                            }

                            Vector2 spawn = PosPick();
                            int fakes = NPCType<Warden_Fake>();
                            if (NPC.type == NPCType<Warden_Echo>())
                                fakes = NPCType<Warden_Echo_Fake>();
                            if (finalPhase)
                            {
                                for (int i = 0; i < 11; i++)
                                    RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)spawn.X, (int)spawn.Y, fakes, NPC.whoAmI);
                            }
                            else
                            {
                                for (int i = 0; i < 3 + (int)(MaskPhase * 2); i++)
                                    RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)spawn.X, (int)spawn.Y, fakes, NPC.whoAmI);
                            }
                            for (int p = 0; p < Main.maxPlayers; p++)
                            {
                                if (!Main.player[p].active || Main.player[p].dead)
                                    continue;
                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    if (finalPhase)
                                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ProjectileType<Warden_FacesFront2>(), 0, 0, Main.player[p].whoAmI, MaskPhase - 1);
                                    else
                                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ProjectileType<Warden_FacesFront>(), 0, 0, Main.player[p].whoAmI, MaskPhase);
                                }
                                Main.player[p].AddBuff(BuffID.Cursed, 300);
                            }
                            TimerRand = 1;
                            NPC.netUpdate = true;
                            break;
                        case 1:
                            NPC.LookAtEntity(player);
                            NPC.dontTakeDamage = true;
                            NPC.chaseable = false;
                            NPC.alpha -= 2;
                            if (NPC.alpha <= 0)
                            {
                                NPC.Shoot(NPC.Center, ProjectileType<ProjDeath>(), 0, Vector2.Zero);
                                NPC.dontTakeDamage = false;
                                TimerRand = 2;
                                NPC.netUpdate = true;
                                if (Main.netMode == NetmodeID.Server && NPC.whoAmI < Main.maxNPCs)
                                    NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
                            }
                            break;
                        case 2:
                            if (ArenaSystem.ArenaPlayerIDs.Contains(Main.LocalPlayer.whoAmI) && Main.LocalPlayer.DistanceSQ(NPC.Center) <= 200f * 200f)
                            {
                                Main.LocalPlayer.RedemptionSubworld().forceZoom = true;
                            }

                            if (AITimer == 2400 - 300)
                                SoundEngine.PlaySound(SoundID.NPCDeath6.WithPitchOffset(-0.5f));
                            if (AITimer == 2400 - 240)
                                SoundEngine.PlaySound(SoundID.NPCDeath6.WithPitchOffset(-0.3f));
                            if (AITimer == 2400 - 180)
                                SoundEngine.PlaySound(SoundID.NPCDeath6.WithPitchOffset(-0.1f));
                            if (AITimer == 2400 - 120)
                                SoundEngine.PlaySound(SoundID.NPCDeath6.WithPitchOffset(0.1f));
                            if (AITimer == 2400 - 60)
                                SoundEngine.PlaySound(SoundID.NPCDeath6.WithPitchOffset(0.3f));
                            if (AITimer++ > 2400)
                            {
                                AITimer = 0;
                                TimerRand = 3;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 3: // :(
                            NPC.dontTakeDamage = false;
                            NPC.chaseable = true;
                            for (int p = 0; p < Main.maxPlayers; p++)
                            {
                                if (!Main.player[p].active || Main.player[p].dead)
                                    continue;
                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                    Projectile.NewProjectile(NPC.GetSource_FromAI(), Main.player[p].Center, Vector2.Zero, ProjectileType<Warden_CandleHitbox>(), 0, 0, Main.player[p].whoAmI, 0, 1);
                            }
                            if (finalPhase)
                                MaskPhase = 0;
                            AITimer = 0;
                            TimerRand = 0;
                            AIState = ActionState.Idle;
                            NPC.netUpdate = true;
                            break;
                        case 4: // :)
                            NPC.dontTakeDamage = false;
                            NPC.chaseable = true;
                            if (finalPhase)
                                MaskPhase = 0;
                            AITimer = 0;
                            TimerRand = 0;
                            AIState = ActionState.Idle;
                            NPC.netUpdate = true;
                            break;
                    }
                    break;
                case ActionState.PhaseTransition:
                    switch (TimerRand)
                    {
                        default:
                            if (!Main.dedServ)
                                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossSoulless2");
                            NPC.dontTakeDamage = true;
                            NPC.velocity *= 0f;
                            NPC.alpha += 5;
                            if (NPC.alpha >= 255)
                            {
                                NPC.Center = PosCenter();
                                TimerRand = 1;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 1:
                            NPC.alpha -= 10;
                            if (NPC.alpha <= 0)
                            {
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            ScreenPlayer.CutsceneLock(player, NPC, ScreenPlayer.CutscenePriority.Max, 0, 0, 0);
                            if (AITimer++ == 10 && !Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.WardenFear);
                            if (AITimer is 110)
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 30;
                            if (AITimer > 110 && AITimer < 420)
                            {
                                if (bigFlareOpacity2 < 2)
                                    bigFlareOpacity2 += .1f;
                                bigFlareOpacity += Main.rand.NextFloat(-.1f, .1f);
                                bigFlareOpacity = MathHelper.Clamp(bigFlareOpacity, .9f, 1.1f);

                                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity = MathHelper.Max(Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity, 5);

                                finalPhase = true;
                                MaskPhase = 0;
                                Shoot(NPC.Center, ProjectileType<Shadeburst1_Proj>(), 0, RedeHelper.PolarVector(10, Main.rand.NextFloat(0, MathHelper.TwoPi)), 4);
                                if (AITimer % 30 == 0)
                                {
                                    if (Main.netMode != NetmodeID.MultiplayerClient)
                                    {
                                        int succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center - new Vector2(0, 40), Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 60f, 1000f);

                                        Scream succModProj = (Scream)Main.projectile[succ].ModProjectile;
                                        succModProj.effectColor = Color.GhostWhite;
                                    }
                                }
                            }
                            else
                            {
                                if (bigFlareOpacity2 > 0)
                                    bigFlareOpacity2 -= .1f;
                            }
                            if (AITimer == 20)
                            {
                                NPC.Shoot(NPC.Center, ProjectileType<ShockwaveBoom3>(), 0, Vector2.Zero);
                                for (int p = 0; p < Main.maxProjectiles; p++)
                                {
                                    if (!Main.projectile[p].active || Main.projectile[p].type != ProjectileType<WardenCandle>())
                                        continue;
                                    Main.projectile[p].Kill();
                                }
                                for (int p = 0; p < Main.maxPlayers; p++)
                                {
                                    if (!Main.player[p].active || Main.player[p].dead)
                                        continue;
                                    if (Main.netMode != NetmodeID.MultiplayerClient)
                                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ProjectileType<WardenCandle>(), 0, 0, Main.player[p].whoAmI, NPC.whoAmI);
                                }
                            }
                            if (AITimer >= 480)
                            {
                                NPC.alpha += 5;
                                NPC.velocity *= 0.98f;
                                if (NPC.alpha >= 255)
                                {
                                    bigFlareOpacity2 = 0;
                                    HideAndSeek = 0;
                                    NPC.dontTakeDamage = false;
                                    NPC.life = NPC.lifeMax;
                                    MaskPhase = 0;
                                    TimerRand = 0;
                                    AITimer = 0;
                                    AIState = ActionState.Attacks;
                                    ID = 6;
                                    NPC.netUpdate = true;
                                    if (Main.netMode == NetmodeID.Server && NPC.whoAmI < Main.maxNPCs)
                                        NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
                                }
                            }
                            break;
                    }
                    break;
                case ActionState.Teddy:
                    ScreenPlayer.CutsceneLock(player, NPC, ScreenPlayer.CutscenePriority.High, 0, 0, 0);
                    RedeSystem.Silence = true;
                    NPC.dontTakeDamage = true;
                    if (AITimer++ < 500)
                        MaskPhase = 2;
                    else
                        MaskPhase = 4;
                    if (AITimer == 60)
                        Main.NewText(Language.GetTextValue("Mods.Redemption.StatusMessage.Other.Warden1"), Colors.RarityPurple.R, Colors.RarityPurple.G, Colors.RarityPurple.B);
                    if (AITimer == 300 && !Main.dedServ)
                    {
                        string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.Warden.Teddy1");
                        string s2 = Language.GetTextValue("Mods.Redemption.Cutscene.Warden.Teddy2");
                        DialogueChain chain = new();
                        chain.Add(new(NPC, s1, Color.GhostWhite, Color.DarkSlateGray, voice, .08f, .5f, 2f, true, bubble: Bubble, modifier: modifier))
                             .Add(new(NPC, s2, Color.GhostWhite, Color.DarkSlateGray, voice, .08f, 2f, .5f, true, bubble: Bubble, modifier: modifier, endID: 1));
                        chain.OnEndTrigger += Chain_OnEndTrigger;
                        ChatUI.Display();
                        ChatUI.Add(chain);
                    }
                    if (AITimer >= 5000)
                    {
                        NPC.dontTakeDamage = false;
                        AIState = ActionState.Idle;
                        AITimer = 0;
                        NPC.netUpdate = true;
                        if (Main.netMode == NetmodeID.Server && NPC.whoAmI < Main.maxNPCs)
                            NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
                    }
                    break;
                case ActionState.Saved:
                    NPC.SetDefaults(NPCType<Warden_Saved>());
                    NPC.netUpdate = true;
                    break;
            }
            if (NPC.type != NPCType<Warden_Echo>() && (NPC.AnyNPCs(NPCType<Keeper_Soulless>()) || NPC.AnyNPCs(NPCType<Keeper_Saved>())) && AIState > ActionState.Begin)
            {
                if (AIState != ActionState.Saved)
                {
                    NPC.velocity *= 0;
                    AIState = ActionState.Saved;
                    AITimer = 0;
                    NPC.netUpdate = true;
                }
            }
        }
        private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
        {
            AITimer = 5000;
        }
        public override void FindFrame(int frameHeight)
        {
            switch (aniType)
            {
                case 0:
                    if (++NPC.frameCounter >= 5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y >= 4 * frameHeight)
                            NPC.frame.Y = 0;
                    }
                    break;
                case 1:
                    if (++NPC.frameCounter >= 5)
                    {
                        NPC.frameCounter = 0;
                        if (NPC.frame.Y++ >= 12)
                        {
                            NPC.frame.Y = 0;
                            aniType = 0;
                        }
                    }
                    break;
                case 2:
                    if (++NPC.frameCounter >= 5)
                    {
                        NPC.frameCounter = 0;
                        if (++NPC.frame.Y >= 5)
                        {
                            NPC.frame.Y = 0;
                            aniType = 0;
                        }
                    }
                    break;
            }
        }
        private void SwapAnimation(int type = 0)
        {
            NPC.frameCounter = 0;
            NPC.frame.Y = 0;
            aniType = type;
        }
        public override bool CheckDead()
        {
            if (finalPhase)
                return true;
            NPC.life = 1;
            AITimer = 0;
            TimerRand = 0;
            AIState = ActionState.PhaseTransition;
            NPC.netUpdate = true;
            for (int p = 0; p < Main.maxProjectiles; p++)
            {
                if (!Main.projectile[p].active || Main.projectile[p].type != ProjectileType<WardenCandle>())
                    continue;
                Main.projectile[p].Kill();
            }
            return false;
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (hit.Damage > 1 && AIState is ActionState.HideAndSeek && TimerRand is 2)
            {
                TimerRand = 4;
                NPC.netUpdate = true;
            }
        }
        public void Teleport(bool specialPos, Vector2 teleportPos)
        {
            Player player = Main.player[NPC.target];
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                if (!specialPos)
                {
                    switch (Main.rand.Next(2))
                    {
                        case 0:
                            Vector2 newPos = new(Main.rand.Next(-400, -250), Main.rand.Next(-200, 50));
                            NPC.Center = player.Center + newPos;
                            NPC.netUpdate = true;
                            break;
                        case 1:
                            Vector2 newPos2 = new(Main.rand.Next(250, 400), Main.rand.Next(-200, 50));
                            NPC.Center = player.Center + newPos2;
                            NPC.netUpdate = true;
                            break;
                    }
                }
                else
                {
                    NPC.Center = player.Center + teleportPos;
                    NPC.netUpdate = true;
                }
            }
        }
        public static Vector2 PosCenter() => (new Vector2(1543, 1125) + SoullessArea.Offset.ToVector2()) * 16;
        public static Vector2 PosPick(bool leftOnly = false, bool rightOnly = false)
        {
            Vector2[] pickArray;
            if (leftOnly)
            {
                pickArray = new Vector2[]
                {
                    new Vector2(1477, 1085),
                    new Vector2(1481, 1153),
                };
            }
            else if (rightOnly)
            {
                pickArray = new Vector2[]
                {
                    new Vector2(1610, 1086),
                    new Vector2(1612, 1151),
                };
            }
            else
            {
                pickArray = new Vector2[]
                {
                    //TopLeft
                    new Vector2(1508, 1067),
                    new Vector2(1477, 1085),
                    new Vector2(1513, 1098),
                    //TopRight
                    new Vector2(1610, 1086),
                    new Vector2(1579, 1067),
                    new Vector2(1577, 1100),
                    //BottomRight
                    new Vector2(1575, 1136),
                    new Vector2(1612, 1151),
                    new Vector2(1576, 1173),
                    //BottomLeft
                    new Vector2(1481, 1153),
                    new Vector2(1513, 1173),
                    new Vector2(1511, 1135),
                };
            }
            return (pickArray[Main.rand.Next(pickArray.Length)] + SoullessArea.Offset.ToVector2()) * 16;
        }
        public override Color? GetAlpha(Color drawColor)
        {
            if (NPC.type == NPCType<Warden_Echo>())
                return Color.White * NPC.Opacity;
            return drawColor * NPC.Opacity;
        }
        public float drawTimer;
        public float bigFlareOpacity;
        public float bigFlareOpacity2;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            candleSwingTex ??= Request<Texture2D>(Texture + "_CandleExtinguish");
            ShadeBurstTex ??= Request<Texture2D>(Texture + "_ShadeBurst");

            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 drawCenter = NPC.Center;
            if (NPC.IsABestiaryIconDummy)
            {
                spriteBatch.Draw(texture.Value, NPC.Center - screenPos, NPC.frame, NPC.IsABestiaryIconDummy ? NPC.GetBestiaryEntryColor() : NPC.GetAlpha(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);
                return false;
            }
            spriteBatch.End();
            spriteBatch.BeginAdditive();

            if (bigFlareOpacity2 > 0)
            {
                Texture2D bigFlareAni = Request<Texture2D>("Redemption/Textures/BigFlare").Value;
                Vector2 flareOrigin = new(bigFlareAni.Width / 2f, bigFlareAni.Height / 2f);
                spriteBatch.Draw(bigFlareAni, NPC.Center - screenPos, null, NPC.GetAlpha(Color.GhostWhite) * bigFlareOpacity * bigFlareOpacity2, 0, flareOrigin, NPC.scale * bigFlareOpacity * bigFlareOpacity2, effects, 0);
                spriteBatch.Draw(bigFlareAni, NPC.Center - screenPos, null, NPC.GetAlpha(Color.GhostWhite) * bigFlareOpacity * bigFlareOpacity2 * .5f, 0, flareOrigin, NPC.scale * bigFlareOpacity * bigFlareOpacity2 * 2, effects, 0);
                spriteBatch.Draw(bigFlareAni, NPC.Center - screenPos, null, NPC.GetAlpha(Color.GhostWhite) * bigFlareOpacity * bigFlareOpacity2 * .3f, 0, flareOrigin, NPC.scale * bigFlareOpacity * bigFlareOpacity2 * 4, effects, 0);
            }
            int height = candleSwingTex.Value.Height / 12;
            int y = height * NPC.frame.Y;
            Rectangle rect = new(0, y, candleSwingTex.Value.Width, height);
            Vector2 origin = new(candleSwingTex.Value.Width / 2f, height / 2f);
            int height2 = ShadeBurstTex.Value.Height / 5;
            int y2 = height2 * NPC.frame.Y;
            Rectangle rect2 = new(0, y2, ShadeBurstTex.Value.Width, height2);
            Vector2 origin2 = new(ShadeBurstTex.Value.Width / 2f, height2 / 2f);

            if (NPC.type == NPCType<Warden_Echo>())
            {
                int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.WispDye);
                spriteBatch.End();
                spriteBatch.BeginAdditive(true);
                GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);
            }
            else
            {
                spriteBatch.End();
                spriteBatch.BeginDefault();
            }
            if (finalPhase)
            {
                switch (aniType)
                {
                    case 0:
                        RedeDraw.DrawTreasureBagEffect(spriteBatch, texture.Value, ref drawTimer, NPC.Center - screenPos, NPC.frame, NPC.GetAlpha(RedeColor.COLOR_GLOWPULSE), NPC.rotation, NPC.frame.Size() / 2, NPC.scale + .1f, effects);
                        break;
                    case 1:
                        RedeDraw.DrawTreasureBagEffect(spriteBatch, candleSwingTex.Value, ref drawTimer, NPC.Center - screenPos, new Rectangle?(rect), NPC.GetAlpha(RedeColor.COLOR_GLOWPULSE), NPC.rotation, origin, NPC.scale + .1f, effects);
                        break;
                    case 2:
                        RedeDraw.DrawTreasureBagEffect(spriteBatch, ShadeBurstTex.Value, ref drawTimer, NPC.Center - screenPos, new Rectangle?(rect2), NPC.GetAlpha(RedeColor.COLOR_GLOWPULSE), NPC.rotation, origin2, NPC.scale + .1f, effects);
                        break;
                }
            }
            switch (aniType)
            {
                case 0:
                    spriteBatch.Draw(texture.Value, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);
                    break;
                case 1:
                    Main.spriteBatch.Draw(candleSwingTex.Value, drawCenter - screenPos, new Rectangle?(rect), NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0f);
                    break;
                case 2:
                    Main.spriteBatch.Draw(ShadeBurstTex.Value, drawCenter - screenPos, new Rectangle?(rect2), NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin2, NPC.scale, effects, 0f);
                    break;
            }
            if (NPC.type == NPCType<Warden_Echo>())
            {
                spriteBatch.End();
                spriteBatch.BeginDefault();
            }
            Vector2 maskCenter = new(NPC.Center.X + (5 * NPC.spriteDirection), NPC.Center.Y - 35);
            if (!finalPhase)
            {
                int height3 = faces.Value.Height / 5;
                int y3 = height3 * (int)MaskPhase;
                spriteBatch.Draw(faces.Value, maskCenter - screenPos, new Rectangle?(new Rectangle(0, y3, faces.Value.Width, height3)), NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, new Vector2(faces.Value.Width / 2f, height3 / 2f), NPC.scale, effects, 0f);
            }
            if (finalPhase && MaskPhase != 0)
            {
                int height3 = falseFaces.Value.Height / 27;
                int y3 = height3 * ((int)MaskPhase - 1);
                spriteBatch.Draw(falseFaces.Value, maskCenter - screenPos, new Rectangle?(new Rectangle(0, y3, falseFaces.Value.Width, height3)), NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, new Vector2(falseFaces.Value.Width / 2f, height3 / 2f), NPC.scale, effects, 0f);
            }
            return false;
        }
    }
    public class Warden_SwingHitbox : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetDefaults()
        {
            Projectile.width = 174;
            Projectile.height = 174;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.timeLeft = 9;
        }
        public override void AI()
        {
            int boss = (int)Projectile.ai[2];
            NPC npc2 = Main.npc[boss];
            if (boss < 0 || boss >= 200 || !npc2.active || (npc2.type != NPCType<Warden>() && npc2.type != NPCType<Warden_Echo>()))
                Projectile.Kill();
            Vector2 HitPos = new(npc2.spriteDirection == -1 ? npc2.Center.X - 60 : npc2.Center.X + 60, npc2.Center.Y);
            Projectile.Center = HitPos;
        }
    }
    public class Warden_CandleHitbox : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetDefaults()
        {
            Projectile.width = 174;
            Projectile.height = 174;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.timeLeft = 10;
        }
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            Projectile.Center = player.Center;
        }
    }
    public class Warden_Saved : ModNPC
    {
        public override string Texture => "Redemption/NPCs/Bosses/Warden/Warden";
        private static Asset<Texture2D> closureTex;
        public override void Load()
        {
            if (Main.dedServ)
                return;
            closureTex = Request<Texture2D>(Texture + "_Transformation");
        }
        public override void Unload()
        {
            closureTex = null;
        }

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 4;
            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 300000;
            NPC.damage = 150;
            NPC.defense = 0;
            NPC.knockBackResist = 0f;
            NPC.width = 72;
            NPC.height = 102;
            NPC.lavaImmune = true;
            NPC.noGravity = true;
            NPC.dontTakeDamage = true;
            NPC.noTileCollide = true;
            NPC.netAlways = true;
            NPC.chaseable = false;
        }
        private static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_Black.Value : null;
        private static readonly SoundStyle voice = CustomSounds.Voice with { Volume = 0 };

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CanHitNPC(NPC target) => false;
        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.6f * balance);
            NPC.damage = (int)(NPC.damage * 0.6f);
        }
        public Vector2 MoveVector2;
        public Vector2 vector;
        public int closureFrame;
        public int frameCounters;
        public int aniType;
        public readonly Vector2 modifier = new(0, -240);
        private int keeperID;
        private bool keeperActive;
        public override void AI()
        {
            Player player = Main.player[NPC.target];
            if (NPC.target < 0 || NPC.target >= 255 || player.dead || !player.active)
                NPC.TargetClosest(true);
            switch (aniType)
            {
                case 0:
                    if (++NPC.frameCounter >= 8)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += 108;
                        if (NPC.frame.Y >= 432)
                            NPC.frame.Y = 0;
                    }
                    break;
                case 1:
                    if (++frameCounters >= 5)
                    {
                        frameCounters = 0;
                        if (++closureFrame >= 5)
                            closureFrame = 3;
                    }
                    break;
            }
            keeperID = NPC.FindFirstNPC(NPCType<Keeper_Saved>());
            if (keeperID > -1 && Main.npc[keeperID].active && Main.npc[keeperID].type == NPCType<Keeper_Saved>())
                keeperActive = true;
            else
                keeperActive = false;

            if (keeperActive)
                ScreenPlayer.CutsceneLock(Main.LocalPlayer, RedeHelper.CenterPoint(NPC.Center, Main.npc[keeperID].Center), ScreenPlayer.CutscenePriority.Max, 0, 0, 0);
            Vector2 SavedPos = new Vector2(SoullessArea.Offset.X + 1538, SoullessArea.Offset.Y + 1121) * 16;
            NPC.dontTakeDamage = true;
            NPC.spriteDirection = 1;
            NPC.MoveToVector2(SavedPos, NPC.DistanceSQ(SavedPos) > 2000 * 2000 ? 50 : 10);
            NPC.ai[2]++;
            if (!Main.dedServ)
            {
                if (NPC.ai[2] == 180 && keeperActive)
                {
                    string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.Warden.Teddy1");
                    string s2 = Language.GetTextValue("Mods.Redemption.Cutscene.Warden.Saved2");
                    string s3 = Language.GetTextValue("Mods.Redemption.Cutscene.Warden.Saved3");
                    string s4 = Language.GetTextValue("Mods.Redemption.Cutscene.Warden.Saved4");
                    string s5 = Language.GetTextValue("Mods.Redemption.Cutscene.Warden.Saved5");
                    string s6 = Language.GetTextValue("Mods.Redemption.Cutscene.Warden.Saved6");
                    string s7 = Language.GetTextValue("Mods.Redemption.Cutscene.Warden.Saved7");
                    string s8 = Language.GetTextValue("Mods.Redemption.Cutscene.Warden.Saved8");
                    string s9 = Language.GetTextValue("Mods.Redemption.Cutscene.Warden.Saved9");
                    string s10 = Language.GetTextValue("Mods.Redemption.Cutscene.Warden.Saved10");
                    DialogueChain chain = new();
                    chain.Add(new(NPC, s1, Color.GhostWhite, Color.DarkSlateGray, voice, .06f, 2f, .5f, false, bubble: Bubble, modifier: modifier))
                         .Add(new(NPC, s2, Color.GhostWhite, Color.DarkSlateGray, voice, .06f, 2f, .5f, true, bubble: Bubble, modifier: modifier))
                         .Add(new(Main.npc[keeperID], s3, Color.MediumPurple, Color.DarkMagenta, voice, .05f, 2f, .5f, false, bubble: Bubble, modifier: modifier))
                         .Add(new(Main.npc[keeperID], s4, Color.MediumPurple, Color.DarkMagenta, voice, .05f, 2f, .5f, true, bubble: Bubble, modifier: modifier))
                         .Add(new(NPC, s5, Color.GhostWhite, Color.DarkSlateGray, voice, .06f, 2f, .5f, false, bubble: Bubble, modifier: modifier))
                         .Add(new(NPC, s6, Color.GhostWhite, Color.DarkSlateGray, voice, .06f, 2f, .5f, true, bubble: Bubble, modifier: modifier))
                         .Add(new(Main.npc[keeperID], s7, Color.MediumPurple, Color.DarkMagenta, voice, .05f, 2f, .5f, false, bubble: Bubble, modifier: modifier))
                         .Add(new(Main.npc[keeperID], s8, Color.MediumPurple, Color.DarkMagenta, voice, .05f, 2f, .5f, false, bubble: Bubble, modifier: modifier))
                         .Add(new(Main.npc[keeperID], s9, Color.MediumPurple, Color.DarkMagenta, voice, .05f, 2f, .5f, false, bubble: Bubble, modifier: modifier))
                         .Add(new(Main.npc[keeperID], s10, Color.MediumPurple, Color.DarkMagenta, voice, .06f, 1.5f, 1f, true, bubble: Bubble, modifier: modifier, endID: 1));
                    chain.OnEndTrigger += Chain_OnEndTrigger;
                    ChatUI.Display();
                    ChatUI.Add(chain);
                }
            }
            if (NPC.ai[2] >= 5000)
            {
                aniType = 1;
                NPC.alpha++;
                if (Main.rand.NextBool(5))
                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.PurificationPowder);
            }
            if (NPC.ai[2] == 5100)
            {
                CombatText.NewText(NPC.getRect(), Color.GhostWhite, "Thank you...", true, false);
            }

            if (NPC.alpha >= 255)
            {
                DustHelper.DrawDustImage(new Vector2(NPC.Center.X + 80, NPC.Center.Y), 20, 1f, "Redemption/Effects/DustImages/Heart", 3, true, 0);
                for (int i = 0; i < 50; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.PurificationPowder, 0f, 0f, 100, default, 2.5f);
                    Main.dust[dustIndex].velocity *= 50;
                }
                Main.NewText(Language.GetTextValue("Mods.Redemption.StatusMessage.Other.Warden2"), Colors.RarityPurple.R, Colors.RarityPurple.G, Colors.RarityPurple.B);
                if (!RedeBossDowned.wardenSaved)
                {
                    for (int num = 0; num < 600; num++)
                    {
                        int xAxis = WorldGen.genRand.Next(1800 + SoullessArea.Offset.X - 45);
                        int yAxis = WorldGen.genRand.Next(1800 + SoullessArea.Offset.Y - 45);
                        for (int DecoX = xAxis; DecoX < xAxis + 45; DecoX++)
                        {
                            for (int DecoY = yAxis; DecoY < yAxis + 45; DecoY++)
                            {
                                ushort type = Framing.GetTileSafely(DecoX, DecoY).TileType;
                                if ((type == TileType<ShadestoneTile>() || type == TileType<ShadestoneMossyTile>()) && !Framing.GetTileSafely(DecoX, DecoY - 1).HasTile)
                                {
                                    if (WorldGen.genRand.NextBool(3))
                                        WorldGen.PlaceObject(DecoX, DecoY - 1, TileType<DreamRoseTile>(), true, Main.rand.Next(6));
                                }
                            }
                        }
                    }

                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        RedeWorld.Alignment += 3;
                        ChaliceAlignmentUI.BroadcastDialogue(NetworkText.FromKey("Mods.Redemption.UI.Chalice.WardenSave"), 280, 30, 0, Color.DarkGoldenrod);
                    }
                }

                SoundEngine.PlaySound(CustomSounds.RapturousAdvent);

                Item.NewItem(NPC.GetSource_Loot(), (int)NPC.position.X, (int)NPC.position.Y, NPC.width, NPC.height, ItemType<WardenTrophy>());
                Item.NewItem(NPC.GetSource_Loot(), (int)NPC.position.X, (int)NPC.position.Y, NPC.width, NPC.height, ItemType<BlessingOfTwoLovers>());
                for (int p = 0; p < Main.maxPlayers; p++)
                {
                    Player player2 = Main.player[p];
                    if (!player2.active || player2.RedemptionAbility().Truesight)
                        continue;
                    RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X + 80, (int)NPC.Center.Y, NPCType<TruesightSoul>(), 0, 0, player.whoAmI);
                }
                NPC.netUpdate = true;
                RedeBossDowned.wardenSaved = true;
                RedeBossDowned.downedWarden = true;
                if (Main.netMode != NetmodeID.SinglePlayer)
                    NetMessage.SendData(MessageID.WorldData);
                NPC.active = false;
            }
        }
        private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
        {
            NPC.ai[2] = 5000;
            NPC.netUpdate = true;
            if (keeperActive)
            {
                Main.npc[keeperID].ai[2] = 5000;
                Main.npc[keeperID].netUpdate = true;
            }
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = TextureAssets.Npc[Type].Value;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            switch (aniType)
            {
                case 0:
                    spriteBatch.Draw(texture, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);
                    break;
                case 1:
                    int height = closureTex.Value.Height / 5;
                    int y = height * closureFrame;
                    spriteBatch.Draw(closureTex.Value, NPC.Center - screenPos, new Rectangle?(new Rectangle(0, y, closureTex.Value.Width, height)), NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, new Vector2(closureTex.Value.Width / 2f, height / 2f), NPC.scale, effects, 0);
                    break;
            }
            return false;
        }
    }
    [AutoloadBossHead]
    public class Warden_Echo : Warden
    {
        public override string Texture => "Redemption/NPCs/Bosses/Warden/Warden";
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 4;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Hide = true
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
            ElementID.NPCShadow[Type] = true;
        }
        public override void OnKill()
        {
            NPC.SetEventFlagCleared(ref RedeBossDowned.downedWarden, -1);
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            base.HitEffect(hit);
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 100; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.DungeonSpirit, Scale: 3);
                    Main.dust[dustIndex].velocity *= 4f;
                }
            }
        }
    }
}
