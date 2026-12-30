using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Helpers;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.Items.Weapons.HM.Melee
{
    public class OversizedScrewdriver_Proj : TrueMeleeProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Oversized Screwdriver");
        }
        public override bool ShouldUpdatePosition() => false;
        public override void SetSafeDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.scale = 1;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 4;
        }
        private Vector2 startVector;
        private Vector2 positionVector;
        public Player Owner => Main.player[Projectile.owner];
        public ref float Length => ref Projectile.ai[1];
        public ref float Timer => ref Projectile.ai[2];
        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.WriteVector2(startVector);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            startVector = reader.ReadVector2();
        }
        private float speedBonus;
        public override void AI()
        {
            if (speedBonus <= 0)
            {
                speedBonus = 8f / Owner.TotalUseTime;
                Projectile.scale *= Owner.GetAdjustedItemScale(Owner.HeldItem);
                Length = 40 * Projectile.scale;
                Projectile.netUpdate = true;
            }
            if (Owner.noItems || !Owner.channel || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            if (Projectile.frameCounter++ >= (Projectile.ai[0] == 0 ? 6 : 2))
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame > 3)
                    Projectile.frame = 0;
            }

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            if (Projectile.OwnedLocally)
            {
                startVector = playerCenter.DirectionTo(Main.MouseWorld);
                Owner.ChangeDir(startVector.X > 0 ? 1 : -1);
                Owner.SyncControls();
                Projectile.netUpdate = true;
            }
            positionVector = startVector * Length;

            switch (Projectile.ai[0])
            {
                case 0:
                    damageIncrease = 1;
                    break;
                case 1:
                    Owner.Redemption().contactImmune = true;
                    if (Timer++ == 4 && Projectile.OwnedLocally)
                    {
                        Owner.velocity = -Main.MouseWorld.DirectionTo(Owner.Center) * 10;
                        Owner.SyncControls();
                    }
                    if (Timer >= 20 * speedBonus)
                        Projectile.ai[0] = 0;
                    break;
            }

            Projectile.Center = playerCenter + positionVector;
            Projectile.spriteDirection = Owner.direction;
            if (Projectile.spriteDirection == 1)
                Projectile.rotation = (Projectile.Center - playerCenter).ToRotation() + MathHelper.PiOver2;
            else
                Projectile.rotation = (Projectile.Center - playerCenter).ToRotation() + MathHelper.PiOver2;
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, (playerCenter - Projectile.Center).ToRotation() + MathHelper.PiOver2);
            Owner.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, (playerCenter - Projectile.Center).ToRotation() + MathHelper.PiOver2);
        }
        private float damageIncrease = 1;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.OwnedLocally)
            {
                Owner.velocity = Main.MouseWorld.DirectionTo(Owner.Center) * 7;
                Owner.SyncControls();
            }
            if (Owner.channel)
            {
                if (Projectile.ai[0] == 1 && damageIncrease <= 3f)
                    damageIncrease += .04f;

                SoundEngine.PlaySound(SoundID.Item23, Projectile.position);
                Timer = 0;
                Projectile.ai[0] = 1;
                Projectile.netUpdate = true;
            }
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.FinalDamage *= damageIncrease;
            if (NPCLists.Robotic.Contains(target.type))
                modifiers.FinalDamage *= 1.2f;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            if (MiscHelper.CheckLinearCollision(playerCenter, Projectile.Center + positionVector, targetHitbox, out Vector2 intersectPoint))
            {
                Vector2 directionFrom = playerCenter.DirectionTo(intersectPoint);
                for (int i = 0; i < 5; i++)
                    Dust.NewDustPerfect(intersectPoint, DustType<DustSpark>(), directionFrom.RotatedBy(Main.rand.NextFloat(-0.6f, 0.6f) + 3.14f) * -Main.rand.NextFloat(0.5f, 5f), 0, new Color(255, 230, 60) * 0.8f, 1.6f);
                return true;
            }
            return false;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(4, 1, Projectile.frame, 0);
            Vector2 origin = rect.Size() / 2;
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Vector2 v = RedeHelper.PolarVector(2, (Projectile.Center - playerCenter).ToRotation());
            Main.EntitySpriteDraw(texture, Projectile.Center - v - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
}