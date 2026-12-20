using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs.Minions;
using Redemption.Globals;
using Redemption.Projectiles.Ritualist;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Minions
{
    public class Marionette : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionSacrificable[Projectile.type] = true;
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;
            Main.projFrames[Projectile.type] = 4;
            Main.projPet[Projectile.type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 52;
            Projectile.height = 72;
            Projectile.hide = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.minionSlots = 1f;
            Projectile.penetrate = -1;
        }

        public override bool? CanCutTiles() => false;
        public override bool MinionContactDamage() => false;
        public int projBuffed;
        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            CheckActive(owner);
            ProjHelper.OverlapCheck(Projectile);
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 4)
                    Projectile.frame = 0;
            }
            Lighting.AddLight(Projectile.Center, Projectile.Opacity * 0.1f, Projectile.Opacity * 0.1f, Projectile.Opacity * 0.1f);
            Projectile.rotation = Projectile.velocity.X * 0.05f;
            Projectile.LookByVelocity();

            if (Projectile.localAI[1] == 0)
            {
                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    Projectile proj = Main.projectile[i];
                    //vanilla minion exception check
                    if (proj.type == ProjectileID.Retanimini || proj.aiStyle == ProjAIStyleID.DesertTigerBall || (proj.aiStyle == ProjAIStyleID.StardustDragon && proj.type != ProjectileID.StardustDragon1))
                        continue;
                    //minion property check
                    if (!proj.active || !proj.minion || proj.type == ProjectileType<Marionette>() || proj.GetGlobalProjectile<MarionetteMinion_Global>().MarionetteBuff > 0)
                        continue;
                    //vanilla minion contact damage check
                    if (proj.ModProjectile == null && !proj.friendly)
                        continue;
                    //modded minion contact damage only check
                    if (proj.ModProjectile != null && !ProjectileLoader.MinionContactDamage(proj))
                        continue;

                    SoundEngine.PlaySound(SoundID.DD2_GhastlyGlaiveImpactGhost with { MaxInstances = 3 }, Projectile.position);
                    projBuffed = proj.whoAmI;
                    Projectile.localAI[1] = 1;
                }
                Projectile.localAI[0] = 0;
            }
            if (Projectile.localAI[1] == 1 && projBuffed >= 0)
            {
                Projectile.velocity *= 0;
                Projectile p = Main.projectile[projBuffed];
                if (!p.active || p.type == ProjectileType<Marionette>() || (p.ModProjectile == null && !p.friendly) || p.ModProjectile != null && !ProjectileLoader.MinionContactDamage(p))
                {
                    Projectile.localAI[0] = 0;
                    Projectile.localAI[1] = 0;
                }
                else
                {
                    Projectile.Center = p.Center + new Vector2(0, -30);
                    p.GetGlobalProjectile<MarionetteMinion_Global>().MarionetteBuff = 2;
                    p.GetGlobalProjectile<MarionetteMinion_Global>().marionetteDamage = Projectile.damage;
                }
            }
            else
            {
                if (Projectile.DistanceSQ(owner.Center - new Vector2(0, 40)) >= 80 * 80)
                    Projectile.Move(owner.Center - new Vector2(0, 40), Projectile.DistanceSQ(owner.Center) > 700 * 700 ? 18 : 10, 40);
                else
                    Projectile.velocity *= 0.98f;
            }

            if (Main.myPlayer == owner.whoAmI && Projectile.DistanceSQ(owner.Center) > 2000 * 2000)
            {
                Projectile.position = owner.Center;
                Projectile.velocity *= 0.1f;
                Projectile.netUpdate = true;
            }
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            overPlayers.Add(index);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            int height = texture.Height / 4;
            int y = height * Projectile.frame;
            Rectangle rect = new(0, y, texture.Width, height);
            Vector2 drawOrigin = new(texture.Width / 2, Projectile.height / 2);
            var effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, new Rectangle?(rect), lightColor * Projectile.Opacity, Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            return false;
        }
        private void CheckActive(Player player)
        {
            if (!player.dead && player.HasBuff(BuffType<MarionetteBuff>()))
                Projectile.timeLeft = 2;
        }
    }
    public class MarionetteMinion_Global : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        public byte MarionetteBuff;
        public int marionetteDamage;
        public override bool PreAI(Projectile projectile)
        {
            if (MarionetteBuff <= 0)
                return base.PreAI(projectile);

            Lighting.AddLight(projectile.Center, projectile.Opacity, .8f * projectile.Opacity, .6f * projectile.Opacity);
            MarionetteBuff--;
            return base.PreAI(projectile);
        }
        public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (MarionetteBuff <= 0)
                return;

            modifiers.FinalDamage *= 1.5f;
        }
        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (MarionetteBuff <= 0)
                return;

            if (Main.player[projectile.owner].MinionAttackTargetNPC == target.whoAmI)
            {
                int proj = Projectile.NewProjectile(projectile.GetSource_FromAI(), projectile.Center, projectile.DirectionTo(target.Center).RotatedByRandom(0.8f) * 4, ProjectileType<AggressiveShadeSoul>(), marionetteDamage, projectile.knockBack);
                Main.projectile[proj].DamageType = DamageClass.Summon;
                Main.projectile[proj].Redemption().FromMinion = true;
            }
        }
    }
}