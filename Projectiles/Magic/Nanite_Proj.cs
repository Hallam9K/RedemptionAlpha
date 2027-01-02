using Redemption.Globals;
using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Magic
{
    public class Nanite_Proj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Nanite");
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ElementID.ProjPsychic[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Magic;
            Projectile.width = 18;
            Projectile.height = 18;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 300;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 60;
            Projectile.penetrate = -1;
        }
        public ref float TargetIndex => ref Projectile.ai[0];
        private Vector2 npcOrigin;
        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.WriteVector2(npcOrigin);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            npcOrigin = reader.ReadVector2();
        }
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + 1.57f;
            if (Projectile.timeLeft < 40)
            {
                Projectile.alpha += 5;
                if (Projectile.alpha >= 255)
                    Projectile.Kill();
            }
            if (TargetIndex != -1)
            {
                if (!RedeHelper.AttachToNPC(Main.npc[(int)TargetIndex]))
                {
                    TargetIndex = -1;
                    Projectile.netUpdate = true;
                    return;
                }
                Projectile.scale -= 0.05f;
                if (Projectile.scale <= 0.1f)
                    Projectile.position = Main.npc[(int)TargetIndex].Center;
                else
                    Projectile.position = Main.npc[(int)TargetIndex].position + npcOrigin;
            }
            else
            {
                Projectile.scale += 0.05f;
                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    Projectile same = Main.projectile[i];
                    if (!same.active || same.whoAmI == Projectile.whoAmI || same.type != Type || !Projectile.Hitbox.Intersects(same.Hitbox))
                        continue;

                    Projectile.position += new Vector2(Main.rand.Next(-2, 3), Main.rand.Next(-2, 3));
                }
                if (Projectile.timeLeft < 280)
                {
                    NPC target = null;
                    if (RedeHelper.ClosestNPC(ref target, 400, Projectile.Center))
                        Projectile.Move(target.Center, 20, 10);
                }
            }
            Projectile.scale = MathHelper.Clamp(Projectile.scale, 0.1f, 1);
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y;
            return false;
        }
        public override bool? CanHitNPC(NPC target)
        {
            return null;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (TargetIndex == -1)
            {
                float x = MathHelper.Distance(Projectile.position.X, target.position.X);
                float y = MathHelper.Distance(Projectile.position.Y, target.position.Y);
                TargetIndex = target.whoAmI;
                npcOrigin = new Vector2(x, y) - Projectile.velocity;
                Projectile.netUpdate = true;
            }
            target.AddBuff(BuffID.Confused, 70);
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.DisableKnockback();
        }
    }
}