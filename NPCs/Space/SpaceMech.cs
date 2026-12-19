using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.Base;
using Redemption.Biomes;
using Redemption.Buffs.Mounts;
using Redemption.Globals;
using Redemption.Items.Quest;
using Redemption.NPCs.Templar.Eymen;
using Redemption.Particles;
using Redemption.Projectiles.Misc;
using Redemption.Tiles.Furniture.SlayerShip;
using Redemption.WorldGeneration.Space;
using ReLogic.Content;
using SubworldLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI.Chat;

namespace Redemption.NPCs.Space
{
    public class SpaceMech : ModNPC
    {
        public enum ActionState
        {
            Idle,
            Mounted
        }
        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }
        public ref float AITimer => ref NPC.ai[1];
        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.friendly = true;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.width = 72;
            NPC.height = 96;
            NPC.lifeMax = 50000;
            NPC.aiStyle = -1;
            NPC.knockBackResist = 0f;
            NPC.npcSlots = 0;
        }
        public override bool CheckActive() => false;
        public override bool NeedSaving() => !SubworldSystem.IsActive<SpaceSub>();
        float landTimer;
        bool landed;
        public override void AI()
        {
            Lighting.AddLight(NPC.Center, 0.5f, 0.5f, 0.8f);
            Player player = Main.LocalPlayer;
            int mountType = MountType<SpaceMech_Mount>();
            switch (AIState)
            {
                case ActionState.Idle:
                    NPC.ShowNameOnHover = true;
                    NPC.velocity *= .96f;
                    break;
                case ActionState.Mounted:
                    NPC.ShowNameOnHover = false;
                    if (player.mount.Type != mountType)
                    {
                        NPC.spriteDirection = player.direction;
                        NPC.Center = player.Center - new Vector2(0, 27);
                        NPC.velocity = player.velocity;
                        AIState = ActionState.Idle;
                    }
                    return;
            }
            float feetRot = .4f * NPC.spriteDirection;
            float armRot2 = 0;

            if (NPC.velocity.Y == 0 && Collision.SolidCollision(NPC.position, NPC.width, NPC.height + 2, true))
            {
                if (!landed)
                {
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.MechStomp, NPC.position);
                    for (int i = 0; i < 30; i++)
                    {
                        int d = Dust.NewDust(NPC.BottomLeft - new Vector2(6, 3), NPC.width + 12, 4, DustID.Smoke, 0, 0, 100, default, Main.rand.NextFloat(1f, 2f)); ;
                        Main.dust[d].velocity.X *= 0.1f;
                        Main.dust[d].velocity.Y *= 0.4f;
                        Main.dust[d].velocity.Y -= 1;
                    }

                    landTimer = 0.6f;
                    landed = true;
                }
                else
                {
                    feetRot = 0;
                    NPC.velocity.X = 0;
                }
            }
            else
            {
                if (NPC.soundDelay-- < -20)
                {
                    SoundEngine.PlaySound(SoundID.Item24 with { Pitch = -1f }, NPC.position);
                    NPC.soundDelay = 0;
                }
                for (int i = 0; i < 2; i++)
                    RedeParticleManager.CreateGlowParticle(NPC.Center - new Vector2((18 + Main.rand.Next(4)) * NPC.spriteDirection, 6 + Main.rand.Next(4)) + NPC.velocity, new Vector2((-1 * NPC.spriteDirection) + Main.rand.NextFloat(-1, 1) - NPC.velocity.X, Main.rand.Next(3, 6)), 1, RedeParticleManager.blueThrusterColors, Main.rand.Next(10, 30), layer: Layer.BeforeNPCs);

                landed = false;
            }

            float legsRot = 0;
            if (landTimer > 0)
            {
                legsRot = (float)Math.Abs(Math.Sin(landTimer * 4) / 2) * NPC.spriteDirection;
                landTimer -= .1f;
            }
            armRot = armRot2 + NPC.velocity.X / 40 - (0.4f * -NPC.spriteDirection);
            handRot = -NPC.velocity.Y / 40 * NPC.spriteDirection;
            legRot = legsRot + (float)Math.Abs(NPC.velocity.Y) / 20 * NPC.spriteDirection;
            frontFootRot = feetRot + (NPC.velocity.Length() / 30 * NPC.spriteDirection);
            backFootRot = feetRot + (NPC.velocity.Length() / 30 * NPC.spriteDirection);
        }
        private float armRot, backFootRot, frontFootRot, handRot, legRot;
        Asset<Texture2D> highlightTex;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (AIState is ActionState.Mounted)
                return false;

            Texture2D arm = Request<Texture2D>(Texture + "_Arm").Value;
            Texture2D backFoot = Request<Texture2D>(Texture + "_FootBack").Value;
            Texture2D frontFoot = Request<Texture2D>(Texture + "_FootFront").Value;
            Texture2D hand = Request<Texture2D>(Texture + "_Hand").Value;
            Texture2D leg = Request<Texture2D>(Texture + "_Leg").Value;
            var effects = NPC.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 origin = NPC.frame.Size() / 2;

            Vector2 pos = NPC.Center;
            if (landTimer > 0)
            {
                float offset = (float)Math.Abs(Math.Sin(landTimer * 4) / 2);
                pos.Y += offset * 6;
            }

            Vector2 armPos = pos - new Vector2(25 * NPC.spriteDirection, 17);
            Vector2 frontLegPos = pos + new Vector2(-9 * NPC.spriteDirection, 5);
            Vector2 backLegPos = pos + new Vector2(11 * NPC.spriteDirection, 5);
            Vector2 armOrigin = new(arm.Width / 2 - 1 * NPC.spriteDirection, arm.Height / 2 - 7);
            Vector2 backFootOrigin = new(backFoot.Width / 2 - 10 * NPC.spriteDirection, backFoot.Height / 2 - 11);
            Vector2 frontFootOrigin = new(frontFoot.Width / 2 - 9 * NPC.spriteDirection, frontFoot.Height / 2 - 11);
            Vector2 handOrigin = new(hand.Width / 2 - 14 * NPC.spriteDirection, hand.Height / 2);
            Vector2 legOrigin = new(leg.Width / 2 + 3 * NPC.spriteDirection, leg.Height / 2 - 6);

            //Back Leg
            spriteBatch.Draw(leg, backLegPos - screenPos, null, NPC.GetAlpha(drawColor), NPC.rotation + legRot, legOrigin, NPC.scale, effects, 0);
            spriteBatch.Draw(backFoot, backLegPos - RedeHelper.PolarVector(1, legRot) - RedeHelper.PolarVector(17, legRot - MathHelper.PiOver2) - screenPos, null, NPC.GetAlpha(drawColor), NPC.rotation + backFootRot, backFootOrigin, NPC.scale, effects, 0);

            //Body
            spriteBatch.Draw(TextureAssets.Npc[NPC.type].Value, pos - screenPos, NPC.frame, NPC.GetAlpha(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
            if (showHighlight)
            {
                highlightTex ??= Request<Texture2D>(Texture + "_Highlight");
                spriteBatch.Draw(highlightTex.Value, pos - screenPos, NPC.frame, Color.Cyan, NPC.rotation, origin, NPC.scale, effects, 0);

                showHighlight = false;
            }

            //Front Leg
            spriteBatch.Draw(leg, frontLegPos - screenPos, null, NPC.GetAlpha(drawColor), NPC.rotation + legRot, legOrigin, NPC.scale, effects, 0);
            spriteBatch.Draw(frontFoot, frontLegPos - RedeHelper.PolarVector(1, legRot) - RedeHelper.PolarVector(17, legRot - MathHelper.PiOver2) - screenPos, null, NPC.GetAlpha(drawColor), NPC.rotation + frontFootRot, frontFootOrigin, NPC.scale, effects, 0);

            //Arm
            spriteBatch.Draw(arm, armPos - screenPos, null, NPC.GetAlpha(drawColor), NPC.rotation + armRot, armOrigin, NPC.scale, effects, 0);
            spriteBatch.Draw(hand, armPos + new Vector2(1, 1) - RedeHelper.PolarVector(16, armRot - MathHelper.PiOver2) - screenPos, null, NPC.GetAlpha(drawColor), NPC.rotation + handRot, handOrigin, NPC.scale, effects, 0);

            return false;
        }
        bool showHighlight;
        public override bool CanChat() => true;
        public override bool PreHoverInteract(bool mouseIntersects)
        {
            Player player = Main.LocalPlayer;

            Rectangle interactionRange = new((int)(player.Center.X - Player.tileRangeX * 16), (int)(player.Center.Y - Player.tileRangeY * 16), Player.tileRangeX * 16 * 2, Player.tileRangeY * 16 * 2);
            if (!interactionRange.Intersects(NPC.getRect()))
            {
                return false;
            }

            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = -1;
            player.cursorItemIconText = Language.GetTextValue("Mods.Redemption.NPCs.SpaceMech.RightClick");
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

                    if (!player.tileInteractionHappened)
                    {
                        if (player.mount.Active)
                            player.mount.Dismount(player);
                        else
                        {
                            if (player.frozen || player.tongued || player.webbed || player.stoned || player.gravDir == -1f || player.dead || player.noItems)
                                return false;

                            int mountType = MountType<SpaceMech_Mount>();
                            if (player.mount.CanMount(mountType, player))
                            {
                                player.Center = NPC.Center + new Vector2(0, 27);
                                player.velocity *= 0;
                                player.mount.SetMount(mountType, Main.LocalPlayer, NPC.spriteDirection == -1);
                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.MechActive, player.Center);
                            }
                        }
                        AIState = ActionState.Mounted;
                        NPC.netUpdate = true;
                    }
                }
            }
            return false;
        }
    }
    public class SpaceMech_Mount : ModMount
    {
        public override string Texture => "Redemption/NPCs/Space/SpaceMech";
        public override void SetStaticDefaults()
        {
            MountData.buff = BuffType<SpaceMechMountBuff>();
            MountData.frontTexture = Request<Texture2D>("Redemption/NPCs/Space/SpaceMech");
            MountData.heightBoost = 52;
            MountData.fallDamage = 0f;
            MountData.runSpeed = 16f;
            MountData.dashSpeed = 16f;
            MountData.flightTimeMax = 99999999;
            MountData.fatigueMax = 99999999;
            MountData.jumpHeight = 10;
            MountData.acceleration = 0.25f;
            MountData.jumpSpeed = 10f;
            MountData.blockExtraJumps = true;
            MountData.totalFrames = 1;
            MountData.usesHover = true;
            int[] array = new int[MountData.totalFrames];
            for (int l = 0; l < array.Length; l++)
            {
                array[l] = 0;
            }
            MountData.playerYOffsets = array;
            MountData.xOffset = 0;
            MountData.bodyFrame = 1;
            MountData.yOffset = -1;
            MountData.playerHeadOffset = 0;
            if (Main.netMode != NetmodeID.Server)
            {
                MountData.textureWidth = MountData.backTexture.Width();
                MountData.textureHeight = MountData.backTexture.Height();
            }
        }
        public override void SetMount(Player player, ref bool skipDust)
        {
            player.controlUseTile = false;
            player.mount._abilityCharge = 10;
            if (SubworldSystem.IsActive<SpaceSub>() && player.InModBiome<SpaceBiome>())
                fontOpacity = 1;
            iconOpacity = 1;
            Rectangle hitbox = new((int)player.Center.X - 22, (int)player.Center.Y - 44, 58, 94);
            if (player.velocity.Y == 0 && Collision.SolidCollision(player.position - new Vector2(0, 51), player.width, player.height + 52, true))
            {
                for (int i = 0; i < 30; i++)
                {
                    int d = Dust.NewDust(hitbox.BottomLeft() - new Vector2(6, 3), hitbox.Width + 12, 4, DustID.Smoke, 0, 0, 100, default, Main.rand.NextFloat(1f, 2f)); ;
                    Main.dust[d].velocity.X *= 0.1f;
                    Main.dust[d].velocity.Y -= 5;
                }
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.MechJetJump, player.position);
                player.position.Y -= MountData.acceleration;
                player.velocity.Y -= MountData.jumpSpeed;
            }
            skipDust = true;
        }
        public override void Dismount(Player player, ref bool skipDust)
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.MechActive with { Pitch = .1f }, player.Center);
            skipDust = true;
        }
        private static bool HoldingWeapon(Player player) => player.HeldItem.damage > 0 && player.HeldItem.pick <= 0 && player.HeldItem.axe <= 0 && player.HeldItem.hammer <= 0;
        private static bool HoldingPick(Player player) => player.HeldItem.pick > 0 || player.HeldItem.axe > 0;
        private static bool HoldingHammer(Player player) => player.HeldItem.hammer > 0;
        private static bool HoldingTile(Player player) => player.HeldItem.createTile > -1 || player.HeldItem.createWall > -1;
        float landTimer;
        bool landed;
        int soundLoop;
        readonly List<Point16> beacons = new();
        public override void UpdateEffects(Player player)
        {
            Lighting.AddLight(player.Center, 0.5f, 0.5f, 0.8f);
            player.GetModPlayer<SpaceMechPlayer>().Active = true;
            Rectangle hitbox = new((int)player.Center.X - 22, (int)player.Center.Y - 44, 58, 94);
            float feetRot = .4f * player.direction;
            float armRot2 = 0;
            player.noKnockback = true;
            player.statDefense += 30;
            player.HeldItem.tileBoost = 20;
            player.tileSpeed = 5;
            player.wallSpeed = 5;

            #region Right-click Ping
            if (player.controlUseTile && player.mount._abilityCharge <= 0)
            {
                beacons.Clear();
                SoundEngine.PlaySound(SoundID.Zombie67, player.position);
                for (int i = 0; i < 10; i++)
                    RedeDraw.SpawnCirclePulse(player.Center, Color.Cyan * (1 - (i / 20f)), .2f * i, player);
                player.mount._abilityCharge = 300;
            }
            if (player.mount._abilityCharge == 280)
            {
                for (int x = -625; x <= 0; x++)
                {
                    for (int y = -625; y <= 0; y++)
                    {
                        Point16 tile = new(((int)player.Center.X / 16) + x, (int)(player.Center.Y / 16) + y);
                        int type = Framing.GetTileSafely(tile).TileType;
                        if (type == TileType<SpaceBeaconTile>() && Framing.GetTileSafely(tile).TileFrameX == 18 && Framing.GetTileSafely(tile).TileFrameY == 0)
                            beacons.Add(tile);
                    }
                }
            }
            if (player.mount._abilityCharge == 278)
            {
                for (int x = 1; x <= 625; x++)
                {
                    for (int y = -625; y <= 0; y++)
                    {
                        Point16 tile = new(((int)player.Center.X / 16) + x, (int)(player.Center.Y / 16) + y);
                        int type = Framing.GetTileSafely(tile).TileType;
                        if (type == TileType<SpaceBeaconTile>() && Framing.GetTileSafely(tile).TileFrameX == 18 && Framing.GetTileSafely(tile).TileFrameY == 0)
                            beacons.Add(tile);
                    }
                }
            }
            if (player.mount._abilityCharge == 276)
            {
                for (int x = -625; x <= 0; x++)
                {
                    for (int y = 1; y <= 625; y++)
                    {
                        Point16 tile = new(((int)player.Center.X / 16) + x, (int)(player.Center.Y / 16) + y);
                        int type = Framing.GetTileSafely(tile).TileType;
                        if (type == TileType<SpaceBeaconTile>() && Framing.GetTileSafely(tile).TileFrameX == 18 && Framing.GetTileSafely(tile).TileFrameY == 0)
                            beacons.Add(tile);
                    }
                }
            }
            if (player.mount._abilityCharge == 274)
            {
                for (int x = 1; x <= 625; x++)
                {
                    for (int y = 1; y <= 625; y++)
                    {
                        Point16 tile = new(((int)player.Center.X / 16) + x, (int)(player.Center.Y / 16) + y);
                        int type = Framing.GetTileSafely(tile).TileType;
                        if (type == TileType<SpaceBeaconTile>() && Framing.GetTileSafely(tile).TileFrameX == 18 && Framing.GetTileSafely(tile).TileFrameY == 0)
                            beacons.Add(tile);
                    }
                }
                if (beacons != null && beacons.Count > 0)
                {
                    for (int i = 0; i < beacons.Count; i++)
                    {
                        int p = Projectile.NewProjectile(player.GetSource_Misc("Mount"), player.Center, Vector2.Zero, ProjectileType<AsteroidBasePointer>(), 0, 0, player.whoAmI);
                        (Main.projectile[p].ModProjectile as AsteroidBasePointer).pingLocation = beacons[i];
                    }
                }
            }
            #endregion

            #region Shoot
            if (player.controlUseItem)
            {
                if (HoldingWeapon(player))
                {
                    player.mount._abilityCooldown--;
                    if (player.mount._abilityCooldown <= -5)
                    {
                        SoundEngine.PlaySound(SoundID.Item91, player.position);
                        armRot2 += 0.1f * player.direction;
                        Vector2 gunOffset;
                        gunOffset = Main.rand.Next(3) switch
                        {
                            1 => new(7 * -player.direction, -4),
                            2 => new(5 * -player.direction, 4),
                            _ => new(0, -4),
                        };
                        Vector2 vector = player.Center + new Vector2(36 * -player.direction, -4f * player.gravDir) + gunOffset;
                        Vector2 gunRot = RedeHelper.PolarVector(10 * player.direction, Main.rand.NextFloat(-.1f, .1f) + handRot);
                        Projectile.NewProjectile(player.GetSource_Misc("Mount"), vector, gunRot, ProjectileType<SpaceMech_Bolt>(), 300, 7f, player.whoAmI);
                        player.mount._abilityCooldown = 0;
                    }
                }
                else if (HoldingPick(player) || HoldingHammer(player) || HoldingTile(player))
                {
                    if (player.IsTargetTileInItemRange(player.HeldItem))
                    {
                        player.mount._abilityCooldown--;
                        if (player.mount._abilityCooldown <= -3)
                        {
                            Tile targetTile = Framing.GetTileSafely(Player.tileTargetX, Player.tileTargetY);
                            if (HoldingPick(player))
                            {
                                if (targetTile.HasTile)
                                    PewToTile(player, ref armRot2);
                                if (player.GetBestPickaxe() != null)
                                    player.PickTile(Player.tileTargetX, Player.tileTargetY, player.GetBestPickaxe().pick);
                            }
                            if (HoldingHammer(player))
                            {
                                if (targetTile.WallType > WallID.None)
                                    PewToTile(player, ref armRot2);
                                player.PickWall(Player.tileTargetX, Player.tileTargetY, 100);
                            }
                            player.mount._abilityCooldown = 0;
                        }
                    }
                }
            }

            if (player.HeldItem.damage > 0)
            {
                player.controlUseItem = false;
                if (!player.IsInTileInteractionRange(Player.tileTargetX, Player.tileTargetY, TileReachCheckSettings.Simple) || !TileID.Sets.Torch[Framing.GetTileSafely(Player.tileTargetX, Player.tileTargetY).TileType])
                    player.controlUseTile = false;
            }
            #endregion

            #region Landing
            if (player.velocity.Y == 0 && Collision.SolidCollision(player.position - new Vector2(0, 51), player.width, player.height + 52, true))
            {
                if (player.controlUp || player.controlJump)
                {
                    for (int i = 0; i < 30; i++)
                    {
                        int d = Dust.NewDust(hitbox.BottomLeft() - new Vector2(6, 3), hitbox.Width + 12, 4, DustID.Smoke, 0, 0, 100, default, Main.rand.NextFloat(1f, 2f)); ;
                        Main.dust[d].velocity.X *= 0.1f;
                        Main.dust[d].velocity.Y -= 5;
                    }
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.MechJetJump, player.position);
                    player.position.Y -= MountData.acceleration;
                    player.velocity.Y -= MountData.jumpSpeed;
                }
                else
                {
                    if (!landed)
                    {
                        player.position = player.oldPosition;
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.MechStomp, player.position);
                        for (int i = 0; i < 30; i++)
                        {
                            int d = Dust.NewDust(hitbox.BottomLeft() - new Vector2(6, 3), hitbox.Width + 12, 4, DustID.Smoke, 0, 0, 100, default, Main.rand.NextFloat(1f, 2f)); ;
                            Main.dust[d].velocity.X *= 0.1f;
                            Main.dust[d].velocity.Y *= 0.4f;
                            Main.dust[d].velocity.Y -= 1;
                        }

                        landTimer = 0.6f;
                        landed = true;
                    }
                    else
                    {
                        feetRot = 0;
                        player.controlDown = false;
                        player.controlLeft = false;
                        player.controlRight = false;
                        player.velocity.Y = MathHelper.Min(player.velocity.Y, 0);
                        player.velocity.X = 0;
                    }
                }
            }
            else
            {
                if (!player.controlUp && !player.controlJump)
                    player.velocity.Y += player.gravity;
                if (player.gravity <= 0.25f || player.controlLeft || player.controlRight || player.controlUp || player.controlJump)
                {
                    if (soundLoop-- < -20)
                    {
                        SoundEngine.PlaySound(SoundID.Item24 with { Pitch = -1f }, player.position);
                        soundLoop = 0;
                    }
                    for (int i = 0; i < 2; i++)
                        RedeParticleManager.CreateGlowParticle(hitbox.Center() - new Vector2((18 + Main.rand.Next(4)) * player.direction, 6 + Main.rand.Next(4)) + player.velocity, new Vector2((-1 * player.direction) + Main.rand.NextFloat(-1, 1) - player.velocity.X, Main.rand.Next(3, 6)), 1, RedeParticleManager.blueThrusterColors, Main.rand.Next(10, 30), layer: Layer.BeforePlayers);
                }
                landed = false;
            }
            #endregion

            if (iconOpacity > 0)
                iconOpacity -= 0.01f;
            if (fontOpacity > 0)
                fontOpacity -= 0.004f;

            float legsRot = 0;
            if (landTimer > 0)
            {
                legsRot = (float)Math.Abs(Math.Sin(landTimer * 4) / 2) * player.direction;
                landTimer -= .1f;
            }
            armRot = armRot2 + player.velocity.X / 40 - (0.4f * -player.direction);
            handRot = -player.velocity.Y / 40 * player.direction;
            legRot = legsRot + (float)Math.Abs(player.velocity.Y) / 20 * player.direction;
            frontFootRot = feetRot + (player.velocity.Length() / 30 * player.direction);
            backFootRot = feetRot + (player.velocity.Length() / 30 * player.direction);
        }
        private static void PewToTile(Player player, ref float armRot2)
        {
            if (Main.MouseWorld.X < player.Center.X)
                player.direction = -1;
            else
                player.direction = 1;

            SoundEngine.PlaySound(SoundID.Item91, player.position);
            armRot2 += 0.1f * player.direction;
            Vector2 gunOffset;
            gunOffset = Main.rand.Next(3) switch
            {
                1 => new(7 * -player.direction, -4),
                2 => new(5 * -player.direction, 4),
                _ => new(0, -4),
            };
            Vector2 vector = player.Center + new Vector2(8 * -player.direction, -4f * player.gravDir) + gunOffset;
            int steps = (int)Vector2.Distance(vector, new Vector2(Player.tileTargetX, Player.tileTargetY) * 16) / 8;
            for (int i = 0; i < steps; i++)
            {
                Dust dust = Dust.NewDustDirect(Vector2.Lerp(vector, new Vector2(Player.tileTargetX, Player.tileTargetY) * 16, (float)i / steps), 2, 2, DustID.Electric, Scale: .5f);
                dust.velocity = vector.DirectionTo(dust.position) * 2;
                dust.noGravity = true;
            }
        }
        private float iconOpacity;
        private float fontOpacity;
        private byte iconChoice;
        private float armRot, backFootRot, frontFootRot, handRot, legRot;
        public override bool Draw(List<DrawData> playerDrawData, int drawType, Player drawPlayer, ref Texture2D texture, ref Texture2D glowTexture, ref Vector2 drawPosition, ref Rectangle frame, ref Color drawColor, ref Color glowColor, ref float rotation, ref SpriteEffects spriteEffects, ref Vector2 drawOrigin, ref float drawScale, float shadow)
        {
            if (shadow > 0)
                return false;
            if (landTimer > 0)
            {
                float offset = (float)Math.Abs(Math.Sin(landTimer * 4) / 2);
                drawPosition.Y += offset * 6;
            }

            Texture2D body = Request<Texture2D>(Texture).Value;
            Texture2D arm = Request<Texture2D>(Texture + "_Arm").Value;
            Texture2D backFoot = Request<Texture2D>(Texture + "_FootBack").Value;
            Texture2D frontFoot = Request<Texture2D>(Texture + "_FootFront").Value;
            Texture2D hand = Request<Texture2D>(Texture + "_Hand").Value;
            Texture2D leg = Request<Texture2D>(Texture + "_Leg").Value;
            var effects = drawPlayer.direction == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 origin = body.Size() / 2;
            Vector2 armPos = drawPosition - new Vector2(25 * drawPlayer.direction, 17);
            Vector2 frontLegPos = drawPosition + new Vector2(-9 * drawPlayer.direction, 5);
            Vector2 backLegPos = drawPosition + new Vector2(11 * drawPlayer.direction, 5);
            Vector2 armOrigin = new(arm.Width / 2 - 1 * drawPlayer.direction, arm.Height / 2 - 7);
            Vector2 backFootOrigin = new(backFoot.Width / 2 - 10 * drawPlayer.direction, backFoot.Height / 2 - 11);
            Vector2 frontFootOrigin = new(frontFoot.Width / 2 - 9 * drawPlayer.direction, frontFoot.Height / 2 - 11);
            Vector2 handOrigin = new(hand.Width / 2 - 14 * drawPlayer.direction, hand.Height / 2);
            Vector2 legOrigin = new(leg.Width / 2 + 3 * drawPlayer.direction, leg.Height / 2 - 6);

            //Back Leg
            playerDrawData.Add(new DrawData(leg, backLegPos, null, drawColor, rotation + legRot, legOrigin, drawScale, effects, 0));
            playerDrawData.Add(new DrawData(backFoot, backLegPos - RedeHelper.PolarVector(1, legRot) - RedeHelper.PolarVector(17, legRot - MathHelper.PiOver2), null, drawColor, rotation + backFootRot, backFootOrigin, drawScale, effects, 0));

            //Body
            playerDrawData.Add(new DrawData(body, drawPosition, null, drawColor, rotation, origin, drawScale, effects, 0));

            //Front Leg
            playerDrawData.Add(new DrawData(leg, frontLegPos, null, drawColor, rotation + legRot, legOrigin, drawScale, effects, 0));
            playerDrawData.Add(new DrawData(frontFoot, frontLegPos - RedeHelper.PolarVector(1, legRot) - RedeHelper.PolarVector(17, legRot - MathHelper.PiOver2), null, drawColor, rotation + frontFootRot, frontFootOrigin, drawScale, effects, 0));

            //Arm
            playerDrawData.Add(new DrawData(arm, armPos, null, drawColor, rotation + armRot, armOrigin, drawScale, effects, 0));
            playerDrawData.Add(new DrawData(hand, armPos + new Vector2(1, 1) - RedeHelper.PolarVector(16, armRot - MathHelper.PiOver2), null, drawColor, rotation + handRot, handOrigin, drawScale, effects, 0));

            Texture2D icons = Request<Texture2D>(Texture + "_Icons").Value;
            sbyte mode = -1;
            if (HoldingWeapon(drawPlayer))
            {
                if (iconChoice != 1)
                {
                    iconOpacity = 1;
                    iconChoice = 1;
                }
                mode = 1;
            }
            else if (HoldingPick(drawPlayer) || HoldingHammer(drawPlayer))
            {
                if (iconChoice != 2)
                {
                    iconOpacity = 1;
                    iconChoice = 2;
                }
                mode = 0;
            }
            else if (HoldingTile(drawPlayer))
            {
                if (iconChoice != 2)
                {
                    iconOpacity = 1;
                    iconChoice = 2;
                }
                mode = 2;
            }
            if (iconOpacity > 0)
                playerDrawData.Add(new DrawData(icons, drawPosition - new Vector2(0, 50), icons.Frame(1, 3, 0, mode), Color.White * iconOpacity, 0, icons.Size() / 2, drawScale, 0));
            if (fontOpacity <= 0)
                return false;

            string s = Language.GetTextValue("Mods.Redemption.NPCs.SpaceMech.PingText");
            int textLength2 = (int)FontAssets.MouseText.Value.MeasureString(s).X;
            ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, FontAssets.MouseText.Value, s, drawPosition + new Vector2(-textLength2 / 2, 80), Color.White * fontOpacity, 0, Vector2.Zero, Vector2.One);
            return false;
        }
    }
    public class AsteroidBasePointer : ModProjectile
    {
        public Point16 pingLocation;
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 18;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 300;
        }

        private float opac;
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            opac = Utils.GetLerpValue(10000, -500, player.Distance(pingLocation.ToVector2() * 16), true);

            Projectile.Center = player.MountedCenter + RedeHelper.PolarVector(600 - (600 * opac), ((pingLocation.ToVector2() * 16) - player.MountedCenter).ToRotation());
            Projectile.rotation = ((pingLocation.ToVector2() * 16) - player.MountedCenter).ToRotation();
            Projectile.direction = 1;

            Projectile.alpha++;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Texture2D glow = Request<Texture2D>("Redemption/Textures/WhiteGlow").Value;
            Vector2 drawOrigin = new(texture.Width / 2, Projectile.height / 2);
            Vector2 drawOrigin2 = new(glow.Width / 2, glow.Height / 2);
            float scale = BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, 0.1f, 0.3f, 0.1f);
            float scale2 = BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, 0.5f, 0.15f, 0.5f);
            float alpha = BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, 0.5f, 1f, 0.5f);

            Main.EntitySpriteDraw(glow, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.Cyan with { A = 0 }) * alpha * opac, Projectile.rotation, drawOrigin2, .33f, SpriteEffects.None, 0);

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.White) * alpha * opac, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.White) * 0.75f * opac, Projectile.rotation, drawOrigin, Projectile.scale + scale2, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.White) * 0.5f * opac, Projectile.rotation, drawOrigin, Projectile.scale + scale, SpriteEffects.None, 0);
            return false;
        }
    }
    public class SpaceMechPlayer : ModPlayer
    {
        public bool Active;
        public override void HideDrawLayers(PlayerDrawSet drawInfo)
        {
            if (Active && !Main.gameMenu)
            {
                foreach (PlayerDrawLayer drawLayer in PlayerDrawLayerLoader.Layers)
                {
                    if (drawLayer != PlayerDrawLayers.MountBack && drawLayer != PlayerDrawLayers.MountFront)
                        drawLayer.Hide();
                }
            }
        }
        public override void ResetEffects()
        {
            Active = false;
        }
        public override void ModifyHurt(ref Player.HurtModifiers modifiers)
        {
            if (Active)
            {
                SoundEngine.PlaySound(SoundID.NPCHit42, Player.position);
                modifiers.DisableSound();
            }
        }
    }
}