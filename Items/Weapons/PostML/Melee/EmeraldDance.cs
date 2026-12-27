using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using Redemption.Rarities;
using Redemption.Textures;
using Redemption.Tiles.Furniture.Kingdom;
using Redemption.Tiles.Furniture.Misc;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Melee
{
    public class EmeraldDance : ModItem
    {
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 42;
            Item.height = 46;
            Item.rare = RarityType<KingdomRarity>();
            Item.value = Item.sellPrice(gold: 30);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 40;
            Item.useTime = 40;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = false;

            // Weapon Properties
            Item.damage = 500;
            Item.knockBack = 7;
            Item.noUseGraphic = true;
            Item.DamageType = DamageClass.MeleeNoSpeed;
            Item.noMelee = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<EmeraldDance_SlashProj>();

            Item.Redemption().TechnicallySlash = true;
            Item.Redemption().CanSwordClash = true;
        }

        public override bool AllowPrefix(int pre) => pre != PrefixID.Broken;

        public override bool MeleePrefix() => true;
        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[Item.shoot] < 1;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            if (Main.keyState.PressingShift())
            {
                TooltipLine line = new(Mod, "Lore", Language.GetTextValue("Mods.Redemption.Items.EmeraldDance.Lore"))
                {
                    OverrideColor = Color.LightGray
                };
                tooltips.Add(line);
            }
            else
            {
                TooltipLine line = new(Mod, "HoldShift", Language.GetTextValue("Mods.Redemption.SpecialTooltips.Viewer"))
                {
                    OverrideColor = Color.Gray,
                };
                tooltips.Add(line);
            }
        }
        public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            if (!Main.LocalPlayer.InModBiome<RuinedKingdomBiome>())
                return true;

            Asset<Texture2D> glow = CommonTextures.WhiteFlare;
            BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, scale, scale * 0.8f, scale);
            Color color = BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, new Color(242, 245, 191), new Color(61, 254, 110), new Color(242, 245, 191));
            Vector2 origin2 = glow.Size() / 2;

            spriteBatch.Draw(glow.Value, position, null, color.WithAlpha(0), Main.GlobalTimeWrappedHourly, origin2, scale, SpriteEffects.None, 0f);
            spriteBatch.Draw(glow.Value, position, null, color.WithAlpha(0), -Main.GlobalTimeWrappedHourly, origin2, scale, SpriteEffects.None, 0f);
            return true;
        }
        public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
        {
            if (!Main.LocalPlayer.InModBiome<RuinedKingdomBiome>())
                return true;

            Asset<Texture2D> glow = CommonTextures.WhiteFlare;
            Color color = BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, new Color(242, 245, 191), new Color(61, 254, 110), new Color(242, 245, 191));
            Vector2 origin = glow.Size() / 2;

            spriteBatch.Draw(glow.Value, Item.Center - Main.screenPosition, null, color.WithAlpha(0), Main.GlobalTimeWrappedHourly, origin, scale, SpriteEffects.None, 0f);
            spriteBatch.Draw(glow.Value, Item.Center - Main.screenPosition, null, color.WithAlpha(0), -Main.GlobalTimeWrappedHourly, origin, scale, SpriteEffects.None, 0f);
            return true;
        }
    }
    public class EmeraldDance_SlashProj : TrueMeleeProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ElementID.ProjEarth[Type] = true;
        }
        public override bool ShouldUpdatePosition() => false;
        public override void SetSafeDefaults()
        {
            Projectile.width = 116;
            Projectile.height = 92;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
        }
        private Vector2 origin;
        private bool parried;
        public override void AI()
        {
            int[] frameCounter = [4, 6, 6, 8];
            if (++Projectile.frameCounter >= frameCounter[Projectile.frame])
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 3)
                    Projectile.Kill();
            }

            Player player = Main.player[Projectile.owner];
            player.heldProj = Projectile.whoAmI;

            if (player.noItems || player.CCed || player.dead || !player.active)
                Projectile.Kill();

            if (Projectile.localAI[1] == 0)
            {
                player.itemRotation = MathHelper.ToRadians(90f * player.direction);
                player.bodyFrame.Y = 5 * player.bodyFrame.Height;
                Projectile.localAI[1] = 1;
            }

            //player.itemRotation += MathHelper.ToRadians(-15f * player.direction);
            float rotation = Projectile.velocity.ToRotation() + (Projectile.frame == 0 ? -MathHelper.PiOver4 * 1: -MathHelper.PiOver4 * 3);
            if(player.direction == -1)
                rotation = Projectile.velocity.ToRotation() + (Projectile.frame == 0 ? -MathHelper.PiOver4 * 3 : -MathHelper.PiOver4 * 1);
            player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, rotation);
            Vector2 ownerMountedCenter = player.RotatedRelativePoint(player.MountedCenter);

            Projectile.spriteDirection = player.direction;

            Projectile.Center = ownerMountedCenter;
            player.itemTime = 2;
            player.itemAnimation = 2;
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2 + MathHelper.Pi;

            bool hit = false;
            Vector2 targetPos = player.Center;
            if ((Projectile.frame is 1 or 2) && Projectile.localAI[0] == 0)
            {
                foreach (Projectile target in Main.ActiveProjectiles)
                {
                    if (target.whoAmI == Projectile.whoAmI)
                        continue;

                    if (!(target.ModProjectile is BuzzsawBig_Proj or BuzzsawSmall_Proj or AncientAxeTrap or CogRailBig_Proj or CogRailSmall_Proj))
                        continue;

                    if (target.ModProjectile is not AncientAxeTrap && target.ai[1] == 1)
                        continue;

                    Vector2 swordCenter = player.Center + RedeHelper.PolarVector(30, Projectile.velocity.ToRotation());
                    Rectangle rect = new((int)swordCenter.X - 30, (int)swordCenter.Y - 30, 60, 60);
                    if (!target.Colliding(target.Hitbox, rect))
                        continue;

                    hit = true;
                    targetPos = target.Center;
                    if (target.ModProjectile is AncientAxeTrap)
                    {
                        targetPos = target.Center + new Vector2(0f, target.ai[0]).RotatedBy(target.rotation);
                    }
                }
                List<Vector2> cogTiles = new();
                List<int> cogSize = new();
                for (int x = -10; x < 10; x++)
                    for (int y = -10; y < 10; y++)
                    {
                        Point playerPos = player.Center.ToTileCoordinates();
                        Tile cogTile = Framing.GetTileSafely(playerPos.X + x, playerPos.Y + y);

                        bool frozen = Main.LocalPlayer.InModBiome<RuinedKingdomBiome>() && !KingdomArea.PlayerInKeep(Main.LocalPlayer) && !KingdomArea.smelteryLit;
                        if (KingdomArea.forgeCogsTimer > 0 && new Rectangle((playerPos.X + x) * 16, (playerPos.Y + y) * 16, 16, 16).Intersects(KingdomArea.minesForgeArea))
                            frozen = false;

                        if (cogTile.frameY < 18 * 2 && !frozen)
                        {
                            if (cogTile.TileType == TileType<EvergoldCogBigTile>())
                            {
                                cogTiles.Add(new Vector2(playerPos.X + x, playerPos.Y + y).ToWorldCoordinates());
                                cogSize.Add(80 - 8);
                            }
                            else if (cogTile.TileType == TileType<EvergoldCogGiantTile>())
                            {
                                cogTiles.Add(new Vector2(playerPos.X + x, playerPos.Y + y).ToWorldCoordinates());
                                cogSize.Add(112 - 8);
                            }
                            else if (cogTile.TileType == TileType<EvergoldCogMediumTile>())
                            {
                                cogTiles.Add(new Vector2(playerPos.X + x, playerPos.Y + y).ToWorldCoordinates());
                                cogSize.Add(48 - 8);
                            }
                            else if (cogTile.TileType == TileType<EvergoldCogSmallTile>())
                            {
                                cogTiles.Add(new Vector2(playerPos.X + x, playerPos.Y + y).ToWorldCoordinates());
                                cogSize.Add(32 - 8);
                            }
                            else if (cogTile.TileType == TileType<NirinCogMediumTile>())
                            {
                                cogTiles.Add(new Vector2(playerPos.X + x, playerPos.Y + y).ToWorldCoordinates());
                                cogSize.Add(48 - 8);
                            }
                            else if (cogTile.TileType == TileType<NirinCogBigTile>())
                            {
                                cogTiles.Add(new Vector2(playerPos.X + x, playerPos.Y + y).ToWorldCoordinates());
                                cogSize.Add(80 - 8);
                            }
                        }
                    }
                if (cogTiles.Count > 0)
                {
                    for (int i = 0; i < cogTiles.Count; i++)
                    {
                        Rectangle cogRect = new((int)cogTiles[i].X - (cogSize[i] / 2), (int)cogTiles[i].Y - (cogSize[i] / 2), cogSize[i], cogSize[i]);
                        Vector2 swordCenter = player.Center + RedeHelper.PolarVector(30, Projectile.velocity.ToRotation());
                        Rectangle rect = new((int)swordCenter.X - 30, (int)swordCenter.Y - 30, 60, 60);
                        if (!cogRect.Intersects(rect))
                            continue;

                        hit = true;
                        targetPos = cogTiles[i];
                    }
                }
            }
            if (hit)
            {
                Vector2 dir = Projectile.Center.DirectionFrom(targetPos);
                Vector2 drawPos = Vector2.Lerp(Projectile.Center, targetPos, 0.9f);
                RedeParticleManager.CreateSlashParticle(drawPos, dir.RotateRandom(.6f) * 120, .4f, Color.LightGreen, 10);
                for (int i = 0; i < 3; i++)
                {
                    float randomRotation = Main.rand.NextFloat(-0.6f, 0.6f);
                    float randomVel = Main.rand.NextFloat(2f, 3f);
                    Vector2 direction = targetPos.DirectionFrom(player.Center);
                    Vector2 position = targetPos - direction * 30;
                    RedeParticleManager.CreateSpeedParticle(position, direction.RotatedBy(randomRotation) * randomVel * 16, .4f, Color.LightGreen.WithAlpha(0));
                }

                SoundEngine.PlaySound(SoundID.Item37 with { Pitch = -1f }, Projectile.position);
                if (Projectile.velocity.ToRotation() > 0)
                    player.velocity = Vector2.Lerp(Projectile.velocity.SafeNormalize(default), Vector2.UnitY, 0.5f) * -10;
                if (Projectile.OwnedLocally)
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), RedeHelper.CenterPoint(player.Center, targetPos), Vector2.Zero, ProjectileType<EmeraldDance_SlashImpact>(), 0, 0, player.whoAmI, (player.Center - targetPos).ToRotation() - MathHelper.PiOver2);
                Projectile.localAI[0] = 1;
            }
            bool parryActive = false;
            if (Projectile.frame is 1 or 2)
            {
                parryActive = true;
                ProjHelper.SwordClashFriendly(Projectile, player, ref parried);

                foreach (Projectile target in Main.ActiveProjectiles)
                {
                    if (!ProjReflect.FriendlyReflectCheck(Projectile, target, 500) || ProjReflect.ProjBlockBlacklist(target, true))
                        continue;

                    if (target.width + target.height > Projectile.width + Projectile.height)
                        continue;

                    if (target.velocity.Length() == 0 || !Projectile.Hitbox.Intersects(target.Hitbox))
                        continue;

                    SoundEngine.PlaySound(SoundID.Tink, Projectile.position);
                    RedeDraw.SpawnExplosion(target.Center, new Color(242, 245, 191), shakeAmount: 0, scale: .5f, noDust: true, rot: RedeHelper.RandomRotation(), tex: "Redemption/Textures/SwordClash");
                    ProjReflect.FriendlyReflectEffect(target, false, .8f, 10);

                    if (target.ModProjectile is AncientSpear_Tip)
                        target.localAI[0]++;
                }
            }

            player.Redemption().CreateParryWindow(Projectile.Hitbox, ref parryActive);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player player = Main.player[Projectile.owner];

            Vector2 dir = Projectile.Center.DirectionFrom(target.Center);
            Vector2 drawPos = Vector2.Lerp(Projectile.Center, target.Center, 0.9f);
            RedeParticleManager.CreateSlashParticle(drawPos, dir.RotateRandom(.6f) * 120, .4f, Color.LightGreen, 10);
            for (int i = 0; i < 3; i++)
            {
                float randomRotation = Main.rand.NextFloat(-0.6f, 0.6f);
                float randomVel = Main.rand.NextFloat(2f, 3f);
                Vector2 direction = target.Center.DirectionFrom(player.Center);
                Vector2 position = target.Center - direction * 30;
                RedeParticleManager.CreateSpeedParticle(position, direction.RotatedBy(randomRotation) * randomVel * 16, .4f, Color.LightGreen.WithAlpha(0));
            }

            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);

            SoundEngine.PlaySound(CustomSounds.Slice4 with { Volume = .5f, Pitch = 1f }, Projectile.position);

            player.velocity = RedeHelper.PolarVector(-4, (target.Center - player.Center).ToRotation());

        }
        public override bool PreDraw(ref Color lightColor)
        {
            Player player = Main.player[Projectile.owner];
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            int height = texture.Height / 3;
            int y = height * Projectile.frame;
            Rectangle rect = new(0, y, texture.Width, height);
            Vector2 drawOrigin = new(texture.Width / 2, Projectile.height / 2);
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 ownerMountedCenter = player.RotatedRelativePoint(player.MountedCenter);
            Vector2 drawPos = ownerMountedCenter + Projectile.velocity.SafeNormalize(default) * 20;

            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);

            return false;
        }
    }
    public class EmeraldDance_SlashImpact : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 2;
        }
        public override bool ShouldUpdatePosition() => false;
        public override void SetDefaults()
        {
            Projectile.width = 50;
            Projectile.height = 16;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
        }
        public override void AI()
        {
            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 2)
                    Projectile.Kill();
            }
            Projectile.rotation = Projectile.ai[0];
        }
        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White;
        }
    }
}