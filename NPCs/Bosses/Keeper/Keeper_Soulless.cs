using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Items.Materials.PostML;
using Redemption.NPCs.Bosses.Warden;
using Redemption.NPCs.PostML;
using Redemption.Particles;
using Redemption.WorldGeneration.Soulless;
using ReLogic.Content;
using SubworldLibrary;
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

namespace Redemption.NPCs.Bosses.Keeper
{
    [AutoloadBossHead]
    public class Keeper_Soulless : ModRedeNPC
    {
        public enum ActionState
        {
            Begin,
            Idle,
            Attacks,
            Death,
            Saved
        }

        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }

        public ref float AITimer => ref NPC.ai[1];

        public ref float TimerRand => ref NPC.ai[2];

        public float[] oldrot = new float[5];
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("The Keeper");
            Main.npcFrameCount[NPC.type] = 6;
            NPCID.Sets.TrailCacheLength[NPC.type] = 5;
            NPCID.Sets.TrailingMode[NPC.type] = 1;

            NPCID.Sets.UsesNewTargetting[Type] = true;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);

            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Inorganic);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffType<BlackenedHeartDebuff>()] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Position = new Vector2(0, 30),
                PortraitPositionYOverride = 8
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 110000;
            NPC.damage = 120;
            NPC.defense = 20;
            NPC.knockBackResist = 0f;
            NPC.width = 36;
            NPC.height = 98;
            NPC.npcSlots = 10f;
            NPC.value = Item.buyPrice(0, 8, 50, 0);
            NPC.SpawnWithHigherTime(30);
            NPC.boss = true;
            NPC.lavaImmune = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.netAlways = true;
            NPC.HitSound = SoundID.NPCHit13;
            NPC.DeathSound = SoundID.NPCDeath19;
            SpawnModBiomes = new int[1] { GetInstance<SoullessBiome>().Type };
            if (!Main.dedServ)
                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossKeeper2");

            NPC.Redemption().BlockFastForwardDialogue = true;
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 30; i++)
                    RedeParticleManager.CreateSpiritParticle(NPC.Center, RedeHelper.Spread(4), 1, RedeParticleManager.soulColors, Main.rand.Next(90, 121));

                for (int i = 0; i < 100; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<VoidFlame>(), Scale: 3);
                    Main.dust[dustIndex].velocity *= 4f;
                }
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<VoidFlame>());
        }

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
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.Keeper_Soulless"))
            });
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.ByCondition(new LostSoulCondition(), ItemType<Shadesoul>(), 1, 5, 5));
        }

        public override void OnKill()
        {
            for (int i = 0; i < 5; i++)
                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<ShadesoulNPC>(), Main.rand.NextFloat(0, 0.8f));

            NPC.SetEventFlagCleared(ref RedeBossDowned.downedKeeperSoulless, -1);
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write(ID);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            ID = reader.ReadInt32();
        }

        void AttackChoice()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            int attempts = 0;
            while (attempts == 0)
            {
                if (CopyList == null || CopyList.Count == 0)
                    CopyList = new List<int>(AttackList);
                ID = CopyList[Main.rand.Next(0, CopyList.Count)];
                CopyList.Remove(ID);
                NPC.netUpdate = true;

                attempts++;
            }
        }

        public List<int> AttackList = new() { 0, 1, 2, 3, 4 };
        public List<int> CopyList = null;

        private float move;
        private float speed = 4;
        public bool Reap;
        private Vector2 origin;
        private bool parried;

        public int ID { get => (int)NPC.ai[3]; set => NPC.ai[3] = value; }

        public override void AI()
        {
            if (!SubworldSystem.IsActive<SoullessSub>())
                NPC.active = false;
            if (AIState == ActionState.Death)
                NPC.DiscourageDespawn(120);

            TargetPlayerByDefault();
            SetPlayerTarget();
            Player player = GetPlayerTarget();
            Entity attacker = Attacker();

            Rectangle SlashHitbox = new((int)(NPC.spriteDirection == -1 ? NPC.Center.X - 64 : NPC.Center.X + 26), (int)(NPC.Center.Y - 38), 38, 86);

            if (NPC.DespawnHandler(1))
                return;

            if (AIState != ActionState.Death && AIState != ActionState.Attacks)
                NPC.LookAtEntity(player);
            bool parryActive = false;
            switch (AIState)
            {
                case ActionState.Begin:
                    if (NPC.type == NPCType<Keeper_Soulless_Echo>())
                    {
                        NPC.alpha -= 2;
                        if (NPC.alpha <= 0)
                        {
                            NPC.dontTakeDamage = false;
                            AIState = ActionState.Idle;
                            AITimer = 0;
                            NPC.netUpdate = true;
                        }
                    }
                    else
                    {
                        NPC.dontTakeDamage = false;
                        AIState = ActionState.Idle;
                        AITimer = 0;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.Idle:
                    if (AITimer++ == 0)
                    {
                        move = NPC.Center.X;
                        speed = 4;
                    }
                    Reap = false;

                    NPC.Move(new Vector2(move, player.Center.Y - 50), speed, 20, false);
                    MoveClamp();
                    if (NPC.DistanceSQ(player.Center) > 400 * 400)
                        speed *= 1.03f;

                    if (AITimer > 60)
                    {
                        AttackChoice();
                        AITimer = 0;
                        AIState = ActionState.Attacks;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.Attacks:
                    switch (ID)
                    {
                        #region Reaper Slash
                        case 0:
                            NPC.netOffset *= 0f;
                            int alphaTimer = Main.expertMode ? 40 : 30;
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
                                    SoundEngine.PlaySound(SoundID.Zombie83 with { Pitch = .3f }, NPC.position);
                                    NPC.velocity.Y = 0;
                                    NPC.velocity.X = -6f * NPC.spriteDirection;
                                }
                                if (AITimer >= 40)
                                {
                                    NPC.alpha += alphaTimer;
                                    NPC.velocity *= 0.96f;
                                }
                                if (NPC.alpha >= 255)
                                {
                                    Reap = true;
                                    NPC.velocity *= 0f;
                                    NPC.position = new Vector2(player.Center.X + (player.velocity.X > 0 ? 200 : -200) + (player.velocity.X * 20), player.Center.Y - 70);
                                    AITimer = 100;
                                }
                            }
                            else
                            {
                                if (AITimer == 100)
                                {
                                    NPC.velocity.X = 6f * NPC.spriteDirection;
                                }
                                if (AITimer >= 100 && AITimer < 200)
                                {
                                    NPC.LookAtEntity(player);
                                    NPC.alpha -= alphaTimer;
                                    NPC.velocity *= 0.96f;
                                }
                                if (NPC.alpha <= 0 && AITimer < 200)
                                {
                                    parried = false;
                                    AITimer = 200;
                                    NPC.frameCounter = 0;
                                    slashFrame = 0;
                                }
                                if (AITimer >= 200 && slashFrame >= 3 && slashFrame <= 4)
                                {
                                    if (slashFrame is 3)
                                        parryActive = true;
                                    ProjHelper.SwordClashHostile(SlashHitbox, NPC, ref parried);
                                    NPC.RedemptionHitbox().DamageInHitbox(NPC, SlashHitbox, NPC.damage, 4.5f, parried);
                                }
                                if (AITimer >= 235)
                                {
                                    NPC.velocity *= 0f;
                                    if (TimerRand >= 3)
                                    {
                                        Reap = false;
                                        TimerRand = 0;
                                        AITimer = 0;
                                        AIState = ActionState.Idle;
                                        NPC.netUpdate = true;
                                    }
                                    else
                                    {
                                        TimerRand++;
                                        AITimer = 30;
                                        NPC.netUpdate = true;
                                    }
                                }
                            }
                            break;
                        #endregion

                        #region Dusksong
                        case 1:
                            NPC.LookAtEntity(player);

                            NPC.velocity *= 0.96f;

                            if (++AITimer == 30)
                                NPC.velocity = player.Center.DirectionTo(NPC.Center) * 6;

                            if (AITimer == 60)
                            {
                                NPC.Shoot(NPC.Center, ProjectileType<Keeper_SoullessDusksong>(), (int)(NPC.damage * 1.1f),
                                    RedeHelper.PolarVector(8, (player.Center - NPC.Center).ToRotation()), SoundID.NPCDeath6, NPC.whoAmI);
                                for (int i = 0; i < 30; i++)
                                {
                                    int dustIndex = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.AncientLight, Scale: 3);
                                    Main.dust[dustIndex].velocity *= 5f;
                                }
                            }
                            if (AITimer >= 90)
                            {
                                TimerRand = 0;
                                AITimer = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                        #endregion

                        #region Shadow Bolts
                        case 2:
                            NPC.LookAtEntity(player);

                            if (AITimer++ == 0)
                                speed = 4;
                            NPC.Move(new Vector2(move, player.Center.Y - 50), speed, 20, false);
                            MoveClamp();
                            if (NPC.DistanceSQ(player.Center) > 400 * 400)
                                speed *= 1.03f;
                            else if (NPC.velocity.Length() > 4 && NPC.DistanceSQ(player.Center) <= 400 * 400)
                                speed *= 0.96f;

                            if (AITimer >= 60 && AITimer % 15 == 0)
                            {
                                Vector2 pos = NPC.Center + Vector2.One.RotatedBy(MathHelper.ToRadians(TimerRand)) * 60;
                                NPC.Shoot(pos, ProjectileType<ShadowBolt_Soulless>(), NPC.damage,
                                       RedeHelper.PolarVector(0.5f, (player.Center - pos).ToRotation()), SoundID.Item20);

                                TimerRand += 45;
                            }
                            if (TimerRand >= 360)
                            {
                                TimerRand = 0;
                                AITimer = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                        #endregion

                        #region Soul Charge
                        case 3:
                            NPC.netOffset *= 0f;
                            AITimer++;
                            if (AITimer < 100)
                            {
                                if (AITimer == 5)
                                {
                                    NPC.LookAtEntity(player);
                                    SoundEngine.PlaySound(SoundID.Zombie83 with { Pitch = .3f }, NPC.position);
                                    NPC.velocity.Y = 0;
                                    NPC.velocity.X = -6f * NPC.spriteDirection;
                                }
                                if (AITimer >= 5)
                                {
                                    NPC.alpha += 40;
                                    NPC.velocity *= 0.9f;
                                }
                                if (NPC.alpha >= 255)
                                {
                                    if (Main.netMode != NetmodeID.MultiplayerClient)
                                    {
                                        NPC.velocity *= 0f;
                                        NPC.position = new Vector2(Main.rand.NextBool(2) ? player.Center.X - 180 : player.Center.X + 180, player.Center.Y - 70);
                                        AITimer = 100;
                                        NPC.netUpdate = true;
                                    }
                                }
                            }
                            else
                            {
                                if (AITimer == 100)
                                    NPC.velocity.X = 6f * NPC.spriteDirection;

                                if (AITimer >= 100 && AITimer < 200)
                                {
                                    NPC.LookAtEntity(player);
                                    NPC.alpha -= 40;
                                    NPC.velocity *= 0.9f;
                                }
                                if (NPC.alpha <= 0 && AITimer < 200)
                                    AITimer = 200;

                                if (AITimer < 260)
                                {
                                    NPC.LookAtEntity(player);
                                    NPC.MoveToVector2(new Vector2(player.Center.X - 160 * NPC.spriteDirection, player.Center.Y - 70), 4);
                                    for (int i = 0; i < 2; i++)
                                    {
                                        Dust dust2 = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.DungeonSpirit, 1);
                                        dust2.velocity = -NPC.DirectionTo(dust2.position);
                                        dust2.noGravity = true;
                                    }
                                    Vector2 vector;
                                    double angle = Main.rand.NextDouble() * 2d * Math.PI;
                                    vector.X = (float)(Math.Sin(angle) * 150);
                                    vector.Y = (float)(Math.Cos(angle) * 150);
                                    Dust dust = Main.dust[Dust.NewDust(NPC.Center + vector, 2, 2, DustType<DustSpark2>(), newColor: new Color(255, 255, 255, 0), Scale: 1f)];
                                    dust.noGravity = true;
                                    dust.velocity = dust.position.DirectionTo(NPC.Center) * 3f;
                                    origin = player.Center;
                                }
                                if (AITimer == 260 && !Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.Ghost2, NPC.position);
                                if (AITimer >= 260 && AITimer < 320)
                                {
                                    NPC.velocity.Y = 0;
                                    NPC.velocity.X = -0.1f * NPC.spriteDirection;
                                    Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity = MathHelper.Max(Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity, 3);

                                    if (AITimer % 2 == 0)
                                    {
                                        NPC.Shoot(NPC.Center, ProjectileType<KeeperSoulCharge>(), (int)(NPC.damage * 1.4f), RedeHelper.PolarVector(Main.rand.NextFloat(14, 16), (origin - NPC.Center).ToRotation()), SoundID.NPCDeath52 with { Volume = .5f });
                                    }
                                }
                                if (AITimer >= 320)
                                    NPC.velocity *= 0.98f;
                            }
                            if (AITimer >= 360)
                            {
                                TimerRand = 0;
                                AITimer = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                        #endregion

                        #region Dread Coil
                        case 4:
                            NPC.LookAtEntity(player);

                            if (AITimer++ == 0)
                                speed = 4;
                            NPC.Move(new Vector2(move, player.Center.Y - 50), speed, 20, false);
                            MoveClamp();
                            if (NPC.DistanceSQ(player.Center) > 400 * 400)
                                speed *= 1.03f;
                            else if (NPC.velocity.Length() > 4 && NPC.DistanceSQ(player.Center) <= 400 * 400)
                                speed *= 0.96f;
                            if (AITimer >= 30 && AITimer % 30 == 0)
                            {
                                SoundEngine.PlaySound(SoundID.Zombie83, NPC.position);
                                NPC.Shoot(new Vector2(NPC.Center.X + 3 * NPC.spriteDirection, NPC.Center.Y - 37), ProjectileType<KeeperDreadCoil_Soulless>(), NPC.damage, RedeHelper.PolarVector(9, (player.Center - NPC.Center).ToRotation() + Main.rand.NextFloat(-0.12f, 0.12f)), SoundID.Item20);
                            }
                            if (AITimer >= 130)
                            {
                                TimerRand = 0;
                                AITimer = 0;
                                AIState = ActionState.Idle;
                                NPC.netUpdate = true;
                            }
                            break;
                        #endregion

                        #region Rupture
                        case 5:
                            break;
                            #endregion
                    }
                    break;
                case ActionState.Death:
                    ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC, ScreenPlayer.CutscenePriority.None, 1200, 2400, 0);
                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity = MathHelper.Max(Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity, 3);
                    NPC.velocity *= 0;
                    Reap = false;

                    if (AITimer++ == 0)
                    {
                        NPC.dontTakeDamage = true;
                        NPC.netUpdate = true;
                        NPC.alpha = 0;
                    }

                    NPC.alpha += 2;

                    if (NPC.alpha > 150)
                    {
                        for (int i = 0; i < 5; i++)
                        {
                            int dustIndex = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<VoidFlame>(), Scale: 3);
                            Main.dust[dustIndex].velocity *= 5f;
                        }
                    }
                    else
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            int dustIndex = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<VoidFlame>(), Scale: 3);
                            Main.dust[dustIndex].velocity *= 2f;
                        }
                    }

                    if (NPC.alpha >= 255)
                    {
                        NPC.dontTakeDamage = false;
                        NPC.netUpdate = true;

                        if (Main.netMode != NetmodeID.MultiplayerClient)
                            NPC.StrikeInstantKill();
                    }
                    break;
                case ActionState.Saved:
                    NPC.SetDefaults(NPCType<Keeper_Saved>());
                    break;
            }
            if (NPC.type != NPCType<Keeper_Soulless_Echo>() && NPC.AnyNPCs(NPCType<Warden_Saved>()))
            {
                if (AIState != ActionState.Saved)
                {
                    NPC.velocity *= 0f;
                    AIState = ActionState.Saved;
                    AITimer = 0;
                    NPC.netUpdate = true;
                }
            }
            NPC.Redemption().CreateParryWindow(SlashHitbox, ref parryActive);
        }

        public void MoveClamp()
        {
            Player player = GetAnyPlayerTarget();
            int xFar = 240;
            if (NPC.dontTakeDamage)
                xFar = 600;
            if (NPC.Center.X < player.Center.X)
            {
                if (move < player.Center.X - xFar)
                {
                    move = player.Center.X - xFar;
                }
                else if (move > player.Center.X - 120)
                {
                    move = player.Center.X - 120;
                }
            }
            else
            {
                if (move > player.Center.X + xFar)
                {
                    move = player.Center.X + xFar;
                }
                else if (move < player.Center.X + 120)
                {
                    move = player.Center.X + 120;
                }
            }
        }

        public override bool CheckDead()
        {
            if (AIState is ActionState.Death && AITimer > 0)
                return true;
            else
            {
                NPC.dontTakeDamage = true;
                SoundEngine.PlaySound(SoundID.NPCDeath19, NPC.position);
                NPC.velocity *= 0;
                NPC.alpha = 0;
                NPC.life = 1;
                AITimer = 0;
                AIState = ActionState.Death;
                NPC.netUpdate = true;
                return false;
            }
        }
        public override void PostAI()
        {
            CustomFrames();
        }
        public int slashFrame;
        public void CustomFrames()
        {
            for (int k = NPC.oldPos.Length - 1; k > 0; k--)
                oldrot[k] = oldrot[k - 1];
            oldrot[0] = NPC.rotation;

            if (AIState is ActionState.Attacks && ID == 0 && AITimer >= 200)
            {
                if (++NPC.frameCounter >= 5)
                {
                    NPC.frameCounter = 0;
                    slashFrame++;
                    NPC.velocity *= 0.8f;
                    if (slashFrame == 3)
                    {
                        SoundEngine.PlaySound(SoundID.Item71, NPC.position);
                        NPC.velocity.X = MathHelper.Clamp(Math.Abs((Attacker().Center.X - NPC.Center.X) / 30), 30, 70) * NPC.spriteDirection;
                    }
                    if (slashFrame > 5)
                        slashFrame = 0;
                }
                return;
            }
        }
        public override void FindFrame(int frameHeight)
        {
            if (AIState is ActionState.Attacks && ID == 0 && AITimer >= 200)
                return;
            if (++NPC.frameCounter >= 5)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y > 5 * frameHeight)
                    NPC.frame.Y = 0;
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[NPC.type];
            Rectangle rect = NPC.frame;
            Vector2 origin = NPC.frame.Size() / 2;
            if (AIState is ActionState.Attacks && ID == 0 && AITimer >= 200)
            {
                texture = Request<Texture2D>(Texture + "_ReaperSlash");
                int height = texture.Height() / 6;
                int y = height * slashFrame;
                rect = new(0, y, texture.Width(), height);
                origin = new(texture.Width() / 2f, height / 2f);
            }
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            int shader = ContentSamples.CommonlyUsedContentSamples.ColorOnlyShaderIndex;

            if (!NPC.IsABestiaryIconDummy)
            {
                spriteBatch.End();
                spriteBatch.BeginAdditive(true);
                GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);

                for (int i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
                {
                    Vector2 oldPos = NPC.oldPos[i];
                    spriteBatch.Draw(texture.Value, oldPos + NPC.Size / 2f - screenPos, new Rectangle?(rect), NPC.GetAlpha(Color.GhostWhite) * 0.5f, oldrot[i], origin, NPC.scale + 0.1f, effects, 0);
                }

                spriteBatch.End();
                spriteBatch.BeginDefault();
            }

            if (NPC.type == NPCType<Keeper_Soulless_Echo>())
            {
                shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.WispDye);
                spriteBatch.End();
                spriteBatch.BeginAdditive(true);
                GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);
            }
            else
            {
                int reapShader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.VoidDye);
                if (Reap)
                {
                    spriteBatch.End();
                    spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.NonPremultiplied, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
                    GameShaders.Armor.ApplySecondary(reapShader, Main.LocalPlayer, null);
                }
            }
            spriteBatch.Draw(texture.Value, NPC.Center - screenPos, new Rectangle?(rect), NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);

            spriteBatch.End();
            spriteBatch.BeginDefault();
            return false;
        }

        public override Color? GetAlpha(Color drawColor)
        {
            if (NPC.IsABestiaryIconDummy)
            {
                return NPC.GetBestiaryEntryColor();
            }
            return null;
        }
    }
    public class Keeper_Saved : ModNPC
    {
        public override string Texture => "Redemption/NPCs/Bosses/Keeper/Keeper_Soulless";
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 6;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 350000;
            NPC.damage = 130;
            NPC.defense = 0;
            NPC.knockBackResist = 0f;
            NPC.width = 36;
            NPC.height = 98;
            NPC.npcSlots = 1f;
            NPC.lavaImmune = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.dontTakeDamage = true;
            NPC.netAlways = true;
            NPC.HitSound = SoundID.NPCHit13;
            NPC.DeathSound = SoundID.NPCDeath19;
            NPC.chaseable = false;
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CanHitNPC(NPC target) => false;

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.6f * balance);
            NPC.damage = (int)(NPC.damage * 0.6f);
        }
        public int closureFrame = 5;
        public int frameCounters;
        public override void AI()
        {
            Player player = Main.player[NPC.target];
            if (NPC.target < 0 || NPC.target >= 255 || player.dead || !player.active)
                NPC.TargetClosest(true);
            Vector2 SavedPos = new Vector2(SoullessArea.Offset.X + 1548, SoullessArea.Offset.Y + 1121) * 16;
            NPC.dontTakeDamage = true;
            NPC.netUpdate = true;
            NPC.MoveToVector2(SavedPos, NPC.DistanceSQ(SavedPos) > 2000 * 2000 ? 50 : 10);
            if (NPC.ai[2] >= 5000)
            {
                NPC.ai[2]++;
                NPC.ai[3] = 5;
                NPC.alpha += 1;
                if (Main.rand.NextBool(5))
                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.PurificationPowder);
            }
            if (NPC.ai[2] == 5100)
            {
                CombatText.NewText(NPC.getRect(), Color.GhostWhite, "Thank you...", true, false);
            }
            if (NPC.alpha >= 255)
            {
                for (int i = 0; i < 50; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.PurificationPowder, 0f, 0f, 100, default, 2.5f);
                    Main.dust[dustIndex].velocity *= 50;
                }

                NPC nPC = new();
                nPC.SetDefaults(NPCType<Keeper_Soulless>());
                Main.BestiaryTracker.Kills.RegisterKill(nPC);

                Main.NewText(Language.GetTextValue("Mods.Redemption.StatusMessage.Other.Keeper4"), Colors.RarityPurple.R, Colors.RarityPurple.G, Colors.RarityPurple.B);
                NPC.netUpdate = true;
                RedeBossDowned.keeperSaved = true;
                if (Main.netMode != NetmodeID.SinglePlayer)
                    NetMessage.SendData(MessageID.WorldData);
                NPC.active = false;
            }
        }
        public override void FindFrame(int frameHeight)
        {
            if (NPC.ai[3] == 0)
            {
                if (++NPC.frameCounter >= 5)
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y += frameHeight;
                    if (NPC.frame.Y >= 6 * frameHeight)
                        NPC.frame.Y = 0;
                }
            }
            else if (NPC.ai[3] == 5)
            {
                if (++frameCounters > 5)
                {
                    frameCounters = 0;
                    if (++closureFrame >= 10)
                        closureFrame = 8;
                }
            }
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            if (NPC.ai[3] != 5)
                spriteBatch.Draw(texture.Value, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);
            else
            {
                int height = Keeper.closureTex.Value.Height / 10;
                int y = height * closureFrame;
                Main.spriteBatch.Draw(Keeper.closureTex.Value, NPC.Center - screenPos, new Rectangle?(new Rectangle(0, y, Keeper.closureTex.Value.Width, height)), NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, new Vector2(Keeper.closureTex.Value.Width / 2f, height / 2f), NPC.scale * 2, effects, 0f);
            }
            return false;
        }
    }
    [AutoloadBossHead]
    public class Keeper_Soulless_Echo : Keeper_Soulless
    {
        public override string Texture => "Redemption/NPCs/Bosses/Keeper/Keeper_Soulless";
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 6;
            NPCID.Sets.TrailCacheLength[NPC.type] = 5;
            NPCID.Sets.TrailingMode[NPC.type] = 1;

            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);

            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Hide = true
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
            ElementID.NPCArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            NPC.alpha = 255;
            NPC.HitSound = SoundID.NPCHit36;
            NPC.DeathSound = SoundID.NPCDeath39;
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 100; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.DungeonSpirit, Scale: 3);
                    Main.dust[dustIndex].velocity *= 4f;
                }
            }
        }
        public override void OnKill()
        {
            NPC.SetEventFlagCleared(ref RedeBossDowned.downedKeeperSoulless, -1);
        }
        public override bool CheckDead() => true;
    }
}