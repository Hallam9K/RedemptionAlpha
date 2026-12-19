using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs.Debuffs;
using Redemption.CrossMod;
using Redemption.Dusts;
using Redemption.Effects;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Items.Accessories.PostML;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Lore;
using Redemption.Items.Materials.HM;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Placeable.Trophies;
using Redemption.Items.Usable;
using Redemption.Items.Weapons.PostML.Magic;
using Redemption.Items.Weapons.PostML.Melee;
using Redemption.Items.Weapons.PostML.Ranged;
using Redemption.Items.Weapons.PostML.Ritualist;
using Redemption.NPCs.Bosses.Cleaver;
using Redemption.Textures;
using Redemption.UI.ChatUI;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Obliterator
{
    [AutoloadBossHead]
    public class OO : ModRedeNPC
    {
        public static Asset<Texture2D> glow;
        public static Asset<Texture2D> glowMono;
        public static Asset<Texture2D> armB;
        public static Asset<Texture2D> armF;
        public static Asset<Texture2D> armB_Overheat;
        public static Asset<Texture2D> armF_Overheat;
        public static Asset<Texture2D> armR;
        public static Asset<Texture2D> hands;
        public static Asset<Texture2D> head;
        public static Asset<Texture2D> head_Overheat;
        public static Asset<Texture2D> headGlow;
        public static Asset<Texture2D> headGlowMono;
        public static Asset<Texture2D> legs;
        public static Asset<Texture2D> legs_Overheat;
        public static Asset<Texture2D> overheat;

        public override void Load()
        {
            if (Main.dedServ)
                return;
            glow = Request<Texture2D>(Texture + "_Glow");
            glowMono = Request<Texture2D>(Texture + "_Glow_Mono");
            armB = Request<Texture2D>(Texture + "_Arm_Back");
            armF = Request<Texture2D>(Texture + "_Arm_Front");
            armR = Request<Texture2D>(Texture + "_Arm_Rockets");
            hands = Request<Texture2D>(Texture + "_Hands");
            head = Request<Texture2D>(Texture + "_Head");
            headGlow = Request<Texture2D>(Texture + "_Head_Glow");
            headGlowMono = Request<Texture2D>(Texture + "_Head_Glow_Mono");
            legs = Request<Texture2D>(Texture + "_Legs");
            armB_Overheat = Request<Texture2D>(Texture + "_Arm_Back_Overheat");
            armF_Overheat = Request<Texture2D>(Texture + "_Arm_Front_Overheat");
            head_Overheat = Request<Texture2D>(Texture + "_Head_Overheat");
            legs_Overheat = Request<Texture2D>(Texture + "_Legs_Overheat");
            overheat = Request<Texture2D>(Texture + "_Overheat");
        }
        public override void Unload()
        {
            glow = null;
            glowMono = null;
            armB = null;
            armF = null;
            armR = null;
            hands = null;
            head = null;
            headGlow = null;
            headGlowMono = null;
            legs = null;
            armB_Overheat = null;
            armF_Overheat = null;
            head_Overheat = null;
            legs_Overheat = null;
            overheat = null;
        }

        public float[] oldrot = new float[5];

        public enum ActionState
        {
            PlayerKilledIntro = -2,
            PlayerKilled = -1,
            Intro,
            Begin,
            Idle,
            Attacks,
            Overheat,
            Death
        }

        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }

        public ref float AITimer => ref NPC.ai[1];
        public ref float TimerRand => ref NPC.ai[2];

        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Omega Obliterator");
            Main.npcFrameCount[NPC.type] = 6;
            NPCID.Sets.TrailCacheLength[NPC.type] = 5;
            NPCID.Sets.TrailingMode[NPC.type] = 1;

            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.UsesNewTargetting[Type] = true;

            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Inorganic);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                CustomTexturePath = "Redemption/Textures/Bestiary/OmegaObliterator_Bestiary"
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 181000;
            NPC.damage = 200;
            NPC.defense = 80;
            NPC.knockBackResist = 0f;
            NPC.width = 100;
            NPC.height = 160;
            NPC.npcSlots = 10f;
            NPC.SpawnWithHigherTime(30);
            NPC.value = Item.buyPrice(0, 20, 0, 0);
            NPC.npcSlots = 1f;
            NPC.boss = true;
            NPC.lavaImmune = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.dontTakeDamage = true;
            NPC.netAlways = true;
            NPC.HitSound = SoundID.NPCHit42;
            NPC.DeathSound = SoundID.NPCDeath14;
            if (!Main.dedServ)
                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossOmega2");
            SpawnModBiomes = new int[2] { GetInstance<LidenBiomeOmega>().Type, GetInstance<LidenBiome>().Type };
            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Fire] *= 1.15f;
        }
        private static Texture2D Bubble => !Main.dedServ ? CommonTextures.TextBubble_Omega.Value : null;
        private static SoundStyle Voice => RedeBossDowned.downedOmega3 ? CustomSounds.RoboVoice with { Pitch = -0.5f } : CustomSounds.RoboVoice;

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.OO"))
            });
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.MissileExplosion, NPC.position);
                RedeDraw.SpawnExplosion(NPC.Center, Color.OrangeRed);

                for (int i = 0; i < 80; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.LifeDrain, 0f, 0f, 100, default, 3f);
                    Main.dust[dustIndex].velocity *= 1.9f;
                }
                for (int i = 0; i < 45; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.SparksMech, 0f, 0f, 100, default, 2f);
                    Main.dust[dustIndex].velocity *= 1.8f;
                }
                for (int i = 0; i < 25; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Smoke, 0f, 0f, 100, default, 2f);
                    Main.dust[dustIndex].velocity *= 1.8f;
                }
                if (Main.netMode == NetmodeID.Server)
                    return;

                for (int i = 0; i < 15; i++)
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/OOGore" + (i + 1)).Type);
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Electric, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);
        }
        public override void OnKill()
        {
            if (!RedeBossDowned.downedOmega3)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ProjectileType<OO_GirusTalk>(), 0, 0, Main.myPlayer);

            NPC.SetEventFlagCleared(ref RedeBossDowned.downedOmega3, -1);
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.BossBag(ItemType<OmegaOblitBag>()));
            npcLoot.Add(ItemDropRule.Common(ItemType<OmegaObliteratorTrophy>(), 10));

            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ItemType<OORelic>()));

            npcLoot.Add(ItemDropRule.MasterModeDropOnAllPlayers(ItemType<ToasterPet>(), 4));

            npcLoot.Add(ItemDropRule.Common(ItemType<FloppyDisk4>()));

            LeadingConditionRule notExpertRule = new(new Conditions.NotExpert());

            notExpertRule.OnSuccess(ItemDropRule.NotScalingWithLuck(ItemType<OOMask>(), 7));

            notExpertRule.OnSuccess(ItemDropRule.OneFromOptions(1, ItemType<BlastBattery>(), ItemType<OOFingergun>(), ItemType<SunInThePalm>(), ItemType<BrainDigger>()));
            notExpertRule.OnSuccess(ItemDropRule.Common(ItemType<CorruptedXenomite>(), 1, 16, 28));
            notExpertRule.OnSuccess(ItemDropRule.Common(ItemType<OmegaPowerCell>(), 1, 8, 16));
            notExpertRule.OnSuccess(ItemDropRule.Common(ItemType<RoboBrain>(), 1, 1, 2));
            npcLoot.Add(notExpertRule);
        }
        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            modifiers.FinalDamage *= 0.8f;
        }
        public override void BossLoot(ref int potionType)
        {
            potionType = ItemID.SuperHealingPotion;
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => NPC.velocity.Length() > 12;
        public override bool CanHitNPC(NPC target) => NPC.velocity.Length() > 12;
        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.6f * balance);
            NPC.damage = (int)(NPC.damage * 0.55f);
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(BeamAnimation);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            BeamAnimation = reader.ReadBoolean();
        }
        public override void OnSpawn(IEntitySource source)
        {
            ArmFrameY[0] = 2;
            ArmFrameY[1] = 1;
            ArmRot[0] = MathHelper.PiOver2 + (NPC.spriteDirection == -1 ? 0 : MathHelper.Pi);
            ArmRot[1] = 0f;
            HandsFrameY[0] = 2;
            HandsFrameY[1] = 2;
        }
        public Vector2 MoveVector2;
        public readonly Vector2 modifier = new(-19, -300);

        public bool BeamAnimation;
        public bool OverheatOverlay;
        public bool OverheatArmRaise;

        public List<int> AttackList = new() { 0, 1, 2, 3, 4, 5, 6, 7 };
        public List<int> CopyList = null;
        public int ID { get => (int)NPC.ai[3]; set => NPC.ai[3] = value; }
        void AttackChoice()
        {
            int attempts = 0;
            while (attempts == 0)
            {
                if (CopyList == null || CopyList.Count == 0)
                    CopyList = new List<int>(AttackList);
                ID = CopyList[Main.rand.Next(0, CopyList.Count)];
                CopyList.Remove(ID);
                NPC.netUpdate = true;

                if ((ID == 6 && NPC.life >= (int)(NPC.lifeMax * 0.6f)) ||
                (ID == 7 && NPC.life >= (int)(NPC.lifeMax * 0.7f)))
                    continue;

                attempts++;
            }
        }
        public override bool SpecialNPCTargets(NPC target) => target.friendly;

        public override void AI()
        {
            TargetPlayerByDefault();
            SetPlayerTarget();
            Player player = GetPlayerTarget();
            Entity attacker = Attacker();

            if (ArenaSystem.ArenaActive && attacker != null && attacker is NPC atkNPC)
            {
                if (!atkNPC.Hitbox.Intersects(ArenaSystem.ArenaBoundsWorld))
                    TargetPlayer();
            }

            if (player.active && !player.dead && (!Main.dayTime || AIState is ActionState.Overheat) && AIState >= 0)
                NPC.DiscourageDespawn(120);
            DespawnHandler();
            Lighting.AddLight(NPC.Center, 0.7f, 0.4f, 0.4f);

            float RotFlip = NPC.spriteDirection == -1 ? 0 : MathHelper.Pi;
            int SpeedBoost = NPC.DistanceSQ(attacker.Center) >= 900 * 900 ? 10 : 0;
            Vector2 DefaultPos = new(attacker.Center.X - (240 * NPC.spriteDirection), attacker.Center.Y - 80);
            Vector2 DefaultPos2 = new(attacker.Center.X - (240 * NPC.spriteDirection), attacker.Center.Y - 40);
            Vector2 LaserPos = new(NPC.position.X + (NPC.spriteDirection == -1 ? 46 : 16), NPC.position.Y + 70);
            Vector2 RandPos = new(Main.rand.Next(-500, -300) * NPC.spriteDirection, Main.rand.Next(-400, 200));
            Vector2 ChargePos = new(attacker.Center.X - (400 * NPC.spriteDirection), attacker.Center.Y);
            Vector2 ShootPos = new(attacker.Center.X - (300 * NPC.spriteDirection), attacker.Center.Y - 10);
            Vector2 HandPos = NPC.Center + new Vector2(NPC.spriteDirection == -1 ? -110 : 64, -6);
            Vector2 EyePos = NPC.Center + RedeHelper.PolarVector(60, NPC.rotation - (float)Math.PI / 2) + RedeHelper.PolarVector(50 * NPC.spriteDirection, NPC.rotation);
            Vector2 BottomPos = new(attacker.Center.X - (500 * NPC.spriteDirection), attacker.Center.Y + 400);

            switch (AIState)
            {
                case ActionState.PlayerKilledIntro:
                    NPC.velocity *= 0.96f;
                    ArmFrameY[0] = 2;
                    ArmFrameY[1] = 1;
                    ArmRot[0].SlowRotation(MathHelper.PiOver2 + RotFlip, MathHelper.Pi / 40);
                    ArmRot[1].SlowRotation(0, MathHelper.Pi / 40);

                    if (AITimer++ == 100 && !Main.dedServ)
                    {
                        DialogueChain chain = new();
                        chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.OO.Success.1"), Colors.RarityRed, Color.DarkRed, Voice, .03f, 2f, 0, false, null, Bubble, modifier: modifier))
                             .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.OO.Success.2"), Colors.RarityRed, Color.DarkRed, Voice, .03f, 2f, .5f, true, null, Bubble, modifier: modifier));

                        ChatUI.Display();
                        ChatUI.Add(chain);
                    }
                    if (!RedeHelper.AnyProjectiles(ProjectileType<OmegaMegaBeam>()))
                        BeamAnimation = false;
                    if (AITimer > 300)
                    {
                        NPC.velocity.Y -= 1;
                        if (NPC.timeLeft > 10)
                            NPC.timeLeft = 10;
                    }
                    break;
                case ActionState.PlayerKilled:
                    NPC.velocity *= 0.96f;
                    ArmFrameY[0] = 2;
                    ArmFrameY[1] = 1;
                    ArmRot[0].SlowRotation(MathHelper.PiOver2 + RotFlip, MathHelper.Pi / 40);
                    ArmRot[1].SlowRotation(0, MathHelper.Pi / 40);

                    if (AITimer++ == 0)
                    {
                        if (!Main.dedServ)
                        {
                            Dialogue d1 = new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.OO.Success.D1"), Colors.RarityRed, Color.DarkRed, Voice, .03f, 2f, .5f, true, null, Bubble, modifier: modifier);

                            ChatUI.Display();
                            ChatUI.Add(d1);
                        }
                    }
                    if (AITimer > 120)
                        NPC.velocity.Y -= 1f;
                    if (NPC.timeLeft > 10)
                        NPC.timeLeft = 10;
                    break;
                case ActionState.Intro:
                    switch (TimerRand)
                    {
                        case 0:
                            if (!Main.dedServ)
                                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence");
                            Redemption.grooveTimer = 0;
                            ArmRot[0] = MathHelper.PiOver2 + (NPC.spriteDirection == -1 ? 0 : MathHelper.Pi);
                            NPC.LookAtEntity(player);
                            AITimer++;
                            if (NPC.DistanceSQ(DefaultPos) < 100 * 100 || AITimer > 200)
                            {
                                AITimer = 0;
                                if (RedeBossDowned.oblitDeath == 2 || RedeBossDowned.downedOmega3)
                                {
                                    AIState = ActionState.Begin;
                                    TimerRand = 0;
                                }
                                else
                                    TimerRand = 1;
                                NPC.netUpdate = true;
                            }
                            else
                                NPC.MoveToVector2(DefaultPos, 11f);
                            break;
                        case 1:
                            NPC.velocity *= 0.96f;
                            if (AITimer++ >= 30)
                            {
                                NPC.velocity *= 0f;
                                ScreenPlayer.CutsceneLock(player, NPC, ScreenPlayer.CutscenePriority.None, 2400, 4800, 0);
                            }
                            if (AITimer == 120)
                            {
                                HandsFrameY[0] = 0;
                                ArmFrameY[0] = 1;
                                HeadFrameY = 1;

                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.ObliteratorYo, NPC.position);
                                if (!Main.dedServ)
                                {
                                    Dialogue d1 = new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.OO.Intro.1"), Colors.RarityRed, Color.DarkRed, CustomSounds.Voice with { Volume = 0 }, .03f, 1, 0, false, null, Bubble, modifier: modifier);

                                    ChatUI.Display();
                                    ChatUI.Add(d1);
                                }
                            }
                            if (AITimer >= 120 && AITimer < 188)
                                ArmRot[0].SlowRotation(MathHelper.PiOver2 + (-1 * NPC.spriteDirection) + RotFlip, MathHelper.Pi / 50);
                            else if (AITimer >= 188 && AITimer < 350)
                            {
                                HeadFrameY = 0;
                                HandsFrameY[0] = 2;
                                ArmRot[0].SlowRotation(0, MathHelper.Pi / 20);
                            }
                            else
                                ArmRot[0] = MathHelper.PiOver2 + RotFlip;
                            if (AITimer == 170)
                                BeamAnimation = true;
                            if (AITimer < 190 || AITimer > 370)
                                NPC.LookAtEntity(player);
                            if (AITimer >= 190 && AITimer < 238)
                            {
                                for (int k = 0; k < 3; k++)
                                {
                                    Vector2 vector;
                                    double angle = Main.rand.NextDouble() * 2d * Math.PI;
                                    vector.X = (float)(Math.Sin(angle) * 100);
                                    vector.Y = (float)(Math.Cos(angle) * 100);
                                    Dust dust2 = Main.dust[Dust.NewDust(LaserPos + vector, 2, 2, DustType<GlowDust>())];
                                    dust2.noGravity = true;
                                    Color dustColor = new(Color.Red.R, Color.Red.G, Color.Red.B) { A = 0 };
                                    dust2.color = dustColor;
                                    dust2.velocity = dust2.position.DirectionTo(LaserPos) * 10f;
                                }
                            }
                            if (AITimer == 190 && player.active && !player.dead)
                            {
                                int funnyDamage = 1000;
                                if (Main.expertMode)
                                    funnyDamage *= Main.masterMode ? 10 * 10 : 10;
                                Shoot(LaserPos, ProjectileType<OmegaMegaBeam>(), funnyDamage, new Vector2(10 * NPC.spriteDirection, 0), CustomSounds.MegaLaser);
                            }
                            if (AITimer == 350)
                            {
                                ArmFrameY[0] = 2;
                                BeamAnimation = false;
                            }
                            if (AITimer == 400 && !Main.dedServ)
                            {
                                Dialogue d1 = new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.OO.Intro.2"), Colors.RarityRed, Color.DarkRed, Voice, .03f, 2f, 0, false, null, Bubble, modifier: modifier);
                                if (RedeBossDowned.oblitDeath == 1)
                                    d1 = new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.OO.Intro.2Alt"), Colors.RarityRed, Color.DarkRed, Voice, .03f, 2f, 0, false, null, Bubble, modifier: modifier);

                                DialogueChain chain = new();
                                chain.Add(d1)
                                     .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.OO.Intro.3"), Colors.RarityRed, Color.DarkRed, Voice, .03f, 2f, 0, false, null, Bubble, modifier: modifier))
                                     .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.OO.Intro.4"), Colors.RarityRed, Color.DarkRed, Voice, .03f, 2f, 0, false, null, Bubble, modifier: modifier))
                                     .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.OO.Intro.5"), Colors.RarityRed, Color.DarkRed, Voice, .03f, 2f, 0, false, null, Bubble, modifier: modifier))
                                     .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.OO.Intro.6"), Colors.RarityRed, Color.DarkRed, Voice, .03f, 2f, 0, false, null, Bubble, modifier: modifier))
                                     .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.OO.Intro.7"), Colors.RarityRed, Color.DarkRed, Voice, .03f, 2f, 0, false, null, Bubble, modifier: modifier))
                                     .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.OO.Intro.8"), Colors.RarityRed, Color.DarkRed, Voice, .03f, 2f, .5f, true, null, Bubble, modifier: modifier, endID: 1));
                                chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                chain.OnEndTrigger += Chain_OnEndTrigger;
                                ChatUI.Display();
                                ChatUI.Add(chain);
                            }
                            if (AITimer > 3000)
                            {
                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.LabSafeS, NPC.position);
                                for (int i = 0; i < 100; i++)
                                {
                                    int dustIndex = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.LifeDrain, Scale: 1.5f);
                                    Main.dust[dustIndex].velocity *= 1.9f;
                                }
                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                {
                                    RedeBossDowned.oblitDeath = 2;
                                    if (Main.netMode == NetmodeID.Server)
                                        NetMessage.SendData(MessageID.WorldData);
                                }
                                AIState = ActionState.Begin;
                                AITimer = 0;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.Begin:
                    #region Fight Startup
                    if (!Main.dedServ)
                        Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossOmega2");

                    NPC.LookAtEntity(player);
                    ArmRot[0] = MathHelper.PiOver2 + (NPC.spriteDirection == -1 ? 0 : MathHelper.Pi);
                    if (AITimer++ == 0)
                        FablesHelper.DisplayBossIntroCard("Mods.Redemption.TitleCard.OO.Name", "Mods.Redemption.TitleCard.OO.Modifier", 120, false, Color.Red, Color.Red, Color.Red, Color.Black, "Hailfire", "Universe");

                    if (AITimer < 60)
                        NPC.Move(DefaultPos2, 9, 10);
                    else
                        NPC.velocity *= 0.96f;
                    if (AITimer == 60)
                    {
                        ArenaSystem.ActivateArena(ArenaBoss.OO, NPC.Center.ToTileCoordinates() + new Point(0, 120));

                        ArmFrameY[0] = 1;
                        HandsFrameY[0] = 1;

                        if (!Main.dedServ)
                        {
                            string s = Language.GetTextValue("Mods.Redemption.Cutscene.OO.Ready");
                            if (RedeBossDowned.downedOmega3)
                                s = Language.GetTextValue("Mods.Redemption.Cutscene.OO.DownedReady");

                            Dialogue d1 = new(NPC, s, Colors.RarityRed, Color.DarkRed, Voice, .03f, 2f, .5f, true, null, Bubble, modifier: modifier); // 176

                            ChatUI.Display();
                            ChatUI.Add(d1);
                        }
                    }
                    if (AITimer >= 236)
                    {
                        NPC.dontTakeDamage = false;
                        ArmFrameY[0] = 2;
                        HandsFrameY[0] = 2;
                        AITimer = 0;
                        AIState = ActionState.Idle;
                        NPC.netUpdate = true;
                        if (Main.netMode == NetmodeID.Server && NPC.whoAmI < Main.maxNPCs)
                            NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
                    }
                    #endregion
                    break;
                case ActionState.Idle:
                    NPC.LookAtEntity(attacker);

                    ArmFrameY[0] = 2;
                    ArmFrameY[1] = 1;
                    ArmRot[0] = MathHelper.PiOver2 + RotFlip;
                    ArmRot[1] = 0;

                    AIState = ActionState.Attacks;
                    AITimer = 0;
                    TimerRand = 0;
                    AttackChoice();
                    MoveVector2 = RandPos;
                    NPC.netUpdate = true;
                    break;
                case ActionState.Attacks:
                    switch (ID)
                    {
                        #region Directional Charge
                        case 0:
                            NPC.Redemption().ignoreNewTargeting = true;

                            if (AITimer < 180)
                            {
                                ArmRot[0].SlowRotation(NPC.velocity.X / 40 - (0.4f * -NPC.spriteDirection), MathHelper.Pi / 40);
                                ArmRot[1].SlowRotation(NPC.velocity.X / 40 - (0.4f * -NPC.spriteDirection), MathHelper.Pi / 40);
                                int frame = 0;
                                if (NPC.velocity.Y >= 1)
                                    frame = 1;
                                ArmFrameY[0] = frame;
                                ArmFrameY[1] = frame;
                            }
                            else
                            {
                                ArmFrameY[0] = 2;
                                ArmFrameY[1] = 1;
                                ArmRot[0].SlowRotation(MathHelper.PiOver2 + RotFlip, MathHelper.Pi / 40);
                                ArmRot[1].SlowRotation(0, MathHelper.Pi / 40);
                            }
                            if (NPC.velocity.Length() <= 12)
                                NPC.LookAtEntity(attacker);

                            if (AITimer == 0)
                            {
                                NPC.velocity *= 0f;
                                AITimer = 1;
                                NPC.netUpdate = true;
                            }
                            else
                            {
                                NPC.velocity *= 0.96f;
                                if (AITimer++ == 2 || AITimer == 100)
                                {
                                    if (!Main.dedServ)
                                        SoundEngine.PlaySound(CustomSounds.OODashReady, NPC.position);
                                    NPC.velocity = -NPC.DirectionTo(attacker.Center) * 7f;
                                }
                                if (AITimer == 40 || AITimer == 140)
                                    Dash(60 + SpeedBoost, true);
                                if (AITimer > 220)
                                {
                                    NPC.velocity *= 0f;
                                    AIState = ActionState.Idle;
                                    AITimer = 0;
                                    TimerRand = 0;
                                    NPC.netUpdate = true;
                                }
                            }
                            break;
                        #endregion

                        #region Side Charge
                        case 1:
                            NPC.Redemption().ignoreNewTargeting = true;

                            if (AITimer >= 200 && AITimer < 260)
                            {
                                ArmRot[0].SlowRotation(NPC.velocity.X / 40 - (0.4f * -NPC.spriteDirection), MathHelper.Pi / 40);
                                ArmRot[1].SlowRotation(NPC.velocity.X / 40 - (0.4f * -NPC.spriteDirection), MathHelper.Pi / 40);
                                int frame = 0;
                                if (NPC.velocity.Y >= 1)
                                    frame = 1;
                                ArmFrameY[0] = frame;
                                ArmFrameY[1] = frame;
                            }
                            else
                            {
                                ArmFrameY[0] = 2;
                                ArmFrameY[1] = 1;
                                ArmRot[0].SlowRotation(MathHelper.PiOver2 + RotFlip, MathHelper.Pi / 40);
                                ArmRot[1].SlowRotation(0, MathHelper.Pi / 40);
                            }
                            if (NPC.velocity.Length() <= 12)
                                NPC.LookAtEntity(attacker);

                            AITimer++;
                            if (AITimer < 200)
                            {
                                if (NPC.DistanceSQ(ChargePos) < 200 * 200 || AITimer >= 60)
                                {
                                    AITimer = 200;
                                    NPC.netUpdate = true;
                                }
                                else
                                    NPC.Move(ChargePos, 15f, 10);
                            }
                            else
                            {
                                NPC.velocity *= 0.96f;
                                if (AITimer == 205)
                                {
                                    if (!Main.dedServ)
                                        SoundEngine.PlaySound(CustomSounds.OODashReady, NPC.position);
                                    NPC.velocity.X = 8 * NPC.RightOfDir(attacker);
                                }

                                if (AITimer == 235)
                                    Dash(60 + SpeedBoost, false);

                                if (AITimer > 235 && AITimer % 3 == 0 && NPC.velocity.Length() > 12)
                                {
                                    Shoot(NPC.Center, ProjectileType<OmegaBlast>(), (int)(NPC.damage * .7f), new Vector2(-4f * NPC.spriteDirection, 12f), SoundID.Item91);
                                    Shoot(NPC.Center, ProjectileType<OmegaBlast>(), (int)(NPC.damage * .7f), new Vector2(-4f * NPC.spriteDirection, -12f), SoundID.Item91);
                                }
                                if (AITimer > 310)
                                {
                                    NPC.velocity *= 0f;
                                    AIState = ActionState.Idle;
                                    AITimer = 0;
                                    TimerRand = 0;
                                    NPC.netUpdate = true;
                                }
                            }
                            break;
                        #endregion

                        #region Plasma Orb 1
                        case 2:
                            NPC.LookAtEntity(attacker);
                            AITimer++;
                            if (AITimer < 200)
                            {
                                if (NPC.DistanceSQ(ShootPos) < 100 * 100 || AITimer >= (NPC.life < (int)(NPC.lifeMax * 0.4f) ? 20 : 40))
                                {
                                    BeamAnimation = true;
                                    if (NPC.frame.Y >= 404)
                                    {
                                        AITimer = 200;
                                        NPC.netUpdate = true;
                                    }
                                }
                                else
                                    NPC.Move(ShootPos, 16 + SpeedBoost, 10);
                            }
                            else
                            {
                                NPC.velocity *= 0.94f;
                                if (AITimer == 210)
                                {
                                    if (NPC.life < (int)(NPC.lifeMax * 0.6f))
                                    {
                                        for (int i = 0; i < 3; i++)
                                        {
                                            int rot = 25 * i;
                                            Shoot(LaserPos, ProjectileType<OmegaPlasmaBall>(), (int)(NPC.damage * .65f), RedeHelper.PolarVector((i == 1 ? 25 : 20) + SpeedBoost, (NPC.spriteDirection == -1 ? MathHelper.Pi : 0) + MathHelper.ToRadians(rot - 25)), CustomSounds.BallCreate);
                                        }
                                    }
                                    else
                                        Shoot(LaserPos, ProjectileType<OmegaPlasmaBall>(), (int)(NPC.damage * .65f), new Vector2((16 + SpeedBoost) * NPC.spriteDirection, 0), CustomSounds.BallCreate);
                                }

                                if (AITimer > 230)
                                {
                                    BeamAnimation = false;
                                    if (TimerRand >= 2)
                                    {
                                        TimerRand = 0;
                                        NPC.velocity *= 0f;
                                        AIState = ActionState.Idle;
                                        AITimer = 0;
                                        NPC.netUpdate = true;
                                    }
                                    else
                                    {
                                        TimerRand++;
                                        AITimer = 0;
                                        NPC.netUpdate = true;
                                    }
                                }
                            }
                            break;
                        #endregion

                        #region Plasma Orb 2
                        case 3:
                            NPC.LookAtEntity(attacker);
                            AITimer++;
                            if (AITimer < 200)
                            {
                                if (NPC.DistanceSQ(ShootPos) < 500 * 500 || AITimer >= 40)
                                {
                                    BeamAnimation = true;
                                    if (NPC.frame.Y >= 404)
                                    {
                                        if (attacker.Center.Y > NPC.Center.Y)
                                            NPC.velocity.Y = 20f;
                                        else
                                            NPC.velocity.Y = -20f;

                                        AITimer = 200;
                                        NPC.netUpdate = true;
                                    }
                                }
                                else
                                    NPC.Move(ShootPos, 19 + SpeedBoost, 10);
                            }
                            else
                            {
                                NPC.velocity.Y *= 0.98f;
                                NPC.velocity.X *= 0.8f;
                                if (AITimer > 200 && AITimer % 7 == 0)
                                    Shoot(LaserPos, ProjectileType<OmegaPlasmaBall>(), (int)(NPC.damage * .65f), new Vector2((12 + SpeedBoost) * NPC.spriteDirection, 0), CustomSounds.BallCreate);

                                if (AITimer > 270)
                                {
                                    BeamAnimation = false;
                                    NPC.velocity *= 0f;
                                    AIState = ActionState.Idle;
                                    AITimer = 0;
                                    NPC.netUpdate = true;
                                }
                            }
                            break;
                        #endregion

                        #region Annihilation Cannon
                        case 4:
                            NPC.LookAtEntity(attacker);
                            if (AITimer >= 200 && AITimer <= 350)
                            {
                                ArmRot[0].SlowRotation(0.4f * -NPC.spriteDirection, MathHelper.Pi / 30);
                                ArmRot[1].SlowRotation(0.4f * -NPC.spriteDirection, MathHelper.Pi / 30);
                                ArmFrameY[0] = 2;
                                ArmFrameY[1] = 2;
                            }
                            else
                            {
                                ArmFrameY[0] = 2;
                                ArmFrameY[1] = 1;
                                ArmRot[0].SlowRotation(MathHelper.PiOver2 + RotFlip, MathHelper.Pi / 20);
                                ArmRot[1].SlowRotation(0, MathHelper.Pi / 20);
                            }
                            AITimer++;
                            if (AITimer < 200)
                            {
                                if (NPC.DistanceSQ(ShootPos) < 500 * 500 || AITimer >= 60)
                                {
                                    AITimer = 200;
                                    NPC.netUpdate = true;
                                }
                                else
                                    NPC.Move(ShootPos, 18 + SpeedBoost, 10);
                            }
                            else
                            {
                                NPC.velocity *= 0.96f;
                                if (NPC.life < (int)(NPC.lifeMax * 0.4f))
                                {
                                    if (AITimer > 200 && AITimer % (NPC.DistanceSQ(attacker.Center) >= 900 * 900 ? 2 : 4) == 0 && AITimer < 320)
                                        Shoot(new Vector2(attacker.Center.X + Main.rand.Next(-600, 600), attacker.Center.Y + Main.rand.Next(-600, 600)) + (attacker.velocity * 20), ProjectileType<OO_Crosshair>(), (int)(NPC.damage * .8f), Vector2.Zero, CustomSounds.Alarm2);
                                }
                                else
                                {
                                    if (AITimer > 200 && AITimer % (NPC.DistanceSQ(attacker.Center) >= 900 * 900 ? 4 : 6) == 0 && AITimer < 320)
                                        Shoot(new Vector2(attacker.Center.X + Main.rand.Next(-600, 600), attacker.Center.Y + Main.rand.Next(-600, 600)) + (attacker.velocity * 20), ProjectileType<OO_Crosshair>(), (int)(NPC.damage * .8f), Vector2.Zero, CustomSounds.Alarm2);
                                }
                                if (AITimer > 380)
                                {
                                    ArmRFrameY[0] = 0;
                                    ArmRFrameY[1] = 0;
                                    AIState = ActionState.Idle;
                                    AITimer = 0;
                                    NPC.netUpdate = true;
                                }
                            }
                            break;
                        #endregion

                        #region Plasma Shots
                        case 5:
                            if (AITimer++ < 300)
                                NPC.LookAtEntity(attacker);

                            ArmRot[0].SlowRotation(MathHelper.PiOver2 + RotFlip, MathHelper.Pi / 20);
                            if (AITimer <= 305)
                                HandsFrameY[0] = 1;
                            else
                                HandsFrameY[0] = 2;

                            if (NPC.life < (int)(NPC.lifeMax * 0.4f))
                            {
                                if ((NPC.life < (int)(NPC.lifeMax * 0.2f) ? AITimer % 8 == 0 : AITimer % 10 == 0) && AITimer < 300)
                                    Shoot(HandPos, ProjectileType<OO_Fingerflash>(), (int)(NPC.damage * .75f), Vector2.Zero);
                            }
                            else
                            {
                                if (AITimer % 15 == 0 && AITimer < 300)
                                    Shoot(HandPos, ProjectileType<OO_Fingerflash>(), (int)(NPC.damage * .75f), Vector2.Zero);
                            }
                            if (AITimer < 200)
                            {
                                if (NPC.DistanceSQ(MoveVector2) < 100 * 100 || AITimer >= 30)
                                {
                                    NPC.netUpdate = true;
                                    AITimer = 200;
                                }
                                else
                                    NPC.Move(attacker.Center + MoveVector2, 20 + SpeedBoost, 10);
                            }
                            else if (AITimer >= 200 && AITimer < 300)
                            {
                                NPC.velocity *= 0.9f;
                                if (AITimer > 210)
                                {
                                    if (TimerRand >= 4)
                                    {
                                        TimerRand = 0;
                                        NPC.velocity *= 0f;
                                        AITimer = 300;
                                        NPC.netUpdate = true;
                                    }
                                    else
                                    {
                                        TimerRand++;
                                        MoveVector2 = RandPos;
                                        AITimer = 0;
                                        NPC.netUpdate = true;
                                    }
                                }
                            }
                            else
                            {
                                NPC.MoveToVector2(ShootPos + new Vector2(0, 40), 8 + SpeedBoost);
                                if (AITimer == 305)
                                {
                                    if (!RedeBossDowned.downedOmega3 && !Main.dedServ)
                                    {
                                        Dialogue d1 = new(NPC, "Eye beam!", Colors.RarityRed, Color.DarkRed, Voice, .03f, 1.16f, .5f, true, null, Bubble, modifier: modifier);
                                        ChatUI.Display();
                                        ChatUI.Add(d1);
                                    }

                                    for (int i = 0; i < 3; i++)
                                        Shoot(EyePos, ProjectileType<OO_NormalBeam>(), (int)(NPC.damage * .9f), new Vector2(1 * NPC.spriteDirection, 0), CustomSounds.Laser1, 0, i);
                                }
                                if (AITimer > 420)
                                {
                                    NPC.velocity *= 0f;
                                    AIState = ActionState.Idle;
                                    AITimer = 0;
                                    NPC.netUpdate = true;
                                }
                            }
                            break;
                        #endregion

                        #region Stun Beam
                        case 6:
                            TargetPlayer();
                            NPC.Redemption().ignoreNewTargeting = true;

                            if (AITimer++ == 0)
                                SoundEngine.PlaySound(CustomSounds.StaticFlare.WithPitchOffset(-0.5f), NPC.position);
                            if (AITimer == 40)
                                SoundEngine.PlaySound(CustomSounds.StaticFlare, NPC.position);

                            if (AITimer >= 200 && AITimer <= 380)
                            {
                                ArmRot[0].SlowRotation(0.4f * -NPC.spriteDirection, MathHelper.Pi / 30);
                                ArmRot[1].SlowRotation(0.4f * -NPC.spriteDirection, MathHelper.Pi / 30);
                                ArmFrameY[0] = 2;
                                ArmFrameY[1] = 2;
                            }
                            else
                            {
                                ArmFrameY[0] = 2;
                                ArmFrameY[1] = 1;
                                ArmRot[0].SlowRotation(MathHelper.PiOver2 + RotFlip, MathHelper.Pi / 20);
                                ArmRot[1].SlowRotation(0, MathHelper.Pi / 20);
                            }
                            if (AITimer < 200)
                            {
                                if (AITimer >= 80)
                                {
                                    Shoot(EyePos, ProjectileType<OO_StunBeam>(), (int)(NPC.damage * .5f), new Vector2(10 * NPC.spriteDirection, 0), CustomSounds.BallFire);
                                    NPC.velocity *= 0f;
                                    AITimer = 200;
                                    NPC.netUpdate = true;
                                }
                                else
                                {
                                    NPC.LookAtEntity(attacker);
                                    NPC.Move(BottomPos, 30 + SpeedBoost, 10);
                                }
                            }
                            else
                            {
                                if (AITimer < 205)
                                    NPC.velocity.Y -= 2f;

                                if (AITimer > 200 && AITimer % 6 == 0 && AITimer < 360 && player.active && !player.dead && player.HasBuff(BuffType<StaticStunDebuff>()))
                                    Shoot(new Vector2(attacker.Center.X + Main.rand.Next(-80, 80), attacker.Center.Y + Main.rand.Next(-80, 80)), ProjectileType<OO_Crosshair>(), (int)(NPC.damage * .8f), Vector2.Zero, CustomSounds.Alarm2);

                                if (AITimer > 300)
                                    NPC.velocity *= 0.98f;

                                if (AITimer > 400)
                                {
                                    NPC.velocity *= 0f;
                                    AITimer = 0;
                                    AIState = ActionState.Idle;
                                    NPC.netUpdate = true;
                                }
                            }
                            break;
                        #endregion

                        #region Waving Deathrays
                        case 7:
                            AITimer++;
                            if (AITimer < 200)
                            {
                                if (NPC.DistanceSQ(ChargePos) < 200 * 200 || AITimer >= 80)
                                {
                                    for (int i = 0; i < 2; i++)
                                        Shoot(LaserPos, ProjectileType<OO_NormalBeam>(), (int)(NPC.damage * .9f), new Vector2(10 * NPC.spriteDirection, 0), CustomSounds.Laser1, 0, i + 3);

                                    NPC.velocity *= 0f;
                                    AITimer = 200;
                                }
                                else
                                {
                                    NPC.LookAtEntity(attacker);
                                    NPC.MoveToVector2(ChargePos, 30 + SpeedBoost);
                                }
                            }
                            else
                            {
                                NPC.MoveToVector2(ChargePos, 6 + SpeedBoost);
                                if (AITimer > 320)
                                    NPC.velocity *= 0.98f;

                                if (AITimer > 380)
                                {
                                    NPC.velocity *= 0f;
                                    AITimer = 0;
                                    AIState = ActionState.Idle;
                                    NPC.netUpdate = true;
                                }
                            }
                            break;
                            #endregion
                    }
                    break;
                case ActionState.Overheat:
                    if (TimerRand == 1)
                    {
                        if (OverheatArmRaise && !RedeBossDowned.downedOmega3)
                        {
                            ArmRot[0].SlowRotation(MathHelper.PiOver2 + ((1f + Main.rand.NextFloat(-0.05f, 0.05f)) * -NPC.spriteDirection) + RotFlip, MathHelper.Pi / 30);
                            ArmRot[1].SlowRotation(MathHelper.PiOver2 + ((1f + Main.rand.NextFloat(-0.05f, 0.05f)) * -NPC.spriteDirection) + RotFlip, MathHelper.Pi / 30);
                            HandsFrameY[0] = 0;
                            HandsFrameY[1] = 0;
                            ArmFrameY[0] = 0;
                            ArmFrameY[1] = 0;
                        }
                        else
                        {
                            ArmFrameY[0] = 2;
                            ArmFrameY[1] = 1;
                            HandsFrameY[0] = 2;
                            HandsFrameY[1] = 2;
                            ArmRot[0].SlowRotation(MathHelper.PiOver2 + RotFlip, MathHelper.Pi / 20);
                            ArmRot[1].SlowRotation(0, MathHelper.Pi / 20);
                        }
                    }
                    int dust = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Smoke, Scale: 3f);
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].velocity.X = 0;
                    Main.dust[dust].velocity.Y = -5;
                    if ((TimerRand == 1 && OverheatOverlay) || TimerRand > 1)
                    {
                        if (Main.netMode != NetmodeID.Server)
                        {
                            VignettePlayer vignettePlayer = Main.LocalPlayer.GetModPlayer<VignettePlayer>();
                            vignettePlayer.SetVignette(0f, 1000, 0.6f, Color.DarkRed, Main.screenPosition + new Vector2(Main.screenWidth / 2, Main.screenHeight / 2));
                        }

                        player.RedemptionScreen().ScreenShakeIntensity = MathHelper.Max(3, player.RedemptionScreen().ScreenShakeIntensity);
                    }
                    if (TimerRand > 1 || (TimerRand == 7 && AITimer < 3000))
                    {
                        NPC.life -= NPC.lifeMax / 1200;
                        NPC.life = (int)MathHelper.Max(NPC.life, 1);
                    }
                    switch (TimerRand)
                    {
                        case 0:
                            NPC.LookAtEntity(attacker);
                            ArmFrameY[0] = 2;
                            ArmFrameY[1] = 1;
                            ArmRot[0] = MathHelper.PiOver2 + RotFlip;
                            ArmRot[1] = 0;
                            HeadFrameY = 0;
                            BeamAnimation = false;

                            ID = 0;
                            AITimer = 0;
                            TimerRand = 1;
                            MoveVector2 = RandPos;
                            NPC.dontTakeDamage = true;
                            NPC.netUpdate = true;
                            if (Main.netMode == NetmodeID.Server && NPC.whoAmI < Main.maxNPCs)
                                NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
                            break;
                        case 1:
                            NPC.LookAtEntity(attacker);
                            NPC.velocity *= 0.8f;
                            AITimer++;
                            if (AITimer == 0)
                            {
                                SoundEngine.PlaySound(SoundID.Item14, NPC.position);
                                RedeDraw.SpawnExplosion(NPC.Center, Color.IndianRed, DustID.LifeDrain, tex: "Redemption/Empty");
                                AITimer = 1;
                            }
                            else
                            {
                                if (AITimer < 1208)
                                {
                                    ScreenPlayer.CutsceneLock(player, NPC, ScreenPlayer.CutscenePriority.Medium, 2000, 5000, 0);
                                }
                                if (AITimer == 60 && !Main.dedServ)
                                {
                                    Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/OmegaOverheat");

                                    if (!RedeBossDowned.downedOmega3)
                                    {
                                        NPC.Redemption().BlockFastForwardDialogue = true;

                                        DialogueChain chain = new();
                                        chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.OO.Desperation.1"), Colors.RarityRed, Color.DarkRed, Voice with { Pitch = -0.5f }, .03f, 2f, 0, false, null, Bubble, modifier: modifier)) // 136
                                             .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.OO.Desperation.2"), Colors.RarityRed, Color.DarkRed, Voice, .03f, 2f, 0, false, null, Bubble, modifier: modifier)) // 204
                                             .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.OO.Desperation.3"), Colors.RarityRed, Color.DarkRed, Voice, .03f, 2f, 0, false, null, Bubble, modifier: modifier)) // 238
                                             .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.OO.Desperation.4"), Colors.RarityRed, Color.DarkRed, Voice with { Pitch = -0.5f }, .03f, 2f, 0, false, null, Bubble, modifier: modifier)) // 218
                                             .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.OO.Desperation.5"), Colors.RarityRed, Color.DarkRed, Voice with { Pitch = 0.1f, PitchVariance = 0.1f }, .03f, 2f, 0, false, null, Bubble, modifier: modifier)) // 156
                                             .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.OO.Desperation.6"), Colors.RarityRed, Color.DarkRed, Voice with { Pitch = 0.3f, PitchVariance = 0.3f }, .03f, 2f, .5f, true, null, Bubble, modifier: modifier, endID: 1)); // 204
                                        chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                        chain.OnEndTrigger += Chain_OnEndTrigger;
                                        ChatUI.Display();
                                        ChatUI.Add(chain);
                                    }
                                    else
                                    {
                                        DialogueChain chain = new();
                                        chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.OO.Desperation.D1"), Colors.RarityRed, Color.DarkRed, Voice, .03f, 2f, 0, false, null, Bubble, modifier: modifier)) // 136
                                             .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.OO.Desperation.D2"), Colors.RarityRed, Color.DarkRed, Voice, .03f, 2f, 0, false, null, Bubble, modifier: modifier, endID: 1)); // 218
                                        chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                        chain.OnEndTrigger += Chain_OnEndTrigger;
                                        ChatUI.Display();
                                        ChatUI.Add(chain);
                                    }
                                }
                                if (AITimer > 3000)
                                {
                                    HeadFrameY = 0;
                                    AITimer = 0;
                                    TimerRand = 2;
                                    NPC.netUpdate = true;
                                }
                                if (OverheatOverlay)
                                {
                                    NPC.life += (int)(NPC.lifeMax / 120f);
                                    if (NPC.life > NPC.lifeMax)
                                        NPC.life = NPC.lifeMax;
                                }
                            }
                            break;
                        case 2:
                            if (AITimer >= 200 && AITimer < 260)
                            {
                                ArmRot[0].SlowRotation(NPC.velocity.X / 40 - (0.4f * -NPC.spriteDirection), MathHelper.Pi / 40);
                                ArmRot[1].SlowRotation(NPC.velocity.X / 40 - (0.4f * -NPC.spriteDirection), MathHelper.Pi / 40);
                                int frame = 0;
                                if (NPC.velocity.Y >= 1)
                                    frame = 1;
                                ArmFrameY[0] = frame;
                                ArmFrameY[1] = frame;
                            }
                            else
                            {
                                ArmFrameY[0] = 2;
                                ArmFrameY[1] = 1;
                                ArmRot[0].SlowRotation(MathHelper.PiOver2 + RotFlip, MathHelper.Pi / 40);
                                ArmRot[1].SlowRotation(0, MathHelper.Pi / 40);
                            }

                            if (NPC.velocity.Length() <= 12)
                                NPC.LookAtEntity(attacker);
                            AITimer++;
                            if (AITimer < 200)
                            {
                                if (NPC.DistanceSQ(ChargePos) < 200 * 200 || AITimer >= 60)
                                {
                                    AITimer = 200;
                                    NPC.netUpdate = true;
                                }
                                else
                                    NPC.Move(ChargePos, 40 + SpeedBoost, 10);
                            }
                            else
                            {
                                NPC.velocity *= 0.96f;
                                if (AITimer == 205)
                                {
                                    if (!Main.dedServ)
                                        SoundEngine.PlaySound(CustomSounds.OODashReady, NPC.position);
                                    NPC.velocity.X = 8 * NPC.RightOfDir(attacker);
                                }

                                if (AITimer == 225)
                                    Dash(60 + SpeedBoost, false);

                                if (AITimer > 225 && AITimer % 3 == 0 && NPC.velocity.Length() > 12)
                                {
                                    Shoot(NPC.Center, ProjectileType<OmegaBlast>(), (int)(NPC.damage * .7f), new Vector2(-4f * NPC.spriteDirection, 12f), SoundID.Item91);
                                    Shoot(NPC.Center, ProjectileType<OmegaBlast>(), (int)(NPC.damage * .7f), new Vector2(-4f * NPC.spriteDirection, -12f), SoundID.Item91);
                                }
                                if (AITimer > 260)
                                {
                                    if (ID >= 1)
                                    {
                                        ArmFrameY[0] = 2;
                                        ArmFrameY[1] = 1;
                                        ArmRot[0] = MathHelper.PiOver2 + RotFlip;
                                        ArmRot[1] = 0;

                                        ID = 0;
                                        NPC.velocity *= 0f;
                                        AITimer = 0;
                                        TimerRand++;
                                        NPC.netUpdate = true;
                                    }
                                    else
                                    {
                                        ID++;
                                        NPC.velocity *= 0f;
                                        AITimer = 0;
                                        NPC.netUpdate = true;
                                    }
                                }
                            }
                            break;
                        case 3:
                            ArmRot[0].SlowRotation(MathHelper.PiOver2 + RotFlip, MathHelper.Pi / 20);
                            if (AITimer <= 305)
                                HandsFrameY[0] = 1;
                            else
                                HandsFrameY[0] = 2;

                            if (AITimer < 300)
                                NPC.LookAtEntity(attacker);

                            AITimer++;
                            if (AITimer % 5 == 0 && AITimer < 300)
                                Shoot(HandPos, ProjectileType<OO_Fingerflash>(), (int)(NPC.damage * .75f), Vector2.Zero);

                            if (AITimer < 200)
                            {
                                if (NPC.Distance(MoveVector2) < 100 || AITimer >= 20)
                                {
                                    SoundEngine.PlaySound(SoundID.Item14, NPC.position);
                                    RedeDraw.SpawnExplosion(NPC.Center, Color.IndianRed, DustID.LifeDrain, tex: "Redemption/Empty");
                                    AITimer = 200;
                                    NPC.netUpdate = true;
                                }
                                else
                                    NPC.Move(attacker.Center + MoveVector2, 50 + SpeedBoost, 10);
                            }
                            else if (AITimer >= 200 && AITimer < 300)
                            {
                                NPC.velocity *= 0.8f;
                                if (AITimer > 210)
                                {
                                    if (ID >= 4)
                                    {
                                        ID = 0;
                                        NPC.velocity *= 0f;
                                        AITimer = 300;
                                        NPC.netUpdate = true;
                                    }
                                    else
                                    {
                                        ID++;
                                        MoveVector2 = RandPos;
                                        AITimer = 0;
                                        NPC.netUpdate = true;
                                    }
                                }
                            }
                            else
                            {
                                NPC.MoveToVector2(ShootPos + new Vector2(0, 40), 8 + SpeedBoost);
                                if (AITimer == 305 && !RedeBossDowned.downedOmega3 && !Main.dedServ)
                                {
                                    Dialogue d1 = new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.OO.Desperation.7"), Colors.RarityRed, Color.DarkRed, Voice with { Pitch = 0.3f, PitchVariance = 0.3f }, .01f, 1.16f, .5f, true, null, Bubble, modifier: modifier);
                                    ChatUI.Display();
                                    ChatUI.Add(d1);
                                }
                                if (AITimer >= 305 && AITimer % 4 == 0 && AITimer <= 355)
                                    Shoot(EyePos, ProjectileType<OO_NormalBeam>(), (int)(NPC.damage * .9f), new Vector2(1 * NPC.spriteDirection, Main.rand.NextFloat(-0.25f, 0.25f)), CustomSounds.Laser1, 0, -1);

                                if (AITimer > 420)
                                {
                                    ID = 0;
                                    NPC.velocity *= 0f;
                                    AITimer = 0;
                                    TimerRand++;
                                    NPC.netUpdate = true;
                                }
                            }
                            break;
                        case 4:
                            NPC.LookAtEntity(attacker);
                            if (AITimer >= 200 && AITimer <= 350)
                            {
                                ArmRot[0].SlowRotation(0.4f * -NPC.spriteDirection, MathHelper.Pi / 30);
                                ArmRot[1].SlowRotation(0.4f * -NPC.spriteDirection, MathHelper.Pi / 30);
                                ArmFrameY[0] = 2;
                                ArmFrameY[1] = 2;
                            }
                            else
                            {
                                ArmFrameY[0] = 2;
                                ArmFrameY[1] = 1;
                                ArmRot[0].SlowRotation(MathHelper.PiOver2 + RotFlip, MathHelper.Pi / 20);
                                ArmRot[1].SlowRotation(0, MathHelper.Pi / 20);
                            }
                            AITimer++;
                            if (AITimer < 200)
                            {
                                if (NPC.DistanceSQ(ShootPos) < 500 * 500 || AITimer >= 30)
                                {
                                    AITimer = 200;
                                    NPC.netUpdate = true;
                                }
                                else
                                    NPC.Move(ShootPos, 25 + SpeedBoost, 10);
                            }
                            else
                            {
                                NPC.velocity *= 0.96f;
                                if (AITimer > 200 && AITimer % 2 == 0 && AITimer < 320)
                                    Shoot(new Vector2(attacker.Center.X + Main.rand.Next(-900, 900), attacker.Center.Y + Main.rand.Next(-900, 900)), ProjectileType<OO_Crosshair>(), (int)(NPC.damage * .8f), Vector2.Zero, CustomSounds.Alarm2);

                                if (AITimer > 380)
                                {
                                    ArmRFrameY[0] = 0;
                                    ArmRFrameY[1] = 0;
                                    NPC.velocity *= 0f;
                                    AITimer = 0;
                                    TimerRand++;
                                    NPC.netUpdate = true;
                                }
                            }
                            break;
                        case 5:
                            NPC.LookAtEntity(attacker);
                            ArmRot[0] = MathHelper.PiOver2 + RotFlip;
                            ArmRot[1] = 0;

                            AITimer++;
                            if (AITimer < 200)
                            {
                                if (NPC.DistanceSQ(ShootPos) < 500 * 500 || AITimer >= 10)
                                {
                                    BeamAnimation = true;
                                    if (NPC.frame.Y >= 404)
                                    {
                                        if (attacker.Center.Y > NPC.Center.Y)
                                            NPC.velocity.Y = 20f;
                                        else
                                            NPC.velocity.Y = -20f;

                                        AITimer = 200;
                                        NPC.netUpdate = true;
                                    }
                                }
                                else
                                    NPC.Move(ShootPos, 24 + SpeedBoost, 10);
                            }
                            else
                            {
                                NPC.velocity.Y *= 0.98f;
                                NPC.velocity.X *= 0.5f;
                                if (AITimer > 200 && AITimer % 5 == 0)
                                    Shoot(LaserPos, ProjectileType<OmegaPlasmaBall>(), (int)(NPC.damage * .65f), new Vector2((12 + SpeedBoost) * NPC.spriteDirection, 0), CustomSounds.BallCreate);

                                if (AITimer > 240)
                                {
                                    BeamAnimation = false;
                                    NPC.velocity *= 0f;
                                    AITimer = 0;
                                    TimerRand++;
                                    NPC.netUpdate = true;
                                }
                            }
                            break;
                        case 6:
                            if (AITimer < 170)
                            {
                                ArmRot[0].SlowRotation(NPC.velocity.X / 40 - (0.4f * -NPC.spriteDirection), MathHelper.Pi / 40);
                                ArmRot[1].SlowRotation(NPC.velocity.X / 40 - (0.4f * -NPC.spriteDirection), MathHelper.Pi / 40);
                                int frame = 0;
                                if (NPC.velocity.Y >= 1)
                                    frame = 1;
                                ArmFrameY[0] = frame;
                                ArmFrameY[1] = frame;
                            }
                            else
                            {
                                ArmFrameY[0] = 2;
                                ArmFrameY[1] = 1;
                                ArmRot[0].SlowRotation(MathHelper.PiOver2 + RotFlip, MathHelper.Pi / 40);
                                ArmRot[1].SlowRotation(0, MathHelper.Pi / 40);
                            }
                            if (NPC.velocity.Length() > 12)
                                NPC.LookAtEntity(attacker);

                            if (AITimer == 0)
                            {
                                SoundEngine.PlaySound(SoundID.Item14, NPC.position);
                                RedeDraw.SpawnExplosion(NPC.Center, Color.IndianRed, DustID.LifeDrain, tex: "Redemption/Empty");
                                NPC.velocity *= 0f;
                                AITimer = 1;
                                NPC.netUpdate = true;
                            }
                            else
                            {
                                NPC.velocity *= 0.96f;
                                AITimer++;
                                if (AITimer == 2 || AITimer == 80)
                                {
                                    if (!Main.dedServ)
                                        SoundEngine.PlaySound(CustomSounds.OODashReady, NPC.position);
                                    NPC.velocity = -NPC.DirectionTo(attacker.Center) * 7f;
                                }

                                if (AITimer == 30 || AITimer == 110)
                                    Dash(70 + SpeedBoost, true);

                                if (AITimer > 170)
                                {
                                    if (ID >= 1)
                                    {
                                        ArmFrameY[0] = 2;
                                        ArmFrameY[1] = 1;
                                        ArmRot[0] = MathHelper.PiOver2 + RotFlip;
                                        ArmRot[1] = 0;

                                        ID = 0;
                                        NPC.velocity *= 0f;
                                        AITimer = 0;
                                        TimerRand++;
                                        NPC.netUpdate = true;
                                    }
                                    else
                                    {
                                        ID++;
                                        NPC.velocity *= 0f;
                                        AITimer = 0;
                                        NPC.netUpdate = true;
                                    }
                                }
                            }
                            break;
                        case 7:
                            TargetPlayer();

                            ArmRot[0] = MathHelper.PiOver2 + RotFlip;
                            ArmRot[1] = 0;
                            AITimer++;
                            if (AITimer < 200)
                            {
                                if (NPC.DistanceSQ(ShootPos) < 200 * 200 || AITimer >= 60)
                                {
                                    BeamAnimation = true;
                                    NPC.velocity *= 0f;
                                    AITimer = 200;
                                    NPC.netUpdate = true;
                                }
                                else
                                {
                                    NPC.MoveToVector2(ShootPos, 34 + SpeedBoost);
                                }
                            }
                            else
                            {
                                if (AITimer < 210 || AITimer > 390)
                                    NPC.LookAtEntity(attacker);
                                if (AITimer >= 210 && AITimer < 258)
                                {
                                    for (int k = 0; k < 3; k++)
                                    {
                                        Vector2 vector;
                                        double angle = Main.rand.NextDouble() * 2d * Math.PI;
                                        vector.X = (float)(Math.Sin(angle) * 100);
                                        vector.Y = (float)(Math.Cos(angle) * 100);
                                        Dust dust2 = Main.dust[Dust.NewDust(LaserPos + vector, 2, 2, DustType<GlowDust>())];
                                        dust2.noGravity = true;
                                        Color dustColor = new(Color.Red.R, Color.Red.G, Color.Red.B) { A = 0 };
                                        dust2.color = dustColor;
                                        dust2.velocity = dust2.position.DirectionTo(LaserPos) * 10f;
                                    }
                                }
                                if (AITimer == 210 && player.active && !player.dead)
                                {
                                    int funnyDamage = 1000;
                                    if (Main.expertMode)
                                        funnyDamage *= Main.masterMode ? 10 * 10 : 10;
                                    Shoot(LaserPos, ProjectileType<OmegaMegaBeam>(), funnyDamage, new Vector2(10 * NPC.spriteDirection, 0), CustomSounds.MegaLaser);
                                }
                                if (AITimer == 370)
                                    BeamAnimation = false;

                                if (AITimer >= 420)
                                {
                                    ScreenPlayer.CutsceneLock(player, NPC, ScreenPlayer.CutscenePriority.High, 0, 0, 0);
                                }
                                if (AITimer == 450)
                                {
                                    SoundEngine.PlaySound(SoundID.Item14, NPC.position);
                                    RedeDraw.SpawnExplosion(NPC.Center, Color.IndianRed, DustID.LifeDrain, tex: "Redemption/Empty");
                                    if (!Main.dedServ)
                                    {
                                        if (!RedeBossDowned.downedOmega3)
                                        {
                                            DialogueChain chain = new();
                                            chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.OO.Desperation.8"), Colors.RarityRed, Color.DarkRed, Voice with { Pitch = -0.5f }, .03f, 2f, 0, false, null, Bubble, modifier: modifier)) // 228
                                                 .Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.OO.Desperation.9"), Colors.RarityRed, Color.DarkRed, Voice with { Pitch = 0.3f, PitchVariance = 0.3f }, .05f, .05f, 0, false, null, Bubble, modifier: modifier)); // 124
                                            chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                            ChatUI.Display();
                                            ChatUI.Add(chain);
                                        }
                                        else
                                        {
                                            DialogueChain chain = new();
                                            chain.Add(new(NPC, Language.GetTextValue("Mods.Redemption.Cutscene.OO.Desperation.8"), Colors.RarityRed, Color.DarkRed, Voice, .03f, 2f, 0, false, null, Bubble, modifier: modifier, endID: 1)); // 228
                                            chain.OnSymbolTrigger += Chain_OnSymbolTrigger;
                                            chain.OnEndTrigger += Chain_OnEndTrigger;
                                            ChatUI.Display();
                                            ChatUI.Add(chain);
                                        }
                                    }
                                }
                                if (AITimer > 3000)
                                {
                                    NPC.velocity *= 0f;
                                    AITimer = 0;
                                    AIState = ActionState.Death;
                                    NPC.netUpdate = true;
                                }
                            }
                            break;
                    }
                    break;
                case ActionState.Death:
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.HeavyExplosion1, NPC.position);

                    NPC.dontTakeDamage = false;
                    NPC.netUpdate = true;
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                        NPC.StrikeInstantKill();
                    break;
            }
            for (int k = NPC.oldPos.Length - 1; k > 0; k--)
                oldrot[k] = oldrot[k - 1];
            oldrot[0] = NPC.rotation;
            NPC.rotation = NPC.velocity.X * 0.01f;
        }
        private void Chain_OnSymbolTrigger(Dialogue dialogue, string signature)
        {
            Player player = GetAnyPlayerTarget();
            switch (signature)
            {
                case "a":
                    HeadFrameY = 2;
                    break;
                case "b":
                    HeadFrameY = 0;
                    break;
                case "c":
                    AITimer = 3000;
                    break;
                case "d":
                    SoundEngine.PlaySound(SoundID.Item14, NPC.position);
                    RedeDraw.SpawnExplosion(NPC.Center, Color.IndianRed, DustID.LifeDrain, tex: "Redemption/Empty");
                    break;
                case "e":
                    OverheatOverlay = true;
                    OverheatArmRaise = true;
                    if (!RedeBossDowned.downedOmega3)
                    {
                        player.RedemptionScreen().TimedZoom(new Vector2(1.2f, 1.2f), 80, 280);
                        HeadFrameY = 2;
                    }
                    break;
            }
        }
        private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
        {
            AITimer = 3000;
            OverheatArmRaise = false;
        }
        public override void FindFrame(int frameHeight)
        {
            if (BeamAnimation)
            {
                if (++NPC.frameCounter >= 5)
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y += frameHeight;
                    if (NPC.frame.Y > 5 * frameHeight)
                        NPC.frame.Y = 5 * frameHeight;
                }
            }
            else
            {
                if (++NPC.frameCounter >= 5)
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y -= frameHeight;
                    if (NPC.frame.Y < 0)
                        NPC.frame.Y = 0;
                }
            }
            if (AIState is ActionState.Attacks || (AIState is ActionState.Overheat && TimerRand > 1))
            {
                if ((NPC.spriteDirection == -1 && NPC.velocity.X >= 8) || (NPC.spriteDirection == 1 && NPC.velocity.X <= -8))
                    HeadFrameY = 2;
                else if ((NPC.spriteDirection == 1 && NPC.velocity.X >= 8) || (NPC.spriteDirection == -1 && NPC.velocity.X <= -8))
                    HeadFrameY = 1;
                else
                    HeadFrameY = 0;
            }
            LegFrameY = 2 + (int)(-NPC.velocity.Y / 6);
            LegFrameY = (int)MathHelper.Clamp(LegFrameY, 0, 4);
        }
        public override bool CheckDead()
        {
            if (AIState is ActionState.Death)
                return true;
            else
            {
                TimerRand = 0;
                AITimer = 0;
                AIState = ActionState.Overheat;
                NPC.life = 1;
                return false;
            }
        }
        public void Dash(int speed, bool directional)
        {
            Entity attacker = Attacker();
            SoundEngine.PlaySound(SoundID.Item74, NPC.position);
            if (directional)
                NPC.velocity = NPC.DirectionTo(attacker.Center) * speed;
            else
                NPC.velocity.X = speed * attacker.RightOfDir(NPC);
        }
        private void DespawnHandler()
        {
            if (AIState >= 0)
            {
                Player player = GetPlayerTarget();
                if (!player.active || player.dead)
                {
                    SetPlayerTarget();
                    player = GetPlayerTarget();
                    if (!player.active || player.dead)
                    {
                        if (AIState is ActionState.Intro && AITimer > 190 && RedeBossDowned.oblitDeath == 0)
                        {
                            if (Main.netMode != NetmodeID.MultiplayerClient)
                            {
                                RedeBossDowned.oblitDeath = 1;
                                if (Main.netMode == NetmodeID.Server)
                                    NetMessage.SendData(MessageID.WorldData);
                            }
                            AITimer = 0;
                            TimerRand = 0;
                            AIState = ActionState.PlayerKilledIntro;
                        }
                        else
                        {
                            AITimer = 0;
                            TimerRand = 0;
                            AIState = ActionState.PlayerKilled;
                        }
                        return;
                    }
                }
            }
            sinTimer++;
            if (Music == MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossOmega2"))
                Redemption.grooveTimer++;
            else
                Redemption.grooveTimer = 0;
        }
        public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
        {
            scale = 1.5f;
            return null;
        }
        private int LegFrameY;
        public int[] ArmFrameY = new int[2];
        public float[] ArmRot = new float[2];
        public int[] ArmRFrameY = new int[2];
        private readonly int[] HandsFrameY = new int[2];
        private int HeadFrameY;
        private readonly int[] HandArmX = new int[] { -18, 0, 6 };
        private readonly int[] HandArmY = new int[] { 8, 0, -14 };
        float sinTimer;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[NPC.type];

            Asset<Texture2D> armBack;
            Asset<Texture2D> armFront;
            Asset<Texture2D> headAsset;
            Asset<Texture2D> legsAsset;
            if (NPC.ai[0] >= 4)
            {
                texture = overheat;
                armBack = armB_Overheat;
                armFront = armF_Overheat;
                headAsset = head_Overheat;
                legsAsset = legs_Overheat;
            }
            else
            {
                armBack = armB;
                armFront = armF;
                headAsset = head;
                legsAsset = legs;
            }
            float thrusterScaleX = MathHelper.Lerp(1f, 0.5f, -NPC.velocity.Y / 20);
            thrusterScaleX = MathHelper.Clamp(thrusterScaleX, 0.5f, 1f);
            float thrusterScaleY = MathHelper.Clamp(-NPC.velocity.Y / 10, 0.9f, 2f);
            Vector2 p = NPC.Center - screenPos;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            int armsHeight = armFront.Value.Height / 3;
            Rectangle rectArmF = new(0, armsHeight * ArmFrameY[1], armFront.Value.Width, armsHeight);
            Rectangle rectArmB = new(0, armsHeight * ArmFrameY[0], armBack.Value.Width, armsHeight);
            Vector2 originArms = new(armFront.Value.Width / 2f + (-6 * NPC.spriteDirection), armsHeight / 2f - 14);

            int handsHeight = hands.Value.Height / 3;
            Rectangle rectHandF = new(0, handsHeight * HandsFrameY[1], hands.Value.Width / 2, handsHeight);
            Rectangle rectHandB = new(hands.Value.Width / 2, handsHeight * HandsFrameY[0], hands.Value.Width / 2, handsHeight);

            int armRHeight = armR.Value.Height / 5;
            int armRWidth = armR.Value.Width / 3;
            Rectangle rectArmRB = new(armRWidth * ArmFrameY[0], armRHeight * ArmRFrameY[0], armRWidth, armRHeight);
            Rectangle rectArmRF = new(armRWidth * ArmFrameY[1], armRHeight * ArmRFrameY[1], armRWidth, armRHeight);

            int headHeight = headAsset.Value.Height / 3;
            Rectangle rectHead = new(0, headHeight * HeadFrameY, headAsset.Value.Width, headHeight);

            int legsHeight = legsAsset.Value.Height / 5;
            Rectangle rectLegs = new(0, legsHeight * LegFrameY, legsAsset.Value.Width, legsHeight);

            if (!NPC.IsABestiaryIconDummy)
            {
                spriteBatch.End();
                spriteBatch.BeginAdditive();

                for (int i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
                {
                    Color glowColor = RedeColor.VlitchGlowColour * 0.7f;
                    if (NPC.frame.Y <= 0)
                    {
                        spriteBatch.Draw(armBack.Value, NPC.oldPos[i] + NPC.Size / 2f - screenPos + new Vector2(NPC.spriteDirection == -1 ? -34 : -10, -13), new Rectangle?(rectArmB), glowColor, ArmRot[0], originArms, NPC.scale, effects, 0);
                        spriteBatch.Draw(hands.Value, NPC.oldPos[i] + NPC.Size / 2f - screenPos + new Vector2(NPC.spriteDirection == -1 ? -34 : -10, -13), new Rectangle?(rectHandB), glowColor, ArmRot[0], originArms - new Vector2((NPC.spriteDirection == -1 ? 29 : 12) + (HandArmX[ArmFrameY[0]] * -NPC.spriteDirection), 78 + HandArmY[ArmFrameY[0]]), NPC.scale, effects, 0);
                    }
                    spriteBatch.Draw(texture.Value, NPC.oldPos[i] + NPC.Size / 2f - screenPos + new Vector2(NPC.spriteDirection == 1 ? -44 : 0, 0), NPC.frame, glowColor, oldrot[i], NPC.frame.Size() / 2f, NPC.scale, effects, 0);
                    if (NPC.frame.Y <= 0)
                        spriteBatch.Draw(headAsset.Value, NPC.oldPos[i] + NPC.Size / 2f - screenPos + new Vector2(NPC.spriteDirection == 1 ? -44 : 0, 0), new Rectangle?(rectHead), glowColor, oldrot[i], NPC.frame.Size() / 2 + new Vector2(NPC.spriteDirection == 1 ? -48 : 4, -2), NPC.scale, effects, 0);
                    spriteBatch.Draw(legsAsset.Value, NPC.oldPos[i] + NPC.Size / 2f - screenPos, new Rectangle?(rectLegs), glowColor, NPC.rotation, NPC.frame.Size() / 2 + new Vector2(22, -78), NPC.scale, effects, 0);
                    if (NPC.frame.Y <= 0)
                    {
                        spriteBatch.Draw(armFront.Value, NPC.oldPos[i] + NPC.Size / 2f - screenPos + new Vector2(NPC.spriteDirection == -1 ? 15 : -59, -22), new Rectangle?(rectArmF), glowColor, ArmRot[1], originArms, NPC.scale, effects, 0);
                        spriteBatch.Draw(hands.Value, NPC.oldPos[i] + NPC.Size / 2f - screenPos + new Vector2(NPC.spriteDirection == -1 ? 15 : -59, -22), new Rectangle?(rectHandF), glowColor, ArmRot[1], originArms - new Vector2((NPC.spriteDirection == -1 ? 28 : 13) + (HandArmX[ArmFrameY[1]] * -NPC.spriteDirection), 78 + HandArmY[ArmFrameY[1]]), NPC.scale, effects, 0);
                    }
                }
                spriteBatch.End();
                spriteBatch.BeginDefault();
            }

            if (NPC.frame.Y <= 0)
            {
                // Back Arm
                spriteBatch.Draw(armBack.Value, p + new Vector2(NPC.spriteDirection == -1 ? -34 : -10, -13), new Rectangle?(rectArmB), NPC.ColorTintedAndOpacity(drawColor), ArmRot[0], originArms, NPC.scale, effects, 0);
                // Back Hand
                spriteBatch.Draw(hands.Value, p + new Vector2(NPC.spriteDirection == -1 ? -34 : -10, -13), new Rectangle?(rectHandB), NPC.ColorTintedAndOpacity(drawColor), ArmRot[0], originArms - new Vector2((NPC.spriteDirection == -1 ? 29 : 12) + (HandArmX[ArmFrameY[0]] * -NPC.spriteDirection), 78 + HandArmY[ArmFrameY[0]]), NPC.scale, effects, 0);
                // Rockets Back
                spriteBatch.Draw(armR.Value, p + new Vector2(NPC.spriteDirection == -1 ? -34 : -10, -13), new Rectangle?(rectArmRB), NPC.ColorTintedAndOpacity(drawColor), ArmRot[0], originArms - new Vector2(NPC.spriteDirection == -1 ? -3 : 14, 0), NPC.scale, effects, 0);
            }
            // Body

            spriteBatch.End();
            spriteBatch.BeginAdditive();

            Asset<Texture2D> thruster = Gigapora.Gigapora.thrusterBlue;
            if (NPC.ai[0] >= 4)
                thruster = Gigapora.Gigapora.thrusterOrange;
            Vector2 thrusterOrigin = new(thruster.Value.Width / 2f, thruster.Value.Height / 2f - 20);
            for (int i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
            {
                float offsetX = (float)Math.Sin((sinTimer + (i * 40)) / 2) / 4;
                float offsetY = (float)Math.Sin((sinTimer + (i * 40)) / 8) / 2;

                Vector2 oldPos = NPC.oldPos[i];
                spriteBatch.Draw(thruster.Value, oldPos + NPC.Size / 2f + RedeHelper.PolarVector(NPC.spriteDirection == 1 ? -44 : 0, NPC.rotation) + RedeHelper.PolarVector(4, NPC.rotation + MathHelper.PiOver2) - screenPos, null, Color.White * MathHelper.Clamp(-NPC.velocity.Y / 20, .7f, 1), oldrot[i], thrusterOrigin, new Vector2(thrusterScaleX + offsetX, thrusterScaleY + offsetY), effects, 0);
            }
            spriteBatch.Draw(thruster.Value, p + RedeHelper.PolarVector(30, NPC.rotation) + RedeHelper.PolarVector(NPC.spriteDirection == 1 ? -44 : 0, NPC.rotation) + RedeHelper.PolarVector(4, NPC.rotation + MathHelper.PiOver2) - screenPos, null, Color.White * MathHelper.Clamp(-NPC.velocity.Y / 20, .7f, 1), NPC.rotation - MathHelper.PiOver2, thrusterOrigin, new Vector2(thrusterScaleX, thrusterScaleY), effects, 0);

            spriteBatch.End();
            spriteBatch.BeginDefault();

            spriteBatch.Draw(texture.Value, p + new Vector2(NPC.spriteDirection == 1 ? -44 : 0, 0), NPC.frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);
            spriteBatch.Draw(glow.Value, p + new Vector2(NPC.spriteDirection == 1 ? -44 : 0, 0), NPC.frame, NPC.ColorTintedAndOpacity(RedeColor.RedPulse), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
            if (NPC.frame.Y <= 0)
            {
                // Head
                spriteBatch.Draw(headAsset.Value, p + new Vector2(NPC.spriteDirection == 1 ? -44 : 0, 0), new Rectangle?(rectHead), NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2 + new Vector2(NPC.spriteDirection == 1 ? -48 : 4, -2), NPC.scale, effects, 0);
                spriteBatch.Draw(headGlow.Value, p + new Vector2(NPC.spriteDirection == 1 ? -44 : 0, 0), new Rectangle?(rectHead), NPC.ColorTintedAndOpacity(RedeColor.RedPulse), NPC.rotation, NPC.frame.Size() / 2 + new Vector2(NPC.spriteDirection == 1 ? -48 : 4, -2), NPC.scale, effects, 0);
            }
            // Legs
            spriteBatch.Draw(legsAsset.Value, p, new Rectangle?(rectLegs), NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2 + new Vector2(22, -78), NPC.scale, effects, 0);
            if (NPC.frame.Y <= 0)
            {
                // Front Arm
                spriteBatch.Draw(armFront.Value, p + new Vector2(NPC.spriteDirection == -1 ? 15 : -59, -22), new Rectangle?(rectArmF), NPC.ColorTintedAndOpacity(drawColor), ArmRot[1], originArms, NPC.scale, effects, 0);
                spriteBatch.Draw(hands.Value, p + new Vector2(NPC.spriteDirection == -1 ? 15 : -59, -22), new Rectangle?(rectHandF), NPC.ColorTintedAndOpacity(drawColor), ArmRot[1], originArms - new Vector2((NPC.spriteDirection == -1 ? 28 : 13) + (HandArmX[ArmFrameY[1]] * -NPC.spriteDirection), 78 + HandArmY[ArmFrameY[1]]), NPC.scale, effects, 0);
                spriteBatch.Draw(armR.Value, p + new Vector2(NPC.spriteDirection == -1 ? 15 : -59, -22), new Rectangle?(rectArmRF), NPC.ColorTintedAndOpacity(drawColor), ArmRot[1], originArms - new Vector2(NPC.spriteDirection == -1 ? -3 : 14, 0), NPC.scale, effects, 0);
            }
            return false;
        }
    }
}
