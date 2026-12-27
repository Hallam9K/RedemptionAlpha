using Redemption.Base;
using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.NPCs.Kingdom;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Hostile
{
    public class TimeCrosshair_Proj : ModProjectile
    {
        public override string Texture => "Redemption/Textures/magic_03";
        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 1000;
            Projectile.alpha = 255;
            Projectile.scale = 3f;
        }
        float rotStart = 1f;
        public override void AI()
        {
            NPC host = Main.npc[(int)Projectile.ai[0]];
            if (!host.active || host.type != NPCType<RyoganTimeshifter>())
            {
                Projectile.ai[1] = 3;
            }
            switch (Projectile.ai[1])
            {
                default:
                    Projectile.scale -= .06f;
                    Projectile.alpha -= 5;
                    rotStart *= .9f;
                    Projectile.rotation += rotStart;
                    Projectile.scale = MathHelper.Max(Projectile.scale, 1);
                    Projectile.alpha = (int)MathHelper.Max(Projectile.alpha, 10);
                    Projectile.MoveToVector2(Main.player[host.target].Center, 10);
                    if (Projectile.alpha <= 10)
                    {
                        SoundEngine.PlaySound(SoundID.Item28 with { Pitch = 0.5f }, Projectile.position);
                        Projectile.scale = 1;
                        Projectile.velocity *= 0;
                        Projectile.ai[1] = 1;
                        Projectile.netUpdate = true;
                    }
                    break;
                case 1:
                    if (Projectile.ai[2]++ <= 5)
                        Projectile.scale += .03f;
                    else
                        Projectile.scale -= .03f;
                    Projectile.scale = MathHelper.Max(Projectile.scale, 1);

                    if (host.HasPlayerTarget)
                    {
                        if (Main.player[host.target].HasBuff<Stunned2Debuff>())
                        {
                            Projectile.ai[1] = 2;
                            Projectile.ai[2] = Main.rand.Next(80, 180);
                            Projectile.netUpdate = true;
                        }
                    }
                    else
                    {
                        Projectile.Kill();
                    }
                    break;
                case 2:
                    if (Projectile.ai[2]-- <= 0)
                    {
                        Vector2 shotPos = host.Center - new Vector2(-3 * host.spriteDirection, 43);
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Teleport1 with { Pitch = 0.4f }, Projectile.position);
                        if (Projectile.OwnedLocally)
                            Projectile.NewProjectile(Projectile.GetSource_FromThis(), shotPos, shotPos.DirectionTo(Projectile.Center) * 20, ProjectileType<DiamondZap_Proj>(), Projectile.damage, 3, Main.myPlayer, ai2: host.whoAmI);
                        Projectile.ai[1] = 3;
                        Projectile.netUpdate = true;
                    }
                    break;
                case 3:
                    Projectile.alpha += 15;
                    if (Projectile.alpha >= 255)
                        Projectile.Kill();
                    break;
            }
        }
        public override Color? GetAlpha(Color lightColor)
        {
            return BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, Color.White, new(243, 212, 236), new(142, 179, 181), Color.White) * Projectile.Opacity;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Main.EntitySpriteDraw(TextureAssets.Projectile[Type].Value, Projectile.Center - Main.screenPosition, null, lightColor with { A = 0 } * .5f * Projectile.Opacity, Projectile.rotation, TextureAssets.Projectile[Type].Size() / 2, Projectile.scale * .2f, 0, 0);
            Main.EntitySpriteDraw(TextureAssets.Projectile[Type].Value, Projectile.Center - Main.screenPosition, null, lightColor with { A = 0 } * .5f * Projectile.Opacity, -Projectile.rotation, TextureAssets.Projectile[Type].Size() / 2, Projectile.scale * .2f, 0, 0);
            return false;
        }
    }
}