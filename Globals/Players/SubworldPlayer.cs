using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs.Debuffs;
using Redemption.Globals.Hooks;
using Redemption.NPCs.Bosses.Fool.P2;
using Redemption.NPCs.Bosses.Warden;
using Redemption.NPCs.Space;
using Redemption.Walls;
using Redemption.WorldGeneration.Misc;
using Redemption.WorldGeneration.Soulless;
using ReLogic.Utilities;
using SubworldLibrary;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.Utilities;

namespace Redemption.Globals.Players
{
    public class SubworldPlayer : ModPlayer
    {
        public bool stalkerSilence;
        public float visionAmt;
        public float candleVigRadius = 1;
        public bool handymanGrab;
        public bool candleDie;
        public int prisonKeyCount;
        public int prisonKeyCount2;
        public float zoomInterpolation;
        public bool forceZoom;

        public bool revealPrisonSegment;
        public bool revealVaultSegment;

        public bool inShadowForestLighting;
        public bool inShadowForest;
        public bool noVignette;

        public int SpaceBreathTimer;

        public int[] SoullessEvents = new int[2];

        public Point returnSpawnPoint;
        public bool useReturnSpawnPoint;

        /// <summary>
        /// [0] - Found Vault
        /// <br/>[1] - Finished Chapel Lines
        /// <br/>[2] - Finished Vault Lines
        /// <br/>[3] - Finished Joe Lines
        /// <br/>[4] - Finished Portal Lines
        /// <br/>[5] - Finished Forest Lines
        /// <br/>[6] - Finished Lift Lines
        /// <br/>[7] - Finished Portal Lines About Nirin
        /// </summary>
        public bool[] dylithDialogue = new bool[8];

        public override void ResetEffects()
        {
            if (!SubworldSystem.AnyActive<Redemption>())
                return;
            bool inForest = SoullessArea.PlayerInForest(Player);
            inShadowForest = SubworldSystem.IsActive<SoullessSub>() && inForest;
            inShadowForestLighting = inShadowForest && Framing.GetTileSafely(Main.LocalPlayer.Center.ToTileCoordinates()).WallType <= WallID.None;

            if (stalkerSilence || inForest)
                visionAmt += 0.02f;
            else
                visionAmt -= 0.05f;
            float max = SoullessArea.soullessInts[2] is 1 ? 1f : 2f;
            if (inForest)
                max = .2f;
            visionAmt = MathHelper.Clamp(visionAmt, 0, max);
            stalkerSilence = false;
            handymanGrab = false;
            noVignette = false;
            candleVigRadius = 1;
        }
        public override void Initialize()
        {
            prisonKeyCount = 0;
            prisonKeyCount2 = 0;
            revealPrisonSegment = false;
            revealVaultSegment = false;

            for (int k = 0; k < SoullessEvents.Length; k++)
                SoullessEvents[k] = 0;
            for (int k = 0; k < dylithDialogue.Length; k++)
                dylithDialogue[k] = false;
        }
        public override void UpdateDead()
        {
            forceZoom = false;
            handymanGrab = false;
            candleVigRadius = 1;
            candleDie = false;
        }
        public override void PostUpdateMiscEffects()
        {
            //Main.NewText((int)Main.MouseWorld.X / 16 + " " + (int)Main.MouseWorld.Y / 16);
            if (SubworldSystem.Current == null)
                return;

            if (SubworldSystem.IsActive<CSub>())
            {
                Player.noBuilding = true;
                Player.controlUseItem = false;
                Player.controlUseTile = false;
                Player.RedemptionScreen().lockScreen = true;
                Player.RedemptionScreen().ScreenFocusPosition = new Vector2(100, 99) * 16;
                Player.RedemptionScreen().interpolantTimer = 100;
            }
            if (SubworldSystem.IsActive<SoullessSub>())
            {
                // Makes the camera zoom in while in front of tiles in the Shadow Forest, beyond the tree that has the candle gate so it only zooms in for cabins and stuff
                Tile wall = Framing.GetTileSafely(Main.LocalPlayer.Center.ToTileCoordinates());
                bool shadowForestCondition = Player.position.X > (888 + SoullessArea.Offset.X) * 16 && wall.WallType > WallID.None && wall.WallType != WallType<ShadestoneWallTile>() && wall.WallType != WallID.EchoWall && SoullessArea.PlayerInForest(Main.LocalPlayer);

                if (shadowForestCondition || forceZoom)
                {
                    if (zoomInterpolation < 1)
                        zoomInterpolation += .01f;
                }
                else
                {
                    if (zoomInterpolation > 0)
                        zoomInterpolation -= .01f;
                }
            }
            forceZoom = false;
        }

        public override void Load()
        {
            if (Main.dedServ)
                return;

            PlayerEvents.PreDrawEvent += Shadow_PreDrawEvent;
        }
        public override void Unload()
        {
            if (Main.dedServ)
                return;

            PlayerEvents.PreDrawEvent -= Shadow_PreDrawEvent;
        }

        private void Shadow_PreDrawEvent(Player player, SpriteBatch spriteBatch, ref bool hideNormalDraw)
        {
            if (!PlayerTarget.canUseTarget)
                return;
            if (!SubworldSystem.IsActive<SoullessSub>() || !SoullessArea.PlayerInForest(player))
                return;

            GraphicsDevice gD = Main.graphics.GraphicsDevice;
            Texture2D target = PlayerTarget.Target;

            bool active = player.active && !player.outOfRange && !player.dead;
            if (Main.dedServ || spriteBatch == null || gD == null || target == null || !active)
                return;

            spriteBatch.End();
            spriteBatch.Begin(default, default, Main.DefaultSamplerState, default, RasterizerState.CullNone, default, Main.GameViewMatrix.ZoomMatrix);

            spriteBatch.Draw(target, PlayerTarget.getPlayerTargetPosition(player.whoAmI), PlayerTarget.getPlayerTargetSourceRectangle(player.whoAmI), Color.Black);

            spriteBatch.End();
            spriteBatch.Begin(default, default, Main.DefaultSamplerState, default, Main.Rasterizer, default, Main.GameViewMatrix.TransformationMatrix);

            hideNormalDraw = true;
        }

        readonly int[] bannedWaterItems = new int[]
        {
            ItemID.BottomlessBucket,
            ItemID.BottomlessHoneyBucket,
            ItemID.BottomlessLavaBucket,
            ItemID.BottomlessShimmerBucket,
            ItemID.EmptyBucket,
            ItemID.HoneyBucket,
            ItemID.LavaBucket,
            ItemID.WaterBucket,
            ItemID.SuperAbsorbantSponge,
            ItemID.UltraAbsorbantSponge,
            ItemID.WetBomb,
            ItemID.DryBomb,
            ItemID.HoneyBomb,
            ItemID.LavaBomb,
        };
        public override void UpdateEquips()
        {
            if (SubworldSystem.Current == null)
                return;

            if (SubworldSystem.IsActive<SoullessSub>())
            {
                Player.InfoAccMechShowWires = false;
                if (Player.InModBiome<SoullessBiome>())
                {
                    Player.RemoveSpawn();

                    Player.waterWalk = false;
                    Player.waterWalk2 = false;
                }
                if (SoullessArea.PlayerInCandleZone(Player) && (!inShadowForest || SoullessArea.soullessInts[3] <= 2))
                {
                    if (!ItemID.Sets.Torches[Player.HeldItem.type] && !Player.Hitbox.Intersects(SoullessArea.candleZoneTemple))
                        Player.noBuilding = true;
                    if (bannedWaterItems.Any(x => x == Player.HeldItem.type))
                        Player.controlUseItem = false;
                }
                Rectangle platformingAqua = SoullessArea.candleZoneAqua;
                platformingAqua.Height -= 186 * 16;
                platformingAqua.Width -= 20 * 16;
                if (Player.Hitbox.Intersects(platformingAqua))
                {
                    if (Player.mount.CanFly())
                        Player.mount.Dismount(Player);
                    Player.wingTime = 0;
                    Player.wings = 0;
                    Player.wingsLogic = 0;
                    Player.rocketBoots = 0;
                    Player.sandStorm = false;
                    Player.blockExtraJumps = true;
                    Player.controlHook = false;
                }
                if (inShadowForest)
                {
                    if (Player.mount.CanFly())
                        Player.mount.Dismount(Player);

                    Player.empressBrooch = false;

                    Player.wingTimeMax /= 8;
                    if (Player.wingTime > Player.wingTimeMax)
                        Player.wingTime = Player.wingTimeMax;
                }
            }
            if (stalkerSilence)
            {
                if (Player.mount.CanFly())
                    Player.mount.Dismount(Player);
                Player.wings = 0;
                Player.wingsLogic = 0;
                if (!ItemID.Sets.Torches[Player.HeldItem.type] && Player.HeldItem.pick == 0)
                    Player.noBuilding = true;
                if (!inShadowForest && Player.HeldItem.damage > 0 && Player.HeldItem.pick == 0)
                    Player.controlUseItem = false;
                Player.controlHook = false;
                Player.slowFall = false;
                Player.gravControl = false;
                Player.gravControl2 = false;
            }
            if (Player.InModBiome<InnerSewerBiome>())
            {
                if (bannedWaterItems.Any(x => x == Player.HeldItem.type))
                    Player.controlUseItem = false;
            }
        }
        public override bool CanBeTeleportedTo(Vector2 teleportPosition, string context)
        {
            if (Player.InModBiome<InnerSewerBiome>())
                return false;
            return base.CanBeTeleportedTo(teleportPosition, context);
        }
        public override void PreUpdate()
        {
            if (SubworldSystem.Current == null)
                return;

            // If Stalker sequence is active and the player is below the broken lift
            if (SoullessEvents[0] is 0 && SoullessArea.soullessInts[1] is 4 && Player.position.Y < (970 + SoullessArea.Offset.Y) * 16)
                SoullessEvents[0] = 1;
            // If in second Stalker Zone and prison sequence isn't complete
            if (SoullessEvents[0] < 2 && SoullessArea.soullessInts[1] <= 7 && Player.Hitbox.Intersects(SoullessArea.stalkerZone2))
                SoullessEvents[0] = 2;

            // If in Ruined Kingdom's Keep prison, reveal it
            if (!revealPrisonSegment && Player.Hitbox.Intersects(KingdomArea.keepPrisonArea))
                revealPrisonSegment = true;

            // If in Ruined Kingdom's Keep vault, reveal it
            if (!revealVaultSegment && Player.Hitbox.Intersects(KingdomArea.keepVaultArea))
                revealVaultSegment = true;

            if (SubworldSystem.IsActive<SoullessSub>())
            {
                if (!Player.dead && !RedeBossDowned.downedFool && (Player.Hitbox.Intersects(KingdomArea.alrokArena) || Player.Hitbox.Intersects(KingdomArea.minesForgeArea) || KingdomArea.PlayerInKeep(Player)) && !NPC.AnyNPCs(NPCType<FoolBoss_P2>()))
                {
                    if (!Player.RedemptionPlayerBuff().foolHex && Main.myPlayer == Player.whoAmI)
                    {
                        // Spawn effect
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 4;

                        SoundEngine.PlaySound(SoundID.Item69);
                        SoundEngine.PlaySound(CustomSounds.StoneAura);
                        for (int i = 0; i < 15; i++)
                        {
                            Dust.NewDust(Player.position, Player.width, Player.height, DustID.Firework_Green, Scale: .6f);
                            int d = Dust.NewDust(Player.position, Player.width, Player.height, DustID.GemEmerald, Scale: 1);
                            Main.dust[d].velocity.X = 0;
                            Main.dust[d].velocity.Y = -Main.rand.NextFloat(3, 6);
                        }
                    }
                    Player.AddBuff(BuffType<SwordCurseDebuff>(), 10);
                }
                if (Player.Hitbox.Intersects(SoullessArea.SilenceAreas[0]) || (Player.Hitbox.Intersects(SoullessArea.SilenceAreas[1]) && !Player.InModBiome<RuinedKingdomBiome>()))
                    RedeSystem.Silence = true;
            }
            #region Deep Space
            if (Player.position.Y >= 16210 && Player.InModBiome<SpaceBiome>() && Player.whoAmI == Main.myPlayer)
            {
                int damage = 8;
                Player.AddBuff(BuffID.Obstructed, 3);
                Player.statLife -= damage;
                NetMessage.SendData(MessageID.SpiritHeal, -1, -1, null, Player.whoAmI, -damage, 0f, 0f, 0, 0, 0);
                if (Player.statLife <= 0)
                    Player.KillMe(PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.Redemption.StatusMessage.Death.DeepSpace" + (Main.rand.Next(9) + 1), Player.name)), 10, 0, false);
            }
            if (Player.InModBiome<SpaceBiome>() && Player.whoAmI == Main.myPlayer)
            {
                Player.accDepthMeter = 0;

                Point point = Player.Center.ToTileCoordinates();
                ushort wallType = Framing.GetTileSafely(point.X, point.Y).WallType;
                if (wallType != WallType<SlayerShipPanelWallTile>() && wallType != WallID.MartianConduit && wallType != WallID.Glass && wallType != WallType<DangerTapeWall2Tile>())
                {
                    Player.gravity /= 20;
                    if (Player.mount.Type != MountType<SpaceMech_Mount>())
                    {
                        Player.breath -= 3;
                        int airCD = 1;
                        if (Player.accDivingHelm || Player.IsRadiationProtected())
                            airCD = 2;
                        if (++SpaceBreathTimer % airCD == 0)
                        {
                            SpaceBreathTimer = 0;
                            Player.breath--;
                        }
                        if (Player.breath < -5)
                        {
                            Player.lifeRegen = 0;
                            Player.lifeRegenTime = 0;
                            Player.breath = -5;
                            Player.statLife -= 2;
                            NetMessage.SendData(MessageID.SpiritHeal, -1, -1, null, Player.whoAmI, -2, 0f, 0f, 0, 0, 0);
                            if (Player.statLife <= 0)
                            {
                                Player.statLife = 0;
                                PlayerDeathReason damageSource = PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.Redemption.StatusMessage.Death.DeepSpace" + (Main.rand.Next(9) + 1), Player.name));
                                Player.KillMe(damageSource, 10.0, 0);
                            }
                        }
                    }
                }
            }
            #endregion
        }
        public override void OnRespawn()
        {
            if (Player.InModBiome<SpaceBiome>())
                SubworldSystem.Exit();
        }

        public static readonly SoundStyle SoullessLoopSound = new("Redemption/Sounds/Ambient/SoullessAmbient") { Type = SoundType.Ambient };
        private SlotId soullessLoopSoundSlot;
        private float soullessEffectIntensity;
        public override void PostUpdate()
        {
            if (SubworldSystem.Current == null)
                return;

            if (Player.whoAmI != Main.myPlayer)
                return;

            float soullessEffectPitch = 0f;
            if (SubworldSystem.IsActive<SoullessSub>() && Player.InModBiome<SoullessBiome>())
            {
                if (SoullessArea.InSilenceArea(Player.Hitbox))
                    soullessEffectIntensity = 0;
                else
                {
                    if (!Main.dedServ && SoullessArea.soullessInts[2] == 0 && Main.rand.NextBool(20000) && !NPC.AnyNPCs(NPCType<Warden_Saved>()))
                        SoundEngine.PlaySound(CustomSounds.SoullessNoise);
                    if (stalkerSilence)
                    {
                        soullessEffectIntensity = MathHelper.Min(0.05f, Main.ambientVolume);
                        soullessEffectPitch = -0.5f;
                    }
                    else
                        soullessEffectIntensity = Main.ambientVolume;
                }
            }
            else
                soullessEffectIntensity = 0;
            CustomSounds.UpdateLoopingSound(ref soullessLoopSoundSlot, SoullessLoopSound, soullessEffectIntensity, soullessEffectPitch);
        }

        public override void SaveData(TagCompound tag)
        {
            var saveS = new List<string>();
            if (revealPrisonSegment) saveS.Add("revealPrisonSegment");
            if (revealVaultSegment) saveS.Add("revealVaultSegment");

            for (int i = 0; i < dylithDialogue.Length; i++)
            {
                if (dylithDialogue[i]) saveS.Add("dylithDialogue" + i);
            }


            tag["saveS"] = saveS;

            for (int k = 0; k < SoullessEvents.Length; k++)
                tag["SoullessEvent" + k] = SoullessEvents[k];

            tag["prisonKeyCount"] = prisonKeyCount;
            tag["prisonKeyCount2"] = prisonKeyCount2;
        }

        public override void LoadData(TagCompound tag)
        {
            var saveS = tag.GetList<string>("saveS");
            revealPrisonSegment = saveS.Contains("revealPrisonSegment");
            revealVaultSegment = saveS.Contains("revealVaultSegment");

            for (int k = 0; k < dylithDialogue.Length; k++)
                dylithDialogue[k] = saveS.Contains("dylithDialogue" + k);

            for (int k = 0; k < SoullessEvents.Length; k++)
                SoullessEvents[k] = tag.GetInt("SoullessEvents" + k);

            prisonKeyCount = tag.GetInt("prisonKeyCount");
            prisonKeyCount2 = tag.GetInt("prisonKeyCount2");
        }
    }
    public class PlayerTransition : ModPlayer
    {
        private string subworld;
        private bool active;
        private bool activePos;
        private bool noFrozen;
        private Vector2 newPos;
        private int timer;
        private bool waiting;

        public void ActivateTransition(string newSubworld)
        {
            FadeEffect.ResetFade();
            if (!FadeEffect.IsFading)
                FadeEffect.StartFadeOut(0.08, selfDraw: true, true);

            subworld = newSubworld;
            active = true;
        }
        private void UpdateTransition()
        {
            if (!active)
                return;

            if (FadeEffect.CurrentFade <= .01)
            {
                if (SubworldSystem.IsActive(GetSubworld()))
                {
                    SubworldSystem.Exit();
                    active = false;
                    return;
                }
                else
                {
                    Main.rand = new UnifiedRandom();
                    SubworldSystem.Enter(GetSubworld());
                    Main.BlackFadeIn = 255;
                    active = false;
                }
            }
        }
        public void ActivatePosTransition(Vector2 newPosition, int newTimer = 0, bool noFreeze = false)
        {
            if (activePos)
                return;
            FadeEffect.ResetFade();
            if (!FadeEffect.IsFading)
                FadeEffect.StartFadeOut(0.08, selfDraw: true);

            timer = newTimer;
            newPos = newPosition;
            noFrozen = noFreeze;
            activePos = true;
        }
        private void UpdatePosTransition()
        {
            if (!activePos)
                return;

            Player.fallStart = (int)(Player.position.Y / 16);
            Player.RedemptionPlayerBuff().HidePlayerStunVisual = true;

            if (!noFrozen)
            {
                Player.position = Player.oldPosition;
                Player.AddBuff(BuffType<StunnedDebuff>(), 1);
            }
            if (!waiting)
            {
                if (FadeEffect.CurrentFade <= .01)
                {
                    if (timer > 0)
                        waiting = true;
                    FadeEffect.StartFadeIn(0.08, selfDraw: true);
                    Player.position = newPos;
                    if (timer <= 0)
                    {
                        activePos = false;
                    }
                }
            }
            else
            {
                Main.BlackFadeIn = 260;
                FadeEffect.StartFadeIn(0.002, selfDraw: true);
                if (timer-- <= 0)
                {
                    FadeEffect.StartFadeIn(0.08, selfDraw: true);

                    waiting = false;
                    activePos = false;
                }
            }
        }
        public string GetSubworld() => "Redemption/" + subworld;
        public override void PostUpdateMiscEffects()
        {
            UpdateTransition();
            UpdatePosTransition();
        }
    }
}