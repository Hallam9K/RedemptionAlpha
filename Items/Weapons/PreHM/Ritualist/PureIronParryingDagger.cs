using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Buffs.Tooltips;
using Redemption.DamageClasses;
using Redemption.Effects.Trails;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Items.Materials.PreHM;
using Redemption.Particles;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PreHM.Ritualist
{
    public class PureIronParryingDagger : ModItem
    {
        public bool alt;
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 38;
            Item.height = 36;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(gold: 1);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 15;
            Item.useTime = 15;
            Item.UseSound = null;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 45;
            Item.damage = 38;
            Item.knockBack = 3;
            Item.noMelee = true;
            Item.noUseGraphic = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<PureIronParryingDagger_Slash>();

            Item.Redemption().TechnicallySlash = true;
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<ParryTooltipBuff>());
        }
        public override bool WeaponPrefix() => true;
        public override bool AltFunctionUse(Player player) => true;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                SoundEngine.PlaySound(SoundID.DD2_MonkStaffSwing, player.position);
                Projectile.NewProjectile(source, position, velocity, ProjectileType<PureIronParryingDagger_Parry>(), damage, knockback, player.whoAmI);
            }
            else
            {
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 1);
            }
            return false;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<PureIronAlloy>(), 8)
                .AddIngredient(ItemType<LostSoul>(), 2)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
    public class PureIronParryingDagger_Slash : ModProjectile
    {
        public Player Owner => Main.player[Projectile.owner];
        public ref float SwingType => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.ai[2];

        public float Progress => Timer / (maxTime * Projectile.MaxUpdates);

        public Vector2 positionVector;

        public Vector2 anchorPoint;

        public float swingProgress;

        public float startRotation;
        public override string Texture => "Redemption/Items/Weapons/PreHM/Ritualist/PureIronParryingDagger";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjIce[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.Redemption().RitDagger = true;
            Projectile.Redemption().TechnicallyMelee = true;

            Projectile.tileCollide = false;
            Projectile.ownerHitCheck = true;

            Projectile.friendly = false;
            Projectile.hostile = false;

            Projectile.width = 30;
            Projectile.height = 30;

            Projectile.penetrate = -1;
            Projectile.extraUpdates = 3;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;

            trailVector = new Vector2[trailLength];
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            Utils.WriteVector2(writer, positionVector);
            writer.Write(parryBuffer);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            positionVector = Utils.ReadVector2(reader);
            parryBuffer = reader.ReadBoolean();
        }
        private int maxTime;
        bool parryBuffer;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                maxTime = Owner.TotalUseTime;
                Projectile.spriteDirection = Owner.direction;
                SoundEngine.PlaySound(SoundID.Item1, Projectile.position);
                startRotation = Owner.direction == 1 ? Projectile.velocity.ToRotation() : -Projectile.velocity.ToRotation() + MathHelper.Pi;

                Projectile.netUpdate = true;
            }
            
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            anchorPoint = Owner.RotatedRelativePoint(Owner.MountedCenter);

            Projectile.friendly = swingProgress < 1;
            if (Projectile.OwnedLocally && Main.mouseRight && Main.mouseRightRelease)
            {
                parryBuffer = true;
                Projectile.netUpdate = true;
            }

            if (parryBuffer && Progress >= 0.5f)
            {
                SoundEngine.PlaySound(SoundID.DD2_MonkStaffSwing, Owner.position);
                Projectile.NewProjectile(Owner.GetSource_ItemUse(Owner.HeldItem), Owner.Center, Vector2.Zero, ProjectileType<PureIronParryingDagger_Parry>(), Projectile.damage, Projectile.knockBack, Owner.whoAmI);
                Projectile.Kill();
            }

            if (Progress <= 1)
            {
                swingProgress = EaseFunction.EaseQuinticInOut.Ease(Progress);
                float initialRotation = 0.35f * -SwingType;
                float angle = (swingProgress * 0.7f * SwingType + initialRotation) * MathHelper.TwoPi;

                Vector2 ellipse = new(210 * MathF.Cos(angle), 40 * MathF.Sin(angle));
                ellipse = ellipse.RotatedBy(startRotation);
                ellipse.X *= Owner.direction;
                positionVector = ellipse;

                if (Timer != 0 && Progress < 1)
                {
                    Vector2 velocity = positionVector;
                    Vector2 drawPos = Projectile.Center + positionVector * -0.1f;

                    Dust dust1 = Dust.NewDustPerfect(drawPos, DustID.IceTorch, velocity * 0.01f, 0, Color.White, 1);
                    dust1.noGravity = true;
                }
            }
            else
            {
                Projectile.Kill();
            }

            TrailSetUp();

            Projectile.rotation = positionVector.ToRotation();
            Projectile.Center = anchorPoint + positionVector;
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation + MathHelper.ToRadians(-90));
            Owner.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, MathHelper.ToRadians(0));
            Timer++;
        }
        public override void CutTiles()
        {
            if (Projectile.friendly)
            {
                DelegateMethods.tilecut_0 = TileCuttingContext.AttackProjectile;
                Utils.TileActionAttempt cut = new(DelegateMethods.CutTiles);
                Vector2 lineStart = Vector2.Lerp(Owner.Center, Projectile.Center, 0.1f);
                Vector2 lineEnd = Vector2.Lerp(Owner.Center, Projectile.Center, 1f);
                Utils.PlotTileLine(lineStart, lineEnd, Projectile.height * Projectile.scale, cut);
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            Vector2 lineStart = Vector2.Lerp(Owner.Center, Projectile.Center, 0.1f);
            Vector2 lineEnd = Vector2.Lerp(Owner.Center, Projectile.Center, 1f);
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, Projectile.height * Projectile.scale, ref point))
                return true;
            return false;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);
            if (Owner.RedemptionPlayerBuff().pureIronBonus)
                target.AddBuff(BuffType<PureChillDebuff>(), 300);
            float angle = MathHelper.Lerp(0, 1.1f, (Owner.Center - target.Center).Length() / 360);
            float rotation = angle * Owner.direction;
            Vector2 direction = Owner.Center.DirectionTo(target.Center);
            Vector2 drawPos = target.Center + new Vector2(Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5));
            Vector2 randVel = direction.RotatedBy(rotation + Main.rand.NextFloat(-0.1f, 0.1f));
            RedeParticleManager.CreateSlashParticle(drawPos, randVel * 80, 2f, Color.LightSteelBlue);
            RedeParticleManager.CreateDevilsPactParticle(drawPos, Vector2.Zero, 3, Color.LightSteelBlue);
            for (int i = 0; i < 6; i++)
            {
                float dir = i >= 3 ? 1 : -1;
                float randomRotation = Main.rand.NextFloat(-0.2f, 0.2f);
                float randomVel = Main.rand.NextFloat(2f, 4f) * dir * 10;
                RedeParticleManager.CreateSharpParticle(drawPos - direction.RotatedBy(-rotation + randomRotation) * 60 * dir, direction.RotatedBy(-rotation + randomRotation) * randomVel, 1f, Color.LightSteelBlue.WithAlpha(0), 14, 0.91f, 20);
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            DrawTrail();
            DrawDagger(lightColor);
            return false;
        }
        private void DrawDagger(Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);

            Vector2 centerToHand = new(2.5f, 7.5f);
            Vector2 dirOffset = centerToHand.RotatedBy(positionVector.ToRotation() + 1.89f) + new Vector2(-4 * Owner.direction, -0.5f);
            Vector2 drawAnchor = Owner.RotatedRelativePoint(Owner.MountedCenter) + dirOffset - Main.screenPosition;
            Vector2 drawPos = drawAnchor + positionVector.SafeNormalize(default) * 34;

            float rotation = Projectile.spriteDirection == 1 ? Projectile.rotation + 3 * MathHelper.PiOver4 : Projectile.rotation + 1 * MathHelper.PiOver4;
            Color alphaColor = Timer >= 2 ? Projectile.GetAlpha(Color.White) with { A = 255 } : Color.Transparent;
            Main.EntitySpriteDraw(texture, drawPos, rect, alphaColor, rotation, origin, Projectile.scale, spriteEffects, 0);
        }

        #region draw trail
        private Ellipse trail;
        private List<Vector2> trailCache = new();
        private Vector2[] trailVector;
        private int trailLength = 20;
        public void TrailSetUp()
        {
            if (!Main.dedServ)
            {
                ManageCache();
                if (trailCache.Count > 3)
                    ManageTrail();
            }
        }
        public void ManageCache()
        {
            for (int i = trailVector.Length - 1; i > 0; i--)
            {
                trailVector[i] = trailVector[i - 1];
            }
            trailVector[0] = positionVector;

            trailCache = new List<Vector2>();
            for (int i = 0; i < trailVector.Length; i++)
            {
                if (trailVector[i] != Vector2.Zero)
                {
                    trailCache.Add(anchorPoint + trailVector[i]);
                }
            }
        }
        public void ManageTrail()
        {
            trail = new Ellipse(RedeGraphics.Instance.Primitives,
            factor =>
            {
                return 1;
            },
            factor =>
            {
                Color color = new Color(211, 211, 255);
                var opacity = MathHelper.Clamp(2 - 2 * Progress, 0, 1);
                return color * opacity;
            });
            trail.SetPositions(trailCache.ToArray(), anchorPoint);
        }
        public void DrawTrail()
        {
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            Main.graphics.GraphicsDevice.RasterizerState = RasterizerState.CullNone;

            Effect effect = Request<Effect>("Redemption/Effects/DaggerSlash").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.X, -Main.screenPosition.Y, 0);
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            Texture2D texture = Request<Texture2D>("Redemption/Textures/Trails/SlashTrail_5").Value;
            effect.Parameters["transformMatrix"].SetValue(world * view * projection);
            effect.Parameters["sampleTexture"].SetValue(texture);
            effect.Parameters["horizontalFlip"].SetValue(false);
            effect.Parameters["brightTip"].SetValue(true);
            effect.Parameters["squishToEdge"].SetValue(1.5f);
            effect.Parameters["tipColor"].SetValue(new Vector4(1, 1, 1, 1));
            effect.Parameters["interpolantStart"].SetValue(0.85f);
            effect.Parameters["interpolantEnd"].SetValue(1f);
            effect.Parameters["intensity"].SetValue(12);

            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }
    public class PureIronParryingDagger_Parry : TrueMeleeProjectile
    {
        public Player Owner => Main.player[Projectile.owner];

        public float glow = 1;
        public override string Texture => "Redemption/Items/Weapons/PreHM/Ritualist/PureIronParryingDagger";
        public override void SetStaticDefaults()
        {
            ElementID.ProjIce[Type] = true;
        }
        public override bool ShouldUpdatePosition() => false;
        public override void SetSafeDefaults()
        {
            Projectile.width = 50;
            Projectile.height = 50;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.timeLeft = 40;
        }
        public override bool? CanHitNPC(NPC target) => false;
        public override void OnSpawn(IEntitySource source)
        {
            Projectile.spriteDirection = Owner.direction;
        }
        private bool clashed;
        public override void AI()
        {
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            bool parryActive = false;
            if (Owner.whoAmI == Projectile.owner)
            {
                switch (Projectile.ai[0])
                {
                    case 0:
                        if (Owner.immune)
                            Projectile.ai[1] = 100;

                        if (Projectile.ai[1]++ <= Owner.Redemption().parryDuration)
                        {
                            parryActive = true;
                            ProjHelper.Parry(Projectile, Owner, true);
                        }
                        else if (glow > 0)
                            glow -= 0.3f;

                        if (Owner.Redemption().parried && Projectile.ai[1] < 100)
                        {
                            Owner.AddBuff(BuffID.ParryDamageBuff, 120);

                            Owner.channel = false;
                            Owner.immune = true;
                            Owner.immuneTime = (int)MathHelper.Max(Owner.immuneTime, 30);
                            glow = 1;
                            Projectile.timeLeft = 40;
                            Projectile.ai[0] = 1;
                            Projectile.ai[1] = 0;
                        }
                        break;
                    case 1:
                        if (Projectile.ai[1]++ == 0)
                        {
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.Reflect, Owner.position);
                            Owner.RedemptionScreen().ScreenShakeIntensity = 6;
                            SoundEngine.PlaySound(SoundID.Tink, Projectile.position);
                            RedeDraw.SpawnExplosion(Projectile.Center, new Color(214, 239, 243), shakeAmount: 0, scale: .5f, noDust: true, rot: RedeHelper.RandomRotation(), tex: "Redemption/Textures/SwordClash");
                        }
                        if (Projectile.ai[1] >= 5)
                        {
                            Projectile.Kill();
                        }
                        break;
                }
            }
            Owner.Redemption().CreateParryWindow(Projectile.Hitbox, ref parryActive);

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            Projectile.Center = playerCenter + new Vector2(20 * Owner.direction, -8);
            Projectile.rotation = 0.4f * Owner.direction;

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Owner.itemRotation = 0;
        }

        private float drawTimer;
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 origin = new(texture.Width / 2f, texture.Height / 2f);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            RedeDraw.DrawTreasureBagEffect(Main.spriteBatch, texture, ref drawTimer, Projectile.Center - Main.screenPosition, null, Color.LightBlue * Projectile.Opacity * glow, Projectile.rotation, origin, Projectile.scale, spriteEffects, Projectile.Opacity * glow);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);
            return false;
        }
        public override void OnKill(int timeLeft)
        {
        }
    }
}