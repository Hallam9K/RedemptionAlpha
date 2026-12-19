using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Items.Accessories.PostML;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Materials.PreHM;
using Redemption.Items.Placeable.Banners;
using Redemption.Items.Usable;
using Redemption.Items.Usable.Potions;
using Redemption.NPCs.Friendly;
using Redemption.NPCs.PreHM;
using System;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace Redemption.NPCs.Kingdom
{
    public class BloodSkeleton : SkeletonBase
    {
        public enum ActionState
        {
            GauntletStart = -2,
            Idle,
            Wander,
            Alert
        }
        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }

        public ref float TimerRand2 => ref NPC.localAI[0];

        public override void SetSafeStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 11;
            NPCID.Sets.TrailCacheLength[NPC.type] = 5;
            NPCID.Sets.TrailingMode[NPC.type] = 1;
            NPCID.Sets.UsesNewTargetting[Type] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new();
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
            ElementID.NPCBlood[Type] = true;
        }
        public override void SetDefaults()
        {
            NPC.width = 30;
            NPC.height = 48;
            NPC.damage = 80;
            NPC.friendly = false;
            NPC.defense = 90;
            NPC.lifeMax = 5600;
            NPC.HitSound = SoundID.DD2_SkeletonHurt;
            NPC.DeathSound = SoundID.DD2_SkeletonDeath;
            NPC.value = 2000;
            NPC.knockBackResist = 0.3f;
            NPC.aiStyle = -1;
            NPC.lavaImmune = true;
            SpawnModBiomes = new int[1] { GetInstance<RuinedKingdomBiome>().Type };
            NPC.Redemption().visionRange = 600;
            NPC.Redemption().EvEDamageScale = 10;

            Banner = NPC.type;
            BannerItem = ItemType<BloodSkeletonBanner>();
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                if (Main.netMode == NetmodeID.Server)
                    return;

                for (int i = 0; i < 10; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<SlateDust>(), NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);
                for (int i = 0; i < 6; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.LifeDrain, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);

                for (int i = 0; i < 4; i++)
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/BloodSkeletonGore2").Type, 1);

                Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/BloodSkeletonGore1").Type, 1);
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<SlateDust>(), NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);

            if (AIState is ActionState.Idle or ActionState.Wander)
            {
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.SkeletonNotice with { Pitch = -.1f }, NPC.position);
                AITimer = 0;
                AIState = ActionState.Alert;
            }
        }

        private int variant;
        private int runCooldown;
        public override void OnSpawn(IEntitySource source)
        {
            variant = Main.rand.Next(3);

            ChoosePersonality();
            SetStats();

            TimerRand = Main.rand.Next(80, 280);
        }
        public override void AI()
        {
            SetPlayerTarget();
            Player player = GetPlayerTarget();
            Entity attacker = Attacker();

            NPC.LookByVelocity();

            Lighting.AddLight(NPC.Center, .6f * NPC.Opacity, .1f * NPC.Opacity, .1f * NPC.Opacity);
            if (Main.rand.NextBool(1500) && !Main.dedServ)
            {
                switch (Main.rand.Next(2))
                {
                    default:
                        SoundEngine.PlaySound(CustomSounds.SkeletonAmbient with { Pitch = -.1f }, NPC.position);
                        break;
                    case 1:
                        SoundEngine.PlaySound(SoundID.Zombie3 with { Pitch = -.2f }, NPC.position);
                        break;
                }
            }
            switch (AIState)
            {
                case ActionState.GauntletStart:
                    NPC.dontTakeDamage = true;
                    switch (TimerRand)
                    {
                        default:
                            NPC.scale = 1.5f;
                            NPC.noGravity = true;
                            NPC.noTileCollide = true;

                            NPC.velocity = new Vector2(player.Center.X < NPC.Center.X ? -Main.rand.Next(2, 5) : Main.rand.Next(2, 5), -Main.rand.Next(12, 19));
                            TimerRand = 1;
                            NPC.netUpdate = true;
                            break;
                        case 1:
                            if (player.Center.Y > NPC.Center.Y || NPC.Center.Y < KingdomArea.gauntletZones[(int)TimerRand2 - 1].Bottom - 300)
                            {
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 2:
                            if (!Collision.SolidCollision(NPC.position, NPC.width, NPC.height))
                            {
                                NPC.noGravity = false;
                                NPC.noTileCollide = false;
                                TimerRand = 3;
                                NPC.netUpdate = true;
                            }
                            break;
                        case 3:
                            NPC.dontTakeDamage = false;

                            NPC.scale -= 0.01f;
                            NPC.scale = MathHelper.Max(NPC.scale, 1);
                            if (AITimer++ > 0 && BaseAI.HitTileOnSide(NPC, 3))
                            {
                                NPC.target = player.whoAmI;
                                moveTo = NPC.FindGround(20);
                                TimerRand = 0;
                                AITimer = 0;
                                AIState = ActionState.Alert;
                                NPC.netUpdate = true;
                                NPC.scale = 1;
                                NPC.netUpdate = true;
                            }
                            break;
                    }
                    break;
                case ActionState.Idle:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X = 0;
                    AITimer++;
                    if (AITimer >= TimerRand)
                    {
                        moveTo = NPC.FindGround(20);
                        AITimer = 0;
                        TimerRand = Main.rand.Next(120, 260);
                        AIState = ActionState.Wander;
                        NPC.netUpdate = true;
                    }

                    SightCheck();
                    break;

                case ActionState.Wander:
                    SightCheck();

                    AITimer++;
                    if (AITimer >= TimerRand || NPC.Center.X + 20 > moveTo.X * 16 && NPC.Center.X - 20 < moveTo.X * 16)
                    {
                        AITimer = 0;
                        TimerRand = Main.rand.Next(80, 280);
                        AIState = ActionState.Idle;
                        NPC.netUpdate = true;
                    }
                    BaseAI.AttemptOpenDoor(NPC, ref doorVars[0], ref doorVars[1], ref doorVars[2], 80, 2, interactDoorStyle: 2);

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, (moveTo.Y - 32) * 16);
                    NPCHelper.HorizontallyMove(NPC, moveTo * 16, 0.4f, 1 * GetMoveSpeed(), 18, 12, NPC.Center.Y > moveTo.Y * 16);
                    break;

                case ActionState.Alert:
                    if (NPC.ThreatenedCheck(ref runCooldown, 180))
                    {
                        runCooldown = 0;
                        AIState = ActionState.Wander;
                        break;
                    }

                    BaseAI.AttemptOpenDoor(NPC, ref doorVars[0], ref doorVars[1], ref doorVars[2], 80, 2, interactDoorStyle: 2);

                    if (!NPC.Sight(attacker, NPC.GetVisionRange(), HasEyes, HasEyes, false, blind: !HasEyes))
                        runCooldown++;
                    else if (runCooldown > 0)
                        runCooldown--;

                    NPC.DamageAttackers(0, 4);

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, attacker.Center.Y);
                    NPCHelper.HorizontallyMove(NPC, (attacker is NPC amalgam && amalgam.type == NPCType<BloodAmalgam>()) ? NPCHelper.RunAwayVector(NPC, attacker) : attacker.Center, 0.2f, 4f * GetMoveSpeed(), 18, 12, NPC.Center.Y > attacker.Center.Y, attacker);
                    break;
            }
        }

        public override bool? CanFallThroughPlatforms() => NPC.Redemption().fallDownPlatform;
        public override void FindFrame(int frameHeight)
        {
            if (Main.netMode != NetmodeID.Server)
                NPC.frame.Width = TextureAssets.Npc[NPC.type].Width() / 3;
            NPC.frame.X = NPC.frame.Width * variant;

            if (NPC.collideY || NPC.velocity.Y == 0)
            {
                NPC.rotation = 0;
                if (NPC.velocity.X == 0)
                {
                    if (++NPC.frameCounter >= 10)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 3 * frameHeight)
                            NPC.frame.Y = 0 * frameHeight;
                    }
                }
                else
                {
                    if (NPC.frame.Y < 5 * frameHeight)
                        NPC.frame.Y = 5 * frameHeight;

                    NPC.frameCounter += NPC.velocity.X * 0.5f;
                    if (NPC.frameCounter is >= 3 or <= -3)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 10 * frameHeight)
                            NPC.frame.Y = 5 * frameHeight;
                    }
                }
            }
            else
            {
                NPC.rotation = NPC.velocity.X * 0.05f;
                NPC.frame.Y = 4 * frameHeight;
            }
        }

        public int GetNearestNPC(int[] WhitelistNPC = default)
        {
            WhitelistNPC ??= new int[] { NPCID.Guide };

            float nearestNPCDist = -1;
            int nearestNPC = -1;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC target = Main.npc[i];
                if (!target.active || target.whoAmI == NPC.whoAmI || target.dontTakeDamage || target.type == NPCID.OldMan || target.type == NPCID.TargetDummy)
                    continue;

                if (!WhitelistNPC.Contains(target.type) && (target.lifeMax <= 5 || (!target.friendly && !NPCID.Sets.TakesDamageFromHostilesWithoutBeingFriendly[target.type])))
                    continue;

                if (nearestNPCDist != -1 && !(target.Distance(NPC.Center) < nearestNPCDist))
                    continue;

                nearestNPCDist = target.Distance(NPC.Center);
                nearestNPC = target.whoAmI;
            }

            return nearestNPC;
        }
        public void SightCheck()
        {
            int gotPlayer = NPC.FindClosestPlayer();
            int gotNPC = GetNearestNPC(!HasEyes ? (Personality == PersonalityState.Aggressive ? NPCLists.HasLostSoul.ToArray() :
                new int[] { NPCType<LostSoulNPC>() }) : default);
            if (gotPlayer >= 0 && NPC.Sight(Main.player[gotPlayer], NPC.GetVisionRange(Main.player[gotPlayer]), HasEyes, HasEyes, false, blind: !HasEyes))
            {
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.SkeletonNotice with { Pitch = -.1f }, NPC.position);
                NPC.target = gotPlayer;
                moveTo = NPC.FindGround(20);
                AITimer = 0;
                AIState = ActionState.Alert;
                NPC.netUpdate = true;
            }
            if (!HasEyes && Personality == PersonalityState.Aggressive && Main.rand.NextBool(1200))
            {
                if (gotNPC != -1 && NPC.Sight(Main.npc[gotNPC], NPC.GetVisionRange(), false, false, blind: !HasEyes))
                {
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.SkeletonNotice with { Pitch = -.1f }, NPC.position);
                    NPC.target = Main.npc[gotNPC].WhoAmIToTargettingIndex;
                    moveTo = NPC.FindGround(20);
                    AITimer = 0;
                    AIState = ActionState.Alert;
                    NPC.netUpdate = true;
                }
                return;
            }
            gotNPC = GetNearestNPC(!HasEyes ? new[] { NPCType<LostSoulNPC>() } : default);
            if (gotNPC != -1 && NPC.Sight(Main.npc[gotNPC], NPC.GetVisionRange(), HasEyes, HasEyes, false, blind: !HasEyes))
            {
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.SkeletonNotice with { Pitch = -.1f }, NPC.position);
                NPC.target = Main.npc[gotNPC].WhoAmIToTargettingIndex;
                moveTo = NPC.FindGround(20);
                AITimer = 0;
                AIState = ActionState.Alert;
                NPC.netUpdate = true;
            }
        }
        public void ChoosePersonality()
        {
            WeightedRandom<PersonalityState> choice = new(Main.rand);
            choice.Add(PersonalityState.Normal, 1);
            choice.Add(PersonalityState.Aggressive, 2);

            Personality = choice;
            if (Main.rand.NextBool(2))
                HasEyes = true;
            NPC.netUpdate = true;
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            if (Main.rand.NextBool(4))
                target.AddBuff(BuffType<BoilingBloodDebuff>(), 300);
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D glow = Request<Texture2D>(Texture + "_Glow").Value;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 pos = NPC.Center;

            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, pos - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);

            if (HasEyes)
            {
                spriteBatch.Draw(glow, pos - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
                spriteBatch.End();
                spriteBatch.BeginAdditive();

                for (int i = 0; i < NPCID.Sets.TrailCacheLength[Type]; i++)
                {
                    Vector2 oldPos = NPC.oldPos[i];
                    spriteBatch.Draw(glow, oldPos + NPC.Size / 2f - screenPos + new Vector2(0, NPC.gfxOffY), NPC.frame, NPC.GetAlpha(RedeColor.VlitchGlowColour) * 0.8f, NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);
                }

                spriteBatch.End();
                spriteBatch.BeginDefault();
            }
            return false;
        }
        public override bool CanHitNPC(NPC target) => AIState == ActionState.Alert;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => AIState == ActionState.Alert;
        public override void OnKill()
        {
            if (HasEyes)
            {
                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<LostSoulNPC>(), Main.rand.NextFloat(.6f, 1.2f));
            }
            else if (Main.rand.NextBool(3))
                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<LostSoulNPC>(), Main.rand.NextFloat(.4f, 1f));
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ItemType<ScorchingCoal>(), 8, 1, 4));
            npcLoot.Add(ItemDropRule.Food(ItemType<ScarletRib>(), 50));
            npcLoot.Add(ItemDropRule.Food(ItemType<EvergoldKey>(), 100));
            npcLoot.Add(ItemDropRule.Common(ItemID.Hook, 125));
            npcLoot.Add(ItemDropRule.Food(ItemType<WineBottle>(), 150));
            npcLoot.Add(ItemDropRule.ByCondition(new LostSoulCondition(), ItemType<LostSoul>(), 3));
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.BloodSkeleton"))
            });
        }
    }
}