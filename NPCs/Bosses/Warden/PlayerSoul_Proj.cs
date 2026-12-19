using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.Globals;
using Redemption.Particles;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Warden
{
    public class PlayerSoul_Proj : ModProjectile
    {
        public override string Texture => "Redemption/Textures/WhiteOrb";
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Soul Fragment");
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }
        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 600;
            Projectile.alpha = 255;
        }
        public Vector2 vector;
        public float speed = 10;
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, Projectile.Opacity, Projectile.Opacity, Projectile.Opacity);
            RedeParticleManager.CreateSpiritParticle(Projectile.RandAreaInEntity() + (Projectile.velocity * 10), Vector2.Zero, cageOpacity > 1 ? .5f : 1f, Main.rand.Next(20, 30));
            if (Projectile.ai[1] < 0)
            {
                Projectile.Kill();
                return;
            }

            Player player = Main.player[(int)Projectile.ai[1]];
            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }
            switch (Projectile.ai[0])
            {
                case 0:
                    if (Projectile.alpha > 0)
                        Projectile.alpha -= 5;
                    Projectile.velocity *= .96f;

                    if (cageOpacity < 1.5f && Projectile.velocity.Length() < 1)
                        cageOpacity += .1f;
                    if (cageOpacity >= 1.5f)
                        cageOffset -= 2;
                    if (cageOffset <= 0)
                    {
                        SoundEngine.PlaySound(CustomSounds.ChainHit, Projectile.position);
                        cageOffset = 0;
                        Projectile.ai[0] = 1;
                        vector = Projectile.Center;
                        Projectile.netUpdate = true;
                    }
                    break;
                case 1:
                    if (Projectile.localAI[0]++ > 40)
                    {
                        bool colliding = true;
                        Projectile.Center = Warden.PosPick() - new Vector2(0, 80);
                        while (colliding)
                        {
                            colliding = false;
                            for (int p = 0; p < Main.maxProjectiles; p++)
                            {
                                Projectile clearCheck = Main.projectile[p];
                                if (!clearCheck.active || clearCheck.whoAmI == Projectile.whoAmI || clearCheck.type != ProjectileType<PlayerSoul_Proj>() || Projectile.DistanceSQ(clearCheck.Center) > 200 * 200)
                                    continue;

                                Projectile.Center = Warden.PosPick() - new Vector2(0, 80);
                                colliding = true;
                                break;
                            }
                            for (int p = 0; p < Main.maxNPCs; p++)
                            {
                                NPC clearCheck = Main.npc[p];
                                if (!clearCheck.active || clearCheck.type != NPCType<CagedSoul>() || Projectile.DistanceSQ(clearCheck.Center) > 200 * 200)
                                    continue;

                                Projectile.Center = Warden.PosPick() - new Vector2(0, 80);
                                colliding = true;
                                break;
                            }
                        }
                        if (!colliding)
                        {
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.Reflect with { Volume = .5f }, vector);
                            int steps = (int)Projectile.Distance(vector) / 8;
                            for (int i = 0; i < steps; i++)
                            {
                                RedeParticleManager.CreateSpiritParticle(Vector2.Lerp(Projectile.Center, vector, (float)i / steps), vector.DirectionTo(Projectile.Center) * 2, 1f, Main.rand.Next(20, 30));
                            }
                            Projectile.velocity *= 0;
                            Projectile.ai[0] = 2;
                        }
                    }
                    break;
                case 2:
                    for (int k = 0; k < 12; k++)
                    {
                        Vector2 dustVector;
                        double angle = Main.rand.NextDouble() * 2d * Math.PI;
                        dustVector.X = (float)(Math.Sin(angle) * 50);
                        dustVector.Y = (float)(Math.Cos(angle) * 50);
                        RedeParticleManager.CreateSpiritParticle(Projectile.Center + dustVector, Projectile.DirectionTo(dustVector) * 6f, 1f, Main.rand.Next(20, 30));
                    }
                    RedeHelper.SpawnNPC(Projectile.GetSource_FromAI(), (int)Projectile.position.X, (int)Projectile.position.Y, NPCType<CagedSoul>(), player.whoAmI);
                    Projectile.Kill();
                    break;
            }
        }
        private float cageOpacity;
        private float cageOffset = 30;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            Main.EntitySpriteDraw(texture, position, null, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k];
                Color color = Projectile.GetAlpha(Color.White) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos + Projectile.Size / 2f - Main.screenPosition, null, Projectile.GetAlpha(color), Projectile.rotation, origin, Projectile.scale, 0, 0f);
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();

            if (cageOpacity <= 0)
                return false;
            Texture2D cage = Request<Texture2D>("Redemption/NPCs/Bosses/Warden/CagedSoul_OpenCage").Value;
            Rectangle rect2 = new(0, 0, cage.Width / 2, cage.Height);
            Rectangle rect3 = new(cage.Width / 2, 0, cage.Width / 2, cage.Height);
            Vector2 origin2 = new(cage.Width / 4f, cage.Height / 2f);

            Main.EntitySpriteDraw(cage, position + new Vector2(0, -cageOffset), new Rectangle?(rect2), lightColor * cageOpacity, Projectile.rotation, origin2, Projectile.scale, 0, 0f);
            Main.EntitySpriteDraw(cage, position + new Vector2(0, cageOffset), new Rectangle?(rect3), lightColor * cageOpacity, Projectile.rotation, origin2, Projectile.scale, 0, 0f);

            return false;
        }
    }
}