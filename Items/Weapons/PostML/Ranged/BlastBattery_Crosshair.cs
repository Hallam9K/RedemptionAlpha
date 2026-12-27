using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Items.Accessories.PostML;
using Redemption.NPCs.Bosses.Obliterator;
using System;
using System.Windows.Markup;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Ranged
{
    public class BlastBattery_Crosshair : ModProjectile
    {
        public override string Texture => "Redemption/NPCs/Bosses/Obliterator/OO_Crosshair";
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Crosshair");
        }
        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 22;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
            Projectile.alpha = 255;
            DrawOffsetX = -18;
            DrawOriginOffsetY = -18;
        }
        NPC target;
        NPC locked;
        private int side;
        public override void AI()
        {
            if (++Projectile.frameCounter >= 3)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 4)
                    Projectile.frame = 0;
            }
            Projectile.rotation += 0.1f;
            Lighting.AddLight(Projectile.Center, 1f * Projectile.Opacity, 0.4f * Projectile.Opacity, 0.4f * Projectile.Opacity);
            Player player = Main.player[Projectile.owner];
            if (!player.active || player.dead || Projectile.localAI[0] >= 5)
                Projectile.Kill();

            if (Projectile.ai[0] == 0)
            {
                switch (Projectile.ai[1])
                {
                    case 0:
                        if (RedeHelper.ClosestNPC(ref target, 300, Projectile.Center, true, player.MinionAttackTargetNPC))
                        {
                            locked = Main.npc[target.whoAmI];
                            Projectile.ai[1] = 1;
                        }
                        else
                        {
                            CombatText.NewText(player.getRect(), Color.Red, Language.GetTextValue("Mods.Redemption.StatusMessage.Other.NoTargets"));
                            Projectile.Kill();
                        }
                        break;
                    case 1:
                        if (!locked.active)
                            Projectile.Kill();

                        Projectile.Center = locked.Center;
                        Projectile.alpha = 0;

                        Projectile.localAI[1]++;
                        if (Projectile.localAI[1] >= 30 && Projectile.localAI[1] % 5 == 0 && Projectile.localAI[1] < 60)
                        {
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.MissileFire1, player.position);

                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), new Vector2(player.Center.X + ((12 + side) * player.direction), player.Center.Y - 10), new Vector2(10 * player.direction, -5), ProjectileType<BlastBattery_Missile>(), Projectile.damage, Projectile.knockBack, Projectile.owner, Projectile.whoAmI, 1);

                            if (side == 0)
                                side = -30;
                            else
                                side = 0;
                        }
                        if (Projectile.localAI[1] >= 60 && !RedeHelper.AnyProjectiles(ProjectileType<BlastBattery_Missile>()))
                            Projectile.Kill();
                        break;
                }
            }
            else
            {
                Projectile.alpha = 0;
                Projectile.localAI[1]++;
                if (Projectile.localAI[1] == 30)
                {
                    if (Main.rand.NextBool(2))
                        side = -30;

                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.MissileFire1, player.position);

                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), new Vector2(player.Center.X + ((12 + side) * player.direction), player.Center.Y - 10), new Vector2(10 * player.direction, -5), ProjectileType<BlastBattery_Missile>(), Projectile.damage, Projectile.knockBack, Projectile.owner, Projectile.whoAmI);
                }
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Vector2 origin = new(texture.Width / 2f, texture.Width / 2f);

            Main.EntitySpriteDraw(texture, position, null, Projectile.GetAlpha(Color.White) * 0.7f, -Projectile.rotation, origin, Projectile.scale + 0.4f, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(texture, position, null, Projectile.GetAlpha(Color.White), Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);

            return false;
        }
    }
    public class OO_Mount_Crosshair : BlastBattery_Crosshair
    {
        public override string Texture => "Redemption/NPCs/Bosses/Obliterator/OO_Crosshair_Mono";
        private int side;
        public override void AI()
        {
            if (++Projectile.frameCounter >= 3)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 4)
                    Projectile.frame = 0;
            }
            Projectile.rotation += 0.1f;
            Lighting.AddLight(Projectile.Center, 1f * Projectile.Opacity, 0.4f * Projectile.Opacity, 0.4f * Projectile.Opacity);
            Player player = Main.player[Projectile.owner];

            if (!player.active || player.dead || !player.mount.Active || player.mount.Type != MountType<ObliterationDrive_Mount>() || Projectile.localAI[0] >= 5)
            {
                Projectile.Kill();
                return;
            }

            Projectile.alpha = 0;
            Projectile.localAI[1]++;
            if (Projectile.localAI[1] == 20 && Projectile.OwnedLocally)
            {
                var data = (ObliterationDrive_Mount.OOSpecificData)player.mount._mountSpecificData;

                float[] armRot = data.ArmRot;
                int[] rocketFrame = data.ArmRFrameY;
                int side = 0;
                if (rocketFrame[0] > 4)
                    side = 1;

                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.MissileFire1, player.position);

                Vector2 x = RedeHelper.PolarVector(player.direction == -1 ? -60 : 20, armRot[side]);
                Vector2 y = RedeHelper.PolarVector(player.direction == -1 ? 8 : 28, armRot[side] - (float)Math.PI / 2);
                Projectile.NewProjectile(player.GetSource_FromAI(), player.MountedCenter + x + y + new Vector2((side == 0 ? 0 : -36) * player.direction, 10) + RedeHelper.Spread(10), RedeHelper.PolarVector(15, armRot[side] + (player.direction == -1 ? MathHelper.Pi : 0)), ProjectileType<OO_Mount_Missile>(), Projectile.damage, Projectile.knockBack, Projectile.owner, Projectile.whoAmI);

                if (rocketFrame[0] <= 4)
                    data.ArmRFrameY[0]++;
                else
                    data.ArmRFrameY[1]++;

                if (rocketFrame[1] > 4)
                {
                    Projectile.localAI[0] = 0;
                    data.ArmRFrameY[0] = 0;
                    data.ArmRFrameY[1] = 0;
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Color glowmaskColor = Main.player[Projectile.owner].eyeColor;
            if (Main.player[Projectile.owner].team > 0)
                glowmaskColor = Main.teamColor[Main.player[Projectile.owner].team];

            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Vector2 origin = new(texture.Width / 2f, texture.Width / 2f);

            Main.EntitySpriteDraw(texture, position, null, Projectile.GetAlpha(glowmaskColor) * 0.7f, -Projectile.rotation, origin, Projectile.scale + 0.4f, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(texture, position, null, Projectile.GetAlpha(glowmaskColor), Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);

            return false;
        }
    }
}