using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Buffs;
using Redemption.Buffs.NPCBuffs;
using Redemption.Globals;
using Redemption.NPCs.Friendly.SpiritSummons;
using Redemption.Particles;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Misc
{
    public class SpiritBanjo_Joe : ModProjectile
    {
        public override string Texture => "Redemption/NPCs/Kingdom/SpiritJoe";
        public Vector2[] oldPos = new Vector2[10];
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 10;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 58;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
        }
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            CheckActive(player);
            Projectile.LookAtEntity(player);

            if (Projectile.ai[0]++ > 300 && Projectile.ai[1] != 0)
            {
                if (++Projectile.frameCounter >= 10)
                {
                    Projectile.frameCounter = 0;
                    if (++Projectile.frame >= 4)
                        Projectile.frame = 0;
                }

                if (Projectile.ai[0] % 15 == 0)
                {
                    RedeDraw.SpawnCirclePulse(Projectile.Center, Color.LightBlue * .8f, 0.4f + ((Projectile.ai[0] - 300) / 60), Projectile);
                    if (!Main.LocalPlayer.RedemptionScreen().cutscene)
                        SoundEngine.PlaySound(CustomSounds.Banjo with { PitchVariance = 1 }, Projectile.position);

                    int MusicNote = Main.rand.Next(570, 573);
                    Vector2 SpawnPosition = Projectile.Center - new Vector2((5 * .8f) + (15 * Projectile.spriteDirection), (11 * .8f) + 11);
                    Vector2 NoteMovement = new(Projectile.velocity.X / 2, -1.5f);
                    NoteMovement.X *= Main.rand.NextFloat(0.5f, 1.5f);
                    NoteMovement.Y *= Main.rand.NextFloat(0.5f, 1.5f);
                    switch (MusicNote)
                    {
                        case 572:
                            SpawnPosition.X -= 8f;
                            break;
                        case 571:
                            SpawnPosition.X -= 4f;
                            break;
                    }

                    Gore.NewGore(Projectile.GetSource_FromThis(), SpawnPosition, NoteMovement, MusicNote, 0.8f);

                    foreach (NPC npc in Main.ActiveNPCs)
                    {
                        if (!npc.friendly || !npc.Redemption().spiritSummon)
                            continue;

                        if (npc.RedemptionNPCBuff().joeBuffID > 0)
                            continue;

                        if (Projectile.DistanceSQ(npc.Center) <= 600 * 600)
                        {
                            npc.AddBuff((int)Projectile.ai[1], 300);

                            for (int i = 0; i < 7; i++)
                            {
                                MusicNote = Main.rand.Next(570, 573);
                                SpawnPosition = RedeHelper.RandAreaInEntity(npc) - new Vector2(5, 11);
                                NoteMovement = new(npc.velocity.X / 2, -0.5f);
                                NoteMovement.X *= Main.rand.NextFloat(0.5f, 1.5f);
                                NoteMovement.Y *= Main.rand.NextFloat(0.5f, 1.5f);
                                switch (MusicNote)
                                {
                                    case 572:
                                        SpawnPosition.X -= 8f;
                                        break;
                                    case 571:
                                        SpawnPosition.X -= 4f;
                                        break;
                                }

                                Gore.NewGore(npc.GetSource_FromThis(), SpawnPosition, NoteMovement, MusicNote);
                            }
                        }
                    }
                }
                if (Projectile.ai[0] >= 360)
                {
                    Projectile.ai[0] = 0;
                    Projectile.netUpdate = true;
                }
            }
            if (Projectile.ai[0] == 300)
            {
                Projectile.ai[1] = Main.rand.Next(5) switch
                {
                    1 => BuffType<JoeSpiritBuff_Defense>(),
                    2 => BuffType<JoeSpiritBuff_Endurance>(),
                    3 => BuffType<JoeSpiritBuff_LifeRegen>(),
                    4 => BuffType<JoeSpiritBuff_Speed>(),
                    _ => (float)BuffType<JoeSpiritBuff_Damage>(),
                };
                Projectile.netUpdate = true;
            }

            if (Projectile.DistanceSQ(player.Center) >= 120 * 120)
            {
                float speed = MathHelper.Lerp(2, 30, Projectile.Distance(player.Center) / 1800f);
                speed = MathHelper.Clamp(speed, 2, 30);
                Projectile.Move(player.Center - new Vector2(50 * Projectile.spriteDirection, 50), speed, 10);
            }
            else if (Projectile.DistanceSQ(player.Center) <= 70 * 70)
            {
                Projectile.Move(player.Center, 4, 40, reverse: true);
            }
            else
                Projectile.velocity *= .96f;

            Projectile.position.Y += (float)Math.Sin(Projectile.localAI[0]++ / 70) / 2;
            Projectile.position.X += (float)Math.Sin(Projectile.localAI[0]++ / 60) / 4;

            if (Main.myPlayer == player.whoAmI && Projectile.DistanceSQ(player.Center) > 2000 * 2000)
            {
                Projectile.position = player.Center;
                Projectile.velocity *= 0.1f;
                Projectile.netUpdate = true;
            }

            if (SSBase.NoSpiritEffect(Projectile))
                Projectile.alpha = 0;
            else
            {
                Projectile.alpha += Main.rand.Next(-10, 11);
                Projectile.alpha = (int)MathHelper.Clamp(Projectile.alpha, 0, 30);
            }

            if (Projectile.timeLeft < 60)
                Projectile.alpha = (int)MathHelper.Lerp(255, 0, Projectile.timeLeft / 60f);

            for (int k = oldPos.Length - 1; k > 0; k--)
                oldPos[k] = oldPos[k - 1];
            oldPos[0] = Projectile.Center;

            if (!Main.rand.NextBool(80) || SSBase.NoSpiritEffect(Projectile))
                return;
            RedeParticleManager.CreateSpiritParticle(Projectile.RandAreaInEntity(), RedeHelper.Spread(2), 1, Main.rand.Next(90, 121));
        }
        private void CheckActive(Player player)
        {
            if (!player.dead && (player.HasBuff<CruxCardBuff>() || player.HasBuff<CruxCardBuff2>()))
                Projectile.timeLeft = 80;
        }

        Asset<Texture2D> coloredJoe;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Color color = Color.White;

            bool noSpiritEffect = SSBase.NoSpiritEffect(Projectile);
            if (noSpiritEffect)
            {
                coloredJoe ??= Request<Texture2D>(Texture + "_Colored");
                texture = coloredJoe;
                color = lightColor;
            }

            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Rectangle rect = texture.Frame(1, 4, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() / 2;

            for (int k = 0; k < oldPos.Length; k++)
            {
                Vector2 drawPos = oldPos[k] - Main.screenPosition;
                Color oldColor = color * ((oldPos.Length - k) / (float)oldPos.Length);
                Main.EntitySpriteDraw(texture.Value, drawPos, rect, Projectile.GetAlpha(oldColor.WithAlpha(0)) * .2f, Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            }
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(Color.White), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            return false;
        }
    }
}