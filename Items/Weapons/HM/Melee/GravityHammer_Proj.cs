using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using Redemption.Projectiles.Melee;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.Items.Weapons.HM.Melee
{
    public class GravityHammer_Proj : TrueMeleeProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Gravity Hammer");
            Main.projFrames[Projectile.type] = 11;
            ElementID.ProjThunder[Type] = true;
            ElementID.ProjEarth[Type] = true;
        }
        public override bool ShouldUpdatePosition() => false;
        public override void SetSafeDefaults()
        {
            Projectile.width = 72;
            Projectile.height = 66;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.Redemption().IsHammer = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override bool? CanCutTiles() => Projectile.frame is 8;
        public override bool? CanHitNPC(NPC target) => Projectile.frame is 8 ? null : false;
        public int maxTime;
        int directionLock = 0;
        private bool miss = false;
        private Vector2 SlamOrigin;
        private float dist;
        private float tilePosY;
        private Player Owner => Main.player[Projectile.owner];
        public override void AI()
        {
            if (maxTime <= 0)
            {
                maxTime = SetUseTime(Owner.HeldItem.useTime);
                Projectile.scale *= Owner.GetAdjustedItemScale(Owner.HeldItem);
            }
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            if (Projectile.ai[0] == 0)
            {
                Owner.itemRotation = MathHelper.ToRadians(-90f * Owner.direction);
                Owner.bodyFrame.Y = 5 * Owner.bodyFrame.Height;
                if (Projectile.OwnedLocally)
                {
                    Owner.ChangeDir(Owner.Center.DirectionTo(Main.MouseWorld).X >= 0 ? 1 : -1);
                    Owner.SyncControls();
                    Projectile.netUpdate = true;
                }
                if (!Owner.channel)
                {
                    Projectile.ai[0] = 1;
                    directionLock = Owner.direction;
                }
                if (++Projectile.frameCounter >= maxTime / 11)
                {
                    Projectile.frameCounter = 0;
                    Projectile.frame++;
                    if (Projectile.frame > 3)
                        Projectile.frame = 3;
                }
            }
            if (Projectile.ai[0] >= 1)
            {
                Owner.direction = directionLock;
                Projectile.ai[0]++;
                if (Projectile.frame > 4)
                    Owner.itemRotation -= MathHelper.ToRadians(-4f * Owner.direction);
                else
                    Owner.bodyFrame.Y = 5 * Owner.bodyFrame.Height;
                int maxFrameCounter = Projectile.frame < 8 ? maxTime / 11 : 5;
                if (++Projectile.frameCounter >= maxFrameCounter)
                {
                    Projectile.frameCounter = 0;
                    Projectile.frame++;
                    if (Projectile.frame is 8)
                    {
                        tilePosY = BaseWorldGen.GetFirstTileFloor((int)(Owner.Center.X / 16), (int)(Owner.Center.Y / 16));
                        dist = (tilePosY * 16) - (int)Owner.Center.Y;
                        Owner.velocity.X += 2 * Owner.direction;
                        Owner.velocity.Y += 25;
                    }
                    if (Projectile.frame > 11)
                        Projectile.Kill();
                }
                if (Projectile.frame >= 8 && Projectile.frame <= 10 && SlamOrigin == Vector2.Zero)
                {
                    tilePosY = BaseWorldGen.GetFirstTileFloor((int)(Owner.Center.X / 16), (int)(Owner.Center.Y / 16));
                    dist = MathHelper.Clamp(dist, 0, 500);

                    Point tileBelow = new Vector2(Owner.Bottom.X, Owner.Bottom.Y).ToTileCoordinates();
                    Tile tile = Framing.GetTileSafely(tileBelow.X, tileBelow.Y);

                    if (Collision.SolidCollision(Owner.position + new Vector2(0, Owner.height / 2), Owner.width, 8 + (Owner.height / 2)) || tile is { HasUnactuatedTile: true } && Main.tileSolid[tile.TileType])
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.GravityHammerSlam, Projectile.position);
                        Owner.RedemptionScreen().ScreenShakeIntensity += 20;
                        SlamOrigin = new(Projectile.Center.X + (70 * Projectile.spriteDirection), Projectile.Center.Y);
                        miss = false;
                    }
                    else if (!miss)
                    {
                        miss = true;
                        SoundEngine.PlaySound(SoundID.Item1, Projectile.position);
                    }
                }
            }
            if (Projectile.frame >= 8 && !miss)
            {
                if (Projectile.localAI[1]++ % 2 == 0 && Projectile.frame <= 11)
                {
                    for (int i = -1; i <= 1; i += 2)
                    {
                        Vector2 origin = SlamOrigin;
                        origin.X += Projectile.localAI[1] * 16 * i;
                        int numtries = 0;
                        int x = (int)(origin.X / 16);
                        int y = (int)(origin.Y / 16);
                        while (y < Main.maxTilesY - 10 && Main.tile[x, y] != null && !WorldGen.SolidTile2(x, y) && Main.tile[x - 1, y] != null && !WorldGen.SolidTile2(x - 1, y) && Main.tile[x + 1, y] != null && !WorldGen.SolidTile2(x + 1, y))
                        {
                            y++;
                            origin.Y = y * 16;
                        }
                        while ((WorldGen.SolidOrSlopedTile(x, y) || WorldGen.SolidTile2(x, y)) && numtries < 20)
                        {
                            numtries++;
                            y--;
                            origin.Y = y * 16;
                        }
                        if (numtries >= 20)
                            break;

                        if (Main.netMode != NetmodeID.Server && Projectile.owner == Main.myPlayer)
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), origin + new Vector2(0, -20), Vector2.Zero, ProjectileType<GravityHammer_GroundShock>(), Projectile.damage, Projectile.knockBack, Main.myPlayer, SlamOrigin.X);
                    }
                }
            }
            Projectile.spriteDirection = Owner.direction;
            Projectile.Center = Owner.RotatedRelativePoint(Owner.MountedCenter);
        }
        public override void ModifyDamageHitbox(ref Rectangle hitbox)
        {
            int width = (int)(96 * Projectile.scale);
            int height = (int)(94 * Projectile.scale);
            int x = (int)(Projectile.Center.X + (Projectile.spriteDirection == 1 ? 0 : -width));
            int y = (int)(Projectile.Center.Y - 66 * Projectile.scale);
            Projectile.Redemption().swordHitbox = new(x, y, width, height);
            hitbox = Projectile.Redemption().swordHitbox;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame(1, 11, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() * 0.5f;
            Vector2 drawPos = Projectile.Center - new Vector2(-8 * Owner.direction, 24) * Projectile.scale;
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);

            Texture2D slash = Request<Texture2D>(Texture + "_Effect").Value;
            int y2 = (Projectile.frame - 2);
            Rectangle rect2 = slash.Frame(1, 10, 0, y2);//new(0, y2, slash.Width, height2);
            Vector2 drawOrigin2 = rect2.Size() * 0.5f;
            Vector2 drawPos2 = Projectile.Center + new Vector2(38 * Owner.direction, -30) * Projectile.scale;
            if (Projectile.frame >= 2 && Projectile.frame <= 12 && !Owner.channel)
                Main.EntitySpriteDraw(slash, drawPos2 - Main.screenPosition, new Rectangle?(rect2), Projectile.GetAlpha(Color.White), Projectile.rotation, drawOrigin2, Projectile.scale, effects, 0);
            return false;
        }
    }
}