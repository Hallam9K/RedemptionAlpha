using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Items.Placeable.Banners;
using Redemption.Items.Usable.Potions;
using Redemption.NPCs.Friendly.SpiritSummons;
using Redemption.NPCs.Templar.Eymen;
using Redemption.Particles;
using Redemption.Projectiles.Hostile;
using Redemption.Textures;
using ReLogic.Content;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.ModLoader.Utilities;

namespace Redemption.NPCs.Bastion
{
    public class WarImp : ModRedeNPC
    {
        public enum ActionState
        {
            Idle,
            Wander,
            Alert,
            FireSickle,
            Fireball,
            Hired = 20,
            EymenVictim = 21,
            ReturnPortal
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
            Main.npcFrameCount[NPC.type] = 12;
            NPCID.Sets.UsesNewTargetting[Type] = true;

            BetterDialogue.BetterDialogue.SupportedNPCs.Add(Type);

            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Demon);
            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Hot);

            NPCID.Sets.NPCBestiaryDrawModifiers value = new();
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
            ElementID.NPCFire[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 9700;
            NPC.damage = 110;
            NPC.defense = 70;
            NPC.knockBackResist = 0.1f;
            NPC.value = 0;
            NPC.width = 64;
            NPC.height = 66;
            NPC.lavaImmune = true;
            NPC.noGravity = true;
            NPC.noTileCollide = false;
            NPC.HitSound = SoundID.DD2_GoblinHurt.WithPitchOffset(-0.5f);
            NPC.DeathSound = SoundID.DD2_GoblinDeath.WithPitchOffset(-0.5f);
            SpawnModBiomes = new int[1] { GetInstance<BlazingBastionBiome>().Type };
            Banner = NPC.type;
            BannerItem = ItemType<WarImpBanner>();

            NPC.Redemption().visionRange = 1200;
            NPC.Redemption().EvEDamageScale = 6;

            DialogueBoxStyle = DEMON;

            if (RedeQuest.DemonHireable || RedeQuest.BastionDefend)
            {
                NPC.friendly = true;
                NPC.dontTakeDamage = true;
            }
        }
        public override bool CanHitNPC(NPC target) => false;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;

        // Hiring
        public bool Hired;
        public override bool CheckActive() => !Hired;
        public override bool CanChat() => (RedeQuest.DemonHireable || (Hired && RedeQuest.nozaVar == 7)) && AIState is not ActionState.Alert and not ActionState.FireSickle and not ActionState.Fireball;
        public override string GetChat() => "...";
        public override bool NeedSaving() => Hired;
        public override void LoadData(TagCompound tag)
        {
            Hired = tag.GetBool("Hired");
        }
        public override void SaveData(TagCompound tag)
        {
            tag["Hired"] = Hired;
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write(Hired);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            Hired = reader.ReadBoolean();
        }
        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            if (Hired)
                modifiers.FinalDamage *= .5f;
        }
        //

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.75f * balance);
            NPC.damage = (int)(NPC.damage * 0.6f);
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                if (Main.netMode != NetmodeID.Server)
                {
                    for (int i = 0; i < 4; i++)
                        Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/WarImpGore" + (i + 1)).Type, 1);
                    for (int i = 0; i < 3; i++)
                        Gore.NewGore(NPC.GetSource_OnHit(NPC), NPC.position, NPC.velocity, Find<ModGore>("Redemption/WarImpGore" + (i + 2)).Type, 1);
                }
                for (int i = 0; i < 40; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Blood, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.Blood);

            if (AIState is ActionState.Idle or ActionState.Wander)
            {
                if (!Main.dedServ)
                    SoundEngine.PlaySound(SoundID.DD2_GoblinScream.WithPitchOffset(-0.5f), NPC.position);

                moveTo = NPC.Center;
                TimerRand = 0;
                AITimer = 0;
                AIState = ActionState.Alert;
                NPC.netUpdate = true;
            }
        }

        private int runCooldown;
        public override void AI()
        {
            Lighting.AddLight(NPC.Center, 1 * NPC.Opacity, .5f * NPC.Opacity, .2f * NPC.Opacity);

            Entity attacker = Attacker();

            NPC.LookByVelocity();
            NPC.rotation = NPC.velocity.X * 0.05f;

            if (Hired && RedeQuest.nozaVar is 5 or 6 or 9)
            {
                AITimer = 0;
                AIState = ActionState.ReturnPortal;
                Hired = false;
                NPC.netUpdate = true;
            }

            switch (AIState)
            {
                case ActionState.Idle:
                    if (Hired)
                    {
                        AIState = ActionState.Hired;
                        NPC.netUpdate = true;
                        break;
                    }
                    NPC.velocity *= 0.9f;
                    if (AITimer++ >= TimerRand)
                    {
                        bool foundPos = false;
                        int attempts = 0;
                        while (!foundPos && attempts++ < 100)
                        {
                            moveTo = NPC.Center + RedeHelper.PolarVector(Main.rand.Next(60, 300), RedeHelper.RandomRotation());
                            if (Collision.CanHitLine(NPC.position, NPC.width, NPC.height, moveTo - (NPC.Size / 2), NPC.width, NPC.height))
                                foundPos = true;
                        }
                        AITimer = 0;
                        TimerRand = Main.rand.Next(180, 300);
                        AIState = ActionState.Wander;
                        NPC.netUpdate = true;
                    }
                    SightCheck();
                    break;
                case ActionState.Wander:
                    if (AITimer++ >= TimerRand || NPC.DistanceSQ(moveTo) < 40 * 40)
                    {
                        AITimer = 0;
                        TimerRand = Main.rand.Next(80, 300);
                        AIState = ActionState.Idle;
                        NPC.netUpdate = true;
                        break;
                    }

                    NPC.Move(moveTo, 4, 10);
                    SightCheck();
                    break;
                case ActionState.Alert:
                    if (RedeQuest.BastionDefendEvent)
                        NPC.dontTakeDamage = false;

                    SightCheck(true);
                    int deAggro = 1400;
                    if (Hired || (RedeQuest.eymenVar == 8 && NPC.Center.X > Main.worldSurface * 16))
                    {
                        deAggro = 9999;
                        NPC.noTileCollide = true;
                    }
                    if (NPC.ThreatenedCheck(ref runCooldown, 600, 0, deAggro))
                    {
                        AITimer = 0;
                        runCooldown = 0;
                        AIState = ActionState.Wander;
                        NPC.netUpdate = true;
                        break;
                    }
                    NPC.LookAtEntity(attacker);

                    if (!NPC.Sight(attacker, NPC.GetVisionRange(), false, true))
                        runCooldown++;
                    else if (runCooldown > 0)
                        runCooldown -= 2;

                    AITimer++;
                    if (AITimer >= 180)
                    {
                        moveTo = NPC.Center;
                        flareOpacity = 0f;

                        if (Main.rand.NextBool())
                            AIState = ActionState.FireSickle;
                        else
                            AIState = ActionState.Fireball;

                        AITimer = 0;
                        TimerRand = 0;
                        NPC.netUpdate = true;
                        break;
                    }

                    if (NPC.DistanceSQ(attacker.Center) < 150 * 150)
                        NPC.Move(attacker.Center + new Vector2(0, 100), 8, 20, false, true);
                    else if (NPC.DistanceSQ(attacker.Center) >= 300 * 300)
                        NPC.Move(attacker.Center - new Vector2(0, 100), 12, 40);
                    else
                        NPC.velocity *= 0.98f;

                    break;
                case ActionState.FireSickle:
                    NPC.Redemption().ignoreNewTargeting = true;
                    if (NPC.ThreatenedCheck(ref runCooldown, 600))
                    {
                        AITimer = 0;
                        runCooldown = 0;
                        AIState = ActionState.Wander;
                        NPC.netUpdate = true;
                        break;
                    }
                    NPC.LookAtEntity(attacker);

                    NPC.velocity *= .95f;

                    int extraTime = 7 * 2;
                    if (TimerRand == 0)
                        extraTime += 10;

                    if (AITimer++ < extraTime && TimerRand == 0 && NPC.frame.Y >= 8 * NPC.frame.Height)
                    {
                        NPC.frame.Y = 8 * NPC.frame.Height;
                        NPC.frameCounter = 0;
                    }
                    if (AITimer == 7 + extraTime)
                    {
                        for (int i = 0; i < 20; i++)
                        {
                            RedeParticleManager.CreateEmberParticle(RedeHelper.RandAreaInEntity(NPC), NPC.DirectionTo(attacker.Center) * Main.rand.NextFloat(5, 15), Main.rand.NextFloat(1f, 1.5f), Main.rand.Next(90, 121));
                        }

                        NPC.velocity = NPC.DirectionTo(attacker.Center) * 10;

                        SoundEngine.PlaySound(SoundID.Item71, NPC.position);
                        Shoot(NPC.Center + RedeHelper.OffsetWithRotation(NPC, 21, 5), ProjectileType<WarImpFireSickle_Proj>(), NPC.damage, NPC.DirectionTo(attacker.Center) * 10, SoundID.DD2_BetsyFireballShot);
                    }
                    if (AITimer >= (7 * 4) + extraTime)
                    {
                        AITimer = 0;

                        int repeat = 0;
                        if (NPC.life < NPC.lifeMax / 2)
                            repeat++;
                        if (NPC.life < NPC.lifeMax / 4)
                            repeat++;

                        if (TimerRand <= repeat && Main.rand.NextBool())
                            TimerRand++;
                        else
                        {
                            TimerRand = 0;
                            AIState = ActionState.Alert;
                        }
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.Fireball:
                    NPC.Redemption().ignoreNewTargeting = true;
                    if (NPC.ThreatenedCheck(ref runCooldown, 600))
                    {
                        flareOpacity = 0f;

                        AITimer = 0;
                        runCooldown = 0;
                        AIState = ActionState.Wander;
                        NPC.netUpdate = true;
                        break;
                    }
                    NPC.LookAtEntity(attacker);

                    NPC.velocity *= .95f;

                    extraTime = 40;

                    if (AITimer++ < extraTime && NPC.frame.Y >= 8 * NPC.frame.Height)
                    {
                        NPC.frame.Y = 8 * NPC.frame.Height;
                        NPC.frameCounter = 0;

                        flareOpacity += .04f;
                    }
                    if (AITimer == 7)
                    {
                        SoundEngine.PlaySound(SoundID.DD2_KoboldIgnite, NPC.position);
                    }
                    if (AITimer == 7 + extraTime)
                    {
                        flareOpacity = 0f;

                        for (int i = 0; i < 20; i++)
                        {
                            RedeParticleManager.CreateEmberParticle(RedeHelper.RandAreaInEntity(NPC), NPC.DirectionTo(attacker.Center) * Main.rand.NextFloat(5, 15), Main.rand.NextFloat(1f, 1.5f), Main.rand.Next(90, 121));
                        }

                        NPC.velocity = NPC.DirectionTo(attacker.Center) * 2;

                        SoundEngine.PlaySound(SoundID.Item71, NPC.position);
                        Vector2 shootPos = NPC.Center + RedeHelper.OffsetWithRotation(NPC, 21, 5);
                        for (int i = 0; i < Main.rand.Next(1, 4); i++)
                        {
                            Shoot(shootPos, ProjectileType<WarImpFireball_Proj>(), NPC.damage, RedeHelper.PolarVector(Main.rand.Next(14, 21), (attacker.Center - NPC.Center).ToRotation() + (Main.rand.NextFloat(0.2f, -.4f) * NPC.spriteDirection)), SoundID.DD2_BetsyFireballShot);
                        }
                    }
                    if (AITimer >= 21 + extraTime)
                    {
                        flareOpacity = 0f;

                        AITimer = 0;
                        TimerRand = 0;
                        AIState = ActionState.Alert;
                        NPC.netUpdate = true;
                    }
                    break;

                case ActionState.Hired:

                    NPC.noTileCollide = false;

                    if (!Collision.LavaCollision(NPC.position, NPC.width, NPC.height + 100))
                        NPC.velocity.Y = 2f;
                    NPC.velocity *= 0.9f;

                    float overlapVelocity2 = 0.2f;
                    foreach (NPC other in Main.ActiveNPCs)
                    {
                        if (other.whoAmI != NPC.whoAmI && NPCLists.Demon.Contains(other.type) && Math.Abs(NPC.position.X - other.position.X) + Math.Abs(NPC.position.Y - other.position.Y) < NPC.width + 40)
                        {
                            if (NPC.position.X < other.position.X)
                                NPC.velocity.X -= overlapVelocity2;
                            else
                                NPC.velocity.X += overlapVelocity2;
                        }
                    }

                    SightCheck();
                    break;

                case ActionState.EymenVictim:
                    NPC.velocity *= 0.9f;

                    Eymen.DemonIntroAI(NPC);
                    break;

                case ActionState.ReturnPortal:
                    NPC.velocity *= 0f;

                    if (AITimer++ == 5)
                        RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, NPCType<DemonPortal>(), 0, 1500, 0, NPC.whoAmI);

                    if (AITimer >= 60)
                        NPC.alpha += 2;

                    if (NPC.alpha >= 255)
                        NPC.active = false;
                    break;
            }

            float overlapVelocity = 0.2f;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC other = Main.npc[i];

                if (i != NPC.whoAmI && other.active && other.type == NPC.type && Math.Abs(NPC.position.X - other.position.X) + Math.Abs(NPC.position.Y - other.position.Y) < NPC.width)
                {
                    if (NPC.position.X < other.position.X)
                        NPC.velocity.X -= overlapVelocity;
                    else
                        NPC.velocity.X += overlapVelocity;

                    if (NPC.position.Y < other.position.Y)
                        NPC.velocity.Y -= overlapVelocity;
                    else
                        NPC.velocity.Y += overlapVelocity;
                }
            }
        }
        private void SightCheck(bool focused = false)
        {
            if (RedeQuest.DemonHireable || RedeQuest.BastionDefend)
            {
                int gotNPC2 = SSBase.GetNearestNPC(NPC, 10);
                if (gotNPC2 != -1 && NPC.Sight(Main.npc[gotNPC2], NPC.GetVisionRange() / (focused ? 10 : .5f), false, false))
                {
                    if (NPC.TranslatedTargetIndex != gotNPC2)
                    {
                        if (!focused)
                        {
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(SoundID.DD2_GoblinScream.WithPitchOffset(-0.5f), NPC.position);

                            AITimer = 0;
                            TimerRand = 0;
                        }
                        moveTo = NPC.Center;
                        AIState = ActionState.Alert;
                    }
                    NPC.target = Main.npc[gotNPC2].WhoAmIToTargettingIndex;
                    NPC.netUpdate = true;
                }
                return;
            }
            int gotPlayer = NPC.FindClosestPlayer();
            if (gotPlayer != -1 && NPC.Sight(Main.player[gotPlayer], NPC.GetVisionRange() / (focused ? 10 : 1), false, true))
            {
                if (NPC.target != gotPlayer)
                {
                    if (!focused)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(SoundID.DD2_GoblinScream.WithPitchOffset(-0.5f), NPC.position);

                        AITimer = 0;
                        TimerRand = 0;
                    }
                    moveTo = NPC.Center;
                    AIState = ActionState.Alert;
                }
                NPC.target = gotPlayer;
                NPC.netUpdate = true;
                return;
            }
            bool lineOfSight = RedeQuest.eymenVar != 8 && !RedeQuest.BastionRaidEvent;

            int gotNPC = SSBase.GetNearestNPC(NPC, 8, !NPC.friendly);
            if (gotNPC != -1 && NPC.Sight(Main.npc[gotNPC], NPC.GetVisionRange() / (focused ? 10 : 1), false, lineOfSight))
            {
                if (NPC.TranslatedTargetIndex != gotNPC)
                {
                    if (!focused)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(SoundID.DD2_GoblinScream.WithPitchOffset(-0.5f), NPC.position);

                        AITimer = 0;
                        TimerRand = 0;
                    }
                    moveTo = NPC.Center;
                    AIState = ActionState.Alert;
                }
                NPC.target = Main.npc[gotNPC].WhoAmIToTargettingIndex;
                NPC.netUpdate = true;
                return;
            }
        }
        public override void FindFrame(int frameHeight)
        {
            if (AIState is ActionState.FireSickle or ActionState.Fireball)
            {
                if (NPC.frame.Y < 6 * frameHeight)
                    NPC.frame.Y = 6 * frameHeight;

                if (++NPC.frameCounter >= 7)
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y += frameHeight;
                    if (NPC.frame.Y > 11 * frameHeight)
                        NPC.frame.Y = 6;
                }
                return;
            }
            if (++NPC.frameCounter >= 5)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y > 5 * frameHeight)
                    NPC.frame.Y = 0;
            }
        }
        Asset<Texture2D> glow;
        Asset<Texture2D> stand;
        Asset<Texture2D> standGlow;
        float flareOpacity;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            glow ??= Request<Texture2D>(Texture + "_Glow");
            stand ??= Request<Texture2D>(Texture + "_Stand");
            standGlow ??= Request<Texture2D>(Texture + "_Stand_Glow");
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            if (AIState is ActionState.Hired && NPC.velocity.X == 0 && NPC.velocity.Y == 0)
            {
                Rectangle rect = stand.Frame(1, 6, 0, NPC.frame.Y / NPC.frame.Height);
                Vector2 origin = rect.Size() / 2;
                spriteBatch.Draw(stand.Value, NPC.Center + new Vector2(-13 * NPC.spriteDirection, -1) - screenPos, rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
                spriteBatch.Draw(standGlow.Value, NPC.Center + new Vector2(-13 * NPC.spriteDirection, -1) - screenPos, rect, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, origin, NPC.scale, effects, 0);
                return false;
            }

            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);

            spriteBatch.Draw(glow.Value, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);

            if (flareOpacity <= 0)
                return false;
            Asset<Texture2D> flare = CommonTextures.BigFlare;
            float scale = .5f * flareOpacity * Main.rand.NextFloat(.8f, 1.2f);
            spriteBatch.Draw(flare.Value, NPC.Center + RedeHelper.OffsetWithRotation(NPC, 22, -33) - screenPos, null, NPC.GetAlpha(new Color(255, 213, 105).WithAlpha(0)) * flareOpacity * Main.rand.NextFloat(.9f, 1f), 0, flare.Size() / 2, scale, 0, 0);
            return false;
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Food(ItemType<DevilCake>(), 150));
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            CustomCollectionInfoProvider provider1 = new(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPC.type], false, 25);
            TownNPCUICollectionInfoProvider provider2 = new(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[NPC.type]);
            bestiaryEntry.UIInfoProvider = new HighestOfMultipleUICollectionInfoProvider(provider1, provider2);

            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheUnderworld,
                new FlavorTextBestiaryInfoElement(Mod.GetLocalization("Bestiary.WarImp").Value)
            });
        }
        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (!RedeBossDowned.GoldenGateway)
                return 0;
            float baseChance = SpawnCondition.Underworld.Chance;
            float questMulti = RedeQuest.DemonHireable ? 25 : 1;

            return baseChance * .05f * questMulti;
        }
    }
}