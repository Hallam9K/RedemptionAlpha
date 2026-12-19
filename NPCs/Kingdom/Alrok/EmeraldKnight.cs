using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs.Debuffs;
using Redemption.CrossMod;
using Redemption.Globals;
using Redemption.Helpers;
using Redemption.Items.Accessories.PostML;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Placeable.Trophies;
using Redemption.Items.Usable;
using Redemption.Items.Weapons.PostML.Melee;
using Redemption.NPCs.Bosses.PatientZero;
using Redemption.Textures;
using Redemption.Tiles.Furniture.Kingdom;
using Redemption.UI;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Kingdom.Alrok
{
    [AutoloadBossHead]
    public class EmeraldKnight : ModNPC
    {
        public static Asset<Texture2D> idleAni;
        public static Asset<Texture2D> slashAni;
        public static Asset<Texture2D> slashSlashAni;
        public static Asset<Texture2D> bounceAni;
        public static Asset<Texture2D> bounceSlashAni;
        public static Asset<Texture2D> wallSlashAni;
        public static Asset<Texture2D> speenAni;
        public override void Load()
        {
            if (Main.dedServ)
                return;
            idleAni = Request<Texture2D>(Texture + "_Idle");
            slashAni = Request<Texture2D>(Texture + "_DashSlash");
            slashSlashAni = Request<Texture2D>(Texture + "_DashSlash_Slash");
            bounceAni = Request<Texture2D>(Texture + "_Bounce");
            bounceSlashAni = Request<Texture2D>(Texture + "_Bounce_Slash");
            wallSlashAni = Request<Texture2D>(Texture + "_WallSlash");
            speenAni = Request<Texture2D>(Texture + "_Speen");
        }
        public override void Unload()
        {
            idleAni = null;
            slashAni = null;
            slashSlashAni = null;
            bounceAni = null;
            bounceSlashAni = null;
            wallSlashAni = null;
            speenAni = null;
        }

        public enum ActionState
        {
            PlayerKilled = -1,
            Start,
            Idle,
            Slash,
            WallSlash,
            SpinnySlash,
            HeadAttack,
            FakeDeath
        }

        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }

        public ref float AITimer => ref NPC.ai[1];
        public ref float TimerRand => ref NPC.ai[2];
        public ref float TimerRand2 => ref NPC.ai[3];
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 1;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new();
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);

            SpiritHelper.AddUndead(Type, true);
        }
        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 50000;
            NPC.damage = 170;
            NPC.defense = 78;
            NPC.knockBackResist = 0f;
            NPC.width = 28;
            NPC.height = 40;
            NPC.value = Item.buyPrice(0, 4, 0, 0);
            NPC.SpawnWithHigherTime(30);
            NPC.npcSlots = 10f;
            NPC.boss = true;
            NPC.lavaImmune = true;
            NPC.dontTakeDamage = true;
            NPC.netAlways = true;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.behindTiles = true;
            NPC.BossBar = GetInstance<AlrokHealthBar>();
            SpawnModBiomes = new int[1] { GetInstance<RuinedKingdomBiome>().Type };
            if (!Main.dedServ)
                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossRK");

            NPC.Redemption().EvEDamageScale = 10;

            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Earth] *= .95f;
            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Blood] *= 1.2f;
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            int nameIndex = bestiaryEntry.Info.FindIndex(e => e is NamePlateInfoElement);
            if (nameIndex != -1)
            {
                bestiaryEntry.Info[nameIndex] = new NamePlateInfoElement(this.GetLocalizationKey("ShortName"), Type);
                bestiaryEntry.Info.Insert(nameIndex + 1, new NamePlateInfoElement(this.GetLocalizationKey("Title"), Type));
                bestiaryEntry.Icon = new UnlockableNPCEntryIcon(Type, overrideNameKey: this.GetLocalizationKey("DisplayName"));
            }

            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.Alrok"))
            });
        }
        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.6f * balance);
            NPC.damage = (int)(NPC.damage * 0.6f);
        }
        public override void OnKill()
        {
            if (!RedeBossDowned.downedAlrok)
            {
                RedeWorld.Alignment += 0;
                ChaliceAlignmentUI.BroadcastDialogue(NetworkText.FromKey("Mods.Redemption.UI.Chalice.AlrokDefeat"), 300, 30, 0, Color.DarkGoldenrod);
            }
            NPC.SetEventFlagCleared(ref RedeBossDowned.downedAlrok, -1);
        }
        public override void BossLoot(ref int potionType)
        {
            potionType = ItemID.SuperHealingPotion;
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ItemType<AlrokRelic>()));
            npcLoot.Add(ItemDropRule.MasterModeDropOnAllPlayers(ItemType<HauntedChains>(), 4));

            npcLoot.Add(ItemDropRule.Common(ItemType<AlrokTrophy>(), 10));
            npcLoot.Add(ItemDropRule.NotScalingWithLuck(ItemType<AlrokHelmet>(), 7));

            npcLoot.Add(ItemDropRule.Common(ItemType<EmeraldDance>()));
            npcLoot.Add(ItemDropRule.Common(ItemType<EvergoldKey>()));
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0 && AIState is ActionState.FakeDeath && AITimer > 0)
            {
                if (Main.netMode == NetmodeID.Server)
                    return;

                for (int i = 0; i < 25; i++)
                {
                    int dustIndex2 = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Blood);
                    Main.dust[dustIndex2].velocity *= 2f;
                }
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Blood);
        }

        public bool IsOutOfPlatform() => NPC.Center.X < (SoullessArea.Offset.X + 1551) * 16 || NPC.Center.X > (SoullessArea.Offset.X + 1575) * 16;
        public static bool LeftOfArena(Entity target) => target.Center.X < (SoullessArea.Offset.X + 1563) * 16;
        public static Vector2 CenterArena() => new((SoullessArea.Offset.X + 1563) * 16, (SoullessArea.Offset.Y + 876) * 16);
        public Vector2 vector;
        public int aniType;
        private bool parried;
        public override void AI()
        {
            if (!Main.LocalPlayer.dead)
            {
                if (!Main.LocalPlayer.RedemptionPlayerBuff().foolHex && !Main.dedServ)
                {
                    // Spawn effect
                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 4;

                    SoundEngine.PlaySound(SoundID.Item69);
                    SoundEngine.PlaySound(CustomSounds.StoneAura);
                    for (int i = 0; i < 15; i++)
                    {
                        Dust.NewDust(Main.LocalPlayer.position, Main.LocalPlayer.width, Main.LocalPlayer.height, DustID.Firework_Green, Scale: .6f);
                        int d = Dust.NewDust(Main.LocalPlayer.position, Main.LocalPlayer.width, Main.LocalPlayer.height, DustID.GemEmerald, Scale: 1);
                        Main.dust[d].velocity.X = 0;
                        Main.dust[d].velocity.Y = -Main.rand.NextFloat(3, 6);
                    }
                }
                Main.LocalPlayer.AddBuff(BuffType<SwordCurseDebuff>(), 10);
            }

            Player player = Main.player[NPC.target];
            if (NPC.target < 0 || NPC.target >= 255 || player.dead || !player.active)
                NPC.TargetClosest();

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

            Rectangle SlashHitbox = new((int)(NPC.spriteDirection == -1 ? NPC.Center.X - 110 : NPC.Center.X), (int)(NPC.Center.Y - 36), 110, 70);

            switch (AIState)
            {
                case ActionState.PlayerKilled:
                    if (AIState is ActionState.FakeDeath)
                    {
                        if (Main.LocalPlayer.dead)
                            Main.BlackFadeIn = 255;
                        NPC.active = false;
                        KingdomArea.ResetUpdateCounter();
                    }
                    else
                    {
                        if (AITimer++ == 0)
                        {
                            NPC.velocity.X = 0;
                            if (NPC.velocity.Y != 0 || IsOutOfPlatform())
                                NPC.velocity = RedeHelper.GetArcVel(NPC, CenterArena(), .2f, 20);
                        }
                        if (AITimer >= 60 || BaseAI.HitTileOnSide(NPC, 3))
                        {
                            if (Main.LocalPlayer.dead)
                                Main.BlackFadeIn = 255;
                            NPC.active = false;
                            KingdomArea.ResetUpdateCounter();
                        }
                    }

                    break;
                case ActionState.Start:
                    if (NPC.type == NPCType<EmeraldKnight_Spirit>())
                    {
                        SwapAnimation(3);
                        if (BaseAI.HitTileOnSide(NPC, 3))
                        {
                            AITimer = 0;
                            TimerRand = 0;
                            SwapAnimation(1);
                            AIState = ActionState.Idle;
                            NPC.dontTakeDamage = false;
                            NPC.netUpdate = true;
                            if (Main.netMode == NetmodeID.Server && NPC.whoAmI < Main.maxNPCs)
                                NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
                        }
                        break;
                    }
                    switch (TimerRand)
                    {
                        default:
                            FablesHelper.DisplayBossIntroCard("Mods.Redemption.TitleCard.Alrok.Name", "Mods.Redemption.TitleCard.Alrok.Modifier", 120, false, Color.LightGreen, Color.LightGreen, Color.LightGreen, Color.DarkGreen, "Soul Extraction", "Yuri O");

                            RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X + 14, (int)NPC.Center.Y + 4, NPCType<EmeraldKnight_Head>(), ai3: NPC.whoAmI);
                            TimerRand = 1;
                            break;
                        case 1:
                            if (AITimer++ >= 100)
                                shake = new Vector2(Main.rand.Next(-2, 3), 0);
                            if (AITimer >= 160)
                            {
                                shake = Vector2.Zero;
                                AITimer = 0;
                                NPC.velocity.X += 1;
                                NPC.velocity.Y -= 4;
                                SwapAnimation(3);
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            NPC.frameCounter = 0;
                            if (BaseAI.HitTileOnSide(NPC, 3))
                            {
                                AITimer = 0;
                                TimerRand = 0;
                                SwapAnimation(1);
                                AIState = ActionState.Idle;
                                NPC.dontTakeDamage = false;
                                NPC.netUpdate = true;
                                if (Main.netMode == NetmodeID.Server && NPC.whoAmI < Main.maxNPCs)
                                    NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
                            }
                            break;
                    }
                    break;
                case ActionState.Idle:
                    NPC.LookAtEntity(player);
                    NPC.noTileCollide = false;
                    NPC.noGravity = false;
                    SwapAnimation(1);
                    NPC.velocity.X = 0;
                    if (Main.rand.NextBool(8) && NPC.type != NPCType<EmeraldKnight_Spirit>())
                        AIState = ActionState.HeadAttack;
                    else
                    {
                        if (player.Center.Y <= (SoullessArea.Offset.Y + 876) * 16)
                            AIState = Main.rand.NextBool(10) ? ActionState.SpinnySlash : ActionState.WallSlash;
                        else
                        {
                            AIState = Main.rand.NextBool(5) ? ActionState.SpinnySlash : ActionState.Slash;
                        }
                    }
                    AITimer = 0;
                    TimerRand = 0;
                    TimerRand2 = 0;
                    NPC.netUpdate = true;
                    break;
                case ActionState.Slash:
                    #region Slash
                    if (AITimer++ == 0)
                        SwapAnimation(2);

                    if (AITimer < 40)
                    {
                        NPC.velocity.X = 0;
                        NPC.frameCounter = 0;
                        NPC.LookAtEntity(player);
                    }
                    if (AITimer == 30)
                        SwordGlint();

                    int damage = NPC.RedemptionNPCBuff().disarmed ? (int)(NPC.damage * .75f) : NPC.damage;
                    if (AITimer == 45)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Slice5, NPC.position);
                        NPC.velocity.X += 8 * NPC.spriteDirection;
                        NPC.Shoot(NPC.Center - new Vector2(-43 * NPC.spriteDirection, 15), ProjectileType<EmeraldKnight_SlashWave_Alt>(), damage, new Vector2(20 * NPC.spriteDirection, 0), SoundID.DD2_PhantomPhoenixShot);
                    }
                    if (AITimer < 60)
                    {
                        NPC.velocity.X *= .96f;
                        Point tileBelow = new Vector2(NPC.Center.X, NPC.Bottom.Y + 1).ToTileCoordinates();
                        Tile tile = Framing.GetTileSafely(tileBelow.X + (2 * NPC.spriteDirection), tileBelow.Y);
                        if (!tile.HasUnactuatedTile)
                            NPC.velocity.X = 0;
                    }
                    if (NPC.frame.Y is 1 && aniType is 2)
                    {
                        if (NPC.frameCounter == 0)
                            parried = false;
                        ProjHelper.SwordClashHostile(SlashHitbox, NPC, ref parried);
                        NPC.RedemptionHitbox().DamageInHitbox(NPC, SlashHitbox, NPC.damage, 4.5f, parried);
                    }
                    if (AITimer == 60)
                        NPC.velocity = RedeHelper.GetArcVel(NPC, CenterArena(), .3f, 8);
                    if (AITimer >= 60)
                        SwapAnimation(3);
                    if (AITimer >= 70 && BaseAI.HitTileOnSide(NPC, 3))
                    {
                        SwapAnimation(1);
                        AIState = ActionState.Idle;
                    }
                    #endregion
                    break;
                case ActionState.WallSlash:
                    #region Wall Slash
                    switch (TimerRand2)
                    {
                        default:
                            if (AITimer++ == 0 || NPC.velocity.Length() is 0)
                            {
                                if (LeftOfArena(player))
                                    NPC.velocity = RedeHelper.GetArcVel(NPC, new Vector2((SoullessArea.Offset.X + 1547) * 16, (SoullessArea.Offset.Y + 880) * 16), .3f, Main.rand.Next(30, 36), heightabovetarget: 50);
                                else
                                    NPC.velocity = RedeHelper.GetArcVel(NPC, new Vector2((SoullessArea.Offset.X + 1579) * 16, (SoullessArea.Offset.Y + 880) * 16), .3f, Main.rand.Next(30, 36), heightabovetarget: 50);
                            }

                            SwapAnimation(3);
                            if (NPC.velocity.Y > 0)
                                NPC.frame.Y = 1;

                            if (AITimer >= 10)
                            {
                                foreach (Projectile target in Main.projectile)
                                {
                                    if (!target.active || (target.ModProjectile is not BuzzsawBig_Proj && target.ModProjectile is not BuzzsawSmall_Proj))
                                        continue;

                                    if (!MiscHelper.CheckLinearCollision(NPC.Center, NPC.Center + new Vector2(0, NPC.velocity.Y) * 10, target.Hitbox, out Vector2 intersect))
                                        continue;

                                    SoundEngine.PlaySound(SoundID.Item37 with { Pitch = -1f }, NPC.position);
                                    NPC.velocity.Y = -Main.rand.NextFloat(9, 11);
                                    NPC.Shoot(intersect, ProjectileType<EmeraldDance_SlashImpact>(), 0, Vector2.Zero, (NPC.Center - target.Center).ToRotation() - MathHelper.PiOver2);

                                    NPC.frame.Y = 2;
                                    AITimer = 0;
                                    TimerRand2 = 1;
                                    NPC.netUpdate = true;
                                }
                                if (BaseAI.HitTileOnSide(NPC, 3))
                                {
                                    NPC.velocity.Y = -Main.rand.NextFloat(9, 11);
                                    AITimer = 0;
                                    TimerRand = 1;
                                    TimerRand2 = 1;
                                    NPC.netUpdate = true;
                                }
                            }
                            break;
                        case 1:
                            if (TimerRand == 1 || AITimer++ >= 32)
                                SwapAnimation(3);

                            if (NPC.velocity.Y > 0 && (BaseAI.HitTileOnSide(NPC, 0, false) || BaseAI.HitTileOnSide(NPC, 1, false)))
                            {
                                NPC.spriteDirection = LeftOfArena(NPC) ? 1 : -1;
                                SwapAnimation(4);
                            }

                            NPC.velocity.X = LeftOfArena(NPC) ? -4 : 4;

                            if ((NPC.velocity.Y > 0 && NPC.Center.Y > player.Center.Y - 20 && (BaseAI.HitTileOnSide(NPC, 0, false) || BaseAI.HitTileOnSide(NPC, 1, false))) || NPC.Center.Y > (SoullessArea.Offset.Y + 880) * 16)
                            {
                                NPC.spriteDirection = LeftOfArena(NPC) ? 1 : -1;
                                SwapAnimation(4);
                                NPC.velocity *= 0;
                                AITimer = 0;
                                TimerRand = 0;
                                TimerRand2 = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            if (AITimer < 50)
                            {
                                NPC.velocity *= 0;
                                NPC.position = NPC.oldPosition;
                            }
                            if (AITimer++ < 30)
                                NPC.frameCounter = 0;

                            if (AITimer == 20)
                                SwordGlint();

                            damage = NPC.RedemptionNPCBuff().disarmed ? (int)(NPC.damage * .75f) : NPC.damage;
                            if (AITimer == 35)
                            {
                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.Slice5, NPC.position);
                                NPC.Shoot(NPC.Center - new Vector2(-21 * NPC.spriteDirection, 4), ProjectileType<EmeraldKnight_SlashWave_Alt>(), damage, new Vector2(40 * NPC.spriteDirection, 0), SoundID.DD2_PhantomPhoenixShot);
                            }
                            if (NPC.frame.Y is 1 && aniType is 4)
                            {
                                if (NPC.frameCounter == 0)
                                    parried = false;
                                ProjHelper.SwordClashHostile(SlashHitbox, NPC, ref parried);
                                NPC.RedemptionHitbox().DamageInHitbox(NPC, SlashHitbox, NPC.damage, 4.5f, parried);
                            }
                            if (AITimer == 50)
                                NPC.velocity = RedeHelper.GetArcVel(NPC, CenterArena(), .3f, 8, maxXvel: 7);
                            if (AITimer >= 50)
                                SwapAnimation(3);
                            if (AITimer >= 60 && BaseAI.HitTileOnSide(NPC, 3))
                            {
                                SwapAnimation(1);
                                AIState = ActionState.Idle;
                            }
                            break;
                    }
                    #endregion
                    break;
                case ActionState.SpinnySlash:
                    #region Spinny Slash
                    switch (TimerRand2)
                    {
                        default:
                            if (AITimer++ == 0 || NPC.velocity.Length() is 0)
                            {
                                NPC.velocity = RedeHelper.GetArcVel(NPC, CenterArena(), .3f, 8, maxXvel: 6);
                            }
                            NPC.velocity.X += LeftOfArena(NPC) ? .1f : -.1f;
                            if (NPC.DistanceSQ(CenterArena()) < 100 * 100)
                                NPC.velocity.X *= .96f;

                            SwapAnimation(3);

                            if (AITimer >= 5 && BaseAI.HitTileOnSide(NPC, 3))
                            {
                                AITimer = 0;
                                TimerRand2 = 1;
                            }
                            break;
                        case 1:
                            if (AITimer++ == 0)
                            {
                                SwapAnimation(2);
                                SoundEngine.PlaySound(CustomSounds.NebSound2 with { Pitch = -.5f }, NPC.position);
                                NPC.Shoot(CenterArena() + new Vector2(0, 16), ProjectileType<SpinSlashWarning>(), 0, Vector2.Zero);
                            }
                            if (AITimer < 280)
                                NPC.velocity.X = 0;
                            if (AITimer < 120)
                            {
                                NPC.frameCounter = 0;
                                NPC.LookAtEntity(player);
                            }
                            if (AITimer == 125)
                                SwapAnimation(5);

                            damage = NPC.RedemptionNPCBuff().disarmed ? (int)(NPC.damage * .75f) : NPC.damage;
                            if (AITimer >= 125)
                            {
                                TimerRand += .1f;
                                NPC.position.X += (float)Math.Sin(TimerRand) * 2;
                                if (NPC.type == NPCType<EmeraldKnight_Spirit>() && AITimer < 240)
                                    NPC.velocity.Y = -1f;

                                if (AITimer % 3 == 0 && AITimer < 240)
                                {
                                    float dir = (float)Math.Sin(TimerRand) * 40;

                                    NPC.Shoot(NPC.Center - new Vector2(0, 15), ProjectileType<EmeraldKnight_SlashWave>(), damage, new Vector2(dir, 0), SoundID.DD2_PhantomPhoenixShot, 1, Math.Abs(dir));
                                    NPC.Shoot(NPC.Center - new Vector2(0, 15), ProjectileType<EmeraldKnight_SlashWave>(), damage, new Vector2(-dir, 0), SoundID.DD2_PhantomPhoenixShot, 2, Math.Abs(dir));
                                }
                            }
                            if (aniType is 5)
                            {
                                if (NPC.frameCounter == 0)
                                    parried = false;
                                ProjHelper.SwordClashHostile(SlashHitbox, NPC, ref parried);
                                NPC.RedemptionHitbox().DamageInHitbox(NPC, SlashHitbox, NPC.damage, 4.5f, parried);
                            }
                            if (AITimer == 240)
                                NPC.velocity = RedeHelper.GetArcVel(NPC, CenterArena(), .3f, 8);
                            if (AITimer >= 240)
                                SwapAnimation(3);
                            if (AITimer >= 250 && BaseAI.HitTileOnSide(NPC, 3))
                            {
                                SwapAnimation(1);
                                AIState = ActionState.Idle;
                            }
                            break;
                    }
                    #endregion
                    break;
                case ActionState.HeadAttack:
                    #region Head Attack
                    switch (TimerRand2)
                    {
                        default:
                            if (AITimer++ == 0 || NPC.velocity.Length() is 0)
                            {
                                TimerRand = Main.rand.Next(5, 8);
                                NPC.frame.Y = 0;
                                if (LeftOfArena(player))
                                    NPC.velocity = RedeHelper.GetArcVel(NPC, new Vector2((SoullessArea.Offset.X + 1547) * 16, (SoullessArea.Offset.Y + 880) * 16), .3f, Main.rand.Next(30, 36), heightabovetarget: 50);
                                else
                                    NPC.velocity = RedeHelper.GetArcVel(NPC, new Vector2((SoullessArea.Offset.X + 1579) * 16, (SoullessArea.Offset.Y + 880) * 16), .3f, Main.rand.Next(30, 36), heightabovetarget: 50);
                                NPC.netUpdate = true;
                            }

                            if (NPC.frame.Y <= 1)
                            {
                                NPC.LookAtEntity(player);
                                SwapAnimation(3);
                            }
                            if (NPC.velocity.Y > 0 && NPC.frame.Y <= 1)
                                NPC.frame.Y = 1;

                            if (AITimer >= 10)
                            {
                                foreach (Projectile target in Main.projectile)
                                {
                                    if (!target.active || (target.ModProjectile is not BuzzsawBig_Proj && target.ModProjectile is not BuzzsawSmall_Proj))
                                        continue;

                                    if (!MiscHelper.CheckLinearCollision(NPC.Center, NPC.Center + new Vector2(0, NPC.velocity.Y) * 8, target.Hitbox, out Vector2 intersect))
                                        continue;

                                    SoundEngine.PlaySound(SoundID.Item37 with { Pitch = -1f }, NPC.position);
                                    NPC.velocity.Y = -Main.rand.NextFloat(7, 10);
                                    NPC.velocity.X = LeftOfArena(NPC) ? -1 : 1;
                                    NPC.Shoot(intersect, ProjectileType<EmeraldDance_SlashImpact>(), 0, Vector2.Zero, (NPC.Center - target.Center).ToRotation() - MathHelper.PiOver2);

                                    TimerRand--;
                                    NPC.frame.Y = 2;
                                    AITimer = 5;
                                    if (TimerRand <= 0)
                                    {
                                        AITimer = 0;
                                        TimerRand = 0;
                                        TimerRand2 = 1;
                                    }
                                    NPC.netUpdate = true;
                                }
                                if (BaseAI.HitTileOnSide(NPC, 3))
                                {
                                    AITimer = 0;
                                    NPC.netUpdate = true;
                                }
                            }
                            break;
                        case 1:
                            if (AITimer++ == 0)
                                NPC.velocity = RedeHelper.GetArcVel(NPC, CenterArena(), .3f, 8, maxXvel: 7);
                            if (AITimer >= 0 && NPC.frame.Y < 1)
                                SwapAnimation(3);
                            if (AITimer >= 10 && BaseAI.HitTileOnSide(NPC, 3))
                            {
                                SwapAnimation(1);
                                AIState = ActionState.Idle;
                            }
                            break;
                    }
                    #endregion
                    break;
                case ActionState.FakeDeath:
                    NPC.frameCounter = 0;
                    if (NPC.DistanceSQ(CenterArena()) < 100 * 100)
                        NPC.velocity.X *= .8f;

                    if (!NPC.AnyNPCs(NPCType<EmeraldKnight_Head>()))
                    {
                        NPC.dontTakeDamage = false;
                        NPC.immortal = false;
                        if (Main.netMode != NetmodeID.MultiplayerClient)
                            NPC.StrikeInstantKill();

                        KingdomArea.ResetUpdateCounter();
                        break;
                    }
                    if (BaseAI.HitTileOnSide(NPC, 3))
                    {
                        NPC.velocity.X = 0;
                        SwapAnimation(0);
                        if (AITimer-- <= 0)
                        {
                            NPC.life += NPC.lifeMax / 240;
                            if (NPC.life > NPC.lifeMax)
                                NPC.life = NPC.lifeMax;
                            if (NPC.life >= NPC.lifeMax)
                            {
                                AITimer = 100;
                                TimerRand = 1;
                                AIState = ActionState.Start;
                                NPC.netUpdate = true;
                            }
                        }
                    }
                    else if (NPC.Center.Y > (SoullessArea.Offset.Y + 878) * 16 && IsOutOfPlatform())
                        NPC.velocity = RedeHelper.GetArcVel(NPC, CenterArena(), .2f, 20);
                    break;
            }
            bool parryActive = false;
            if ((aniType is 2 or 4 && NPC.frame.Y is 1) || aniType is 5)
                parryActive = true;

            NPC.Redemption().CreateParryWindow(SlashHitbox, ref parryActive);

            glintOpacity -= .1f;
            glintOpacity = MathHelper.Clamp(glintOpacity, 0, 1);
        }
        void SwordGlint()
        {
            SoundEngine.PlaySound(SoundID.Item4 with { Pitch = .5f }, NPC.position);
            glintOpacity = 1;
        }

        public override bool CheckDead()
        {
            if (AIState is ActionState.FakeDeath)
            {
                if (!NPC.AnyNPCs(NPCType<EmeraldKnight_Head>()))
                    return true;
                NPC.life = 1;
                return false;
            }
            else
            {
                NPC.velocity.X = 0;
                if (NPC.velocity.Y != 0 || IsOutOfPlatform())
                    NPC.velocity = RedeHelper.GetArcVel(NPC, CenterArena(), .2f, 20);
                NPC.dontTakeDamage = true;
                NPC.life = 1;
                AITimer = 0;
                TimerRand = 0;
                TimerRand2 = 0;
                AIState = ActionState.FakeDeath;

                if (Main.netMode == NetmodeID.Server && NPC.whoAmI < Main.maxNPCs)
                    NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
                return false;
            }
        }
        public override void FindFrame(int frameHeight)
        {
            if (NPC.IsABestiaryIconDummy)
            {
                aniType = 1;
                if (++NPC.frameCounter >= 8)
                {
                    NPC.frameCounter = 0;
                    if (++NPC.frame.Y >= 4)
                        NPC.frame.Y = 0;
                }
                return;
            }
            headFrame = 2;
            switch (aniType)
            {
                case 0: // Kneel
                    NPC.rotation = 0;
                    NPC.frameCounter = 0;
                    NPC.frame.Y = 0;
                    break;
                case 1: // Idle
                    NPC.rotation = 0;
                    if (++NPC.frameCounter >= 8)
                    {
                        NPC.frameCounter = 0;
                        if (++NPC.frame.Y >= 4)
                            NPC.frame.Y = 0;
                    }
                    break;
                case 2: // Slash
                    NPC.rotation = 0;
                    if (++NPC.frameCounter >= 5)
                    {
                        NPC.frameCounter = 0;
                        if (++NPC.frame.Y >= 4)
                            NPC.frame.Y = 0;
                    }
                    break;
                case 3: // Bounce
                    NPC.rotation = NPC.velocity.X * 0.05f;
                    if (++NPC.frameCounter >= 8)
                    {
                        NPC.frameCounter = 0;
                        if (++NPC.frame.Y >= 6)
                            NPC.frame.Y = 0;
                    }
                    break;
                case 4: // Wall Slash
                    NPC.rotation = 0;
                    if (++NPC.frameCounter >= 5)
                    {
                        NPC.frameCounter = 0;
                        if (++NPC.frame.Y >= 4)
                            NPC.frame.Y = 0;
                    }
                    break;
                case 5: // Speen
                    headFrame = 1;
                    NPC.rotation = 0;
                    if (++NPC.frameCounter >= 4)
                    {
                        NPC.frameCounter = 0;
                        if (++NPC.frame.Y >= 2)
                            NPC.frame.Y = 0;
                    }
                    break;
            }
            if (NPC.type == NPCType<EmeraldKnight_Spirit>())
                HeadOffset = SetHeadOffset(NPC, aniType);
        }
        private void SwapAnimation(int type = 0)
        {
            NPC.frameCounter = 0;
            NPC.frame.Y = 0;
            aniType = type;
        }
        private Vector2 shake;
        public override Color? GetAlpha(Color drawColor)
        {
            return (NPC.type == NPCType<EmeraldKnight_Spirit>() ? Color.White * .9f : drawColor) * NPC.Opacity;
        }

        float glintOpacity;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = TextureAssets.Npc[Type].Value;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 drawCenter = NPC.Center - new Vector2(0, 2);

            if (NPC.type == NPCType<EmeraldKnight_Spirit>())
            {
                int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.WispDye);
                spriteBatch.End();
                spriteBatch.BeginAdditive(true);
                GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);
            }

            switch (aniType)
            {
                default:
                    spriteBatch.Draw(texture, drawCenter + new Vector2(9, 9) + shake - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, SpriteEffects.FlipHorizontally, 0f);
                    break;
                case 1:
                    int height = idleAni.Value.Height / 4;
                    int y = height * NPC.frame.Y;
                    spriteBatch.Draw(idleAni.Value, drawCenter - screenPos, new Rectangle?(new Rectangle(0, y, idleAni.Value.Width, height)), NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, new Vector2(idleAni.Value.Width / 2f, height / 2f), NPC.scale, effects, 0f);
                    break;
                case 2:
                    height = slashAni.Value.Height / 4;
                    y = height * NPC.frame.Y;
                    spriteBatch.Draw(slashAni.Value, drawCenter - new Vector2(0, 12) - screenPos, new Rectangle?(new Rectangle(0, y, slashAni.Value.Width, height)), NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, new Vector2(slashAni.Value.Width / 2f, height / 2f), NPC.scale, effects, 0f);
                    if (NPC.frame.Y is 1 or 2)
                    {
                        height = slashSlashAni.Value.Height / 2;
                        y = height * (NPC.frame.Y - 1);
                        spriteBatch.Draw(slashSlashAni.Value, drawCenter + new Vector2(57 * NPC.spriteDirection, -12) - screenPos, new Rectangle?(new Rectangle(0, y, slashSlashAni.Value.Width, height)), NPC.GetAlpha(Color.White), NPC.rotation, new Vector2(slashSlashAni.Value.Width / 2f, height / 2f), NPC.scale, effects, 0f);
                    }
                    break;
                case 3:
                    height = bounceAni.Value.Height / 6;
                    y = height * NPC.frame.Y;
                    spriteBatch.Draw(bounceAni.Value, drawCenter - screenPos, new Rectangle?(new Rectangle(0, y, bounceAni.Value.Width, height)), NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, new Vector2(bounceAni.Value.Width / 2f, height / 2f), NPC.scale, effects, 0f);
                    if (NPC.frame.Y is 2 or 3)
                    {
                        height = bounceSlashAni.Value.Height / 2;
                        y = height * (NPC.frame.Y - 2);
                        spriteBatch.Draw(bounceSlashAni.Value, drawCenter + new Vector2(2 * NPC.spriteDirection, 22) - screenPos, new Rectangle?(new Rectangle(0, y, bounceSlashAni.Value.Width, height)), NPC.GetAlpha(Color.White), NPC.rotation, new Vector2(bounceSlashAni.Value.Width / 2f, height / 2f), NPC.scale, effects, 0f);
                    }
                    break;
                case 4:
                    height = wallSlashAni.Value.Height / 4;
                    y = height * NPC.frame.Y;
                    spriteBatch.Draw(wallSlashAni.Value, drawCenter - screenPos, new Rectangle?(new Rectangle(0, y, wallSlashAni.Value.Width, height)), NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, new Vector2(wallSlashAni.Value.Width / 2f, height / 2f), NPC.scale, effects, 0f);
                    break;
                case 5:
                    height = speenAni.Value.Height / 2;
                    y = height * NPC.frame.Y;
                    spriteBatch.Draw(speenAni.Value, drawCenter + new Vector2(0, 4) - screenPos, new Rectangle?(new Rectangle(0, y, speenAni.Value.Width, height)), NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, new Vector2(speenAni.Value.Width / 2f, height / 2f), NPC.scale, effects, 0f);
                    break;
            }

            if (glintOpacity > 0)
            {
                int yOffset = aniType == 2 ? -2 : 10;
                Main.EntitySpriteDraw(CommonTextures.WhiteFlare.Value, drawCenter + new Vector2(-35 * NPC.spriteDirection, yOffset) - screenPos, null, NPC.GetAlpha(Color.LightGreen with { A = 0 }) * glintOpacity, 0, CommonTextures.WhiteFlare.Size() / 2, NPC.scale * .8f, 0, 0);
                Main.EntitySpriteDraw(CommonTextures.WhiteFlare.Value, drawCenter + new Vector2(-35 * NPC.spriteDirection, yOffset) - screenPos, null, NPC.GetAlpha(Color.White with { A = 0 }) * glintOpacity, 0, CommonTextures.WhiteFlare.Size() / 2, NPC.scale * .5f, 0, 0);
            }

            if (NPC.type == NPCType<EmeraldKnight_Spirit>())
            {
                spriteBatch.End();
                spriteBatch.BeginDefault();
            }
            return false;
        }
        private byte headFrame;
        private Vector2 HeadOffset;
        public static Vector2 SetHeadOffset(NPC npc, int aniType)
        {
            return aniType switch
            {
                0 => npc.frame.Y switch
                {
                    _ => new Vector2(npc.spriteDirection == -1 ? -5 : -20, 3),
                },
                3 => npc.frame.Y switch
                {
                    1 => new Vector2(npc.spriteDirection == -1 ? -13 : 3, 28),
                    2 => new Vector2(npc.spriteDirection == -1 ? -13 : 3, 26),
                    3 => new Vector2(npc.spriteDirection == -1 ? -13 : 3, 28),
                    4 => new Vector2(npc.spriteDirection == -1 ? -13 : 3, 28),
                    5 => new Vector2(npc.spriteDirection == -1 ? -13 : 3, 28),
                    _ => new Vector2(npc.spriteDirection == -1 ? -13 : 3, 28),
                },
                4 => npc.frame.Y switch
                {
                    1 => new Vector2(npc.spriteDirection == -1 ? 5 : -13, 13),
                    _ => new Vector2(npc.spriteDirection == -1 ? 3 : -11, 13),
                },
                5 => Vector2.Zero,
                1 => npc.frame.Y switch
                {
                    2 or 3 => new Vector2(npc.spriteDirection == -1 ? -4 : -6, 21),
                    _ => new Vector2(npc.spriteDirection == -1 ? -4 : -6, 23),
                },
                _ => npc.frame.Y switch
                {
                    1 => new Vector2(npc.spriteDirection == -1 ? 7 : -17, 24),
                    2 => new Vector2(npc.spriteDirection == -1 ? 5 : -13, 24),
                    _ => new Vector2(npc.spriteDirection == -1 ? 3 : -9, 24),
                },
            };
        }
        public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (NPC.type != NPCType<EmeraldKnight_Spirit>())
                return;
            int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.WispDye);
            spriteBatch.End();
            spriteBatch.BeginAdditive(true);
            GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);

            Texture2D head = Request<Texture2D>(Texture + "_Head").Value;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 drawCenter = NPC.Center - new Vector2(0, 2);
            Vector2 origin = NPC.frame.Size() / 2;
            float rot = 0;
            if (headFrame is 1)
            {
                effects = 0;
                drawCenter.Y += 0;
                drawCenter.X -= 23;
                origin = head.Size() / 2;
                rot = MathHelper.PiOver4;
            }

            int height = head.Height / 3;
            int y = height * headFrame;
            spriteBatch.Draw(head, drawCenter - screenPos, new Rectangle?(new Rectangle(0, y, head.Width, height)), NPC.ColorTintedAndOpacity(drawColor), NPC.rotation + rot, origin + HeadOffset, NPC.scale, effects, 0f);

            spriteBatch.End();
            spriteBatch.BeginDefault();
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CanHitNPC(NPC target) => false;
    }
}
