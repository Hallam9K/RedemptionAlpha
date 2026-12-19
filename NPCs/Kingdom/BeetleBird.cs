using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Items.Accessories.PostML;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Placeable.Banners;
using Redemption.Items.Usable.Potions;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.UI;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Kingdom
{
    public class BeetleBird : ModRedeNPC
    {
        public enum ActionState
        {
            Idle,
            LookAround,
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
        public ref float Gender => ref NPC.ai[3];

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 16;
            NPCID.Sets.UsesNewTargetting[Type] = true;
            NPCID.Sets.CountsAsCritter[Type] = true;
            NPCID.Sets.DontDoHardmodeScaling[Type] = true;
            NPCID.Sets.TakesDamageFromHostilesWithoutBeingFriendly[Type] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Velocity = 1f
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.width = 34;
            NPC.height = 62;
            NPC.lifeMax = 5;
            NPC.defense = 800;
            NPC.HitSound = SoundID.NPCHit33;
            NPC.DeathSound = SoundID.NPCDeath47;
            NPC.value = 0;
            NPC.aiStyle = -1;
            Banner = NPC.type;
            BannerItem = ItemType<BeetleBirdBanner>();
            NPC.Redemption().visionRange = 180;
            SpawnModBiomes = new int[1] { GetInstance<RuinedKingdomBiome>().Type };
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;

        private int runCooldown;
        private bool fed;
        public override void OnSpawn(IEntitySource source)
        {
            Gender = Main.rand.Next(2);
        }
        public override void AI()
        {
            NPC.LookByVelocity();

            switch (AIState)
            {
                case ActionState.Idle or ActionState.LookAround:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= 0.5f;

                    AITimer++;

                    if (AITimer >= TimerRand)
                    {
                        moveTo = NPC.FindGround(15);
                        AITimer = 0;
                        TimerRand = Main.rand.Next(120, 261);
                        AIState = ActionState.Wander;
                        NPC.netUpdate = true;
                    }

                    if (AIState == ActionState.Idle && AITimer % 5 == 0 && Main.rand.NextBool(10))
                    {
                        NPC.frameCounter = 0;
                        AIState = ActionState.LookAround;
                        NPC.netUpdate = true;
                    }
                    if (AIState == ActionState.LookAround && NPC.frameCounter >= TimerRand / 4)
                    {
                        AIState = ActionState.Idle;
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
                        TimerRand = Main.rand.Next(240, 361);
                        AIState = ActionState.Idle;
                        NPC.netUpdate = true;
                    }

                    NPCHelper.HorizontallyMove(NPC, moveTo * 16, 0.2f, 1, 6, 6, false);
                    break;

                case ActionState.Alert:
                    if (Main.rand.NextBool(50))
                        SightCheck();

                    if (NPC.ThreatenedCheck(ref runCooldown, 180))
                    {
                        runCooldown = 0;
                        AIState = ActionState.Wander;
                        NPC.netUpdate = true;
                        break;
                    }

                    if (!NPC.Sight(Attacker(), NPC.GetVisionRange() + 100, false, true))
                        runCooldown++;
                    else if (runCooldown > 0)
                        runCooldown--;

                    NPCHelper.HorizontallyMove(NPC, NPCHelper.RunAwayVector(NPC, Attacker()), 0.2f, 4.5f, 18, 14, NPC.Center.Y > Attacker().Center.Y);
                    break;
            }
            if (NPC.velocity.Y > 0)
                NPC.GravityMultiplier *= .25f;
        }

        public override void FindFrame(int frameHeight)
        {
            if (Main.netMode != NetmodeID.Server)
                NPC.frame.Width = TextureAssets.Npc[NPC.type].Width() / 2;
            NPC.frame.X = (int)Gender * NPC.frame.Width;

            if (NPC.collideY || NPC.velocity.Y == 0)
            {
                NPC.rotation = 0;
                if (NPC.frame.Y > 11 * frameHeight)
                    NPC.frame.Y = 11 * frameHeight;

                if (NPC.velocity.X == 0)
                {
                    if (NPC.frame.Y > 3 * frameHeight)
                        NPC.frame.Y = 0 * frameHeight;

                    if (AIState is ActionState.LookAround)
                    {
                        if (++NPC.frameCounter % 5 == 0)
                        {
                            if (NPC.frame.Y > 0)
                            {
                                NPC.frame.Y += frameHeight;
                                if (NPC.frame.Y > 3 * frameHeight)
                                    NPC.frame.Y = 3 * frameHeight;
                            }
                        }
                        return;
                    }
                    if (++NPC.frameCounter % 5 == 0)
                    {
                        if (NPC.frame.Y > 0)
                        {
                            NPC.frame.Y -= frameHeight;
                            if (NPC.frame.Y < 0)
                                NPC.frame.Y = 0;
                        }
                    }
                }
                else
                {
                    if (NPC.frame.Y < 4 * frameHeight)
                        NPC.frame.Y = 4 * frameHeight;

                    NPC.frameCounter += NPC.velocity.X * 0.75f;
                    if (NPC.frameCounter is >= 5 or <= -5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 11 * frameHeight)
                            NPC.frame.Y = 4 * frameHeight;
                    }
                }
            }
            else
            {
                NPC.rotation = NPC.velocity.X * 0.05f;
                if (NPC.velocity.Y > 0)
                {
                    if (NPC.frame.Y < 12 * frameHeight)
                        NPC.frame.Y = 12 * frameHeight;

                    if (++NPC.frameCounter >= 5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 15 * frameHeight)
                            NPC.frame.Y = 12 * frameHeight;
                    }
                }
                else
                    NPC.frame.Y = 10 * frameHeight;
            }
        }

        public void SightCheck()
        {
            int gotPlayer = NPC.FindClosestPlayer();
            int gotNPC = RedeHelper.GetNearestNPC(NPC.Center);
            if (gotPlayer != -1 && NPC.Sight(Main.player[gotPlayer], NPC.GetVisionRange(Main.player[gotPlayer]), true, true) && !Main.player[gotPlayer].RedemptionPlayerBuff().devilScented && Main.player[gotPlayer].HeldItem.type != ItemType<Groundcherry>() && !fed)
            {
                NPC.target = gotPlayer;
                AITimer = 0;
                if (AIState != ActionState.Alert)
                    AIState = ActionState.Alert;
            }
            if (gotNPC != -1 && NPC.Sight(Main.npc[gotNPC], NPC.GetVisionRange(), true, true))
            {
                NPC.target = Main.npc[gotNPC].WhoAmIToTargettingIndex;
                AITimer = 0;
                if (AIState != ActionState.Alert)
                    AIState = ActionState.Alert;
            }
        }

        Asset<Texture2D> highlightTex;
        bool showHighlight;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, NPC.Center - new Vector2(0, 3) - screenPos, NPC.frame, NPC.IsABestiaryIconDummy ? drawColor : NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);

            if (showHighlight)
            {
                highlightTex ??= Request<Texture2D>(Texture + "_Highlight");
                spriteBatch.Draw(highlightTex.Value, NPC.Center - new Vector2(0, 3) - screenPos, NPC.frame, Color.Yellow * .5f, NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);

                showHighlight = false;
            }
            return false;
        }

        bool CanInteract()
        {
            Player player = Main.LocalPlayer;
            if (player.HeldItem.type != ItemType<Groundcherry>() || NPC.velocity.X != 0 || fed)
                return false;

            Rectangle interactionRange = new((int)(player.Center.X - Player.tileRangeX * 16), (int)(player.Center.Y - Player.tileRangeY * 16), Player.tileRangeX * 16 * 2, Player.tileRangeY * 16 * 2);
            interactionRange.Inflate(10, 10);
            if (!interactionRange.Intersects(NPC.getRect()))
            {
                return false;
            }
            return true;
        }

        public override bool CanChat() => CanInteract();
        public override bool PreHoverInteract(bool mouseIntersects)
        {
            Player player = Main.LocalPlayer;
            if (!CanInteract())
                return true;

            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ItemType<Groundcherry>();
            player.noThrow = 2;
            showHighlight = true;

            if (!player.dead)
            {
                PlayerInput.SetZoom_MouseInWorld();
                if (Main.mouseRight && Main.npcChatRelease)
                {
                    Main.npcChatRelease = false;
                    if (PlayerInput.UsingGamepad)
                    {
                        player.releaseInventory = false;
                    }

                    if (!player.tileInteractionHappened && player.ConsumeItem(ItemType<Groundcherry>()))
                    {
                        SoundEngine.PlaySound(SoundID.Item2, NPC.position);
                        EmoteBubble.NewBubble(EmoteID.EmotionLove, new WorldUIAnchor(NPC), 180);

                        Item.NewItem(NPC.GetSource_GiftOrReward(), NPC.Hitbox, ItemType<GroundcherrySeeds>());

                        for (int i = 0; i < 15; i++)
                        {
                            Color color = Utils.Next(Main.rand, ItemID.Sets.FoodParticleColors[ItemType<Groundcherry>()]);
                            Dust.NewDust(NPC.Center + new Vector2(16 * NPC.spriteDirection, -11) - new Vector2(5, 4),  10, 8, DustID.FoodPiece, 0, 0, 0, color);
                        }

                        fed = true;
                    }
                }
            }
            return false;
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            int feather = DustType<ChickenFeatherDust8>();

            if (NPC.life <= 0)
            {
                if (Main.netMode != NetmodeID.Server)
                {
                    if (Gender == 0)
                        Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/BeetleBirdGore0").Type, 1);
                    else
                        Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/BeetleBirdGore1").Type, 1);

                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/BeetleBirdGore2").Type, 1);
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/BeetleBirdGore3").Type, 1);
                    Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/BeetleBirdGore3").Type, 1);
                }

                for (int i = 0; i < 30; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<YellowBloodDust>(),
                        NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);

                for (int i = 0; i < 8; i++)
                {
                    int dust = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, feather,
                        NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);
                    Main.dust[dust].velocity *= 3f;
                }
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, feather, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);

            if (AIState is not ActionState.Alert)
            {
                AITimer = 0;
                AIState = ActionState.Alert;
            }
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.BeetleBird"))
            });
        }
    }
}