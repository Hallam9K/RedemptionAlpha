using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Buffs.Minions;
using Redemption.Globals;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Minions
{
    public class LavaSalamander : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 6;
            Main.projPet[Projectile.type] = true;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 3;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;

            ProjectileID.Sets.MinionSacrificable[Projectile.type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 50;
            Projectile.tileCollide = false;

            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.minionSlots = 1f;
            Projectile.penetrate = -1;
        }

        public override bool? CanCutTiles() => false;
        public override bool MinionContactDamage() => false;

        private int attackPosition;
        private int headFrame;
        private NPC target;
        Vector2 AttackPos;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];

            if (!CheckActive(owner))
                return;

            Projectile.rotation = Projectile.velocity.X * 0.05f;

            Projectile.frameCounter++;
            if (Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;

                if (Projectile.frame >= Main.projFrames[Projectile.type])
                    Projectile.frame = 0;
            }

            ProjHelper.OverlapCheck(Projectile);

            if (RedeHelper.ClosestNPC(ref target, 700, Projectile.Center, false, owner.MinionAttackTargetNPC) ||
                RedeHelper.ClosestNPC(ref target, 200, Projectile.Center, true, owner.MinionAttackTargetNPC))
            {
                if (!Collision.CanHitLine(Projectile.position - new Vector2(0, 20), Projectile.width, Projectile.height, target.position, target.width, target.height))
                {
                    Projectile.localAI[0] = 0;
                    AttackPos = Vector2.Zero;
                }
                else
                {
                    if (attackPosition == 0 || Projectile.localAI[0]++ % 120 == 0)
                    {
                        attackPosition = Main.rand.Next(target.width + 40, target.width + 180);
                        AttackPos = new(attackPosition * Projectile.RightOfDir(target), -Main.rand.NextFloat(attackPosition));
                    }
                }

                Projectile.Move(target.Center + AttackPos, 16, 30);
                Projectile.LookAtEntity(target);

                Projectile.ai[0]++;
                if (Projectile.ai[0] == 30)
                    headFrame = 1;
                if (Projectile.ai[0] == 40)
                    headFrame = 2;
                if (Projectile.ai[0] == 50)
                    headFrame = 3;
                if (Projectile.ai[0] == 10)
                    headFrame = 0;

                if (Projectile.ai[0] >= 50)
                {
                    SoundEngine.PlaySound(SoundID.Item85, Projectile.position);

                    if (Main.myPlayer == owner.whoAmI)
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            Vector2 pos = Projectile.Center + RedeHelper.OffsetWithRotation(Projectile, 7, -20);
                            Vector2 vel = RedeHelper.PolarVector(Main.rand.NextFloat(8, 14), (target.Center - Projectile.Center).ToRotation() + Main.rand.NextFloat(0.4f) * -Projectile.direction);
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), pos, vel, ProjectileType<LavaSalamander_Spit>(), Projectile.damage, Projectile.knockBack, Main.myPlayer);
                        }
                    }
                    Projectile.ai[0] = 0;
                }
            }
            else
            {
                Projectile.ai[0] = 0;
                headFrame = 0;
                attackPosition = 0;
                Projectile.LookAtEntity(owner);
                Projectile.AI_GetMyGroupIndexAndFillBlackList(null, out int index, out int _);

                Vector2 homePos = new(owner.Center.X + (20 + index * 40) * -owner.direction, owner.Center.Y - 42);

                Projectile.Move(homePos, 16, 60);
            }

            if (Main.myPlayer == owner.whoAmI && Projectile.DistanceSQ(owner.Center) > 2000 * 2000)
            {
                Projectile.position = owner.Center;
                Projectile.velocity *= 0.1f;
                Projectile.netUpdate = true;
            }
        }

        Asset<Texture2D> headTex;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            headTex ??= Request<Texture2D>(Texture + "_Head");
            Rectangle rect = texture.Frame(1, 6, 0, Projectile.frame);
            Vector2 origin = rect.Size() / 2;

            int headOffset = 0;
            if (Projectile.frame >= 3)
                headOffset = 2;

            Rectangle headRect = headTex.Frame(1, 4, 0, headFrame);
            Vector2 headOrigin = headRect.Size() / 2 + new Vector2(-3 * Projectile.spriteDirection, 16 + headOffset);
            var effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            /*for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + origin;
                Color color = Projectile.GetAlpha(Color.Orange.WithAlpha(0)) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture.Value, drawPos, new Rectangle?(rect), color, Projectile.rotation, origin, Projectile.scale, effects, 0);
            }*/

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, effects, 0);
            Main.EntitySpriteDraw(headTex.Value, Projectile.Center - Main.screenPosition, headRect, Projectile.GetAlpha(lightColor), Projectile.rotation, headOrigin, Projectile.scale, effects, 0);
            return false;
        }

        private bool CheckActive(Player owner)
        {
            if (owner.dead || !owner.active)
            {
                owner.ClearBuff(BuffType<LavaSalamanderBuff>());

                return false;
            }

            if (owner.HasBuff(BuffType<LavaSalamanderBuff>()))
                Projectile.timeLeft = 2;

            return true;
        }
    }
}