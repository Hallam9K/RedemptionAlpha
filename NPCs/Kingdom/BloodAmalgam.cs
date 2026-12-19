using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs.Debuffs;
using Redemption.CrossMod;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Placeable.Banners;
using Redemption.Items.Usable;
using Redemption.Items.Usable.Potions;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Kingdom
{
    public class BloodAmalgam : ModRedeNPC
    {
        public enum ActionState
        {
            Sleeping,
            Awaking,
            Idle,
            Wander,
            Alert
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
            Main.npcFrameCount[NPC.type] = 15;
            NPCID.Sets.TrailCacheLength[NPC.type] = 5;
            NPCID.Sets.TrailingMode[NPC.type] = 1;
            NPCID.Sets.UsesNewTargetting[Type] = true;

            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Inorganic);

            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Velocity = 2f,
                Position = new Vector2(0f, -12f),
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
            ElementID.NPCBlood[Type] = true;

            SpiritHelper.AddUndead(Type);
        }
        public override void SetDefaults()
        {
            NPC.width = 80;
            NPC.height = 48;
            NPC.friendly = false;
            NPC.damage = 100;
            NPC.defense = 120;
            NPC.lifeMax = 22000;
            NPC.HitSound = SoundID.DD2_SkeletonHurt;
            NPC.DeathSound = SoundID.DD2_SkeletonDeath;
            NPC.aiStyle = -1;
            NPC.value = 9500;
            NPC.knockBackResist = 0f;
            NPC.lavaImmune = true;
            SpawnModBiomes = new int[1] { GetInstance<RuinedKingdomBiome>().Type };
            NPC.Redemption().visionRange = 700;
            NPC.Redemption().EvEDamageScale = 18;
            Banner = NPC.type;
            BannerItem = ItemType<BloodAmalgamBanner>();
        }
        private int runCooldown;
        public override void AI()
        {
            Entity attacker = Attacker();
            NPC.LookByVelocity();

            if (AIState is ActionState.Sleeping or ActionState.Awaking)
                Lighting.AddLight(NPC.Center, .2f * NPC.Opacity, 0, 0);
            else
                Lighting.AddLight(NPC.Center, .8f * NPC.Opacity, .1f * NPC.Opacity, .1f * NPC.Opacity);

            if (AIState is not ActionState.Sleeping && Main.rand.NextBool(1000))
            {
                switch (Main.rand.Next(2))
                {
                    default:
                        SoundEngine.PlaySound(SoundID.Zombie23 with { Pitch = -1 }, NPC.position);
                        break;
                    case 1:
                        SoundEngine.PlaySound(SoundID.Zombie21 with { Pitch = -1 }, NPC.position);
                        break;
                }
            }
            switch (AIState)
            {
                case ActionState.Sleeping:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X = 0;
                    SightCheck(true);
                    NPC.ShowNameOnHover = false;
                    break;

                case ActionState.Awaking:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X = 0;

                    if (AITimer++ == 1 && !Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.SoulfulSkeletonNotice with { Pitch = -1 }, NPC.position);
                    if (AITimer < 100)
                        NPC.rotation = Main.rand.NextFloat(-.1f, .1f);
                    if (AITimer == 100)
                    {
                        Main.LocalPlayer.GetModPlayer<ScreenPlayer>().ScreenShakeOrigin = NPC.Center;
                        Main.LocalPlayer.GetModPlayer<ScreenPlayer>().ScreenShakeIntensity += 15;
                        SoundEngine.PlaySound(SoundID.NPCDeath51 with { Volume = 2, Pitch = -1 }, NPC.position);
                        Flare = true;
                        NPC.rotation = 0;
                        NPC.velocity.Y -= 4;
                    }
                    if (AITimer >= 110)
                    {
                        AIState = ActionState.Alert;
                        NPC.netUpdate = true;
                        NPC.ShowNameOnHover = true;
                    }
                    break;

                case ActionState.Idle:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X = 0;
                    AITimer++;
                    if (AITimer >= TimerRand)
                    {
                        if (Main.rand.NextBool(4))
                        {
                            AITimer = 0;
                            TimerRand = 0;
                            AIState = ActionState.Sleeping;
                            NPC.netUpdate = true;
                            break;
                        }
                        moveTo = NPC.FindGround(30);
                        AITimer = 0;
                        TimerRand = Main.rand.Next(120, 260);
                        AIState = ActionState.Wander;
                        NPC.netUpdate = true;
                    }

                    SightCheck();
                    break;

                case ActionState.Wander:
                    AITimer++;
                    if (AITimer >= TimerRand || NPC.Center.X + 20 > moveTo.X * 16 && NPC.Center.X - 20 < moveTo.X * 16)
                    {
                        AITimer = 0;
                        TimerRand = Main.rand.Next(80, 120);
                        AIState = ActionState.Idle;
                        NPC.netUpdate = true;
                    }

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 30, (moveTo.Y - 32) * 16);
                    NPCHelper.HorizontallyMove(NPC, moveTo * 16, 0.1f, 3f, 20, 14, NPC.Center.Y > moveTo.Y * 16);

                    SightCheck();
                    break;

                case ActionState.Alert:
                    if (NPC.ThreatenedCheck(ref runCooldown, 380))
                    {
                        runCooldown = 0;
                        AIState = ActionState.Wander;
                        break;
                    }

                    if (!NPC.Sight(attacker, NPC.GetVisionRange() + 100, false, true, blind: true, moveThreshold: 4))
                        runCooldown++;
                    else if (runCooldown > 0)
                        runCooldown -= 2;

                    NPC.DamageAttackers(0, 8);

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, attacker.Center.Y);
                    NPCHelper.HorizontallyMove(NPC, attacker.Center, 0.15f, 22f, 40, 14, NPC.Center.Y > attacker.Center.Y, attacker);

                    break;
            }
            if (AIState is ActionState.Sleeping or ActionState.Awaking)
            {
                NPC.width = 56;
                NPC.height = 48;
            }
            else
            {
                NPC.width = 80;
                NPC.height = 48;
            }
            if (Flare)
            {
                FlareTimer++;
                if (FlareTimer > 60)
                {
                    Flare = false;
                    FlareTimer = 0;
                }
            }
        }
        public override bool? CanFallThroughPlatforms() => NPC.Redemption().fallDownPlatform;
        public override void FindFrame(int frameHeight)
        {
            if (!NPC.IsABestiaryIconDummy && AIState is ActionState.Sleeping or ActionState.Awaking)
            {
                NPC.frame.Y = 14 * frameHeight;
                return;
            }
            if (NPC.collideY || NPC.velocity.Y == 0)
            {
                NPC.rotation = 0;
                if (NPC.velocity.X == 0)
                {
                    if (++NPC.frameCounter >= 5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 7 * frameHeight)
                            NPC.frame.Y = 0;
                    }
                }
                else
                {
                    if (NPC.frame.Y < 8 * frameHeight)
                        NPC.frame.Y = 8 * frameHeight;
                    NPC.frameCounter += NPC.velocity.X * 0.5f;
                    if (NPC.frameCounter is >= 5 or <= -5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 13 * frameHeight)
                            NPC.frame.Y = 8 * frameHeight;
                    }
                }
            }
            else
            {
                NPC.rotation = NPC.velocity.X * 0.05f;
                NPC.frame.Y = 11 * frameHeight;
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

                if (!WhitelistNPC.Contains(target.type) && NPCLists.Inorganic.Contains(target.type) && (target.lifeMax <= 5 || (!target.friendly && !NPCID.Sets.TakesDamageFromHostilesWithoutBeingFriendly[target.type])))
                    continue;

                if (nearestNPCDist != -1 && !(target.Distance(NPC.Center) < nearestNPCDist))
                    continue;

                nearestNPCDist = target.Distance(NPC.Center);
                nearestNPC = target.whoAmI;
            }

            return nearestNPC;
        }
        public void SightCheck(bool sleeping = false)
        {
            int gotPlayer = NPC.FindClosestPlayer();
            int gotNPC = GetNearestNPC();
            if (gotPlayer >= 0 && NPC.Sight(Main.player[gotPlayer], sleeping ? NPC.GetVisionRange(Main.player[gotPlayer]) / 5 : NPC.GetVisionRange(Main.player[gotPlayer]), false, true, blind: true, moveThreshold: sleeping ? 8 : 4))
            {
                if (AIState is not ActionState.Sleeping)
                    SoundEngine.PlaySound(SoundID.Zombie22 with { Pitch = -1 }, NPC.position);
                NPC.target = gotPlayer;
                moveTo = NPC.FindGround(20);
                AITimer = 0;
                AIState = AIState is ActionState.Sleeping ? ActionState.Awaking : ActionState.Alert;
                NPC.netUpdate = true;
            }
            if (!Helpers.MiscHelper.OnScreen(NPC.Center - Main.screenPosition))
                return;
            if (gotNPC != -1 && NPC.Sight(Main.npc[gotNPC], sleeping ? NPC.GetVisionRange() / 5 : NPC.GetVisionRange(), false, true, blind: true, moveThreshold: sleeping ? 8 : 4))
            {
                if (AIState is not ActionState.Sleeping)
                    SoundEngine.PlaySound(SoundID.Zombie22 with { Pitch = -1 }, NPC.position);
                NPC.target = Main.npc[gotNPC].WhoAmIToTargettingIndex;
                moveTo = NPC.FindGround(20);
                AITimer = 0;
                AIState = AIState is ActionState.Sleeping ? ActionState.Awaking : ActionState.Alert;
                NPC.netUpdate = true;
            }
            if (Main.rand.NextBool(200))
            {
                gotNPC = GetNearestNPC(new[] { Type });
                if (gotNPC != -1 && NPC.Sight(Main.npc[gotNPC], sleeping ? NPC.GetVisionRange() / 5 : NPC.GetVisionRange(), false, true, blind: true, moveThreshold: sleeping ? 6 : 4))
                {
                    if (AIState is not ActionState.Sleeping)
                        SoundEngine.PlaySound(SoundID.Zombie22 with { Pitch = -1 }, NPC.position);
                    NPC.target = Main.npc[gotNPC].WhoAmIToTargettingIndex;
                    moveTo = NPC.FindGround(20);
                    AITimer = 0;
                    AIState = AIState is ActionState.Sleeping ? ActionState.Awaking : ActionState.Alert;
                    NPC.netUpdate = true;
                }
            }
        }
        private bool Flare;
        private float FlareTimer;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = TextureAssets.Npc[Type].Value;
            Texture2D trail = Request<Texture2D>(Texture + "_Glow").Value;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            int y = -8;
            if (AIState is ActionState.Sleeping or ActionState.Awaking)
                y = 8;
            if (!NPC.IsABestiaryIconDummy)
            {
                spriteBatch.End();
                spriteBatch.BeginAdditive();

                for (int i = 0; i < NPCID.Sets.TrailCacheLength[Type]; i++)
                {
                    Vector2 oldPos = NPC.oldPos[i];
                    spriteBatch.Draw(trail, oldPos + NPC.Size / 2f - screenPos + new Vector2(0, y + NPC.gfxOffY), NPC.frame, NPC.GetAlpha(RedeColor.VlitchGlowColour) * 0.4f, NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);
                }

                spriteBatch.End();
                spriteBatch.BeginDefault();
            }
            spriteBatch.Draw(texture, NPC.Center + new Vector2(0, y) - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);
            return false;
        }
        public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (Flare)
            {
                int y = -8;
                if (AIState is ActionState.Sleeping or ActionState.Awaking)
                    y = 8;

                Vector2 position = NPC.Center - screenPos + new Vector2(0, y + NPC.gfxOffY);
                Vector2 position2 = NPC.Center - screenPos + new Vector2(11 * NPC.spriteDirection, y + 1 + NPC.gfxOffY);
                Vector2 position3 = NPC.Center - screenPos + new Vector2(-16 * NPC.spriteDirection, y + 5 + NPC.gfxOffY);
                Vector2 position4 = NPC.Center - screenPos + new Vector2(-16 * NPC.spriteDirection, y + -8 + NPC.gfxOffY);
                RedeDraw.DrawEyeFlare(spriteBatch, ref FlareTimer, position, Color.Red, NPC.rotation);
                RedeDraw.DrawEyeFlare(spriteBatch, ref FlareTimer, position2, Color.Red, NPC.rotation, .95f);
                RedeDraw.DrawEyeFlare(spriteBatch, ref FlareTimer, position3, Color.Red, NPC.rotation, .7f);
                RedeDraw.DrawEyeFlare(spriteBatch, ref FlareTimer, position4, Color.Red, NPC.rotation, .5f);
            }
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ItemType<ScorchingCoal>(), 2, 4, 8));
            npcLoot.Add(ItemDropRule.Food(ItemType<EvergoldKey>(), 4));
            npcLoot.Add(ItemDropRule.Food(ItemType<WineBottle>(), 150));
        }
        public override void ModifyHitByItem(Player player, Item item, ref NPC.HitModifiers modifiers)
        {
            if (!Collision.CanHitLine(player.position, player.width, player.height, NPC.position, NPC.width, NPC.height))
                modifiers.FinalDamage *= .1f;
        }
        public override void ModifyHitByProjectile(Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            Player player = Main.player[projectile.owner];
            if (projectile.friendly && !Collision.CanHitLine(player.position, player.width, player.height, NPC.position, NPC.width, NPC.height))
                modifiers.FinalDamage *= .1f;
        }

        public override bool CanHitNPC(NPC target) => AIState == ActionState.Alert;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => AIState == ActionState.Alert;

        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            if (Main.rand.NextBool(2))
                target.AddBuff(BuffType<BoilingBloodDebuff>(), Main.rand.Next(600));
        }
        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            if (AIState is ActionState.Sleeping or ActionState.Awaking)
            {
                SoundEngine.PlaySound(SoundID.DD2_WitherBeastCrystalImpact with { Pitch = -.5f }, NPC.position);
                modifiers.FinalDamage *= 0.1f;
                modifiers.Knockback *= 0f;
            }
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                if (Main.netMode == NetmodeID.Server)
                    return;
                for (int i = 0; i < 30; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustType<SlateDust>(), Scale: 2f);
                    Main.dust[dustIndex].velocity *= 2f;
                }
                for (int i = 0; i < 10; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.LifeDrain, Scale: 2f);
                    Main.dust[dustIndex].velocity *= 3f;
                }
                for (int i = 0; i < 4; i++)
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/BloodSkullMonsterGore" + (i + 1)).Type, 1);
                Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/BloodSkullMonsterGore3").Type, 1);
                Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/BloodSkullMonsterGore4").Type, 1);
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<SlateDust>(), NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.LifeDrain, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);

            if (AIState is ActionState.Idle or ActionState.Wander or ActionState.Sleeping)
            {
                if (AIState is ActionState.Sleeping && hit.Damage < 10 && !Main.rand.NextBool(3))
                    return;
                if (AIState is not ActionState.Sleeping)
                    SoundEngine.PlaySound(SoundID.Zombie22 with { Pitch = -1 }, NPC.position);
                AITimer = 0;
                AIState = AIState is ActionState.Sleeping ? ActionState.Awaking : ActionState.Alert;
            }
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.UIInfoProvider = new CustomCollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[Type], false, 25);
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.BloodAmalgam"))
            });
        }
    }
}