using Redemption.Biomes;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts;
using Redemption.NPCs.Friendly;
using Redemption.Particles;
using Redemption.WorldGeneration.Soulless;
using SubworldLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using static Terraria.ModLoader.BackupIO;

namespace Redemption.Globals.Players
{
    public class AbilityPlayer : ModPlayer
    {
        public bool Spiritwalker;
        public bool SpiritwalkerActive;
        public int SpiritwalkerTimer;
        public int SpiritwalkerCooldown;
        public bool SpiritwalkerWeak;

        public bool Stardash;
        public bool StardashOff;
        public bool respawnWithStardash;

        public bool Truesight;

        public override void Initialize()
        {
            Spiritwalker = false;
            Stardash = false;
            Truesight = false;
        }
        public override void SaveData(TagCompound tag)
        {
            var abilityS = new List<string>();
            if (Spiritwalker) abilityS.Add("Spiritwalker");
            if (Stardash) abilityS.Add("Stardash");
            if (Truesight) abilityS.Add("Truesight");

            tag["abilityS"] = abilityS;
        }
        public override void LoadData(TagCompound tag)
        {
            var abilityS = tag.GetList<string>("abilityS");
            Spiritwalker = abilityS.Contains("Spiritwalker");
            Stardash = abilityS.Contains("Stardash");
            Truesight = abilityS.Contains("Truesight");
        }
        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if (!SubworldSystem.IsActive<SoullessSub_AutomatonQuest>())
            {
                if (Spiritwalker && SpiritwalkerCooldown <= 0 && Redemption.RedeSpiritwalkerAbility.Current && Player.active && !Player.dead && (Truesight || !Player.InModBiome<SoullessBiome>()))
                {
                    if (SpiritwalkerTimer++ >= 60)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.PortalWub with { Volume = 2f, Pitch = -0.5f }, Player.position);
                        SpiritwalkerActive = !SpiritwalkerActive;
                        SpiritwalkerCooldown = 60;
                        SpiritwalkerTimer = 0;
                    }
                }
                else
                    SpiritwalkerTimer--;

                SpiritwalkerCooldown--;
                SpiritwalkerCooldown = (int)MathHelper.Clamp(SpiritwalkerCooldown, 0, 60);
                SpiritwalkerTimer = (int)MathHelper.Clamp(SpiritwalkerTimer, 0, 60);
            }

            if (Player.GetModPlayer<ScreenPlayer>().cutscene)
                return;

            if (Redemption.RedeDashAbility.JustPressed && CanUseDash())
            {
                if (Player.controlRight)
                    DashDir = DashRight;
                else if (Player.controlLeft)
                    DashDir = DashLeft;
                else if (Player.controlDown)
                    DashDir = DashDown;
                else if (Player.controlUp)
                    DashDir = DashUp;
                else
                    DashDir = Player.direction == 1 ? 2 : 3;
            }
        }
        public override void OnRespawn()
        {
            if (respawnWithStardash)
            {
                Point spawn = new Point(Player.SpawnX, Player.SpawnY);
                if (Player.SpawnX <= -1 || Player.SpawnY <= -1)
                    spawn = new Point(Main.spawnTileX, Main.spawnTileY);
                RedeHelper.SpawnNPC(Player.GetSource_Death(), spawn.X * 16, spawn.Y * 16, NPCType<StardashSoul>(), 0, 0, Player.whoAmI);
                respawnWithStardash = false;
            }
        }
        public override void PreUpdate()
        {
            if (Main.dedServ)
                return;

            Player.ManageSpecialBiomeVisuals("MoR:SpiritSky", false, Player.Center);
            Player.ManageSpecialBiomeVisuals("MoR:TruesightSky", false, Player.Center);
            Player.ManageSpecialBiomeVisuals("MoR:FogOverlay", false);
        }
        public override void DrawEffects(PlayerDrawSet drawInfo, ref float r, ref float g, ref float b, ref float a, ref bool fullBright)
        {
            if (SpiritwalkerTimer > 0)
            {
                if (Main.rand.NextBool(2) && drawInfo.shadow == 0f)
                {
                    for (int k = 0; k < 3; k++)
                    {
                        Vector2 vector;
                        double angle = Main.rand.NextDouble() * 2d * Math.PI;
                        vector.X = (float)(Math.Sin(angle) * (130 - (SpiritwalkerTimer * 2)));
                        vector.Y = (float)(Math.Cos(angle) * (130 - (SpiritwalkerTimer * 2)));
                        Dust dust2 = Main.dust[Dust.NewDust(drawInfo.Center + vector, 2, 2, DustID.DungeonSpirit, Scale: 2)];
                        dust2.noGravity = true;
                        dust2.noLight = true;
                        Color dustColor = new(180, 255, 255) { A = 0 };
                        dust2.color = dustColor;
                        dust2.velocity = dust2.position.DirectionTo(drawInfo.Center) * 8f;
                    }
                }
            }
        }

        public const int DashDown = 0;
        public const int DashUp = 1;
        public const int DashRight = 2;
        public const int DashLeft = 3;

        public int DashCooldown = 100;
        public int DashDuration = 7;

        public const float DashVelocity = 40f;
        public Vector2 dashVel;

        public int DashDir = -1;

        public int DashDelay = 0;
        public int DashTimer = 0;

        public bool hasNebWings;

        public override void ResetEffects()
        {
            if (!StardashOff && DashDir == -1 && CanUseDash())
            {
                if (Player.controlRight && Player.releaseRight && Player.doubleTapCardinalTimer[DashRight] < 15)
                    DashDir = DashRight;
                else if (Player.controlLeft && Player.releaseLeft && Player.doubleTapCardinalTimer[DashLeft] < 15)
                    DashDir = DashLeft;
                else if (Player.controlDown && Player.releaseDown && Player.doubleTapCardinalTimer[DashDown] < 15)
                    DashDir = DashDown;
                else if (Player.controlUp && Player.releaseUp && Player.doubleTapCardinalTimer[DashUp] < 15)
                    DashDir = DashUp;
                else
                    DashDir = -1;
            }

            if (DashDelay > 0)
                DashDir = -1;

            hasNebWings = false;
        }
        public override void PostUpdateRunSpeeds()
        {
            if (DashTimer > 0)
            {
                Player.jump = 0;
                Player.wingsLogic = -1;
                Player.maxFallSpeed += 40;
            }
        }
        public override void PreUpdateMovement()
        {
            if (CanUseDash() && DashDir != -1 && DashDelay == 0)
            {
                Vector2 newVelocity = Player.velocity;

                switch (DashDir)
                {
                    case DashUp when Player.velocity.Y > -DashVelocity:
                    case DashDown when Player.velocity.Y < DashVelocity:
                        {
                            float dashDirection = DashDir == DashDown ? 1 : -1f;
                            newVelocity.X = 0;
                            newVelocity.Y = dashDirection * DashVelocity;
                            break;
                        }
                    case DashLeft when Player.velocity.X > -DashVelocity:
                    case DashRight when Player.velocity.X < DashVelocity:
                        {
                            float dashDirection = DashDir == DashRight ? 1 : -1;
                            newVelocity.X = dashDirection * DashVelocity;
                            newVelocity.Y = 0;
                            break;
                        }
                    default:
                        return;
                }
                DashDir = -1;
                Player.velocity = newVelocity;
                dashVel = newVelocity;

                DashDelay = DashCooldown - (hasNebWings && Player.wings > 0 ? 20 : 0);
                DashTimer = DashDuration + (hasNebWings && Player.wings > 0 ? 3 : 0);
                DashTimer = newVelocity.X == 0 ? DashTimer - 2 : DashTimer;
                Player.ChangeDir(newVelocity.X > 0 ? 1 : -1);

                SoundEngine.PlaySound(SoundID.Item74, Player.position);
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.Teleport1, Player.position);

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    DustHelper.DrawParticleStar(Player.Center, Color.IndianRed * .5f, 5, 0.5f, 3, 0.7f, 2, 0, ai1: Main.rand.Next(20, 30));
                    DustHelper.DrawParticleStar(Player.Center, Color.Pink * .5f, 5, 1f, 3, 0.7f, 2, 0, ai1: Main.rand.Next(20, 30));
                    DustHelper.DrawParticleStar(Player.Center, Color.Purple * .5f, 5, 1.5f, 3, 0.7f, 2, 0, ai1: Main.rand.Next(20, 30));
                    DustHelper.DrawParticleStar(Player.Center, Color.Blue * .5f, 5, 2f, 3, 0.7f, 2, 0, ai1: Main.rand.Next(20, 30));
                }
            }
            else DashDir = -1;

            if (DashDelay > 0)
                DashDelay--;

            if (DashDelay == 1)
            {
                for (int i = 0; i < 8; i++)
                {
                    Dust dust = Main.dust[Dust.NewDust(Player.Center + Player.velocity, 2, 2, DustType<GlowDust>())];
                    dust.noGravity = true;
                    dust.noLight = true;
                    Color dustColor = new(Main.DiscoR, Main.DiscoG, Main.DiscoB) { A = 0 };
                    dust.color = dustColor * .4f;
                }
                SoundEngine.PlaySound(SoundID.MaxMana with { Pitch = -.2f }, Player.position);
            }

            if (DashTimer > 0)
            {
                Player.eocDash = DashTimer - 1;
                Player.armorEffectDrawShadowEOCShield = true;

                Player.immune = true;
                Player.immuneTime = (int)MathHelper.Max(Player.immuneTime, 4);
            }
            if (DashTimer-- == 1)
            {
                if (hasNebWings && ((Player.velocity.X < 0 && Player.controlLeft) ||
                    (Player.velocity.X > 0 && Player.controlRight) ||
                    (Player.velocity.Y > 0 && Player.controlDown) ||
                    (Player.velocity.Y < 0 && Player.controlUp)))
                {
                    Player.velocity = dashVel * 0.5f;
                }
                else
                {
                    Player.velocity = dashVel * 0.25f;
                }
                dashVel *= 0;
            }
        }
        public override void PostUpdate()
        {
            if (DashTimer > 0)
            {
                for (int i = 0; i < 3; i++)
                    RedeParticleManager.CreateRainbowParticle(Player.Center, RedeHelper.Spread(3), Main.rand.NextFloat(.4f, .8f), .2f, Main.rand.Next(20, 40));
                for (int i = 0; i < 8; i++)
                {
                    Dust dust = Main.dust[Dust.NewDust(Player.Center, 2, 2, DustType<GlowDust>(), Scale: 2)];
                    dust.noGravity = true;
                    dust.noLight = true;
                    Color dustColor = new(Main.DiscoR, Main.DiscoG, Main.DiscoB) { A = 0 };
                    dust.color = dustColor * .3f;
                }
                Player.velocity = dashVel;
            }
        }
        private bool CanUseDash()
        {
            return Stardash
                && !Player.CCed
                && !Player.mount.Active
                && !Player.HasBuff(BuffType<StunnedDebuff>());
        }
    }
}