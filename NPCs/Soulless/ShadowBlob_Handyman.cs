using Microsoft.Xna.Framework.Graphics;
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
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Soulless
{
    public class ShadowBlob_Handyman : ModNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 1;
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
            NPC.width = 132;
            NPC.height = 112;
            NPC.alpha = 255;
            NPC.lavaImmune = true;
            NPC.chaseable = false;
            NPC.noGravity = true;
            NPC.dontTakeDamage = true;
            NPC.ShowNameOnHover = false;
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
                    Rectangle zone = new((SoullessArea.Offset.X + 1180) * 16, (SoullessArea.Offset.Y + 916) * 16, 16 * 16, 39 * 16);
                    if (Main.LocalPlayer.RedemptionSubworld().inShadowForest && Main.LocalPlayer.Hitbox.Intersects(zone))
                    {
                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            SoullessArea.soullessInts[2] = 1;
                            if (Main.netMode == NetmodeID.Server)
                                NetMessage.SendData(MessageID.WorldData);
                        }

                        if (!Main.dedServ)
                            SoundEngine.PlaySound(new SoundStyle("Redemption/Sounds/Ambient/SoullessNoise4") { Pitch = 1f, Volume = .7f });

                        NPC.target = Main.LocalPlayer.whoAmI;
                        player = Main.player[NPC.target];

                        NPC.Shoot(new Vector2(player.Center.X, (SoullessArea.Offset.Y + 967) * 16), ProjectileType<ShadowBlob_Handyman_Hand>(), 0, Vector2.Zero, ai2: NPC.whoAmI);
                        NPC.ai[2] = 1;
                        NPC.netUpdate = true;
                    }
                    break;
                case 1:
                    if (NPC.alpha > 0)
                        NPC.alpha -= 5;

                    player.AddBuff(BuffType<StalkerDebuff>(), 120);
                    player.RedemptionScreen().cutscene = true;

                    player.RedemptionScreen().ScreenShakeIntensity += .3f;
                    if (NPC.ai[1]++ < 600)
                        NPC.position.Y -= 0.01f;
                    if (NPC.ai[1] >= 60 && SoullessArea.soullessInts[2] >= 3)
                    {
                        FadeEffect.StartFadeIn(.01, true);
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.SpookyNoise with { Pitch = .2f });

                        NPC.ai[1] = 0;
                        NPC.ai[2] = 3;
                        NPC.netUpdate = true;
                    }
                    break;
                case 3:
                    player.ClearBuff(BuffType<StalkerDebuff>());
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

                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.MaskLaugh1 with { Pitch = -1f, Volume = .1f }, NPC.position);
                    NPC.active = false;
                    break;
            }
        }
        public override Color? GetAlpha(Color drawColor)
        {
            return Color.White * NPC.Opacity;
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> tex = TextureAssets.Npc[Type];
            SpriteEffects effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.NegativeDye);
            spriteBatch.End();
            spriteBatch.BeginAdditive(true);
            GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);

            spriteBatch.Draw(tex.Value, NPC.Center + RedeHelper.Spread(2) - screenPos, NPC.frame, NPC.GetAlpha(Color.White) * .5f, NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);

            spriteBatch.End();
            spriteBatch.BeginDefault();

            spriteBatch.Draw(tex.Value, NPC.Center - screenPos, NPC.frame, Color.White * NPC.Opacity, 0, NPC.frame.Size() / 2, NPC.scale, effects, 0);
            return false;
        }
    }
    public class ShadowBlob_Handyman2 : ModNPC
    {
        public override void SetStaticDefaults()
        {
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
            NPC.height = 66;
            NPC.lavaImmune = true;
            NPC.chaseable = false;
            NPC.dontTakeDamage = true;
            NPC.ShowNameOnHover = false;
        }
        public override bool CheckActive() => false;
        public override void AI()
        {
            if (SoullessArea.soullessInts[3] >= 3)
                NPC.active = false;

            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();
            Player player = Main.player[NPC.target];

            if (NPC.ai[3] is 1)
            {
                for (int i = 0; i < 20; i++)
                {
                    int dust = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustType<ShadowMatterDust>(), Main.rand.NextFloat(.5f, 1));
                    Main.dust[dust].velocity *= 3f;
                }

                FadeEffect.StartFadeIn(.02, true);
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.SpookyNoise with { Pitch = .5f }, NPC.position);
                SoundEngine.PlaySound(SoundID.NPCDeath21 with { Pitch = -.5f }, NPC.position);
                NPC.active = false;
            }
            else
            {
                if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 100 * 100)
                {
                    NPC.ai[3] = 1;
                    NPC.netUpdate = true;
                }
            }
        }
        public override Color? GetAlpha(Color drawColor)
        {
            return Color.White * NPC.Opacity;
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> tex = TextureAssets.Npc[Type];
            SpriteEffects effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.NegativeDye);
            spriteBatch.End();
            spriteBatch.BeginAdditive(true);
            GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);

            spriteBatch.Draw(tex.Value, NPC.Center + RedeHelper.Spread(2) - screenPos, NPC.frame, NPC.GetAlpha(Color.White) * .5f, NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);

            spriteBatch.End();
            spriteBatch.BeginDefault();

            spriteBatch.Draw(tex.Value, NPC.Center - screenPos, NPC.frame, Color.White * NPC.Opacity, 0, NPC.frame.Size() / 2, NPC.scale, effects, 0);
            return false;
        }
    }
}