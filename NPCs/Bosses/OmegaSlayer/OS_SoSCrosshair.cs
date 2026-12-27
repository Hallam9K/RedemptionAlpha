using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Projectiles;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;

namespace Redemption.NPCs.Bosses.OmegaSlayer
{
    public class OS_SoSCrosshair : ModRedeProjectile
    {
        public override string Texture => "Redemption/NPCs/Bosses/Obliterator/OO_Crosshair";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
        }
        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 22;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.scale = 3;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 600;
            Projectile.hide = true;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            overPlayers.Add(index);
        }
        public Vector2[] crossPos = new Vector2[4];
        public override void AI()
        {
            if (++Projectile.frameCounter >= 3)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 4)
                    Projectile.frame = 0;
            }
            Projectile.rotation += 0.05f;
            NPC host = Main.npc[(int)Projectile.ai[2]];
            if (!host.active || host.ModNPC is not OS)
            {
                Projectile.Kill();
                return;
            }

            Entity attacker;
            if (host.HasPlayerTarget)
            {
                attacker = Main.player[host.target];
                if (!attacker.active || (attacker is Player player && player.dead))
                {
                    Projectile.Kill();
                    return;
                }
                Projectile.Center = attacker.Center;
            }
            else
            {
                attacker = Main.npc[host.TranslatedTargetIndex];
                if (!attacker.active)
                {
                    Projectile.Kill();
                    return;
                }
                Projectile.Center = attacker.Center;
            }
            if (attacker == null)
                return;

            switch (Projectile.ai[1])
                {
                    case 0:
                        Projectile.localAI[1]++;
                        Projectile.localAI[0] += 6;
                        for (int i = 0; i < 4; i++)
                            crossPos[i] = Projectile.Center + Vector2.One.RotatedBy(MathHelper.ToRadians((360 / 4 * i) + Projectile.localAI[0])) * (120 - Projectile.localAI[1]);

                        Projectile.scale -= 0.03f;
                        Projectile.scale = MathHelper.Clamp(Projectile.scale, 1, 3);
                        if (Projectile.localAI[1] >= 120)
                        {
                            Projectile.scale = 1;
                            Projectile.localAI[1] = 0;
                            Projectile.ai[1] = 1;
                        }
                        break;
                    case 1:
                        for (int i = 0; i < 4; i++)
                            crossPos[i] = Projectile.Center;

                        Projectile.localAI[1]++;
                        if (Projectile.localAI[1] >= 30 && Projectile.localAI[1] % 5 == 0 && Projectile.localAI[1] < 70 && Projectile.OwnedLocally)
                        {
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.MissileFire1, attacker.position);

                            Projectile.NewProjectile(Terraria.Entity.InheritSource(host), new Vector2(attacker.Center.X + Main.rand.Next(-200, 201), attacker.Center.Y - 800), RedeHelper.PolarVector(14, (attacker.Center - Projectile.Center).ToRotation()), ProjectileType<OS_SoSMissile>(), Projectile.damage, Projectile.knockBack, Main.myPlayer, Projectile.whoAmI, 1, host.whoAmI);
                        }
                        if (Projectile.localAI[1] >= 60 && !RedeHelper.AnyProjectiles(ProjectileType<OS_SoSMissile>()))
                            Projectile.Kill();
                        break;
                }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Vector2 drawOrigin = texture.Size() / 2;

            for (int i = 0; i < 4; i++)
            {
                float rot = Projectile.rotation;
                if (i >= 2)
                    rot = -Projectile.rotation;

                Main.EntitySpriteDraw(texture.Value, crossPos[i] - Main.screenPosition, null, Projectile.GetAlpha(Color.White) * 0.25f, rot, drawOrigin, Projectile.scale, 0, 0);
            }
            return false;
        }
    }
}