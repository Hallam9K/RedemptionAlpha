using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.NPCs.Bosses.Warden;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Soulless
{
    public class ShadowBlob_Restrained : ModNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 28;
            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 1;
            NPC.damage = 0;
            NPC.defense = 0;
            NPC.knockBackResist = 0f;
            NPC.HitSound = SoundID.NPCHit3;
            NPC.DeathSound = SoundID.NPCDeath6;
            NPC.width = 54;
            NPC.height = 47;
            NPC.alpha = 255;
            NPC.lavaImmune = true;
            NPC.chaseable = false;
            NPC.dontTakeDamage = true;
            NPC.ShowNameOnHover = false;
            NPC.scale = 2;
            NPC.hide = true;
        }
        public override void DrawBehind(int index)
        {
            Main.instance.DrawCacheNPCsOverPlayers.Add(index);
        }
        public override bool CheckActive() => false;
        public override void AI()
        {
            if (SoullessArea.soullessInts[3] >= 3)
                NPC.active = false;

            NPC.spriteDirection = -1;
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();
            Player player = Main.player[NPC.target];

            switch (NPC.ai[2])
            {
                default:
                    if (Main.LocalPlayer.position.X < (SoullessArea.Offset.X + 938) * 16 && Main.LocalPlayer.position.Y > (SoullessArea.Offset.Y + 890) * 16 && Main.LocalPlayer.RedemptionSubworld().inShadowForest)
                    {
                        NPC.target = Main.LocalPlayer.whoAmI;
                        NPC.ai[2] = 1;
                        NPC.netUpdate = true;
                    }
                    break;
                case 1:
                    RedeSystem.Silence = true;
                    player.AddBuff(BuffType<StalkerDebuff>(), 120);

                    Rectangle zone = new((SoullessArea.Offset.X + 1004) * 16, (SoullessArea.Offset.Y + 949) * 16, 11 * 16, 8 * 16);
                    if (Main.LocalPlayer.RedemptionSubworld().inShadowForest && Main.LocalPlayer.Hitbox.Intersects(zone))
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(new SoundStyle("Redemption/Sounds/Ambient/SoullessNoise1") { Pitch = .2f, Volume = .2f });

                        NPC.ai[2] = 2;
                        NPC.netUpdate = true;
                    }
                    break;
                case 2:
                    if (NPC.alpha > 0)
                        NPC.alpha -= 5;

                    player.position = player.oldPosition;
                    player.velocity *= 0;

                    RedeSystem.Silence = true;
                    player.AddBuff(BuffType<StalkerDebuff>(), 120);
                    player.AddBuff(BuffType<Stunned2Debuff>(), 2);
                    player.RedemptionScreen().cutscene = true;

                    if (NPC.ai[1]++ % 4 == 0 && NPC.ai[1] <= 34)
                    {
                        NPC.Shoot(player.Bottom + new Vector2(Main.rand.Next(-20, 21), 4), ProjectileType<ShadowBlob_Chain>(), 0, new Vector2(Main.rand.NextFloat(-6, 6), -10), CustomSounds.ChainHit with { Pitch = -.5f }, ai2: NPC.whoAmI);
                        NPC.Shoot(player.Bottom + new Vector2(Main.rand.Next(-20, 21), 4), ProjectileType<ShadowBlob_Chain>(), 0, new Vector2(Main.rand.NextFloat(-6, 6), -10), CustomSounds.ChainHit with { Pitch = -1f }, ai2: NPC.whoAmI);
                    }
                    if (NPC.ai[1] >= 300)
                    {
                        FadeEffect.StartFadeIn(.02, true);
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.SpookyNoise with { Pitch = .7f });
                        aniType = WALK;

                        NPC.ai[1] = 0;
                        NPC.ai[2] = 3;
                        NPC.netUpdate = true;
                    }
                    break;
                case 3:
                    GrabPlayer grabPlayer = player.GetModPlayer<GrabPlayer>();
                    grabPlayer.BeingGrabbed(NPC.whoAmI, CustomSounds.ChainHit.WithPitchOffset(.5f).WithVolumeScale(.5f), false);

                    player.position = player.oldPosition + RedeHelper.Spread(grabPlayer.StruggleCounter / 40f);
                    player.velocity *= 0;

                    player.AddBuff(BuffType<StalkerDebuff>(), 120);
                    player.AddBuff(BuffType<Stunned2Debuff>(), 2);
                    player.RedemptionScreen().cutscene = true;

                    if (NPC.frameCounter == 15 && (NPC.frame.Y == 9 * NPC.frame.Height || NPC.frame.Y == 13 * NPC.frame.Height))
                    {
                        NPC.velocity.X -= 2;
                    }
                    if (NPC.frameCounter == 15 && (NPC.frame.Y == 10 * NPC.frame.Height || NPC.frame.Y == 10 * NPC.frame.Height))
                    {
                        SoundEngine.PlaySound(SoundID.DD2_EtherianPortalSpawnEnemy with { Pitch = -1f, MaxInstances = 6 }, NPC.position);
                    }
                    BaseAI.WalkupHalfBricks(NPC);

                    NPC.velocity.X *= .94f;

                    if (NPC.position.X < player.position.X + 180)
                    {
                        FadeEffect.StartFadeIn(.02, true);
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.SpookyNoise with { Pitch = .2f });
                        aniType = SLAM_START;
                        NPC.position.X = player.position.X + 10;
                        NPC.velocity.X = 0;

                        NPC.ai[1] = 0;
                        NPC.ai[2] = 4;
                        NPC.netUpdate = true;
                    }
                    break;
                case 4:
                    grabPlayer = player.GetModPlayer<GrabPlayer>();
                    grabPlayer.BeingGrabbed(NPC.whoAmI, CustomSounds.ChainHit.WithPitchOffset(.5f).WithVolumeScale(.5f), false);

                    player.position = player.oldPosition + RedeHelper.Spread(grabPlayer.StruggleCounter / 40f);
                    player.velocity *= 0;

                    player.RedemptionScreen().ScreenShakeIntensity += .3f;

                    RedeSystem.Silence = true;
                    player.AddBuff(BuffType<StalkerDebuff>(), 120);
                    player.AddBuff(BuffType<Stunned2Debuff>(), 2);
                    player.RedemptionScreen().cutscene = true;

                    if (NPC.ai[1]++ == 225)
                        aniType = SLAM;

                    if (NPC.ai[1] >= 240)
                    {
                        player.ClearBuff(BuffType<Stunned2Debuff>());
                        foreach (Projectile candle in Main.ActiveProjectiles)
                        {
                            if (candle.ModProjectile is not WardenCandle || candle.owner != player.whoAmI)
                                continue;

                            SoundEngine.PlaySound(SoundID.Zombie82 with { Volume = 2 }, candle.position);
                            candle.localAI[0] = 50;
                            for (int i = 0; i < 3; i++)
                            {
                                Dust dust = Dust.NewDustDirect(candle.position, candle.width, candle.height, DustID.AncientLight, 0f, 0f, 100, default, 1);
                                dust.velocity = -candle.DirectionTo(dust.position);
                            }
                            candle.frame = 8;

                            Main.LocalPlayer.AddBuff(BuffID.Darkness, 120);
                        }
                        for (int i = 0; i < 30; i++)
                        {
                            int dust = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustType<ShadowMatterDust>(), Main.rand.NextFloat(.5f, 1));
                            Main.dust[dust].velocity *= 0f;
                        }
                        SoundEngine.PlaySound(SoundID.NPCDeath19 with { Pitch = -1f }, NPC.position);


                        FadeEffect.StartFadeIn(.005, true);
                        if (!Main.dedServ)
                        {
                            SoundEngine.PlaySound(CustomSounds.EarthBoom with { Pitch = -1 }, NPC.position);
                            SoundEngine.PlaySound(CustomSounds.SpookyNoise with { Pitch = .3f });
                            SoundEngine.PlaySound(new SoundStyle("Redemption/Sounds/Ambient/SoullessNoise4") { Pitch = .3f, Volume = .4f });
                        }
                        NPC.active = false;
                    }
                    break;
            }
        }
        public override bool? CanFallThroughPlatforms() => true;
        public override Color? GetAlpha(Color drawColor)
        {
            return Color.White * NPC.Opacity;
        }

        int aniType;
        const int WALK = 1, SLAM_START = 2, SLAM = 3;
        public override void FindFrame(int frameHeight)
        {
            switch (aniType)
            {
                default:
                    if (++NPC.frameCounter >= 20)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 3 * frameHeight)
                            NPC.frame.Y = 0;
                    }
                    break;
                case WALK:
                    if (NPC.frame.Y < 4 * frameHeight)
                        NPC.frame.Y = 4 * frameHeight;

                    if (++NPC.frameCounter >= 20)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 13 * frameHeight)
                            NPC.frame.Y = 5 * frameHeight;
                    }
                    break;
                case SLAM_START:
                    if (NPC.frame.Y < 14 * frameHeight)
                        NPC.frame.Y = 14 * frameHeight;

                    if (++NPC.frameCounter >= 20)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 21 * frameHeight)
                            NPC.frame.Y = 21 * frameHeight;
                    }
                    break;
                case SLAM:
                    if (NPC.frame.Y < 22 * frameHeight)
                        NPC.frame.Y = 22 * frameHeight;

                    if (++NPC.frameCounter >= 5)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 27 * frameHeight)
                            NPC.frame.Y = 27 * frameHeight;
                    }
                    break;
            }
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> tex = TextureAssets.Npc[Type];
            SpriteEffects effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            spriteBatch.Draw(tex.Value, NPC.Center - new Vector2(0, 24) - screenPos, NPC.frame, Color.White * NPC.Opacity, 0, NPC.frame.Size() / 2, NPC.scale, effects, 0);
            return false;
        }
    }
}