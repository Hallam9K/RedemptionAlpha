using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Magic
{
    public class SilverwoodScepter_Tree : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ElementID.ProjNature[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 112;
            Projectile.height = 162;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 600;

            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;

            scaleY = .1f;
            scaleX = 1f;
        }
        public override bool? CanDamage() => false;
        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (!CheckActive(owner))
                return;

            Projectile.velocity *= 0;

            switch (Projectile.ai[0])
            {
                case 0:
                    scaleY += .4f;
                    scaleX -= .01f;
                    if (scaleY >= 1.4f)
                        Projectile.ai[0]++;
                    break;
                case 1:
                    scaleY -= .2f;
                    scaleX += .1f;
                    if (scaleY <= 0.8f)
                        Projectile.ai[0]++;
                    break;
                case 2:
                    scaleY += .2f;
                    scaleX -= .1f;
                    if (scaleY >= 1f)
                    {
                        SoundEngine.PlaySound(SoundID.Item149, Projectile.position);
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.ShootChange.WithPitchOffset(-1f), Projectile.position);
                        if (Projectile.OwnedLocally)
                        {
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center + new Vector2(-16, 49), new Vector2(-1, 9), ProjectileType<SilverwoodScepter_Tree_Root>(), Projectile.damage, Projectile.knockBack, Projectile.owner, -6);
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center + new Vector2(14, 49), new Vector2(2, 9), ProjectileType<SilverwoodScepter_Tree_Root>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 6);
                        }
                        scaleX = 1;
                        scaleY = 1;
                        Projectile.ai[0]++;
                    }
                    break;
            }
            if (Projectile.ai[0] >= 3 && Projectile.ai[0]++ % (owner.TotalUseTime * 2) == 0)
            {
                SoundEngine.PlaySound(SoundID.Item149, Projectile.position);
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.ShootChange.WithPitchOffset(-1f), Projectile.position);
                if (Projectile.OwnedLocally)
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center + new Vector2(Main.rand.Next(-10, 11), 49), new Vector2(Main.rand.NextFloat(-3, 3), 9), ProjectileType<SilverwoodScepter_Tree_Root>(), Projectile.damage, Projectile.knockBack, Projectile.owner, -6);
                }
            }
            if (Projectile.ai[1] == 0)
            {
                SoundEngine.PlaySound(CustomSounds.Thorn1.WithPitchOffset(.8f), Projectile.position);
                Projectile.ai[1] = 1;
            }
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
            if (Main.netMode != NetmodeID.Server)
            {
                for (int i = 0; i < 15; i++)
                {
                    Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.position + new Vector2(Main.rand.Next(12, Projectile.width - 12), Main.rand.Next(10, 76)) - new Vector2(6), Vector2.Zero, Find<ModGore>("Redemption/SilverwoodLeafFX").Type);
                }
                Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.position + new Vector2(40, 92), Vector2.Zero, Find<ModGore>("Redemption/SilverwoodScepterGore1").Type);
                Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.position + new Vector2(40, 100), Vector2.Zero, Find<ModGore>("Redemption/SilverwoodScepterGore2").Type);
            }
            for (int i = 0; i < 30; i++)
            {
                Dust.NewDust(Projectile.Center - new Vector2(22, 37), 44, 74, DustID.Pearlwood, Scale: Main.rand.NextFloat(1, 1.5f));
                Dust.NewDust(Projectile.Center - new Vector2(44, -39), 80, 20, DustID.Dirt, Scale: Main.rand.NextFloat(1, 1.5f));
            }
        }
        private bool CheckActive(Player owner)
        {
            if (owner.noItems || owner.CCed || !owner.channel || owner.dead || !owner.active)
            {
                Projectile.Kill();
                return false;
            }
            return true;
        }
        float scaleX;
        float scaleY;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Vector2 drawOrigin = texture.Size() / 2;
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, new Vector2(scaleX * Projectile.scale, scaleY * Projectile.scale), 0, 0);
            return false;
        }
    }

}