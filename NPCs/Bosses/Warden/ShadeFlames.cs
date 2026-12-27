using ParticleLibrary.Core;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.NPCs.Soulless.VV;
using Redemption.Particles;
using Redemption.Projectiles;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Warden
{
    public class ShadeFlames : ModRedeProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 8;
        }
        public override void SetDefaults()
        {
            Projectile.width = 122;
            Projectile.height = 66;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = true;
            Projectile.alpha = 255;
            Projectile.timeLeft = 400;
            Projectile.hide = true;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }
        public override void AI()
        {
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 8)
                    Projectile.frame = 0;
            }
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || host.ModNPC is not Warden)
            {
                Projectile.alpha += 10;
                if (Projectile.alpha >= 255)
                    Projectile.Kill();
                return;
            }

            switch (Projectile.ai[1])
            {
                case 0:
                    Projectile.ai[0]++;
                    if (Projectile.ai[0] > 60)
                        Projectile.alpha -= 10;
                    if (Projectile.alpha <= 0)
                    {
                        Projectile.ai[0] = 0;
                        Projectile.ai[1] = 1;
                        Projectile.netUpdate = true;
                    }
                    break;
                case 1:
                    Projectile.ai[0]++;
                    if (Projectile.ai[0] > 30 && Projectile.timeLeft >= 80 && Projectile.OwnedLocally)
                    {
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity = MathHelper.Max(Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity, 3);
                        int amount = host.localAI[1] is 3 or 7 && host.ai[0] == 2 ? 60 : 6;
                        if (Projectile.ai[0] % amount == 0)
                        {
                            int p = Projectile.NewProjectile(Terraria.Entity.InheritSource(host), new Vector2(Projectile.position.X + Main.rand.Next(0, Projectile.width), Projectile.Center.Y + 20), new Vector2(Main.rand.Next(-5, 6), -5), ProjectileType<Shadeburst3_Proj>(), Projectile.damage, 1, Main.myPlayer, 3, 0, host.whoAmI);
                            Main.projectile[p].scale = 1.5f;
                        }
                    }
                    if (Projectile.timeLeft < 80)
                        Projectile.alpha = (int)MathHelper.Lerp(255, 80, Projectile.timeLeft / 80);
                    break;
            }

            foreach (var proj in Main.ActiveProjectiles)
            {
	            if (proj.whoAmI == Projectile.whoAmI || proj.type != Type)
		            continue;

	            if (Projectile.Hitbox.Intersects(proj.Hitbox))
		            Projectile.Center = PosPick();
            }
            if (Projectile.alpha <= 20 && Main.rand.NextBool(4))
            {
                RedeParticleManager.CreateSpiritParticle(Projectile.position + new Vector2(Main.rand.Next(Projectile.width), Projectile.height - Main.rand.Next(0, 6)), new Vector2(Main.rand.NextFloat(-2, 3), -Main.rand.NextFloat(0, 3)), .6f, RedeParticleManager.soulColors, Main.rand.Next(90, 121), layer: Layer.BeforeSolidTiles);
            }
        }

        public static Vector2 PosPick()
        {
            Vector2[] pickArray = new Vector2[]
            {
                //TopLeft
                new Vector2(1508, 1067),
                new Vector2(1477, 1085),
                new Vector2(1513, 1098),
                //TopRight
                new Vector2(1610, 1086),
                new Vector2(1579, 1067),
                new Vector2(1577, 1100),
                //BottomRight
                new Vector2(1575, 1136),
                new Vector2(1612, 1151),
                new Vector2(1576, 1173),
                //BottomLeft
                new Vector2(1481, 1153),
                new Vector2(1513, 1173),
                new Vector2(1511, 1135),
                //
                new Vector2(1543, 1125),

            };
            return (pickArray[Main.rand.Next(pickArray.Length)] + SoullessArea.Offset.ToVector2()) * 16;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.velocity *= 0;
            return false;
        }
        public override Color? GetAlpha(Color lightColor) => Color.White with { A = 100 } * Projectile.Opacity;
    }
}