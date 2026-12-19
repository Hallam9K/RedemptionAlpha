using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Mounts;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Weapons.HM.Melee;
using Redemption.Items.Weapons.PostML.Magic;
using Redemption.Items.Weapons.PostML.Ranged;
using Redemption.NPCs.Bosses.Gigapora;
using Redemption.NPCs.Bosses.Obliterator;
using Redemption.Projectiles.Melee;
using Redemption.Textures;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PostML
{
    public class ObliterationDrive_Mount : ModMount
    {
        public override string Texture => "Redemption/NPCs/Bosses/Obliterator/OO";
        public class OOSpecificData
        {
            internal int AIState = 0;

            internal float startingMountOffsetX;
            internal int soundLoop;

            internal int eyeBeamActiveTimer;
            internal int missileActiveTimer;
            internal int dashActiveTimer;
            internal int lockDir;
            internal float dashRotation;

            public int LegFrameY;
            public int[] ArmFrameY = new int[2];
            public float[] ArmRot;
            public int[] ArmRFrameY;
            public readonly int[] HandsFrameY = new int[2];
            public int HeadFrameY;
            public readonly int[] HandArmX = new int[] { -18, 0, 6 };
            public readonly int[] HandArmY = new int[] { 8, 0, -14 };
            internal float sinTimer;

            internal Rectangle bodyFrame;
            internal int frameCounter;
            internal int frameY;

            internal float opacity;
            internal float eyeFlareOpacity;
            internal float mountOffsetX;

            public Vector2[] oldPos = new Vector2[5];

            public OOSpecificData()
            {
                ArmRot = new float[2];
                ArmRFrameY = new int[2];
            }
        }

        public override void SetStaticDefaults()
        {
            MountData.buff = BuffType<ObliteratorMountBuff>();
            MountData.spawnDust = DustID.Firework_Red;
            MountData.spawnDustNoGravity = true;
            MountData.frontTexture = Request<Texture2D>(Texture);
            MountData.backTexture = Request<Texture2D>(Texture);
            MountData.heightBoost = 0;
            MountData.fallDamage = 0f;
            MountData.runSpeed = 16f;
            MountData.dashSpeed = 16f;
            MountData.flightTimeMax = 99999999;
            MountData.fatigueMax = 99999999;
            MountData.jumpHeight = 10;
            MountData.acceleration = .7f;
            MountData.jumpSpeed = 20f;
            MountData.blockExtraJumps = true;
            MountData.totalFrames = 6;
            MountData.usesHover = true;
            MountData.bodyFrame = 0;
            int[] array = new int[MountData.totalFrames];
            for (int l = 0; l < array.Length; l++)
            {
                array[l] = 0;
            }
            MountData.playerYOffsets = array;
            MountData.xOffset = 0;
            MountData.yOffset = 20;
            MountData.playerHeadOffset = 0;
            if (Main.netMode != NetmodeID.Server)
            {
                MountData.textureWidth = MountData.backTexture.Width();
                MountData.textureHeight = MountData.backTexture.Height();
            }
        }
        public override void SetMount(Player player, ref bool skipDust)
        {
            player.mount._mountSpecificData = new OOSpecificData();
            var data = (OOSpecificData)player.mount._mountSpecificData;

            float RotFlip = player.direction == -1 ? 0 : MathHelper.Pi;
            data.ArmFrameY[0] = 2;
            data.ArmFrameY[1] = 1;
            data.ArmRot[0] = MathHelper.PiOver2 + RotFlip;
            data.ArmRot[1] = 0;

            data.AIState = 0;
            data.opacity = 0;
            data.mountOffsetX = -80 * player.direction;
            data.startingMountOffsetX = data.mountOffsetX;
            data.frameY = 5;

            skipDust = true;
        }
        public override void Dismount(Player player, ref bool skipDust)
        {
            var data = (OOSpecificData)player.mount._mountSpecificData;

            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.MechActive.WithPitchOffset(-0.1f).WithVolumeScale(0.7f), player.Center);

            data.AIState = 0;
            data.opacity = 0;
            data.mountOffsetX = -80 * player.direction;
            data.startingMountOffsetX = data.mountOffsetX;
            data.frameY = 5;

            player.mount._abilityCooldown = 0;
            player.mount._abilityDuration = 0;
            data.eyeBeamActiveTimer = 0;
            data.missileActiveTimer = 0;
        }
        public override void UpdateEffects(Player player)
        {
            var data = (OOSpecificData)player.mount._mountSpecificData;

            data.eyeFlareOpacity -= 0.1f;
            float RotFlip = player.direction == -1 ? 0 : MathHelper.Pi;
            Lighting.AddLight(player.MountedCenter + new Vector2(data.mountOffsetX, 0), 0.8f, 0.5f, 0.5f);
            if (data.AIState == 0)
            {
                player.mount._abilityCooldown += 2;
                data.mountOffsetX = MathHelper.Lerp(data.startingMountOffsetX, 0, EaseFunction.EaseCubicOut.Ease(player.mount._abilityCooldown / 30f));
                data.opacity = MathHelper.Lerp(0, 1, EaseFunction.EaseCubicOut.Ease(player.mount._abilityCooldown / 30f));
                player.velocity *= 0;
                player.direction = player.oldDirection;
                player.controlMount = false;
                player.controlUseItem = false;
                if (player.mount._abilityCooldown < 10)
                    data.frameCounter = 0;
                if (player.mount._abilityCooldown > 20)
                    player.GetModPlayer<ObliterationDrive_Player>().Active = true;
                if (player.mount._abilityCooldown == 20)
                {
                    player.RedemptionScreen().ScreenShakeIntensity += 10;
                    data.eyeFlareOpacity = 1;
                }

                if (player.mount._abilityCooldown >= 30)
                {
                    SoundEngine.PlaySound(CustomSounds.MechStomp, player.position);

                    data.opacity = 1;
                    data.AIState = 1;
                    player.mount._abilityCooldown = 0;
                }

                data.sinTimer++;

                for (int k = data.oldPos.Length - 1; k > 0; k--)
                    data.oldPos[k] = data.oldPos[k - 1];
                data.oldPos[0] = player.MountedCenter + new Vector2(data.mountOffsetX, 0);

                FindFrame(player);
                return;
            }
            player.GetModPlayer<ObliterationDrive_Player>().Active = true;
            player.noKnockback = true;

            if (player.controlJump)
            {
                player.velocity.Y -= 1;
                player.velocity.Y = MathHelper.Max(player.velocity.Y, -15);
            }

            if (player.velocity.Length() < 2)
            {
                data.ArmFrameY[0] = 1;
                data.ArmFrameY[1] = 1;
                if (data.missileActiveTimer <= 0)
                {
                    data.ArmRot[0] = 0;
                    data.ArmRot[1] = 0;
                }
                data.HandsFrameY[0] = 2;
            }
            else
            {
                if (data.missileActiveTimer <= 0)
                {
                    data.ArmRot[0].SlowRotation(player.velocity.X / 80 - 0.2f * -player.direction, MathHelper.Pi / 40);
                    data.ArmRot[1].SlowRotation(player.velocity.X / 80 - 0.2f * -player.direction, MathHelper.Pi / 40);
                }
                int frame = 0;
                if (player.velocity.Y >= -10)
                    frame = 1;

                data.HandsFrameY[0] = 2;
                data.ArmFrameY[0] = frame;
                data.ArmFrameY[1] = frame;
            }

            if (data.soundLoop-- < -20)
            {
                float volume = player.velocity.Length() / 10;
                volume = MathHelper.Clamp(volume, 0.3f, 1f);
                SoundEngine.PlaySound(SoundID.Item24.WithPitchOffset(-1f).WithVolumeScale(volume), player.position);
                data.soundLoop = 0;
            }

            data.sinTimer++;

            for (int k = data.oldPos.Length - 1; k > 0; k--)
                data.oldPos[k] = data.oldPos[k - 1];
            data.oldPos[0] = player.MountedCenter + new Vector2(data.mountOffsetX, 0);

            FindFrame(player);
        }

        public override void UseAbility(Player player, Vector2 mousePosition, bool toggleOn)
        {
            var data = (OOSpecificData)player.mount._mountSpecificData;

            if (data.dashActiveTimer > 0)
            {
                if (data.dashActiveTimer == 30)
                    SoundEngine.PlaySound(CustomSounds.OODashReady, player.position);

                if (player.velocity.Length() > 12)
                {
                    Rectangle hitbox = player.Hitbox;
                    hitbox.Inflate(16, 16);
                    foreach (NPC npc in Main.ActiveNPCs)
                    {
                        if (npc.dontTakeDamage || npc.friendly || !npc.Hitbox.Intersects(hitbox))
                            continue;

                        if (npc.immune[player.whoAmI] <= 0)
                        {
                            BaseAI.DamageNPC(npc, 600, 20, player);
                            npc.immune[player.whoAmI] = 40;
                        }
                    }

                    if (player.velocity.X < 0)
                        player.direction = -1;
                    else
                        player.direction = 1;
                }

                if (data.dashActiveTimer > 76)
                    player.velocity = RedeHelper.PolarVector(60, data.dashRotation);
                else
                    player.velocity *= 0.96f;
                data.dashActiveTimer--;
            }
            if (player.ownedProjectileCounts[ProjectileType<OO_Mount_EnergyBall>()] > 0)
            {
                player.direction = Main.MouseWorld.X < player.MountedCenter.X ? -1 : 1;

                data.ArmFrameY[0] = 1;
                data.ArmRot[0] = player.MountedCenter.DirectionTo(Main.MouseWorld).ToRotation() - MathHelper.PiOver2;
                data.HandsFrameY[0] = 0;

                player.mount._abilityCooldown = 60;
                player.controlUseTile = false;
                return;
            }
            if (data.eyeBeamActiveTimer > 0)
            {
                player.direction = data.lockDir;

                data.HeadFrameY = 1;
                data.eyeBeamActiveTimer--;
            }
            if (data.missileActiveTimer > 0)
            {
                player.direction = data.lockDir;
                data.ArmRot[0].SlowRotation(0.4f * -player.direction, MathHelper.Pi / 30);
                data.ArmRot[1].SlowRotation(0.4f * -player.direction, MathHelper.Pi / 30);
                data.ArmFrameY[0] = 2;
                data.ArmFrameY[1] = 2;

                if (EnergyPlayer.HasEnergy(player, 6))
                {
                    if (data.missileActiveTimer <= 100 - 20 && data.missileActiveTimer % 6 == 0 && data.missileActiveTimer > 100 - (20 + (6 * 6)))
                    {
                        SoundEngine.PlaySound(CustomSounds.Alarm2.WithVolumeScale(0.5f), player.position);
                        Projectile.NewProjectile(player.GetSource_Misc("Mount"), Main.MouseWorld + RedeHelper.Spread(80), Vector2.Zero, ProjectileType<OO_Mount_Crosshair>(), 450, 7, player.whoAmI);

                        EnergyPlayer.ConsumeEnergy(player, 6);
                    }
                }

                data.missileActiveTimer--;
                player.controlUseItem = false;
                player.controlUseTile = false;
                return;
            }

            if (!player.controlUseItem && !player.controlUseTile)
                return;

            if (data.AIState == 0)
            {
                player.controlUseItem = false;
                player.controlUseTile = false;
                return;
            }

            if (player.HeldItem.type == ItemType<SwordRemote>())
                return;

            if (player.controlUseTile)
            {
                Dash(player);
                player.controlUseTile = false;
                return;
            }
            if (player.HeldItem.DamageType == DamageClass.Melee || player.HeldItem.DamageType == DamageClass.MeleeNoSpeed)
            {
                SunInPalmAttack(player);
            }
            else if (player.HeldItem.DamageType == DamageClass.Ranged)
            {
                MissileAttack(player);
            }
            else if (player.HeldItem.DamageType == DamageClass.Summon || player.HeldItem.DamageType == DamageClass.SummonMeleeSpeed)
            {
                EyeBeamAttack(player);
            }
            else if (player.HeldItem.DamageType == GetInstance<RitualistDaggerClass>() || player.HeldItem.DamageType == GetInstance<RitualistClass>())
            {
                SunInPalmAttack(player);
            }
            else // Magic or anything else
            {
                FingerLaserAttack(player);
            }

            player.controlUseItem = false;
            player.controlUseTile = false;
        }

        private static void Dash(Player player)
        {
            if (player.mount._abilityCooldown > 0 || !EnergyPlayer.HasEnergy(player, 25))
                return;

            var data = (OOSpecificData)player.mount._mountSpecificData;

            if (player.mount._abilityCooldown <= 0)
            {
                SoundEngine.PlaySound(SoundID.Item74, player.position);
                player.velocity = player.DirectionTo(Main.MouseWorld) * 60;
                data.dashRotation = player.velocity.ToRotation();

                EnergyPlayer.ConsumeEnergy(player, 25);
                player.mount._abilityCooldown = 80;
                data.dashActiveTimer = 80;
            }
        }
        private static void SunInPalmAttack(Player player)
        {
            if (player.mount._abilityCooldown > 0 || !EnergyPlayer.HasEnergy(player, 20) || player.ownedProjectileCounts[ProjectileType<OO_Mount_EnergyBall>()] > 0)
                return;

            int p = Projectile.NewProjectile(player.GetSource_Misc("Mount"), player.MountedCenter, Vector2.Zero, ProjectileType<OO_Mount_EnergyBall>(), 300, 5, player.whoAmI);
        }
        private static void MissileAttack(Player player)
        {
            if (player.mount._abilityCooldown > 0 || !EnergyPlayer.HasEnergy(player, 6))
                return;

            var data = (OOSpecificData)player.mount._mountSpecificData;

            player.direction = Main.MouseWorld.X < player.MountedCenter.X ? -1 : 1;
            data.lockDir = player.direction;

            if (player.mount._abilityCooldown <= 0)
            {
                player.mount._abilityCooldown = 120;
                data.missileActiveTimer = 100;
            }
        }
        private static void EyeBeamAttack(Player player)
        {
            if (player.mount._abilityCooldown > 0 || !EnergyPlayer.HasEnergy(player, 20))
                return;

            var data = (OOSpecificData)player.mount._mountSpecificData;

            player.direction = Main.MouseWorld.X < player.MountedCenter.X ? -1 : 1;
            data.lockDir = player.direction;

            if (player.mount._abilityCooldown <= 0)
            {
                Vector2 EyePos = player.MountedCenter + RedeHelper.PolarVector(30, player.bodyRotation - (float)Math.PI / 2) + RedeHelper.PolarVector(player.direction == -1 ? -20 : 10, player.bodyRotation);
                SoundEngine.PlaySound(CustomSounds.Laser1, player.position);

                for (int i = 0; i < 2; i++)
                {
                    int p = Projectile.NewProjectile(player.GetSource_Misc("Mount"), EyePos, new Vector2(10 * player.direction, 0), ProjectileType<OO_Mount_NormalBeam>(), 250, 3, player.whoAmI, 0, i + 3, -1);
                    Main.projectile[p].DamageType = DamageClass.Generic;
                }

                EnergyPlayer.ConsumeEnergy(player, 20);
                player.mount._abilityCooldown = 180;
                data.eyeBeamActiveTimer = 180;
            }
        }
        private static void FingerLaserAttack(Player player)
        {
            if (player.mount._abilityCooldown > 0 || !EnergyPlayer.HasEnergy(player, 4))
                return;

            var data = (OOSpecificData)player.mount._mountSpecificData;

            player.mount._abilityCooldown--;

            player.direction = Main.MouseWorld.X < player.MountedCenter.X ? -1 : 1;
            float RotFlip = player.direction == -1 ? 0 : MathHelper.Pi;

            data.ArmFrameY[0] = 1;
            if (player.mount._abilityDuration-- > 0)
            {
                data.ArmRot[0] = MathHelper.Lerp(MathHelper.PiOver2 + RotFlip, MathHelper.PiOver2 + RotFlip - 0.4f * player.direction, player.mount._abilityDuration / 10f);
            }
            else
                data.ArmRot[0] = MathHelper.PiOver2 + RotFlip;
            data.HandsFrameY[0] = 1;

            if (player.mount._abilityCooldown <= -10)
            {
                Vector2 HandPos = player.MountedCenter + new Vector2(player.direction == -1 ? -110 : 64, -6);
                int p = Projectile.NewProjectile(player.GetSource_Misc("Mount"), HandPos, Vector2.Zero, ProjectileType<OOFingergun_Fingerflash>(), 250, 3, player.whoAmI, -2, 0, -1);
                Main.projectile[p].DamageType = DamageClass.Generic;

                EnergyPlayer.ConsumeEnergy(player, 4);
                player.mount._abilityCooldown = 0;
            }
        }

        static void FindFrame(Player player)
        {
            var data = (OOSpecificData)player.mount._mountSpecificData;

            if (++data.frameCounter >= 5)
            {
                data.frameCounter = 0;
                data.frameY--;
                if (data.frameY < 0)
                    data.frameY = 0;
            }

            if (player.direction == -1 && player.velocity.X >= 8 || player.direction == 1 && player.velocity.X <= -8)
                data.HeadFrameY = 2;
            else if (player.direction == 1 && player.velocity.X >= 8 || player.direction == -1 && player.velocity.X <= -8)
                data.HeadFrameY = 1;
            else
                data.HeadFrameY = 0;

            data.LegFrameY = 2 + (int)(-player.velocity.Y / 6);
            data.LegFrameY = (int)MathHelper.Clamp(data.LegFrameY, 0, 4);
        }

        public override bool Draw(List<DrawData> playerDrawData, int drawType, Player drawPlayer, ref Texture2D texture, ref Texture2D glowTexture, ref Vector2 drawPosition, ref Rectangle frame, ref Color drawColor, ref Color glowColor, ref float rotation, ref SpriteEffects spriteEffects, ref Vector2 drawOrigin, ref float drawScale, float shadow)
        {
            // OO draw code was first try at something with "limbs" that rotate around other parts so its messy,
            // and I didn't feel like cleaning it up for this.

            if (shadow > 0)
                return false;

            var data = (OOSpecificData)drawPlayer.mount._mountSpecificData;

            MountData.xOffset = 18 * drawPlayer.direction;
            drawColor *= data.opacity;
            drawPosition.X += data.mountOffsetX;

            Color glowmaskColor = drawPlayer.eyeColor;
            if (drawPlayer.team > 0)
                glowmaskColor = Main.teamColor[drawPlayer.team];

            data.bodyFrame = texture.Frame(1, 6, 0, data.frameY);

            var effects = drawPlayer.direction == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            float thrusterScaleX = MathHelper.Lerp(1f, 0.5f, -drawPlayer.velocity.Y / 20);
            thrusterScaleX = MathHelper.Clamp(thrusterScaleX, 0.5f, 1f);
            float thrusterScaleY = MathHelper.Clamp(-drawPlayer.velocity.Y / 10, 0.9f, 2f);
            Vector2 p = drawPosition;

            int armsHeight = OO.armF.Value.Height / 3;
            Rectangle rectArmF = new(0, armsHeight * data.ArmFrameY[1], OO.armF.Value.Width, armsHeight);
            Rectangle rectArmB = new(0, armsHeight * data.ArmFrameY[0], OO.armB.Value.Width, armsHeight);
            Vector2 originArms = new(OO.armF.Value.Width / 2f + -6 * drawPlayer.direction, armsHeight / 2f - 14);

            int handsHeight = OO.hands.Value.Height / 3;
            Rectangle rectHandF = new(0, handsHeight * data.HandsFrameY[1], OO.hands.Value.Width / 2, handsHeight);
            Rectangle rectHandB = new(OO.hands.Value.Width / 2, handsHeight * data.HandsFrameY[0], OO.hands.Value.Width / 2, handsHeight);

            int armRHeight = OO.armR.Value.Height / 5;
            int armRWidth = OO.armR.Value.Width / 3;
            Rectangle rectArmRB = new(armRWidth * data.ArmFrameY[0], armRHeight * data.ArmRFrameY[0], armRWidth, armRHeight);
            Rectangle rectArmRF = new(armRWidth * data.ArmFrameY[1], armRHeight * data.ArmRFrameY[1], armRWidth, armRHeight);

            int headHeight = OO.head.Value.Height / 3;
            Rectangle rectHead = new(0, headHeight * data.HeadFrameY, OO.head.Value.Width, headHeight);

            int legsHeight = OO.legs.Value.Height / 5;
            Rectangle rectLegs = new(0, legsHeight * data.LegFrameY, OO.legs.Value.Width, legsHeight);

            if (drawType != 0)
                return false;

            if (data.frameY <= 0)
            {
                // Back Arm
                playerDrawData.Add(new DrawData(OO.armB.Value, p + new Vector2(drawPlayer.direction == -1 ? -34 : -10, -13), rectArmB, drawColor, data.ArmRot[0], originArms, drawScale, effects, 0)
                {
                    shader = drawPlayer.cMount
                });
                // Back Hand
                playerDrawData.Add(new DrawData(OO.hands.Value, p + new Vector2(drawPlayer.direction == -1 ? -34 : -10, -13), rectHandB, drawColor, data.ArmRot[0], originArms - new Vector2((drawPlayer.direction == -1 ? 29 : 12) + data.HandArmX[data.ArmFrameY[0]] * -drawPlayer.direction, 78 + data.HandArmY[data.ArmFrameY[0]]), drawScale, effects, 0)
                {
                    shader = drawPlayer.cMount
                });

                // Rockets Back
                playerDrawData.Add(new DrawData(OO.armR.Value, p + new Vector2(drawPlayer.direction == -1 ? -34 : -10, -13), rectArmRB, drawColor, data.ArmRot[0], originArms - new Vector2(drawPlayer.direction == -1 ? -3 : 14, 0), drawScale, effects, 0)
                {
                    shader = drawPlayer.cMount
                });
            }

            // Body

            Asset<Texture2D> thruster = Gigapora.thrusterBlue;
            Vector2 thrusterOrigin = new(thruster.Value.Width / 2f, thruster.Value.Height / 2f - 20);
            float maxSizeMulti = data.dashActiveTimer > 0 ? 3 : 1;
            for (int i = 0; i < 5; i++)
            {
                float offsetX = (float)Math.Sin((data.sinTimer + i * 40) / 2) / 4;
                float offsetY = (float)Math.Sin((data.sinTimer + i * 40) / 8) / 2;

                playerDrawData.Add(new DrawData(thruster.Value, p + RedeHelper.PolarVector(drawPlayer.direction == 1 ? -44 : 0, rotation) + RedeHelper.PolarVector(4, rotation + MathHelper.PiOver2), null, Color.White * data.opacity * MathHelper.Clamp(-drawPlayer.velocity.Y / 20, .7f, 1 * maxSizeMulti), rotation, thrusterOrigin, new Vector2(thrusterScaleX + offsetX, thrusterScaleY + offsetY), effects, 0));
            }
            thrusterScaleX = MathHelper.Lerp(1f, 0.5f, Math.Abs(drawPlayer.velocity.X) / 20);
            thrusterScaleX = MathHelper.Clamp(thrusterScaleX, 0.5f, 1f * maxSizeMulti);
            thrusterScaleY = MathHelper.Clamp(Math.Abs(drawPlayer.velocity.X) / 10, 0.9f, 2f * maxSizeMulti);

            playerDrawData.Add(new DrawData(thruster.Value, p + RedeHelper.PolarVector(30, rotation) + RedeHelper.PolarVector(drawPlayer.direction == 1 ? -64 : -40, rotation) + RedeHelper.PolarVector(4, rotation + MathHelper.PiOver2), null, Color.White * data.opacity * MathHelper.Clamp(Math.Abs(drawPlayer.velocity.X) / 20, 0f, 1f), rotation + MathHelper.PiOver2 * drawPlayer.direction, thrusterOrigin, new Vector2(thrusterScaleX, thrusterScaleY), effects, 0));

            playerDrawData.Add(new DrawData(texture, p + new Vector2(drawPlayer.direction == 1 ? -44 : 0, 0), data.bodyFrame, drawColor, rotation, data.bodyFrame.Size() / 2, drawScale, effects, 0)
            {
                shader = drawPlayer.cMount
            });

            playerDrawData.Add(new DrawData(OO.glowMono.Value, p + new Vector2(drawPlayer.direction == 1 ? -44 : 0, 0), data.bodyFrame, glowmaskColor * data.opacity, rotation, data.bodyFrame.Size() / 2, drawScale, effects, 0));

            if (data.frameY <= 0)
            {
                // Head
                playerDrawData.Add(new DrawData(OO.head.Value, p + new Vector2(drawPlayer.direction == 1 ? -44 : 0, 0), rectHead, drawColor, rotation, data.bodyFrame.Size() / 2 + new Vector2(drawPlayer.direction == 1 ? -48 : 4, -2), drawScale, effects, 0)
                {
                    shader = drawPlayer.cMount
                });

                playerDrawData.Add(new DrawData(OO.headGlowMono.Value, p + new Vector2(drawPlayer.direction == 1 ? -44 : 0, 0), rectHead, glowmaskColor * data.opacity, rotation, data.bodyFrame.Size() / 2 + new Vector2(drawPlayer.direction == 1 ? -48 : 4, -2), drawScale, effects, 0));
            }

            // Legs
            playerDrawData.Add(new DrawData(OO.legs.Value, p, rectLegs, drawColor, rotation, data.bodyFrame.Size() / 2 + new Vector2(22, -78), drawScale, effects, 0)
            {
                shader = drawPlayer.cMount
            });


            if (data.frameY <= 0)
            {
                // Front Arm
                playerDrawData.Add(new DrawData(OO.armF.Value, p + new Vector2(drawPlayer.direction == -1 ? 15 : -59, -22), rectArmF, drawColor, data.ArmRot[1], originArms, drawScale, effects, 0)
                {
                    shader = drawPlayer.cMount
                });

                playerDrawData.Add(new DrawData(OO.hands.Value, p + new Vector2(drawPlayer.direction == -1 ? 15 : -59, -22), rectHandF, drawColor, data.ArmRot[1], originArms - new Vector2((drawPlayer.direction == -1 ? 28 : 13) + data.HandArmX[data.ArmFrameY[1]] * -drawPlayer.direction, 78 + data.HandArmY[data.ArmFrameY[1]]), drawScale, effects, 0)
                {
                    shader = drawPlayer.cMount
                });

                playerDrawData.Add(new DrawData(OO.armR.Value, p + new Vector2(drawPlayer.direction == -1 ? 15 : -59, -22), rectArmRF, drawColor, data.ArmRot[1], originArms - new Vector2(drawPlayer.direction == -1 ? -3 : 14, 0), drawScale, effects, 0)
                {
                    shader = drawPlayer.cMount
                });

            }

            if (data.eyeFlareOpacity > 0)
            {
                Vector2 flarePos = p + new Vector2(drawPlayer.direction == 1 ? -18 : -18, -40);
                playerDrawData.Add(new DrawData(CommonTextures.BigFlare.Value, flarePos, null, glowmaskColor.WithAlpha(0) * data.eyeFlareOpacity, rotation, CommonTextures.BigFlare.Size() / 2, drawScale, effects, 0));
                playerDrawData.Add(new DrawData(CommonTextures.BigFlare.Value, flarePos, null, glowmaskColor.WithAlpha(0) * data.eyeFlareOpacity, rotation, CommonTextures.BigFlare.Size() / 2, drawScale * .5f, effects, 0));
            }
            return false;
        }
    }
    public class ObliterationDrive_Player : ModPlayer
    {
        public bool Active;
        public bool VisibleHitbox;
        public override void HideDrawLayers(PlayerDrawSet drawInfo)
        {
            if (Active && !Main.gameMenu)
            {
                foreach (PlayerDrawLayer drawLayer in PlayerDrawLayerLoader.Layers)
                {
                    if (drawLayer != PlayerDrawLayers.MountBack && drawLayer != PlayerDrawLayers.MountFront && drawLayer != GetInstance<ObliterationDrive_DrawPlayer>())
                        drawLayer.Hide();
                }
            }
        }
        public override void ResetEffects()
        {
            Active = false;
        }
        public override void PostUpdateEquips()
        {
            if (!Active)
                return;

            if (Player.statDefense < 80)
            {
                int value = 80 - Player.statDefense;
                Player.statDefense += value;
            }
        }
        public override void ModifyHurt(ref Player.HurtModifiers modifiers)
        {
            if (Active)
            {
                SoundEngine.PlaySound(SoundID.NPCHit42, Player.position);
                modifiers.FinalDamage *= 0.8f;
                modifiers.DisableSound();
            }
        }
    }
    public class ObliterationDrive_DrawPlayer : PlayerDrawLayer
    {
        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) => drawInfo.drawPlayer.GetModPlayer<ObliterationDrive_Player>().Active;
        public override Position GetDefaultPosition() => new AfterParent(PlayerDrawLayers.MountFront);

        public bool VisibleHitbox;
        public override void Draw(ref PlayerDrawSet drawInfo)
        {
            if (!drawInfo.drawPlayer.GetModPlayer<ObliterationDrive_Player>().VisibleHitbox)
                return;

            int x = (int)(drawInfo.Position.X - Main.screenPosition.X + (drawInfo.drawPlayer.width / 2));
            int y = (int)(drawInfo.Position.Y - Main.screenPosition.Y + (drawInfo.drawPlayer.height / 2));

            Texture2D texture = Request<Texture2D>("Redemption/Textures/Hitbox").Value;
            Rectangle rect = texture.Frame();
            Vector2 origin = rect.Size() / 2;

            DrawData item = new DrawData(texture, new Vector2(x, y), (Rectangle?)rect, drawInfo.colorArmorBody, 0f, origin, 1f, drawInfo.playerEffect, 0f);
            drawInfo.DrawDataCache.Add(item);
        }
    }
    public class ObliterationDrive_GlobalItem : GlobalItem
    {
        public override bool InstancePerEntity => true;
        public override GlobalItem Clone(Item item, Item itemClone)
        {
            return base.Clone(item, itemClone);
        }
        public override bool AltFunctionUse(Item item, Player player)
        {
            if (player.mount.Active && player.mount.Type == MountType<ObliterationDrive_Mount>() && item.type != ItemType<SwordRemote>())
                return false;
            return base.AltFunctionUse(item, player);
        }
        public override bool CanUseItem(Item item, Player player)
        {
            if (player.mount.Active && player.mount.Type == MountType<ObliterationDrive_Mount>() && item.type != ItemType<SwordRemote>())
                return false;
            
            return base.CanUseItem(item, player);
        }
    }
}