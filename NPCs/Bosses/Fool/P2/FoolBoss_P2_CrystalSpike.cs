using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Fool.P2
{
    public class FoolBoss_P2_CrystalSpike : FoolBoss_EmeraldWave
    {
        public override string Texture => "Redemption/NPCs/Bosses/Fool/FoolBoss_EmeraldWave";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 64;
            Projectile.height = 64;
        }
        public override void AI()
        {
            if (Projectile.ai[0]++ == 0)
            {
                Projectile.Center = new(Projectile.position.X, Projectile.position.Y);

                SoundEngine.PlaySound(SoundID.DD2_CrystalCartImpact, Projectile.Center);
                for (int i = 0; i < 15; i++)
                {
                    int DustID2 = Dust.NewDust(Projectile.position + new Vector2(0f, Projectile.height / 2), Projectile.width, 2, DustID.GemEmerald, 0f, 0f, 20, default, 1.5f);
                    Main.dust[DustID2].noGravity = true;
                    Main.dust[DustID2].velocity.Y = -1f + -25f * Main.rand.NextFloat();
                }
            }
            if (Projectile.timeLeft >= 100)
            {
                Projectile.alpha -= 20;
                if (Projectile.alpha < 0)
                    Projectile.alpha = 0;
            }
            else
            {
                Projectile.alpha += 5;
                if (Projectile.alpha >= 255)
                    Projectile.Kill();
            }

            if (_spikes.Length > 0)
            {
                for (int i = 0; i < _spikes.Length; i++)
                {
                    if (_spikes[i].Delay > 0)
                    {
                        _spikes[i].Delay--;
                    }
                    else if (_spikes[i].ScaleCounter < 30)
                    {
                        _spikes[i].Scale = MathHelper.Lerp(0f, _spikes[i].MaxScale, _spikes[i].ScaleCounter / 30f);

                        _spikes[i].ScaleCounter++;
                    }
                }
            }
        }
        public override bool? SafeCanHitNPC(NPC target) => null;
        public override bool CanHitPlayer(Player target) => true;
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, Projectile.Center);
            SoundEngine.PlaySound(SoundID.Item27, Projectile.Center);

            Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 8;

            for (int i = 0; i < 15; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GemEmerald, 0f, 0f, 20, default, 1);
            for (int i = 0; i < 3; i++)
            {
                for (int k = 0; k < 3; k++)
                    Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.position, RedeHelper.Spread(12), Find<ModGore>("Redemption/PZGoreShard" + (k + 1)).Type);
            }
            Projectile.Kill();
        }
    }
    public class FoolBoss_P2_EmeraldWave : FoolBoss_EmeraldWave
    {
        public override string Texture => "Redemption/NPCs/Bosses/Fool/FoolBoss_EmeraldWave";
        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 100;
            Projectile.hostile = true;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.alpha = 255;
            Projectile.timeLeft = 170;
            maxTimeLeft = Projectile.timeLeft;
            Projectile.extraUpdates = 4;
            Projectile.hide = true;
            Projectile.Redemption().friendlyHostile = true;

            float direction = Projectile.velocity.X;

            _spikes = new Spikes[6];
            for (int i = 0; i < _spikes.Length; i++)
            {
                _spikes[i].Position.Y = Main.rand.Next(-20, 21);
                _spikes[i].Position.X = (110 / 6 * (1 + i) + Main.rand.Next(-5, 6)) * direction;

                _spikes[i].Type = Main.rand.Next(4);

                _spikes[i].Rotation = MathHelper.ToRadians(Main.rand.Next(-20, 21));

                _spikes[i].Scale = 0f;
                _spikes[i].MaxScale = 0.5f + Main.rand.NextFloat();
                _spikes[i].ScaleCounter = 0;

                _spikes[i].Delay = 5 * (6 - i);
            }
        }
        public override void AI()
        {
            if (++Projectile.ai[0] == 20 && Projectile.ai[1] > 0)
            {
                if (Projectile.ai[1] % 2 == 0)
                {
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.CrystalHit, Projectile.Center);
                    SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, Projectile.Center);

                    Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = Projectile.Center;
                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 2;
                }
                Vector2 pos = new(Projectile.Center.X + Projectile.width / 2 * Projectile.velocity.X, Projectile.Center.Y);

                Vector2 origin = Projectile.Center;
                origin.X += Projectile.width * Projectile.velocity.X;
                int numtries = 0;
                int x = (int)(origin.X / 16);
                int y = (int)(origin.Y / 16);
                while (y < Main.maxTilesY - 10 && Main.tile[x, y] != null && !WorldGen.SolidTile2(x, y) && Main.tile[x - 1, y] != null && !WorldGen.SolidTile2(x - 1, y) && Main.tile[x + 1, y] != null && !WorldGen.SolidTile2(x + 1, y))
                {
                    y++;
                    origin.Y = y * 16;
                }
                while ((WorldGen.SolidOrSlopedTile(x, y) || WorldGen.SolidTile2(x, y)) && numtries < 12)
                {
                    numtries++;
                    y--;
                    origin.Y = y * 16;
                }
                if (numtries < 12)
                {
                    if (Projectile.OwnedLocally)
                    {
                        int p = Projectile.NewProjectile(Projectile.GetSource_FromAI(), origin + new Vector2(0, offsetY), new Vector2(Projectile.velocity.X, 0), Type, Projectile.damage, 3, Main.myPlayer, 0f, Projectile.ai[1] - 1, Projectile.ai[2]);
                        Main.projectile[p].timeLeft = maxTimeLeft;
                        (Main.projectile[p].ModProjectile as FoolBoss_EmeraldWave).maxTimeLeft = maxTimeLeft;
                    }
                }
            }

            if (Projectile.ai[0] == 60 && Projectile.ai[1] > 1)
            {
                for (int i = 0; i < 15; i++)
                {
                    int DustID2 = Dust.NewDust(Projectile.position + new Vector2(0f, Projectile.height / 2), Projectile.width, 2, DustID.GemEmerald, 0f, 0f, 20, default, 1.5f);
                    Main.dust[DustID2].noGravity = true;
                    Main.dust[DustID2].velocity.Y = -1f + -25f * Main.rand.NextFloat();
                }
            }
            if (Projectile.timeLeft >= 100)
            {
                Projectile.alpha -= 10;
                if (Projectile.alpha < 0)
                    Projectile.alpha = 0;
            }
            else
            {
                Projectile.alpha += 5;
                if (Projectile.alpha >= 255)
                    Projectile.Kill();
            }

            if (_spikes.Length > 0)
            {
                for (int i = 0; i < _spikes.Length; i++)
                {
                    if (_spikes[i].Delay > 0)
                    {
                        _spikes[i].Delay--;
                    }
                    else if (_spikes[i].ScaleCounter < 30)
                    {
                        _spikes[i].Scale = MathHelper.Lerp(0f, _spikes[i].MaxScale, _spikes[i].ScaleCounter / 30f);

                        _spikes[i].ScaleCounter++;
                    }
                }
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Projectile.type];
            int num214 = TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type];

            float direction = Projectile.velocity.X;

            if (_spikes.Length > 0)
            {
                for (int i = 0; i < _spikes.Length; i++)
                {
                    int y6 = num214 * _spikes[i].Type;
                    Main.EntitySpriteDraw(texture.Value, Projectile.Center + Vector2.UnitY * 30 + _spikes[i].Position - Main.screenPosition, new Rectangle?(new Rectangle(0, y6, texture.Width(), num214)), Projectile.GetAlpha(Color.White), _spikes[i].Rotation, new Vector2(32f, 118f), _spikes[i].Scale, SpriteEffects.None, 0);
                }
            }
            return false;
        }
    }
}