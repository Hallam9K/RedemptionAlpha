using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.Effects;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Magic
{
    public class SoulScepter_Charge : ModProjectile
    {
        public override string Texture => "Redemption/NPCs/Bosses/Keeper/KeeperSoulCharge";
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Soul Charge");
            Main.projFrames[Projectile.type] = 4;
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 34;
            Projectile.height = 34;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.alpha = 255;
            Projectile.timeLeft = 200;
        }
        public Player Owner => Main.player[Projectile.owner];
        public int maxTime;
        private Vector2 move;
        public override void AI()
        {
            if(maxTime <= 0)
            {
                maxTime = Owner.TotalUseTime;
            }
            Projectile.timeLeft = 2;
            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 4)
                    Projectile.frame = 0;
            }
            Lighting.AddLight(Projectile.Center, Projectile.Opacity * .4f, Projectile.Opacity * .4f, Projectile.Opacity * .4f);

            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.Pi;

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = maxTime;
            Owner.itemAnimation = maxTime;

            if (Projectile.localAI[0] == 0)
            {
                if (Owner.channel)
                {
                    Projectile.ai[0] += 4;
                    Projectile.ai[1] += 0.2f;
                    Projectile.ai[1] = MathHelper.Clamp(Projectile.ai[1], 0, 40);
                    if (Projectile.owner == Main.myPlayer)
                    {
                        move = Main.MouseWorld + Vector2.One.RotatedBy(MathHelper.ToRadians(Projectile.ai[0])) * (Projectile.ai[1] + 10);
                        Projectile.Move(move, 16, 20);
                    }
                    Projectile.localAI[1]++;
                }
                else
                    Projectile.Kill();
            }
            if (Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height))
                Projectile.velocity *= .8f;

            Projectile.alpha = (int)MathHelper.Clamp(Projectile.alpha - 20, 0, 255);
            if(Projectile.alpha < 100)
                RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center, Projectile.velocity, new Vector2(2, 1) * 0.75f, Color.GhostWhite, 32, 0.5f);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            return true;
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 25; i++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.SpectreStaff, Scale: 4f);
                Main.dust[dustIndex].velocity *= 0.6f;
                Main.dust[dustIndex].noGravity = true;
            }
        }
        public override Color? GetAlpha(Color lightColor) => new Color(255, 255, 255, 0) * Projectile.Opacity;
    }
    public class SoulScepter_ChargeS : SoulScepter_Charge
    {
        public override string Texture => "Redemption/NPCs/Bosses/Keeper/KeeperSoulCharge";

        public override bool PreAI()
        {
            if (Projectile.localAI[0] == 0)
            {
                Player player = Main.player[Projectile.owner];
                if (player.channel)
                {
                    int mana = player.inventory[player.selectedItem].mana;
                    if (Projectile.localAI[1] % maxTime == 0 && !BasePlayer.ReduceMana(player, 3))
                        player.channel = false;

                    if (Projectile.localAI[1] == 0)
                        SoundEngine.PlaySound(SoundID.NPCDeath52, player.position);

                    if (Projectile.localAI[1] == maxTime * 6)
                    {
                        if (BasePlayer.ReduceMana(player, (int)(mana * 1.5f)))
                        {
                            SoundEngine.PlaySound(SoundID.NPCDeath52, player.position);
                            if (Projectile.owner == Main.myPlayer)
                                Projectile.NewProjectile(Projectile.GetSource_FromAI(), player.Center, Vector2.One, ProjectileType<SoulScepter_Charge>(), Projectile.damage, Projectile.knockBack, Main.myPlayer, Projectile.ai[0] + 90, Projectile.ai[1]);
                        }
                    }
                    if (Projectile.localAI[1] == maxTime * 12)
                    {
                        if (BasePlayer.ReduceMana(player, (int)(mana * 2f)))
                        {
                            SoundEngine.PlaySound(SoundID.NPCDeath52, player.position);
                            if (Projectile.owner == Main.myPlayer)
                                Projectile.NewProjectile(Projectile.GetSource_FromAI(), player.Center, Vector2.One, ProjectileType<SoulScepter_Charge>(), Projectile.damage, Projectile.knockBack, Main.myPlayer, Projectile.ai[0] + 180, Projectile.ai[1]);
                        }
                    }
                    if (Projectile.localAI[1] == maxTime * 18)
                    {
                        if (BasePlayer.ReduceMana(player, (int)(mana * 2.5f)))
                        {
                            SoundEngine.PlaySound(SoundID.NPCDeath52, player.position);
                            if (Projectile.owner == Main.myPlayer)
                                Projectile.NewProjectile(Projectile.GetSource_FromAI(), player.Center, Vector2.One, ProjectileType<SoulScepter_Charge>(), Projectile.damage, Projectile.knockBack, Main.myPlayer, Projectile.ai[0] + 270, Projectile.ai[1]);
                        }
                    }
                }
            }
            return true;
        }
    }
}