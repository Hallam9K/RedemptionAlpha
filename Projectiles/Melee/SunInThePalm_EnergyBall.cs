using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items.Weapons.PostML.Melee;
using Redemption.Particles;
using Redemption.Textures;
using ReLogic.Content;
using ReLogic.Utilities;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Melee
{
    public class SunInThePalm_EnergyBall : ModProjectile
    {
        public override string Texture => "Redemption/NPCs/Lab/MACE/MACE_FireBlast";
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Sun Blast");
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 8;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjFire[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 140;
            Projectile.height = 140;
            Projectile.alpha = 255;
            Projectile.timeLeft = 600;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.scale = 1;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 10;
        }
        private SlotId rumble;
        private ActiveSound sound;
        private float SwingSpeed;
        public float SetSwingSpeed(float speed)
        {
            Player player = Main.player[Projectile.owner];
            return speed / player.GetTotalAttackSpeed(DamageClass.Melee);
        }
        public override void AI()
        {
            SwingSpeed = SetSwingSpeed(1);
            Projectile proj = Main.projectile[(int)Projectile.ai[0]];
            Player player = Main.player[Projectile.owner];
            Projectile.width = Projectile.height = (int)(140 * Projectile.scale);
            switch (Projectile.localAI[0])
            {
                case 0:
                    if (sound == null && !Main.dedServ)
                        rumble = SoundEngine.PlaySound(CustomSounds.EnergyCharge2 with { Pitch = -.4f }, Projectile.position);
                    Projectile.scale = 0.1f;
                    Projectile.localAI[0] = 1;
                    break;
                case 1:
                    Vector2 Pos = proj.Center + proj.DirectionFrom(player.Center) * 40 * Projectile.scale;
                    Projectile.Center = Pos;
                    Projectile.timeLeft = 10;
                    if (!proj.active || proj.type != ProjectileType<SunInThePalm_Proj>())
                        Projectile.Kill();

                    if (Projectile.scale >= 1 / SwingSpeed)
                    {
                        foreach (Projectile target in Main.ActiveProjectiles)
                        {
                            if (!ProjReflect.FriendlyReflectCheck(Projectile, target, 400))
                                continue;

                            if (target.width + target.height > Projectile.width + Projectile.height)
                                continue;

                            if (target.velocity.Length() == 0 || !Projectile.Hitbox.Intersects(target.Hitbox) || ProjReflect.ProjBlockBlacklist(target, true))
                                continue;

                            target.Redemption().DissolveTimer++;
                            int d = Dust.NewDust(target.position, target.width, target.height, DustID.RedTorch, Scale: 3);
                            Main.dust[d].noGravity = true;
                            if (target.Redemption().DissolveTimer >= (int)(target.damage * .75f))
                            {
                                RedeDraw.SpawnExplosion(target.Center, Color.IndianRed, shakeAmount: 0, scale: 1f, noDust: true, rot: RedeHelper.RandomRotation(), tex: "Redemption/Textures/SwordClash");
                                target.Kill();
                            }
                        }
                    }
                    if (Projectile.scale > 2f / SwingSpeed)
                    {
                        if (Projectile.localAI[1]++ >= 70)
                        {
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.MACEProjectLaunch, Projectile.position);
                            player.AddBuff(BuffID.OnFire, 180);
                            Projectile.Kill();
                        }
                    }
                    if (player.channel)
                    {
                        if (Projectile.scale <= 2f / SwingSpeed)
                        {
                            Projectile.localAI[1] = 0;

                            if (sound == null && !Main.dedServ)
                                rumble = SoundEngine.PlaySound(CustomSounds.EnergyCharge2 with { Pitch = -.4f }, Projectile.position);

                            Projectile.scale += 0.01f / SwingSpeed;
                            if (Projectile.alpha > 0)
                                Projectile.alpha -= 10;
                        }
                    }
                    else
                    {
                        Projectile.localAI[1] = 0;
                        if (player.controlUseItem)
                            player.channel = true;
                        if (sound != null)
                        {
                            sound.Stop();
                            rumble = SlotId.Invalid;
                        }
                        Projectile.scale -= 0.04f / SwingSpeed;
                        if (Projectile.scale <= .1f)
                            Projectile.Kill();
                    }
                    break;
            }
            SoundEngine.TryGetActiveSound(rumble, out sound);
            if (sound != null)
                sound.Position = Projectile.position;
            Projectile.rotation += 0.1f;
            Lighting.AddLight(Projectile.Center, Projectile.Opacity * 0.9f, Projectile.Opacity * 0.2f, Projectile.Opacity * 0.2f);
        }
        public override bool? CanHitNPC(NPC target) => Projectile.localAI[0] == 1 ? null : false;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire3, 900);
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.FinalDamage *= ((Projectile.scale / 8) + 1);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.BloodbathDye);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive(true);
            GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);

            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2, texture.Height / 2);
            Vector2 drawOrigin = new(texture.Width * 0.5f, texture.Height * 0.5f);
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + new Vector2(70 * Projectile.scale, 70 * Projectile.scale);
                Color color = Projectile.GetAlpha(Color.White) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, null, color, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            }
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(Color.White), Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Texture2D flare = Request<Texture2D>("Redemption/Textures/RedEyeFlare").Value;
            Rectangle rect2 = new(0, 0, flare.Width, flare.Height);
            Vector2 origin2 = new(flare.Width / 2, flare.Height / 2);
            if (Projectile.localAI[0] < 2)
            {
                Main.EntitySpriteDraw(flare, Projectile.Center - Main.screenPosition, new Rectangle?(rect2), Projectile.GetAlpha(Color.OrangeRed) * 0.6f, Projectile.rotation, origin2, Projectile.scale * 2f, SpriteEffects.None, 0);
                Main.EntitySpriteDraw(flare, Projectile.Center - Main.screenPosition, new Rectangle?(rect2), Projectile.GetAlpha(Color.OrangeRed) * 0.6f, -Projectile.rotation, origin2, Projectile.scale * 2f, SpriteEffects.None, 0);
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
        public override void OnKill(int timeLeft)
        {
            if (sound != null)
            {
                sound.Stop();
                rumble = SlotId.Invalid;
            }
            Player player = Main.player[Projectile.owner];
            player.RedemptionScreen().ScreenShakeIntensity += 20 * (Projectile.scale * 2);
            for (int i = 0; i < 40; i++)
                RedeParticleManager.CreateEmberBurstParticle(Projectile.Center, RedeHelper.Spread(10 * Projectile.scale), 3 * Projectile.scale, RedeParticleManager.redColors, Main.rand.Next(90, 121), .9f);
            for (int i = 0; i < 20; i++)
                RedeParticleManager.CreateEmberParticle(Projectile.Center, RedeHelper.Spread(10 * Projectile.scale), 1, RedeParticleManager.redColors, Main.rand.Next(90, 121));
            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.MissileExplosion with { Volume = 1 * Projectile.scale, Pitch = -.5f }, Projectile.position);

            int boomOrigin = (int)(140 * Projectile.scale);
            Rectangle boom = new((int)Projectile.Center.X - boomOrigin, (int)Projectile.Center.Y - boomOrigin, boomOrigin * 2, boomOrigin * 2);
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC target = Main.npc[i];
                if (!target.active || !target.CanBeChasedBy())
                    continue;

                if (target.immune[Projectile.owner] > 0 || !target.Hitbox.Intersects(boom))
                    continue;

                target.immune[Projectile.owner] = 20;
                int hitDirection = target.RightOfDir(Projectile);
                BaseAI.DamageNPC(target, (int)(Projectile.damage * (Projectile.scale * 1.5f)), 7, hitDirection, Projectile, crit: Projectile.HeldItemCrit());
                BaseAI.DamageNPC(target, (int)(Projectile.damage * (Projectile.scale * 1.25f)), 4, hitDirection, Projectile, crit: Projectile.HeldItemCrit());
            }
            for (int i = 0; i < 20; i++)
            {
                int dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.RedTorch, Scale: 2);
                Main.dust[dust].velocity *= 6;
                Main.dust[dust].noGravity = true;
            }
        }
    }
    public class OO_Mount_EnergyBall : SunInThePalm_EnergyBall
    {
        public override string Texture => "Redemption/NPCs/Lab/MACE/MACE_FireBlast_Mono";

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.DamageType = DamageClass.Generic;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            overPlayers.Add(index);
        }
        private SlotId rumble;
        private ActiveSound sound;
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            Projectile.width = Projectile.height = (int)(140 * Projectile.scale);
            switch (Projectile.localAI[0])
            {
                case 0:
                    if (sound == null && !Main.dedServ)
                        rumble = SoundEngine.PlaySound(CustomSounds.EnergyCharge2 with { Pitch = -.6f }, Projectile.position);
                    Projectile.scale = 0.1f;
                    Projectile.localAI[0] = 1;
                    break;
                case 1:
                    if (player.whoAmI == Main.myPlayer)
                    {
                        Vector2 Pos = player.MountedCenter + Main.MouseWorld.DirectionFrom(player.Center) * 70 * ((Projectile.scale / 10) + 1);
                        Projectile.Center = Pos;
                    }
                    Projectile.timeLeft = 10;
                    if (!player.active || !player.mount.Active || !EnergyPlayer.HasEnergy(player, 2))
                    {
                        Projectile.Kill();
                        return;
                    }

                    if (Projectile.localAI[2]++ % 5 == 0)
                        EnergyPlayer.ConsumeEnergy(player, 2);

                    Color glowmaskColor = Main.player[Projectile.owner].eyeColor;
                    if (Main.player[Projectile.owner].team > 0)
                        glowmaskColor = Main.teamColor[Main.player[Projectile.owner].team];

                    if (Projectile.scale >= 1)
                    {
                        foreach (Projectile target in Main.ActiveProjectiles)
                        {
                            if (!ProjReflect.FriendlyReflectCheck(Projectile, target, 400))
                                continue;

                            if (target.width + target.height > Projectile.width + Projectile.height)
                                continue;

                            if (target.velocity.Length() == 0 || !Projectile.Hitbox.Intersects(target.Hitbox) || ProjReflect.ProjBlockBlacklist(target, true))
                                continue;

                            target.Redemption().DissolveTimer++;
                            int d = Dust.NewDust(target.position, target.width, target.height, DustID.RedTorch, Scale: 3);
                            Main.dust[d].noGravity = true;
                            if (target.Redemption().DissolveTimer >= (int)(target.damage * .75f))
                            {
                                RedeDraw.SpawnExplosion(target.Center, glowmaskColor, shakeAmount: 0, scale: 1f, noDust: true, rot: RedeHelper.RandomRotation(), tex: "Redemption/Textures/SwordClash");
                                target.Kill();
                            }
                        }
                    }
                    if (Projectile.scale > 2.5f)
                    {
                        if (Projectile.localAI[1]++ >= 70)
                        {
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.MACEProjectLaunch, Projectile.position);
                            player.AddBuff(BuffID.OnFire, 180);
                            Projectile.Kill();
                        }
                    }

                    if (player.controlUseItem)
                    {
                        if (Projectile.scale <= 2.5f)
                        {
                            Projectile.localAI[1] = 0;

                            if (sound == null && !Main.dedServ)
                                rumble = SoundEngine.PlaySound(CustomSounds.EnergyCharge2 with { Pitch = -.6f }, Projectile.position);

                            Projectile.scale += 0.01f;
                            if (Projectile.alpha > 0)
                                Projectile.alpha -= 10;
                        }
                    }
                    else
                    {
                        Projectile.localAI[1] = 0;
                        if (sound != null)
                        {
                            sound.Stop();
                            rumble = SlotId.Invalid;
                        }
                        Projectile.scale -= 0.04f;
                        if (Projectile.scale <= .1f)
                            Projectile.Kill();
                    }
                    break;
            }
            SoundEngine.TryGetActiveSound(rumble, out sound);
            if (sound != null)
                sound.Position = Projectile.position;
            Projectile.rotation += 0.1f;
            Lighting.AddLight(Projectile.Center, Projectile.Opacity * 0.9f, Projectile.Opacity * 0.2f, Projectile.Opacity * 0.2f);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Color glowmaskColor = Main.player[Projectile.owner].eyeColor;
            if (Main.player[Projectile.owner].team > 0)
                glowmaskColor = Main.teamColor[Main.player[Projectile.owner].team];

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Vector2 origin = texture.Size() / 2;
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + new Vector2(70 * Projectile.scale, 70 * Projectile.scale);
                Color color = Projectile.GetAlpha(glowmaskColor) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture.Value, drawPos, null, color, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);
            }
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(glowmaskColor), Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.White), Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);

            Asset<Texture2D> flare = CommonTextures.BigFlare;
            Vector2 origin2 = flare.Size() / 2;
            if (Projectile.localAI[0] < 2)
            {
                Main.EntitySpriteDraw(flare.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(glowmaskColor) * 0.6f, Projectile.rotation, origin2, Projectile.scale * 1f, SpriteEffects.None, 0);
                Main.EntitySpriteDraw(flare.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(glowmaskColor) * 0.6f, -Projectile.rotation, origin2, Projectile.scale * 1f, SpriteEffects.None, 0);
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
        public override void OnKill(int timeLeft)
        {
            if (sound != null)
            {
                sound.Stop();
                rumble = SlotId.Invalid;
            }
            Player player = Main.player[Projectile.owner];
            player.RedemptionScreen().ScreenShakeIntensity += 20 * (Projectile.scale * 2);

            Color glowmaskColor = Main.player[Projectile.owner].eyeColor;
            if (Main.player[Projectile.owner].team > 0)
                glowmaskColor = Main.teamColor[Main.player[Projectile.owner].team];

            for (int i = 0; i < 40; i++)
                RedeParticleManager.CreateEmberBurstParticle(Projectile.Center, RedeHelper.Spread(10 * Projectile.scale), 3 * Projectile.scale, glowmaskColor, glowmaskColor, glowmaskColor, Main.rand.Next(90, 121), .9f);
            for (int i = 0; i < 20; i++)
                RedeParticleManager.CreateEmberParticle(Projectile.Center, RedeHelper.Spread(10 * Projectile.scale), 1, glowmaskColor, glowmaskColor, glowmaskColor, Main.rand.Next(90, 121));
            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.MissileExplosion with { Volume = 1 * Projectile.scale, Pitch = -.5f }, Projectile.position);

            int boomOrigin = (int)(140 * Projectile.scale);
            Rectangle boom = new((int)Projectile.Center.X - boomOrigin, (int)Projectile.Center.Y - boomOrigin, boomOrigin * 2, boomOrigin * 2);
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC target = Main.npc[i];
                if (!target.active || !target.CanBeChasedBy())
                    continue;

                if (target.immune[Projectile.owner] > 0 || !target.Hitbox.Intersects(boom))
                    continue;

                target.immune[Projectile.owner] = 20;
                int hitDirection = target.RightOfDir(Projectile);
                BaseAI.DamageNPC(target, (int)(Projectile.damage * (Projectile.scale * 1.5f)), 7, hitDirection, Projectile, crit: Projectile.HeldItemCrit());
                BaseAI.DamageNPC(target, (int)(Projectile.damage * (Projectile.scale * 1.25f)), 4, hitDirection, Projectile, crit: Projectile.HeldItemCrit());
            }
        }
    }
}
