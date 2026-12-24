using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Core;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Projectiles.Hostile;
using Redemption.Tiles.Furniture.Bastion;
using Redemption.WorldGeneration;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.UI;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace Redemption.NPCs.Bastion.ObsidianWatcher;

public partial class ObsidianWatcher
{
    public enum State : byte
    {
        Start,
        Idle,
        Guard,
        Dash,
        Spin,
        MagicG,
        MagicA,
        Stab,
        Slam,
        Death,
        Despawn
    }

    private bool Grounded
    {
	    get
	    {
		    var platform = false;
		    for (var i = -2; i < 3; i++)
		    {
			    var x = (int)NPC.Bottom.X / 16 + i;
			    var y = (int)NPC.Bottom.Y / 16;
			    if (!WorldGen.InWorld(x, y))
				    continue;

			    if (TileID.Sets.Platforms[Main.tile[x, y].TileType] && !Main.tile[x, y].IsActuated && Main.tile[x, y].HasTile)
				    platform = true;
		    }

		    if (!NPC.noTileCollide && !CanFallThroughPlatforms().Value && platform)
			    return NPC.oldPosition == NPC.position && NPC.velocity.Y is >= 0 and < 1;

		    return NPC.velocity.Y == 0f
		           || !Collision.CanHitLine(NPC.position, NPC.width, NPC.height, NPC.BottomLeft + new Vector2(0, 2), NPC.width, 2)
		           || Collision.SolidCollision(NPC.BottomLeft - new Vector2(0, 2), NPC.width, 6, !CanFallThroughPlatforms().Value);
	    }
    }

    private WeightedRandom<State> PossibleStates => new(Main.rand,
	    new Tuple<State, double>(State.Dash, 1.8),
	    new Tuple<State, double>(State.Spin, 1.3),
        new Tuple<State, double>(State.MagicG, 2),
	    new Tuple<State, double>(State.MagicA, 1.5),
	    new Tuple<State, double>(State.Stab, 0.6),
	    new Tuple<State, double>(State.Slam, 11));

    private void SwitchState()
    {
        SwitchAnimationState(Flying ? Animation.Air : Animation.Idle);
        if (!Main.IsMpClient)
        {
	        var distX = MathF.Abs(NPC.Center.X - Player.Center.X);
	        
            var atts = 0;
            do
            {
                NextState = PossibleStates.Get();
            } while (NextState == AIState && AIState != State.Slam && atts++ < 1000);

            if (NPC.life < NPC.lifeMax / 2 && !Flying && !Empowered && Main.rand.NextBool(NPC.life < NPC.lifeMax / 4 ? 2 : 4) && distX < 400)
            {
	            NPC.velocity.X = 0f;
	            AIState = State.Guard;
            }
            else
            {
	            AIState = State.Idle;
            }
        }

        if (Empowered)
        {
	        RedeDraw.SpawnRing(NPC.Center, demon_purple * 0.4f, 0.3f);
	        SoundEngine.PlaySound(SoundID.DD2_WitherBeastAuraPulse with { Pitch = -0.3f }, NPC.Center);

	        Empowered = false;
        }
        
        AITimer = 0;
        SecondaryTimer = 0;
        afterImageOpacity = 0;
        NPC.netUpdate = true;
    }

    private void SwitchSubstate(int? newState = null)
    {
        AITimer = 0;
        SecondaryTimer = newState ?? SecondaryTimer + 1;
        NPC.netUpdate = true;
    }

    private void TakeOff()
    {
        SwitchAnimationState(Grounded ? Animation.TakeOff : Animation.Air);

        if (Grounded)
        {
            SoundEngine.PlaySound(SoundID.DD2_GhastlyGlaiveImpactGhost, NPC.Center);
            for (var i = 0; i < 15; i++)
                Dust.NewDustPerfect(NPC.Bottom + new Vector2(Main.rand.NextFloat(-NPC.width, NPC.width), Main.rand.NextFloat(-4, 4)), DustID.Torch, new Vector2(NPC.direction * Main.rand.NextFloat(1, 5), Main.rand.NextFloat(-10, -1)), Scale: 2f).noGravity = true;
        }

        NPC.velocity.Y -= 7;
        NPC.noGravity = true;
        Flying = true;
    }

    private Vector2 flightTarget;

    private void FlyTo(Vector2 position)
    {
	    var distY = NPC.Center.Y - flightTarget.Y;
        NPC.velocity.Y = MathHelper.Lerp(NPC.velocity.Y, distY < -100 ? 5f : 2.4f, 0.1f);
        if (distY > -140)
        {
	        var interval = 30;

	        if (AITimer % interval == 0)
	        {
		        flightTarget = position;
		        NPC.netUpdate = true;
		        NPC.frameCounter = 0;
	        }

	        if ((int)AITimer % interval == 5)
	        {
		        NPC.velocity.X = (NPC.Center.X > position.X ? -1 : 1) * 5;

		        NPC.velocity.Y -= 7.5f + (!Collision.CanHitLine(NPC.position, NPC.width, NPC.height, NPC.Left, NPC.width, NPC.height) ? 5 : 0);
	        }
        }

        if (MathF.Abs(NPC.Center.X - position.X) < 100 && MathF.Abs(NPC.velocity.X) >= 1f)
            NPC.velocity.X *= 0.98f;
    }

    public override bool? CanFallThroughPlatforms() => AIState == State.Start || Flying || (!Flying && NPC.Bottom.Y < Player.Bottom.Y - 20);

    static void FocusCamera(Vector2 pos)
    {
        ScreenPlayer.CutsceneLock(Main.LocalPlayer, pos, ScreenPlayer.CutscenePriority.Max, 3000, 3000, 3000);
    }

    private void DoStart()
    {
        if (SecondaryTimer < 1 && Main.tile[NPC.Center.ToTileCoordinates().X, NPC.Bottom.ToTileCoordinates().Y - 1].TileType != TileType<ObsidianTombTile>())
        {
            AIState = State.Idle;
            NPC.netUpdate = true;
            return;
        }

        var direction = RedeGen.bastionLeftSide ? -1 : 1;
        if (!BastionArea.obsidianTombOpened)
            switch (SecondaryTimer)
            {
                case 0:
                    NPC.localAI[1] = NPC.Center.Y;
                    cachedPosition = Player.position;
                    NPC.behindTiles = true;
                    NPC.noGravity = true;
                    Flying = true;
                    PunchCameraModifier camPunch = new(NPC.Center, new Vector2(0, -1), 20f, 3f, 40, 1600f, "OW");
                    Main.instance.CameraModifiers.Add(camPunch);
                    NPC.direction = Player.Center.X > NPC.Center.X ? 1 : -1;
                    NPC.velocity = new Vector2(0, -5);

                    SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, NPC.position);
                    SoundEngine.PlaySound(SoundID.DD2_ExplosiveTrapExplode.WithPitchOffset(-1), NPC.position);

                    SwitchAnimationState(Animation.Air);
                    SwitchSubstate();
                    break;

                case 1:
                    NPC.behindTiles = false;
                    NPC.noTileCollide = false;
                    Flying = false;

                    if (!Grounded)
                    {
                        NPC.velocity.Y += MathHelper.SmoothStep(0.2f, 0.7f, MathHelper.Clamp(AITimer / 50f, 0, 1));
                    }
                    else
                    {
                        NPC.noGravity = false;
                        SwitchAnimationState(Animation.Land);
                        SwitchSubstate();
                    }

                    break;

                case 2:
                    var length = 80 + 120 + 220 + 180;

                    // DIALOGUE
                    if ((int)AITimer == 80)
                    {
                        //SoundEngine.PlayReverberatedSound(SoundID.NPCHit21 with { Pitch = -0.56f, PitchVariance = 0.05f, Volume = 0.85f }, 1f, NPC.Center);
                        SoundEngine.PlaySound(SoundID.NPCHit21 with { Pitch = -0.56f, PitchVariance = 0.05f, Volume = 0.85f }, NPC.Center);

                        AdvancedPopupRequest fireText = new();
                        fireText.Text = Mod.GetLocalization("Cutscene.ObsidianWatcher.Intro0").Value;
                        fireText.DurationInFrames = 80;
                        fireText.Color = Color.OrangeRed;
                        fireText.Velocity = new Vector2(0, -3);
                        PopupText.NewText(fireText, NPC.Top);
                    }
                    if ((int)AITimer == 80 + 120)
                    {
                        //SoundEngine.PlayReverberatedSound(SoundID.NPCHit21 with { Pitch = -0.56f, PitchVariance = 0.05f, Volume = 0.85f }, 1f, NPC.Center);
                        SoundEngine.PlaySound(SoundID.NPCHit21 with { Pitch = -0.56f, PitchVariance = 0.05f, Volume = 0.85f }, NPC.Center);

                        AdvancedPopupRequest fireText = new();
                        fireText.Text = Mod.GetLocalization("Cutscene.ObsidianWatcher.Intro1").Value;
                        fireText.DurationInFrames = 180;
                        fireText.Color = Color.OrangeRed;
                        fireText.Velocity = new Vector2(0, -3);
                        PopupText.NewText(fireText, NPC.Top);
                    }
                    if ((int)AITimer == 80 + 120 + 220)
                    {
                        //SoundEngine.PlayReverberatedSound(SoundID.NPCHit21 with { Pitch = -0.56f, PitchVariance = 0.05f, Volume = 0.85f }, 1f, NPC.Center);
                        SoundEngine.PlaySound(SoundID.NPCHit21 with { Pitch = -0.56f, PitchVariance = 0.05f, Volume = 0.85f }, NPC.Center);

                        AdvancedPopupRequest fireText = new();
                        fireText.Text = Mod.GetLocalization("Cutscene.ObsidianWatcher.Intro2").Value;
                        fireText.DurationInFrames = 180;
                        fireText.Color = Color.OrangeRed;
                        fireText.Velocity = new Vector2(0, -3);
                        PopupText.NewText(fireText, NPC.Top);
                    }

                    FocusCamera(Vector2.Lerp(Main.LocalPlayer.Center, NPC.Center, MathHelper.SmoothStep(0, 1f, AITimer / 80f)));
                    if (AITimer > length)
                    {
                        SwitchAnimationState(Animation.Guard);
                        SwitchSubstate();
                    }

                    break;
            }

        switch (SecondaryTimer)
        {
            case 0:
                if (BastionArea.obsidianTombOpened)
                {
                    if (Player.DistanceSQ(NPC.Center) >= 160 * 160)
                    {
                        NPC.dontTakeDamage = true;
                        NPC.boss = false;
                        break;
                    }
                    
                    EmoteBubble.NewBubble(EmoteID.EmotionAlert, new WorldUIAnchor(NPC), 50);

                    NPC.boss = true;
                    NPC.localAI[1] = NPC.Center.Y;
                    NPC.behindTiles = false;
                    NPC.noTileCollide = false;
                    Flying = false;
                    NPC.direction = Player.Center.X > NPC.Center.X ? 1 : -1;
                    cachedPosition = Player.position;
                    SwitchSubstate(3);
                }

                break;

            case 3:
                if (BastionArea.obsidianTombOpened && AITimer > 30 && AnimationState != Animation.Guard)
                    SwitchAnimationState(Animation.Guard);

                FocusCamera(BastionArea.obsidianTombOpened ? Vector2.Lerp(Player.Center, NPC.Center, MathHelper.SmoothStep(0, 1, AITimer / 60f)) : NPC.Center);

                if (AITimer > (BastionArea.obsidianTombOpened ? 60 : 20))
                {
                    TakeOff();
                    NPC.noTileCollide = true;
                    NPC.velocity = NPC.DirectionTo(Player.Center) * 16f;
                    SwitchSubstate();
                }

                break;

            case 4:
	            BastionArea.obsidianTombOpened = true;
	            if (Main.netMode == NetmodeID.Server)
		            NetMessage.SendData(MessageID.WorldData);
	            
                if (AITimer < 30f)
                    FocusCamera(Vector2.Lerp(Player.Center, NPC.Center, MathHelper.SmoothStep(1, 0, MathHelper.Clamp(AITimer / 30f, 0, 1))));

                NPC.velocity.X *= 0.98f;
                if (Player.Distance(NPC.Center) < 32f || AITimer > 100)
                {
                    if (!RedeGen.bastionLeftSide ? NPC.velocity.X < 0 : NPC.velocity.X > 0)
                        NPC.velocity.X = 0;

                    NPC.velocity.X = MathHelper.Clamp(NPC.velocity.X, -12f, 12f);

                    NPC.direction = direction;
                    SwitchAnimationState(Animation.Dash);
                    SwitchSubstate();
                }

                break;

            case 5:
                FocusCamera(Player.Center);
                if (MathF.Abs(NPC.velocity.X) < 6f)
                    NPC.velocity.X += NPC.direction;
                if (NPC.velocity.Y < 16f)
                    NPC.velocity.Y += MathHelper.SmoothStep(0.3f, 1f, MathHelper.Clamp(AITimer / 40f, 0, 1f));
                cachedPosition = NPC.Center + new Vector2(8, 0).RotatedBy(NPC.velocity.ToRotation());

                if (NPC.Center.Y > NPC.localAI[1] + 16 * 15)
                {
                    NPC.noTileCollide = false;

                    if (Grounded)
                    {
                        SoundEngine.PlaySound(SoundID.Item89, NPC.Center);
                        for (var i = 0; i < 15; i++)
                        {
                            Dust.NewDustPerfect(NPC.Bottom + new Vector2(-NPC.direction * Main.rand.NextFloat(NPC.width), Main.rand.NextFloat(-4, 4)), DustID.Torch, new Vector2(-NPC.direction * Main.rand.NextFloat(1, 7), Main.rand.NextFloat(-10, -1)), Scale: 2f).noGravity = true;
                            Dust.NewDustPerfect(NPC.Bottom + new Vector2(NPC.width * Main.rand.NextFloat(-1f, 1f), Main.rand.NextFloat(-4, 4)), DustID.Smoke, new Vector2(Main.rand.NextFloat(-7, 7), Main.rand.NextFloat(-10, -1)), Scale: 2f).noGravity = true;
                        }

                        Collision.HitTiles(NPC.position, NPC.velocity, NPC.width, NPC.height + 4);

                        var camPunch = new PunchCameraModifier(NPC.Center, new Vector2(0, -1), 30f, 3f, 40, 1600f, "OW");
                        Main.instance.CameraModifiers.Add(camPunch);

                        Flying = false;
                        NPC.noGravity = false;
                        NPC.velocity = Vector2.Zero;
                        Player.velocity = new Vector2(NPC.direction * 15, -8f);
                        NPC.behindTiles = true;
                        SwitchAnimationState(Animation.Stab);
                        SwitchSubstate();
                    }
                }

                break;

            case 6:
                if (AITimer < 40f)
                    FocusCamera(Player.Center);
                while (!Collision.CanHitLine(NPC.position, NPC.width, NPC.height, NPC.Left, NPC.width, NPC.height - 8))
                    NPC.Center -= new Vector2(0, 16);

                var length = 120f;
                var factor = MathHelper.SmoothStep(0, 1f, AITimer / length);
                for (var i = 0; i < 1 + 4 * factor; i++) RedeParticleManager.CreateEmberBurstParticle(NPC.Bottom + new Vector2(Main.rand.NextFloat(-170, 170) * (2f - factor * 1.5f), 0), new Vector2(0, Main.rand.NextFloat(-10, -2)), 1.2f, Color.White * factor, Color.OrangeRed * factor * 0.5f, demon_purple * 0.5f, 20);

                if (AITimer < length - 20f)
                    for (var i = 0; i < 1 + 4 * factor; i++)
                    {
                        var pos = NPC.Center - new Vector2(0, Main.rand.NextFloat(125, 300)).RotatedByRandom(1.4f + factor);

                        RedeParticleManager.CreateChargeParticle(pos, NPC.Center + Main.rand.NextVector2Circular(4, 4), 2f, Color.Lerp(Color.OrangeRed, demon_purple, Main.rand.NextFloat()), 15, NPC);
                    }


                if (AITimer > length - 60 && AITimer <= length - 55 && !Main.IsMpClient)
                    for (var i = -1; i < 2; i += 2)
	                    NPCHelper.Shoot(NPC, NPC.Center + new Vector2((AITimer - (length - 60)) * 50 * i, 0), ProjectileType<ObsidianWatcher_Beam>(), Damage, Vector2.Zero, ai2: MathHelper.SmoothStep(140, -80, (AITimer - (length - 60)) / 5f));

                if ((int)AITimer == (int)length - 20)
                {
                    SoundEngine.PlaySound(SoundID.Item4 with { Pitch = 0.5f, MaxInstances = 4 }, NPC.Center);
                    RedeDraw.SpawnWarningSign(NPC.Center, Color.OrangeRed, new Vector2(0, -20), ringScale: 0);
                    RedeDraw.SpawnWarningSign(NPC.Center, demon_purple, new Vector2(0, -20), ringScale: 0);
                }

                if (AITimer < length - 5)
                {
                    Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 1 + factor * 2;
                }

                if (AITimer > length)
                {
                    SwitchAnimationState(Animation.StabPull);
                    SoundEngine.PlaySound(SoundID.Item20, NPC.Center);
                    SoundEngine.PlaySound(SoundID.DD2_BetsyFireballImpact, NPC.Center);

                    RedeHelper.PlayerRadiusDamage(120, NPC, NPCHelper.HostileProjDamageInc(Damage), 1);

                    Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 40;

                    RedeDraw.SpawnWarningSign(NPC.Center, demon_purple * 0.35f, Vector2.Zero, 0, 27f);

                    for (var i = 0; i < 120; i++)
                        RedeParticleManager.CreateChargeParticle(NPC.Center, NPC.Center + Main.rand.NextVector2Unit() * Main.rand.NextFloat(400, 1200), Main.rand.NextFloat(2.2f, 3f), Color.Lerp(demon_purple, Color.White, Main.rand.NextFloat(0.7f)), Main.rand.Next(15, 35), NPC);

                    for (var i = 0; i < 200; i++)
                        RedeParticleManager.CreateEmberBurstParticle(NPC.Center, Main.rand.NextVector2Circular(45, 45), Main.rand.NextFloat(1, 2), Color.White, Color.OrangeRed, demon_purple, Main.rand.Next(20, 50), Main.rand.NextFloat(0.9f, 0.99f));

                    SwitchSubstate();
                }

                break;

            case 7:
                length = 100f;

                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 1f - AITimer / length;

                if (AITimer > length)
                {
                    NPC.localAI[1] = 0;
                    SwitchState();
                }

                break;
        }

        var shouldSetCachedPos = cachedPosition.Distance(Player.Center) > 1000;
        if (shouldSetCachedPos && (int)SecondaryTimer != 5) cachedPosition = Player.position;
        if ((int)SecondaryTimer is 1 or 2 or 3 or 4 or 5 && !shouldSetCachedPos)
        {
            Player.channel = false;
            Player.position = SecondaryTimer <= 4 ? new Vector2(cachedPosition.X, Player.position.Y) : cachedPosition;
            Player.direction = -NPC.direction;
            Player.AddBuff(BuffType<StunnedDebuff>(), 40);
            Player.RedemptionPlayerBuff().HidePlayerStunVisual = true;
            if (Player.statLife < 1)
                Player.statLife = 1;
        }

        return;
    }

    private void DoDeath()
    {
        NPC.rotation = 0;
        switch (SecondaryTimer)
        {
            case 0:
                SoundEngine.PlaySound(SoundID.Item20, NPC.Center);
                SoundEngine.PlaySound(SoundID.DD2_BetsyFireballImpact, NPC.Center);
                SoundEngine.PlaySound(CustomSounds.GuardBreak.WithPitchOffset(-0.1f), NPC.Center);

                Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20;

                RedeDraw.SpawnWarningSign(NPC.Center, demon_purple * 0.35f, Vector2.Zero, 0, 23f);

                for (var i = 0; i < 60; i++)
                    RedeParticleManager.CreateChargeParticle(NPC.Center, NPC.Center + Main.rand.NextVector2Unit() * Main.rand.NextFloat(300, 500), 2.2f, Color.Lerp(demon_purple, Color.White, Main.rand.NextFloat(0.7f)), Main.rand.Next(15, 35), NPC);

                for (var i = 0; i < 80; i++)
                    RedeParticleManager.CreateEmberBurstParticle(NPC.Center, Main.rand.NextVector2Circular(25, 25), 1.2f, Color.White, Color.OrangeRed, demon_purple, Main.rand.Next(20, 50), Main.rand.NextFloat(0.9f, 0.99f));

                if (Main.netMode != NetmodeID.Server)
                {
                    for (int i = 0; i < 5; i++)
                        Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/ObsidianWatcherGore" + (i + 1)).Type, 1);
                }

                SwitchAnimationState(Flying ? Animation.DefeatFall : Animation.Defeat);
                NPC.noGravity = false;
                Flying = false;
                NPC.velocity.X = 0;

                SwitchSubstate(Grounded ? 2 : 1);
                break;

            case 1:
                if (Grounded)
                {
                    SwitchAnimationState(Animation.Defeat);
                    SwitchSubstate();
                }
                break;

            case 2:
                FocusCamera(Vector2.Lerp(Main.LocalPlayer.Center, NPC.Center, MathHelper.SmoothStep(0, 1f, AITimer / 80f)));

                if ((int)AITimer == 80)
                {
                    //SoundEngine.PlayReverberatedSound(SoundID.NPCHit21 with { Pitch = -0.56f, PitchVariance = 0.05f, Volume = 0.85f }, 1f, NPC.Center);
                    SoundEngine.PlaySound(SoundID.NPCHit21 with { Pitch = -0.56f, PitchVariance = 0.05f, Volume = 0.85f }, NPC.Center);

                    AdvancedPopupRequest fireText = new();
                    fireText.Text = Mod.GetLocalization("Cutscene.ObsidianWatcher.Defeat0").Value;
                    fireText.DurationInFrames = 180;
                    fireText.Color = Color.OrangeRed;
                    fireText.Velocity = new Vector2(0, -3);
                    PopupText.NewText(fireText, NPC.Top);
                }

                if ((int)AITimer == 160)
                    SwitchAnimationState(Animation.DefeatTakeOff);

                if (AITimer >= 160 + 21)
                {
                    if (Grounded)
                    {
                        SoundEngine.PlaySound(SoundID.DD2_GhastlyGlaiveImpactGhost, NPC.Center);
                        for (var i = 0; i < 15; i++)
                            Dust.NewDustPerfect(NPC.Bottom + new Vector2(Main.rand.NextFloat(-NPC.width, NPC.width), Main.rand.NextFloat(-4, 4)), DustID.Torch, new Vector2(NPC.direction * Main.rand.NextFloat(1, 5), Main.rand.NextFloat(-10, -1)), Scale: 2f).noGravity = true;
                    }

                    NPC.velocity.Y -= 7;
                    NPC.noGravity = true;
                    NPC.noTileCollide = true;
                    Flying = true;

                    SwitchSubstate();
                }
                break;

            case 3:
                FocusCamera(NPC.Center);

                NPC.velocity.Y *= 0.94f;

                if ((int)AITimer == 80)
                {
                    //SoundEngine.PlayReverberatedSound(SoundID.NPCHit21 with { Pitch = -0.56f, PitchVariance = 0.05f, Volume = 0.85f }, 1f, NPC.Center);
                    SoundEngine.PlaySound(SoundID.NPCHit21 with { Pitch = -0.56f, PitchVariance = 0.05f, Volume = 0.85f }, NPC.Center);

                    AdvancedPopupRequest fireText = new();
                    fireText.Text = Mod.GetLocalization("Cutscene.ObsidianWatcher.Defeat1").Value;
                    fireText.DurationInFrames = 200;
                    fireText.Color = Color.OrangeRed;
                    fireText.Velocity = new Vector2(0, -3);
                    PopupText.NewText(fireText, NPC.Top);
                }
                if ((int)AITimer == 80 + 240)
                {
                    //SoundEngine.PlayReverberatedSound(SoundID.NPCHit21 with { Pitch = -0.56f, PitchVariance = 0.05f, Volume = 0.85f }, 1f, NPC.Center);
                    SoundEngine.PlaySound(SoundID.NPCHit21 with { Pitch = -0.56f, PitchVariance = 0.05f, Volume = 0.85f }, NPC.Center);

                    AdvancedPopupRequest fireText = new();
                    fireText.Text = Mod.GetLocalization("Cutscene.ObsidianWatcher.Defeat2").Value;
                    fireText.DurationInFrames = 240;
                    fireText.Color = Color.OrangeRed;
                    fireText.Velocity = new Vector2(0, -3);
                    PopupText.NewText(fireText, NPC.Top);
                }

                if (AITimer >= 560)
                {
                    NPC.NPCLoot();
                    SwitchSubstate();
                }
                break;

            case 4:
                NPC.velocity.Y -= 0.2f;
                NPC.velocity.X += 0.1f;

                NPC.alpha++;
                if (AITimer >= 255)
                {
                    NPC.active = false;
                }
                break;
        }
    }

    private void DoIdle()
    {
        SecondaryTimer++;
        var distX = MathF.Abs(NPC.Center.X - Player.Center.X);
        NPC.direction = NPC.Center.X > Player.Center.X ? -1 : 1;

        var nextMoveFlight = Flying && NextState is State.Dash or State.MagicA or State.Stab;

        if (nextMoveFlight)
        {
            FlyTo(Player.Center - new Vector2(150 * NPC.direction, 0));
            if (AITimer > MathHelper.Lerp(100, 50, 1f - NPC.life / (float)NPC.lifeMax))
            {
                AIState = NextState;
                AITimer = 0;
                SecondaryTimer = 0;
                NPC.netUpdate = true;
            }

            return;
        }

        if (distX < 200 && Flying && !Collision.SolidTiles(NPC.position, NPC.width, NPC.height) && Collision.CanHitLine(NPC.position, NPC.width, NPC.height, Player.position, Player.width, Player.height))
        {
            SecondaryTimer = 0;
            SwitchAnimationState(Animation.Land);
            if (NPC.velocity.Y > -5f)
	            NPC.velocity.Y -= 7;
            NPC.noGravity = false;
            Flying = false;
        }

        if (distX > 350 && !Flying)
        {
            SecondaryTimer = 0;
            TakeOff();
        }

        NPC.rotation = NPC.velocity.X * 0.02f;

        if (Flying)
        {
            if (SecondaryTimer < 15)
            {
                NPC.velocity.X += 0.3f * NPC.direction;
                NPC.velocity.Y += 0.3f;
                return;
            }

            FlyTo(Player.Center);
        }
        else
        {
            NPC.velocity.X *= 0.96f;
            NPC.velocity.Y += 0.5f;

            if (!Grounded)
            {
                SecondaryTimer = -2;
                return;
            }

            if (Grounded)
            {
                if ((int)SecondaryTimer == -1)
                {
                    SoundEngine.PlaySound(SoundID.Item89, NPC.Center);
                    for (var i = 0; i < 15; i++)
                    {
                        Dust.NewDustPerfect(NPC.Bottom + new Vector2(-NPC.direction * Main.rand.NextFloat(NPC.width), Main.rand.NextFloat(-4, 4)), DustID.Torch, new Vector2(-NPC.direction * Main.rand.NextFloat(1, 7), Main.rand.NextFloat(-10, -1)), Scale: 2f).noGravity = true;
                        Dust.NewDustPerfect(NPC.Bottom + new Vector2(NPC.width * Main.rand.NextFloat(-1f, 1f), Main.rand.NextFloat(-4, 4)), DustID.Smoke, new Vector2(Main.rand.NextFloat(-7, 7), Main.rand.NextFloat(-10, -1)), Scale: 2f).noGravity = true;
                    }

                    Collision.HitTiles(NPC.position, NPC.velocity, NPC.width, NPC.height + 4);
                }

                NPC.velocity.X *= 0.9f;
                if (SecondaryTimer > MathHelper.Lerp(55, 20, 1f - NPC.life / (float)NPC.lifeMax) / (NextState == State.Slam ? 3f : 1))
                {
	                if (distX > 120 && NextState == State.Slam)
	                {
		                var atts = 0;
		                do
		                {
			                NextState = PossibleStates.Get();
		                } while (NextState == State.Slam && atts++ < 100);
	                }

	                AIState = NextState;
                    AITimer = 0;
                    SecondaryTimer = 0;
                    NPC.netUpdate = true;
                }
            }
        }
    }

    private void DoGuard()
    {
	    Flying = false;
	    NPC.noGravity = false;
	    NPC.velocity.X *= 0.9f;
	    NPC.direction = NPC.Center.X > Player.Center.X ? -1 : 1;
	    var distX = MathF.Abs(NPC.Center.X - Player.Center.X);

	    switch (SecondaryTimer)
	    {
		    case 0:
			    SwitchAnimationState(Animation.Guard);
			    SwitchSubstate();
			    break;

		    case 1:
			    var length = 220f;

			    if (ConstantTimer % (AITimer > length / 2f ? 16 : 32) == 0)
			    {
				    //SoundEngine.PlayReverberatedSound(SoundID.DD2_WitherBeastAuraPulse with { Variants = [1], Pitch = 0.2f + AITimer / length * 0.2f, PitchVariance = 0.05f, Volume = 0.8f, MaxInstances = -1 }, 0.2f, NPC.Center);
				    SoundEngine.PlaySound(SoundID.DD2_WitherBeastAuraPulse with { Variants = [1], Pitch = 0.2f + AITimer / length * 0.2f, PitchVariance = 0.05f, Volume = 0.8f, MaxInstances = -1 }, NPC.Center);

				    RedeDraw.SpawnWarningSign(NPC.Center, demon_purple * (0.5f + AITimer / length * 0.5f), new Vector2(NPC.direction * 16, -6), 0, 0.2f + AITimer / length);
			    }

			    if (AITimer > length || NPC.RedemptionGuard().GuardBroken)
			    {
				    if (NPC.RedemptionGuard().GuardBroken)
				    {
					    Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
					    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20;

					    var amt = 15f;
					    for (var i = 0; i < amt; i++)
					    {
						    var pos = NPC.Center + new Vector2(Main.rand.NextFloat(200, 375), 0).RotatedBy(MathHelper.TwoPi / amt * i + Main.rand.NextFloat(-0.2f, 0.2f));

						    RedeParticleManager.CreateChargeParticle(NPC.Center, pos, 3f, demon_purple, Main.rand.Next(25, 29), NPC, 60);
					    }

					    SoundEngine.PlaySound(CustomSounds.GuardBreak with { Pitch = 0.2f }, NPC.Center);

					    RedeDraw.SpawnWarningSign(NPC.Center, demon_purple * 0.5f, new Vector2(NPC.direction * 16, -6), 0, 10f);
				    }
				    else
				    {
					    //SoundEngine.PlayReverberatedSound(SoundID.DD2_WitherBeastAuraPulse with { Variants = [1], Pitch = 0.5f, MaxInstances = -1 }, 0.2f, NPC.Center);
					    SoundEngine.PlaySound(SoundID.DD2_WitherBeastAuraPulse with { Variants = [1], Pitch = 0.5f, MaxInstances = -1 }, NPC.Center);
					    
					    SoundEngine.PlaySound(SoundID.Item105 with { Pitch = -0.25f, MaxInstances = -1 }, NPC.Center);

					    RedeDraw.SpawnWarningSign(NPC.Center, demon_purple, new Vector2(NPC.direction * 16, -6), 2);

					    Empowered = true;
				    }
				    
				    SwitchAnimationState(Animation.Unguard);

				    SwitchSubstate();
			    }

			    break;

		    case 2:

			    if (AITimer > 25)
			    {
				    if (distX > 120 && NextState == State.Slam)
				    {
					    var atts = 0;
					    do
					    {
						    NextState = PossibleStates.Get();
					    } while (NextState == State.Slam && atts++ < 100);
				    }
				    
				    AIState = NextState;
				    AITimer = 0;
				    SecondaryTimer = 0;
				    NPC.netUpdate = true;
			    }

			    break;
	    }
    }

    private void DoDash()
    {
        if (AITimer < 2)
            TakeOff();

        var stab = AIState == State.Stab;

        if (Flying && AITimer < 150)
        {
            NPC.rotation = 0;
            var offset = stab ? new Vector2(NPC.direction * 160, 450) : new Vector2(NPC.direction * 500, 10);
            FlyTo(Player.Center - offset);

            NPC.direction = NPC.Center.X > Player.Center.X ? -1 : 1;
        }

        if (AITimer > 150 && SecondaryTimer == 0)
        {
            if (stab)
            {
                SoundEngine.PlaySound(SoundID.Item4 with { Pitch = -0.5f, MaxInstances = 4 }, NPC.Center);
                RedeDraw.SpawnWarningSign(NPC.Center, Color.OrangeRed, new Vector2(NPC.direction * 10, -20), .5f, 0f);
            }

            if (!stab)
                SwitchAnimationState(Animation.DashWindup);
            SecondaryTimer = 1;
        }

        if (SecondaryTimer > 0)
        {
            SecondaryTimer++;
            if (SecondaryTimer < 20 + stab.ToInt() * 30)
            {
                if (stab && (int)SecondaryTimer == 30)
                    SwitchAnimationState(Animation.DashWindup);

                var pos = NPC.Center + new Vector2(NPC.direction * Main.rand.NextFloat(40, 50), 0).RotatedByRandom(1);
                RedeParticleManager.CreateChargeParticle(pos, NPC.Center, 1.2f, Color.OrangeRed, 15, NPC, 10);

                if (stab && (int)SecondaryTimer == 10)
                {
                    SoundEngine.PlaySound(SoundID.Item4 with { Pitch = 0.5f, MaxInstances = 4 }, NPC.Center);
                    RedeDraw.SpawnWarningSign(NPC.Center, demon_purple, new Vector2(NPC.direction * 10, -20), ringScale: 0);
                }

                if (stab && SecondaryTimer > 30)
                    NPC.velocity -= NPC.DirectionTo(Player.Center) * 0.3f;
                NPC.velocity *= 0.98f;
            }
            else if (SecondaryTimer < 30 + stab.ToInt() * 30)
            {
                SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = -.5f }, NPC.position);
                SoundEngine.PlaySound(SoundID.Item20 with { Pitch = -0.5f }, NPC.Center);
                SoundEngine.PlaySound(SoundID.DD2_BetsyFireballShot, NPC.Center);
                if (stab)
                    SoundEngine.PlaySound(SoundID.DD2_BetsyFireballShot, NPC.Center);
                for (var i = 0; i < 25; i++)
                    Dust.NewDustPerfect(NPC.Center, DustID.Torch, new Vector2(NPC.direction * Main.rand.NextFloat(5, 15), 0).RotatedByRandom(1), Scale: 2).noGravity = true;

                NPC.velocity = NPC.DirectionTo(Player.Center + Player.velocity) * 17;
                if (stab)
                    NPC.velocity.Y = MathHelper.Clamp(MathF.Abs(NPC.velocity.Y + 2), 6, float.MaxValue);
                SecondaryTimer = 30 + stab.ToInt() * 30;
            }
            else if (stab ? Flying : SecondaryTimer < 70)
            {

                afterImageOpacity = MathHelper.Lerp(afterImageOpacity, 1, 0.1f);
                var x = (int)NPC.position.X - 80;
                var y = (int)NPC.position.Y + 20;
                if (!stab)
	                RedeHelper.PlayerRadiusDamage(new Rectangle(x, y, 160, 30), NPC, NPCHelper.HostileProjDamageInc(Damage), 1f);
                else
	                RedeHelper.PlayerRadiusDamage(NPC.Hitbox, NPC, NPCHelper.HostileProjDamageInc(Damage), 1f);

                NPC.velocity.Y = MathHelper.Lerp(NPC.velocity.Y, -4, 0.008f);
                if (stab)
                    NPC.rotation = NPC.velocity.ToRotation() + (NPC.direction == -1 ? MathF.PI : 0);
                else
                    NPC.rotation = Utils.AngleLerp(NPC.rotation, NPC.velocity.Y * 0.1f * NPC.direction, 0.2f);

                if (stab && !Collision.CanHitLine(NPC.position, NPC.width, NPC.height, NPC.Left, NPC.width, NPC.height) && NPC.noGravity)
                {
                    SoundEngine.PlaySound(SoundID.Item89, NPC.Center);
                    SoundEngine.PlaySound(SoundID.Item69, NPC.Center);
                    for (var i = 0; i < 15; i++)
                    {
                        Dust.NewDustPerfect(NPC.Bottom + new Vector2(-NPC.direction * Main.rand.NextFloat(NPC.width), Main.rand.NextFloat(-4, 4)), DustID.Torch, new Vector2(-NPC.direction * Main.rand.NextFloat(1, 7), Main.rand.NextFloat(-10, -1)), Scale: 2f).noGravity = true;
                        Dust.NewDustPerfect(NPC.Bottom + new Vector2(NPC.width * Main.rand.NextFloat(-1f, 1f), Main.rand.NextFloat(-4, 4)), DustID.Smoke, new Vector2(Main.rand.NextFloat(-7, 7), Main.rand.NextFloat(-10, -1)), Scale: 2f).noGravity = true;
                    }

                    Collision.HitTiles(NPC.position, NPC.velocity, NPC.width, NPC.height + 4);

                    NPC.rotation = 0;
                    SecondaryTimer = 70;
                    NPC.noGravity = false;
                    Flying = false;
                    NPC.velocity = Vector2.Zero;
                    SwitchAnimationState(Animation.Stab);
                }
            }
            else if (!stab || !Flying)
            {
                while (stab && !Collision.CanHitLine(NPC.position, NPC.width, NPC.height, NPC.Left, NPC.width, NPC.height - 8))
                    NPC.Center -= new Vector2(0, 16);

                afterImageOpacity = MathHelper.Lerp(afterImageOpacity, 0, 0.1f);
                NPC.velocity *= 0.96f;
                NPC.rotation = Utils.AngleLerp(NPC.rotation, 0, 0.1f);

                if (AnimationState == Animation.Dash && NPC.velocity.Length() < 10f)
                    SwitchAnimationState(Animation.DashWinddown);

                if (stab)
                {
                    if (SecondaryTimer < 160)
                    {
                        var factor = (SecondaryTimer - 70) / 90f;
                        NPC.rotation = Main.rand.NextFloat(-factor, factor) * 0.025f;

                        for (var i = 0; i < 1 + 4 * factor; i++)
                        {
                            RedeParticleManager.CreateEmberBurstParticle(NPC.Bottom + new Vector2(Main.rand.NextFloat(-60, 60) * (2f - factor * 1.5f), 0), new Vector2(0, Main.rand.NextFloat(-10, -2)), 1.2f, Color.White * factor, Color.OrangeRed * factor * 0.5f, demon_purple * 0.5f, 20);
                        }

                        if (SecondaryTimer < 120)
                            for (var i = 0; i < 1 + 4 * factor; i++)
                            {
                                var pos = NPC.Center - new Vector2(0, Main.rand.NextFloat(75, 200)).RotatedByRandom(1.4f + factor);

                                RedeParticleManager.CreateChargeParticle(pos, NPC.Center + Main.rand.NextVector2Circular(4, 4), 2f, Color.Lerp(Color.OrangeRed, demon_purple, Main.rand.NextFloat()), 15, NPC);
                            }

                        if ((int)SecondaryTimer == 140)
                        {
                            SoundEngine.PlaySound(SoundID.Item4 with { Pitch = 0.5f, MaxInstances = 4 }, NPC.Center);
                            RedeDraw.SpawnWarningSign(NPC.Center, Color.OrangeRed, new Vector2(0, -20), ringScale: 0);
                            RedeDraw.SpawnWarningSign(NPC.Center, demon_purple, new Vector2(0, -20), ringScale: 0);
                        }
                    }

                    else if (AnimationState == Animation.Stab)
                    {
                        NPC.rotation = 0;
                        SwitchAnimationState(Animation.StabPull);
                        SoundEngine.PlaySound(SoundID.Item20, NPC.Center);
                        SoundEngine.PlaySound(SoundID.DD2_BetsyFireballImpact, NPC.Center);

                        RedeHelper.PlayerRadiusDamage(200, NPC, NPCHelper.HostileProjDamageInc(Damage), 6);

                        Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20;

                        RedeDraw.SpawnWarningSign(NPC.Center, demon_purple * 0.35f, Vector2.Zero, 0, 23f);

                        for (var i = 0; i < 60; i++)
                            RedeParticleManager.CreateChargeParticle(NPC.Center, NPC.Center + Main.rand.NextVector2Unit() * Main.rand.NextFloat(300, 500), 2.2f, Color.Lerp(demon_purple, Color.White, Main.rand.NextFloat(0.7f)), Main.rand.Next(15, 35), NPC);

                        for (var i = 0; i < 80; i++)
                            RedeParticleManager.CreateEmberBurstParticle(NPC.Center, Main.rand.NextVector2Circular(25, 25), 1.2f, Color.White, Color.OrangeRed, demon_purple, Main.rand.Next(20, 50), Main.rand.NextFloat(0.9f, 0.99f));
                    }
                }

                if (SecondaryTimer > 120 + stab.ToInt() * 80)
                    SwitchState();
            }
        }
    }

    private void DoSpin()
    {
        switch (SecondaryTimer)
        {
            case 0:
                SoundEngine.PlaySound(SoundID.DD2_BetsyFlameBreath, NPC.Center);
                SwitchAnimationState(Animation.PrepSpin);
                SwitchSubstate();
                break;

            case 1:
                if (AITimer < 20)
                    for (var i = 0; i < 2; i++)
                    {
                        var dir = Main.rand.Next([-1, 1]);
                        var position = NPC.Bottom + new Vector2(dir * Main.rand.NextFloat(50, 230), Main.rand.NextFloat(-40, 8));

                        RedeParticleManager.CreateChargeParticle(position, NPC.Center + Main.rand.NextVector2Circular(4, 4), 1.2f + AITimer / 20f * 2, Color.Lerp(Color.Red, Color.OrangeRed, AITimer / 20f), 15, NPC);
                    }

                if (AITimer >= 30)
                    SwitchSubstate();
                break;

            case 2:
	            if (ConstantTimer % 15 == 0 && AITimer < 180)
	            {
		            var dir = NPC.Center.X > Player.Center.X ? -1 : 1;
		            if (NPC.direction != dir)
		            {
			            NPC.velocity.X = 0;
			            NPC.direction = dir;
		            }
	            }

	            var length = Player.Center.Y < NPC.Center.Y - 32 ? 100 : 220;

	            NPC.localAI[1] = MathHelper.Lerp(NPC.localAI[1], 1f, 0.1f);
	            NPC.velocity.X += NPC.direction * 0.032f;

	            Collision.StepUp(ref NPC.position, ref NPC.velocity, NPC.width, NPC.height, ref NPC.stepSpeed, ref NPC.gfxOffY);

	            Dust.NewDustPerfect(NPC.Center + new Vector2(Main.rand.NextFloat(-86, 6) * -NPC.direction, Main.rand.NextFloat(24, 30)), DustID.Torch, new Vector2(Main.rand.NextFloat(12, 15) * -NPC.direction, Main.rand.NextFloat(-3, -0.5f)), Scale: Main.rand.NextFloat(1.5f, 2)).noGravity = true;

	            Dust.NewDustPerfect(NPC.Center + new Vector2(Main.rand.NextFloat(-86, 86), Main.rand.NextFloat(24, 30)), DustID.Torch, new Vector2(Main.rand.NextFloat(-4f, 4), Main.rand.NextFloat(-15, -0.5f)), Scale: Main.rand.NextFloat(1.5f, 2)).noGravity = true;

	            var x = (int)NPC.position.X - 80;
	            var y = (int)NPC.position.Y + 20;
	            RedeHelper.PlayerRadiusDamage(new Rectangle(x, y, 160, 30), NPC, NPCHelper.HostileProjDamageInc(Damage), 1f);

	            if (ConstantTimer % 20 == 0) 
					SoundEngine.PlaySound(SoundID.Item20 with { Pitch = -0.3f, MaxInstances = 5, SoundLimitBehavior = SoundLimitBehavior.IgnoreNew }, NPC.Center);

	            if ((int)AITimer > length)
	            {
		            SoundEngine.PlaySound(SoundID.Item4 with { Pitch = 0.5f, MaxInstances = 4 }, NPC.Center);
		            RedeDraw.SpawnWarningSign(NPC.Center, Color.OrangeRed, new Vector2(0, -20), ringScale: 0);
		            SwitchSubstate();
	            }
	            break;

            case 3:
	            if (AITimer > 20)
	            {
		            SoundEngine.PlaySound(SoundID.DD2_FlameburstTowerShot with { Pitch = -0.4f }, NPC.Center);
		            SwitchAnimationState(Animation.SpinSlam);
		            SwitchSubstate();
	            }
	            break;
            
            case 4:
                NPC.velocity.X = 0;

                if (AITimer >= 15)
                {
                    if (!Main.IsMpClient)
                        for (var i = -1; i < 2; i++)
	                        Shoot(NPC.Center - new Vector2(-NPC.direction * 20, 30), ProjectileType<ObsidianWatcher_Fireball>(), Damage, new Vector2(NPC.direction * (5 + (-i + 1) * 2.3f), -4 - MathF.Sign(i) * 9));
                    
                    Shoot(NPC.Center - new Vector2(-NPC.direction * 20, 30), ProjectileType<ObsidianWatcher_Fireball>(), Damage, new Vector2(NPC.direction * -.3f, -16));

                    SwitchSubstate();
                }

                break;

            case 5:
                NPC.localAI[1] = MathHelper.Lerp(NPC.localAI[1], 0f, 0.1f);

                if (AITimer > 55)
                    SwitchState();
                break;
        }
    }

    private void DoAirCast()
    {
        var shouldFly = Flying;

        switch ((int)SecondaryTimer)
        {
            case 0:
                if (AITimer < 2)
                    TakeOff();

                if (AITimer > 90)
                {
                    //SoundEngine.PlayReverberatedSound(SoundID.NPCHit21 with { Pitch = -0.56f, PitchVariance = 0.05f, Volume = 0.85f }, 1f, NPC.Center);
                    SoundEngine.PlaySound(SoundID.NPCHit21 with { Pitch = -0.56f, PitchVariance = 0.05f, Volume = 0.85f }, NPC.Center);

                    SwitchAnimationState(Animation.AerialMagic);
                    NPC.velocity.Y = -1;

                    SwitchSubstate();
                }

                break;

            case 1:
                if (AITimer > 15)
                {
                    shouldFly = false;

                    if (ConstantTimer % 15 == 0)
                        SoundEngine.PlaySound(SoundID.Item20, NPC.Center);

                    Dust.NewDustPerfect(NPC.Center + new Vector2(NPC.direction * 4, 0) + Main.rand.NextVector2Circular(5, 5), DustID.Shadowflame, Main.rand.NextVector2Circular(5, 5));

                    if (AITimer < 40)
                        RedeParticleManager.CreateChargeParticle(NPC.Center + new Vector2(NPC.direction * Main.rand.NextFloat(60, 120), 0).RotatedByRandom(1.2f), NPC.Center + new Vector2(NPC.direction * 12, 8) + Main.rand.NextVector2Circular(4, 4), 1.2f, demon_purple, Main.rand.Next(10, 20), NPC);

                    NPC.velocity.Y += 0.12f;
                    NPC.velocity.X *= 0.95f;
                }

                if (AITimer > 50)
                {
                    SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
                    if (!Main.IsMpClient)
                    {
	                    var firstVariation = Main.rand.Next(3);
	                    var variation = firstVariation;
	                    for (int k = 0; k < (NPC.life < NPC.lifeMax / 3 ? 2 : 1); k++)
	                    {
		                    switch (variation)
		                    {
			                    case 0:
				                    for (var i = -2; i < 3; i++)
					                    Shoot(NPC.Center, ProjectileType<ObsidianWatcher_Scythe>(), Damage, new Vector2(NPC.direction, 0.25f).RotatedBy(i * 0.5f) * (3 - MathF.Abs(i)), i * -0.01f);
				                    break;
			                    case 1:
				                    for (var i = -3; i < 4; i++)
					                    Shoot(NPC.Center, ProjectileType<ObsidianWatcher_Scythe>(), Damage, new Vector2(NPC.direction, 0.25f).RotatedBy(i * 0.3f), i * -0.01f);
				                    break;
			                    case 2:
				                    for (var i = 1; i < 5; i++)
					                    Shoot(NPC.Center, ProjectileType<ObsidianWatcher_Scythe>(), Damage, new Vector2(NPC.direction, 0.25f).RotatedByRandom(0.3f) * i * Main.rand.NextFloat(0.4f, 0.6f), 0.001f);
				                    break;
		                    }

		                    var atts = 0;
		                    do
		                    {
			                    variation = Main.rand.Next(3);
		                    } while (variation == firstVariation && atts++ < 1000); 
	                    }
                    }

                    for (var i = 0; i < 15; i++)
                        RedeParticleManager.CreateEmberBurstParticle(NPC.Center, Main.rand.NextVector2Circular(15, 15), 1, RedeParticleManager.purpleColors, Main.rand.Next(20, 40), 0.85f);

                    NPC.velocity.Y -= 7;

                    SwitchSubstate();
                }

                break;

            case 2:
                if (AITimer > 50)
                    SwitchState();
                break;
        }

        if (shouldFly)
            FlyTo(Player.Center + new Vector2(300 * -NPC.direction, -50));
    }

    private void DoGroundedCast()
    {
        switch (SecondaryTimer)
        {
            case 0:
                NPC.direction = NPC.Center.X > Player.Center.X ? -1 : 1;
                if (AITimer < 2) SwitchAnimationState(Animation.PrepMagic);

                if (AITimer > 25)
                {
                    SoundEngine.PlaySound(SoundID.Item4 with { Pitch = -1.25f, Volume = 0.8f }, NPC.Center);
                    AITimer = 0;
                    SecondaryTimer++;
                    NPC.netUpdate = true;
                }

                break;
            case 1:
                NPC.velocity *= 0.98f;

                if (AITimer < 50)
                {
                    var factor = MathHelper.SmoothStep(0.2f, 1, (AITimer + 20f) / 70f);
                    var pos = NPC.Center + new Vector2(Main.rand.NextFloat(50, 100) * NPC.direction, Main.rand.NextFloat(-120, 120) * (1f - factor)) * factor;

                    Dust.NewDustPerfect(NPC.Center + new Vector2(NPC.direction * 4, 0) + Main.rand.NextVector2Circular(5, 5), DustID.Shadowflame, Main.rand.NextVector2Circular(5, 5));
                    RedeParticleManager.CreateChargeParticle(pos, NPC.Center + new Vector2(NPC.direction * 12, 8) + Main.rand.NextVector2Circular(4, 4), 1.8f, demon_purple, (int)MathHelper.Lerp(3, 10, factor), NPC);
                }

                if (AITimer > 65 && AnimationState != Animation.Magic)
                {
                    //SoundEngine.PlayReverberatedSound(SoundID.NPCHit21 with { Pitch = -0.56f, PitchVariance = 0.05f, Volume = 0.85f }, 1f, NPC.Center);
                    SoundEngine.PlaySound(SoundID.NPCHit21 with { Pitch = -0.56f, PitchVariance = 0.05f, Volume = 0.85f }, NPC.Center);
                    SwitchAnimationState(Animation.Magic);
                }

                if (AITimer > 70)
                {
                    SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
                    if (!Main.IsMpClient)
                        SwitchSubstate(Main.rand.Next(2, 4));
                }

                break;

            case 2:
                {
                    var pos = NPC.Center;
                    for (var i = AITimer > 60 ? MathHelper.SmoothStep(0, AITimer * 2.5f, (AITimer - 60f) / 30f) : 0; i < AITimer * 2.5f; i += 5f)
                    {
                        pos = NPC.Center + new Vector2(NPC.direction * i * 4, 0);
                        var atts = 0;

                        while (!Collision.SolidTiles(pos, 2, 2) && atts++ < 100)
                            pos.Y += 2;

                        if (Collision.SolidTiles(pos - new Vector2(0, 2), 2, 2))
                        {
                            pos.Y += 18;
                            break;
                        }

                        RedeParticleManager.CreateEmberBurstParticle(pos + new Vector2(NPC.direction * 30, 0), new Vector2(Main.rand.NextFloat(-0.5f, 0.5f), Main.rand.NextFloat(-8, -2f)), 1.2f, Color.White * 0.1f, demon_purple * 0.2f, Color.OrangeRed * 0.1f, 15);
                    }

                    if (AITimer % (NPC.life < NPC.lifeMax / 2 ? 10 : 20) == 0 && AITimer <= 80)
                    {
                        SoundEngine.PlaySound(SoundID.Item4 with { Pitch = 0.5f, MaxInstances = 4 }, NPC.Center);
                        RedeDraw.SpawnWarningSign(pos, demon_purple, Vector2.Zero, ringScale: 0);
                        NPCHelper.Shoot(NPC, pos, ProjectileType<ObsidianWatcher_Beam>(), Damage, Vector2.Zero);
                    }

                    if (AITimer > 90)
                        SwitchState();
                }
                break;

            case 3:
                SoundEngine.PlaySound(SoundID.Item4 with { Pitch = 0.5f, MaxInstances = 4 }, NPC.Center);

                var amount = (NPC.life / (float)NPC.lifeMax) switch
                {
	                < 0.25f => 2,
					< 0.5f => 1,
					_ => 0
                };

                for (int i = -amount; i < amount + 1; i++)
                {
	                var offset = new Vector2(i * 135, 0);
	                RedeDraw.SpawnWarningSign(Player.Center, demon_purple, Vector2.Zero, ringScale: 0);
	                NPCHelper.Shoot(NPC, Player.Center + offset, ProjectileType<ObsidianWatcher_Beam>(), Damage, Vector2.Zero, ai2: 100 - MathF.Abs(i) * 49);
                }

                SwitchSubstate();
                break;
            case 4:
                if (AITimer > 50)
                    SwitchState();
                break;
        }
    }
    
    private void DoSlam()
    {
	    var hitLeft = NPC.direction == 1 ? NPC.Bottom : NPC.Bottom - new Vector2(160, 0);
	    var hitbox = new Rectangle((int)hitLeft.X, (int)NPC.Top.Y, 160, NPC.height);
	    switch (SecondaryTimer)
	    {
		    case 0:
			    SoundEngine.PlaySound(SoundID.Item1, NPC.Center);
			    SwitchAnimationState(Animation.Slam);
			    SwitchSubstate();

			    for (var i = 0; i < 20; i++)
			    {
				    var pos = NPC.Center + new Vector2(NPC.direction * Main.rand.NextFloat(40, 50), -22).RotatedByRandom(1);
				    RedeParticleManager.CreateChargeParticle(pos, NPC.Center + new Vector2(NPC.direction * 16, -22), Main.rand.NextFloat(1.2f, 1.6f), Color.OrangeRed, Main.rand.Next(10, 20), NPC, 10);
			    }

			    break;
		    case 1:
			    if (AITimer > 20)
			    {
				    SoundEngine.PlaySound(SoundID.Item4 with { Pitch = 0.5f, MaxInstances = 4 }, NPC.Center);
				    RedeDraw.SpawnWarningSign(NPC.Center, Color.OrangeRed, new Vector2(NPC.direction * 16, -22), ringScale: 0);
				    SwitchSubstate();
			    }

			    break;

		    case 2:
			    if (AITimer > 10)
			    {
				    SoundEngine.PlaySound(SoundID.Item1, NPC.Center);
				    SoundEngine.PlaySound(SoundID.DD2_BetsyFireballImpact, NPC.Center);
				    SoundEngine.PlaySound(SoundID.Item89, NPC.Center);

				    for (var i = 0; i < 30; i++) RedeParticleManager.CreateEmberBurstParticle(NPC.Bottom + new Vector2(NPC.direction * 80 + Main.rand.NextFloat(-60, 60), 0), new Vector2(Main.rand.NextFloat(6) * NPC.direction, Main.rand.NextFloat(-30, -0.2f)), Main.rand.NextFloat(1.2f, 2), Color.White, Color.OrangeRed * 0.5f, Color.OrangeRed * 0.5f, Main.rand.Next(20, 40), 0.9f);

				    for (var i = 0; i < 15; i++)
				    {
					    Dust.NewDustPerfect(Main.rand.NextVector2FromRectangle(hitbox), DustID.Torch, new Vector2(-NPC.direction * Main.rand.NextFloat(1, 7), Main.rand.NextFloat(-10, -1)), Scale: 2f).noGravity = true;
					    Dust.NewDustPerfect(hitLeft, DustID.Smoke, new Vector2(Main.rand.NextFloat(-7, 7), Main.rand.NextFloat(-10, -1)), Scale: 2f).noGravity = true;
				    }

				    Collision.HitTiles(hitLeft, Vector2.UnitY * -15, 150, 16);

				    SwitchSubstate();
			    }

			    break;

		    case 3:
			    if (AITimer < 5)
				    RedeHelper.PlayerRadiusDamage(hitbox, NPC, NPCHelper.HostileProjDamageInc(Damage), 1f);

			    if (AITimer > 25)
				    SwitchState();
			    break;
	    }
    }

    void DoDespawn()
    {
	    switch (SecondaryTimer)
	    {
			case 0:
				TakeOff();
				NPC.noTileCollide = true;
				SwitchSubstate();
				break;
			case 1:
				var length = 120f;

				NPC.Opacity = 1f - AITimer / length;
				FlyTo(NPC.Center + new Vector2(NPC.direction * 100, -2000));
				if (AITimer > length)
					NPC.active = false;
				break;
	    }
    }
}