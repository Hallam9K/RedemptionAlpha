using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Projectiles.Magic;
using Redemption.Textures;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.Templar
{
    public class LightOrb_NPCProj : LightOrb_Proj
    {
        public override string Texture => "Redemption/Textures/WhiteOrb";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.friendly = true;
        }

        Vector2 origin;
        public override void AI()
        {
            Projectile.velocity *= 0.96f;
            if (Projectile.localAI[1] == 0)
            {
                Projectile.ai[0] += 0.01f;
                if (Projectile.ai[0] > 0.04f)
                    Projectile.localAI[1] = 1;
            }
            else if (Projectile.localAI[1] == 1)
            {
                Projectile.ai[0] -= 0.01f;
                if (Projectile.ai[0] < -0.04f)
                    Projectile.localAI[1] = 0;
            }
            squish += Projectile.ai[0];
            rayOpacity -= .58f;
            rayOpacity = MathHelper.Max(rayOpacity, 0);

            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active )
                return;

            if (host.HasPlayerTarget)
            {
                int closePlayer = Projectile.GetNearestAlivePlayer();
                if (closePlayer >= 0 && Main.player[closePlayer].DistanceSQ(Projectile.Center) <= 500 * 500)
                {
                    if (Projectile.localAI[0]++ == 40)
                        origin = Main.player[closePlayer].Center;

                    if (Projectile.localAI[0] >= 60 && origin != Vector2.Zero)
                    {
                        for (int i = 0; i < 4; i++)
                        {
                            MakeParticle();
                            randRot[i] = Main.rand.NextFloat(-.1f, .1f);
                            distance[i] = Main.rand.Next(70, 101);
                        }
                        rayOpacity = 1;

                        SoundEngine.PlaySound(SoundID.Item115 with { Volume = .5f }, Projectile.position);
                        Projectile.localAI[0] = 0;

                        RedeHelper.PlayerRadiusDamage(40, origin, Projectile, Projectile.damage, Projectile.knockBack);
                    }
                }
            }
            else if (host.HasNPCTarget)
            {
                if (HostAttacker() != null && HostAttacker().DistanceSQ(Projectile.Center) <= 500 * 500)
                {
                    if (Projectile.localAI[0]++ >= 20 && Projectile.OwnedLocally)
                    {
                        SoundEngine.PlaySound(SoundID.Item115 with { Volume = .5f }, Projectile.position);
                        for (int i = 0; i < Main.rand.Next(2, 4); i++)
                        {
                            MakeParticle();
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<LightOrbRay_Proj>(), 0, Projectile.knockBack, Projectile.owner, HostAttacker().whoAmI, Projectile.whoAmI);
                        }
                        Projectile.localAI[0] = 0;
                        BaseAI.DamageNPC(HostAttacker() as NPC, Projectile.damage, Projectile.knockBack, Projectile, crit: RedeHelper.HeldItemCrit(Projectile));
                    }
                }
            }
        }
        private float[] randRot = new float[4];
        private float[] distance = new float[4];
        private float rayOpacity;
        public override void PostDraw(Color lightColor)
        {
            if (Projectile.localAI[0] >= 40 && origin != Vector2.Zero)
            {
                Asset<Texture2D> flare = CommonTextures.WhiteFlare;

                Main.EntitySpriteDraw(flare.Value, origin - Main.screenPosition, null, Color.LightYellow.WithAlpha(0) * Projectile.Opacity, Main.GlobalTimeWrappedHourly * 2, flare.Size() / 2, 1, 0, 0f);
                Main.EntitySpriteDraw(flare.Value, origin - Main.screenPosition, null, Color.LightYellow.WithAlpha(0) * Projectile.Opacity, -Main.GlobalTimeWrappedHourly * 2, flare.Size() / 2, 1, 0, 0f);
            }

            if (origin != Vector2.Zero && rayOpacity > 0)
            {
                Main.instance.LoadProjectile(ProjectileID.MedusaHeadRay);
                Asset<Texture2D> texture = TextureAssets.Projectile[ProjectileID.MedusaHeadRay];

                Main.spriteBatch.End();
                Main.spriteBatch.BeginAdditive();

                for (int i = 0; i < 4; i++)
                {
                    Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Color.White * Projectile.Opacity * rayOpacity, (origin - Projectile.Center).ToRotation() + MathHelper.PiOver2 + randRot[i], new Vector2(10, 100), new Vector2(Projectile.width / 20f, Projectile.Distance(origin) / distance[i]), 0, 0f);
                }

                Main.spriteBatch.End();
                Main.spriteBatch.BeginDefault();
            }
        }
    }
}