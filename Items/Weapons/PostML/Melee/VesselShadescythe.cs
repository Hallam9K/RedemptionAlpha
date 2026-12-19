using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Buffs.NPCBuffs;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Items.Materials.PostML;
using Redemption.Particles;
using Redemption.Rarities;
using System;
using System.IO;
using Redemption.Globals.Projectiles;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Melee
{
    public class VesselShadescythe : ModItem
    {
        public bool enraged;
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.ArcaneS);
        public override void SetStaticDefaults()
        {
            ElementID.ItemArcane[Type] = true;
            ElementID.ItemShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.damage = 450;
            Item.DamageType = DamageClass.Melee;
            Item.width = 96;
            Item.height = 74;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 6;
            Item.value = Item.sellPrice(0, 55, 0, 0);
            Item.UseSound = null;
            Item.autoReuse = true;
            Item.channel = true;
            Item.noMelee = true;
            Item.noUseGraphic = true;

            Item.shoot = ProjectileType<VesselShadescythe_Hold>();
            Item.shootSpeed = 10;
            Item.rare = RarityType<SoullessRarity>();

            Item.Redemption().HideElementTooltip[ElementID.Arcane] = true;
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<BlackenedHeartDebuff>());
            Item.Redemption().TechnicallySlash = true;
        }
        public override bool MeleePrefix() => true;
        public override bool CanUseItem(Player Player)
        {
            return Player.ownedProjectileCounts[ProjectileType<VesselShadescythe_Hold>()] <= 0;
        }
        public override bool Shoot(Player Player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, ProjectileType<VesselShadescythe_Hold>(), damage, knockback, Player.whoAmI);
            return false;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemType<VesselFragment>(), 34)
                .AddIngredient(ItemType<Shadesoul>(), 6)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
    public class VesselShadescythe_Hold : TrueMeleeProjectile
    {
        public Player Owner => Main.player[Projectile.owner];
        public float Timer;
        public ref float ChargeCheck => ref Projectile.ai[1];

        public float[] oldrot = new float[10];

        public Vector2[] oldPos = new Vector2[10];

        public float startRotation;

        public float glow;

        public float progress;

        public Vector2 positionVector;

        public bool OnHit = false;

        private int pauseTimer;

        private int count;

        private float Length;

        private float origScale;
        public override string Texture => "Redemption/Items/Weapons/PostML/Melee/VesselShadescythe_Hold";
        public override void SetStaticDefaults()
        {
            ElementID.ProjShadow[Type] = true;
        }
        public override bool ShouldUpdatePosition() => false;
        public override void SetSafeDefaults()
        {
            Projectile.width = 96;
            Projectile.height = 96;
            Projectile.penetrate = -1;
            Projectile.alpha = 255;

            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.extraUpdates = 1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.ownerHitCheck = true;
            Projectile.ownerHitCheckDistance = 300f;
            Projectile.usesOwnerMeleeHitCD = true;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write(Timer);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            Timer = reader.ReadSingle();
        }

        public int maxTime;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                Projectile.spriteDirection = Owner.direction;
                Projectile.scale *= Owner.GetAdjustedItemScale(Owner.HeldItem);
                origScale = Projectile.scale;
                maxTime = SetUseTime(Owner.HeldItem.useTime);
            }

            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(Owner.direction * -4, -4);
            if (Projectile.ai[0] == 0)
            {
                progress = MathHelper.Clamp(Timer / (maxTime * 3 * Projectile.MaxUpdates), 0, 1);
                if (Projectile.OwnedLocally)
                {
                    Projectile.velocity = armCenter.DirectionTo(Main.MouseWorld);
                    Projectile.netUpdate = true;
                }

                startRotation = Projectile.velocity.ToRotation();
                Owner.ChangeDir(Projectile.velocity.X > 0 ? 1 : -1);
                Projectile.spriteDirection = Owner.direction;

                glow = progress * 60;
                glow = MathHelper.Clamp(glow, 0, 60f);
                Projectile.scale = origScale * (1 + progress * 0.5f);
                Length = 70f * Projectile.scale;

                Projectile.rotation = startRotation - Owner.direction * BaseUtility.MultiLerp(EaseFunction.EaseQuadOut.Ease(progress), MathHelper.ToRadians(90), MathHelper.ToRadians(150));
                positionVector = Projectile.rotation.ToRotationVector2() * Length;

                if (glow >= 60 && ChargeCheck == 0)
                {
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(SoundID.Zombie53 with { Volume = 0.6f }, Projectile.Center);
                    ChargeCheck = 1;
                }

                if (!Owner.channel)
                {
                    Projectile.alpha = 0;
                    Projectile.ai[0] = 1;
                    Timer = 0;

                    Projectile.netUpdate = true;
                }

                Timer++;
            }

            if ((int)Projectile.ai[0] == 1 && pauseTimer-- <= 0)
            {
                var usetime = MathHelper.Lerp(maxTime * 1.5f, maxTime * 2.5f, glow / 60);
                var startAngle = MathHelper.Lerp(90, 150, glow / 60);
                progress = Timer / (usetime * Projectile.MaxUpdates);

                Projectile.rotation = startRotation - Owner.direction * BaseUtility.MultiLerp(EaseFunction.EaseQuinticInOut.Ease(progress), MathHelper.ToRadians(startAngle), MathHelper.ToRadians(-160));
                positionVector = Projectile.rotation.ToRotationVector2() * Length;

                Projectile.friendly = progress > 0.2f;

                if (progress > 0.3f && progress < 0.6f)
                    MakeDust();

                if ((int)Timer == (int)(usetime * 0.4f * Projectile.MaxUpdates))
                    SoundEngine.PlaySound(SoundID.Item71 with { Volume = 2f }, Owner.position);

                if ((int)Timer == (int)(usetime * 0.8f * Projectile.MaxUpdates))
                    Projectile.friendly = false;

                if (progress >= 1)
                    Projectile.Kill();

                Timer++;
            }
            
            Projectile.Center = armCenter + positionVector;
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, positionVector.ToRotation() - MathHelper.PiOver2);

            if (Timer > 1)
                Projectile.alpha = 0;

            if (Timer == 2)
            {
                Projectile.alpha = 0;
                for (int k = oldPos.Length - 1; k >= 0; k--)
                {
                    oldPos[k] = positionVector;
                    oldrot[k] = Projectile.rotation;
                }
            }
            for (int k = oldPos.Length - 1; k > 0; k--)
            {
                oldPos[k] = oldPos[k - 1];
                oldrot[k] = oldrot[k - 1];
            }
            oldPos[0] = positionVector;
            oldrot[0] = Projectile.rotation;

            count = Owner.ownedProjectileCounts[ProjectileType<VesselScythe_Proj>()];
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);
            target.AddBuff(BuffType<BlackenedHeartDebuff>(), 120);
            if (count <= 10)
            {
                SoundEngine.PlaySound(SoundID.Item103, Projectile.position);
                Projectile.NewProjectile(Projectile.GetSource_FromAI(), target.Center, RedeHelper.PolarVector(15, (Owner.Center - Main.MouseWorld).ToRotation() + Main.rand.NextFloat(-1f, 1f)), ProjectileType<VesselScythe_Proj>(), (int)(Projectile.damage * 2f), Projectile.knockBack, Owner.whoAmI, 36 * count);
            }
            if (!OnHit && Owner.HeldItem.ModItem is VesselShadescythe weapon)
            {
                weapon.enraged = false;
                SoundEngine.PlaySound(CustomSounds.Slice4 with { Volume = .9f, Pitch = -.3f }, Projectile.position);
                Owner.RedemptionScreen().ScreenShakeIntensity += 3;
                pauseTimer = (int)(maxTime / 2);
                OnHit = true;
            }
            Vector2 dir = Projectile.Center.DirectionFrom(target.Center);
            Vector2 drawPos = Vector2.Lerp(Projectile.Center, target.Center, 0.9f);
            RedeParticleManager.CreateSlashParticle(drawPos, dir.RotatedBy(0.4f * Owner.direction) * 80, 1.5f, Color.MediumPurple, 10);
            for (int i = 0; i < 5; i++)
            {
                float randomRotation = Main.rand.NextFloat(-0.4f, 0.4f);
                float randomVel = Main.rand.NextFloat(2f, 3f);
                Vector2 direction = target.Center.DirectionFrom(Owner.Center);
                Vector2 position = target.Center - direction * 30;
                RedeParticleManager.CreateSpeedParticle(position, direction.RotatedBy(randomRotation) * randomVel * 16, .8f, Color.MediumPurple.WithAlpha(0));
            }
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= 1 + (glow / 15f);
        }
        public override void OnKill(int timeLeft)
        {
            if (!OnHit && Owner.HeldItem.ModItem is VesselShadescythe weapon)
                weapon.enraged = true;
        }
        public override void CutTiles()
        {
            if (Projectile.friendly)
            {
                DelegateMethods.tilecut_0 = TileCuttingContext.AttackProjectile;
                Utils.TileActionAttempt cut = new(DelegateMethods.CutTiles);
                float dist = 1;
                Vector2 lineStart = Owner.Center;
                Vector2 lineEnd = Owner.Center + positionVector * dist;
                Utils.PlotTileLine(lineStart, lineEnd, Projectile.height * Projectile.scale, cut);
            }
        }
        public override bool? CanCutTiles() => true;
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            Vector2 lineStart = Owner.Center;
            Vector2 lineEnd = Owner.Center + positionVector * 1.6f;
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), lineStart, lineEnd, 70 * Projectile.scale, ref point))
                return true;
            return false;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            var effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 drawOrigin = Projectile.spriteDirection == 1 ? new(texture.Height / 2, texture.Height / 2) : new(texture.Width - texture.Height / 2, texture.Height / 2);
            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(Owner.direction * -4, -4);
            Vector2 drawPos = armCenter + positionVector * 0.8f;
            float rotation = Projectile.spriteDirection == 1 ? Projectile.rotation + 1 * MathHelper.PiOver4 : Projectile.rotation + 3 * MathHelper.PiOver4;
            if(Timer > 2)
            {
                Main.spriteBatch.End();
                Main.spriteBatch.BeginAdditive();

                for (int k = 0; k < oldPos.Length; k++)
                {
                    Vector2 drawPos2 = armCenter + oldPos[k] * 0.8f;
                    Color color = Color.MediumPurple * ((oldPos.Length - k) / (float)oldPos.Length);
                    float rot = Projectile.spriteDirection == 1 ? oldrot[k] + 1 * MathHelper.PiOver4 : oldrot[k] + 3 * MathHelper.PiOver4;
                    if (Projectile.ai[0] == 1)
                        Main.EntitySpriteDraw(texture, drawPos2 - Main.screenPosition, null, color, rot, drawOrigin, Projectile.scale, effects, 0);
                }

                Main.spriteBatch.End();
                Main.spriteBatch.BeginDefault();
            }
            Main.EntitySpriteDraw(texture, drawPos - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), rotation, drawOrigin, Projectile.scale, effects, 0);
            DrawProj_Excalibur(Projectile);
            return false;
        }
        public void DrawProj_Excalibur(Projectile proj)
        {
            Texture2D Swing = Request<Texture2D>("Redemption/Textures/BladeSwing").Value;
            SpriteEffects effects = Projectile.spriteDirection == -1 ? SpriteEffects.FlipVertically : SpriteEffects.None;

            Vector2 Center = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(Owner.direction * -4, -4);
            Rectangle rectangle = Swing.Frame(1, 4);
            Vector2 origin = rectangle.Size() / 2f;

            Vector2 vec = Projectile.velocity.SafeNormalize(default) + positionVector.SafeNormalize(default);
            float rotation = vec.ToRotation();
            float opacity = BaseUtility.MultiLerp(EaseFunction.EaseCubicInOut.Ease(progress), 0, 1, 0);
            float scale = Projectile.scale * 1.5f;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            if (Projectile.ai[0] is 1)
            {
                Main.spriteBatch.Draw(Swing, Center - Main.screenPosition, Swing.Frame(1, 4, 0, 0), Color.MediumPurple * opacity * 0.15f, rotation , origin, scale * 1f, effects, 0f);
                Main.spriteBatch.Draw(Swing, Center - Main.screenPosition, Swing.Frame(1, 4, 0, 0), Color.MediumPurple * opacity * 0.15f, rotation, origin, scale * 0.8f, effects, 0f);
                Main.spriteBatch.Draw(Swing, Center - Main.screenPosition, Swing.Frame(1, 4, 0, 1), Color.MediumPurple * opacity * 0.3f, rotation , origin, scale * 1f, effects, 0f);
                Main.spriteBatch.Draw(Swing, Center - Main.screenPosition, Swing.Frame(1, 4, 0, 1), Color.MediumPurple * opacity * 0.3f, rotation, origin, scale * 0.8f, effects, 0f);
                Main.spriteBatch.Draw(Swing, Center - Main.screenPosition, Swing.Frame(1, 4, 0, 2), Color.MediumPurple * opacity * 0.5f, rotation , origin, scale * 1f, effects, 0f);
                Main.spriteBatch.Draw(Swing, Center - Main.screenPosition, Swing.Frame(1, 4, 0, 2), Color.MediumPurple * opacity * 0.5f, rotation, origin, scale * 0.8f, effects, 0f);
                Main.spriteBatch.Draw(Swing, Center - Main.screenPosition, Swing.Frame(1, 4, 0, 3), Color.White * 0.7f * opacity, rotation, origin, scale * 1f, effects, 0f);
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);
        }
        public void MakeDust()
        {
            Vector2 tip = Projectile.Center + RedeHelper.PolarVector(30 * (1.1f + glow / 40), positionVector.ToRotation());
            RedeParticleManager.CreateSpiritParticle(tip + Main.rand.NextVector2Square(-50, 50), RedeHelper.SpreadUp(1), 0.2f, Main.rand.Next(50, 71));
            RedeParticleManager.CreateGlowParticle(tip + Main.rand.NextVector2Square(-50, 50), new Vector2(0, -1), 1f, Color.White, Main.rand.Next(30, 60));
        }
    }
    public class VesselScythe_Proj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 70;
            Projectile.height = 70;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = 1;
            Projectile.alpha = 40;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.stopsDealingDamageAfterPenetrateHits = true;
        }
        public override bool? CanCutTiles() => false;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<BlackenedHeartDebuff>(), 120);
            SoundEngine.PlaySound(CustomSounds.Slice4 with { Volume = .5f, Pitch = .4f }, Projectile.position);
            Owner.RedemptionScreen().ScreenShakeIntensity += 3;
            Vector2 directionTo = target.DirectionTo(Projectile.Center);

            for (int i = 0; i < 8; i++)
            {
                float randomRotation = Main.rand.NextFloat(-0.6f, 0.6f);
                float randomVel = Main.rand.NextFloat(2f, 3f);
                Vector2 direction = target.Center.DirectionFrom(Projectile.Center);
                Vector2 position = target.Center - direction * 30;
                RedeParticleManager.CreateSpeedParticle(position, direction.RotatedBy(randomRotation) * randomVel * Projectile.velocity.Length(), .8f, Color.MediumPurple.WithAlpha(0));
            }

            FakeKill();
        }

        public int count;
        public bool check = false;

        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write(check);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            check = reader.ReadBoolean();
        }

        NPC target;
        public override void AI()
        {
            if (Owner.dead || !Owner.active || Projectile.timeLeft <= 2 || Owner.HeldItem.type != ItemType<VesselShadescythe>())
            {
                FakeKill();
                return;
            }
            Projectile.rotation += 0.3f;

            if (!Projectile.friendly)
                Projectile.timeLeft = 180;

            if (Owner.HeldItem.ModItem is VesselShadescythe weapon && Projectile.OwnedLocally)
            {
                if (weapon.enraged && !check)
                {
                    check = true;
                    Projectile.netUpdate = true;
                }
                else if (!weapon.enraged && check)
                {
                    check = false;
                    Projectile.netUpdate = true;
                }
            }

            if (Projectile.localAI[0]++ == 0)
            {
                for (int i = 0; i < 4; i++)
                {
                    int dust = Dust.NewDust(Projectile.Center + Projectile.velocity - Vector2.One, 1, 1, DustType<GlowDust>(), 0, 0, 0, default, 4f);
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].velocity *= 0;
                    Color dustColor = Color.GhostWhite;
                    Main.dust[dust].color = dustColor;
                }
            }
            count = Owner.ownedProjectileCounts[ProjectileType<VesselScythe_Proj>()];
            Orbiting();
        }
        private int fakeTimer;
        private void FakeKill()
        {
            if (fakeTimer++ == 0)
            {
                for (int i = 0; i < 8; i++)
                {
                    int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.AncientLight, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
                    Main.dust[d].noGravity = true;
                    Main.dust[d].velocity *= 3f;
                }
            }
            Projectile.rotation += 0.3f;
            Projectile.alpha += 10;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.velocity *= .8f;
            Projectile.timeLeft = 2;
            Projectile.tileCollide = false;
            if (Projectile.alpha >= 255)
                Projectile.Kill();
        }
        public override Color? GetAlpha(Color lightColor)
        {
            return BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, Color.GhostWhite with { A = 200 }, Color.Black with { A = 100 }, Color.GhostWhite with { A = 200 }) * Projectile.Opacity;
        }
        private float rageOpacity;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            SpriteEffects effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                Color color = lightColor * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, null, Projectile.GetAlpha(color) * .2f, Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            }
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Color.MediumPurple * rageOpacity, Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            return false;
        }
        public override bool? CanHitNPC(NPC target) => !target.friendly && Projectile.alpha <= 200 ? null : false;
        private Player Owner => Main.player[Projectile.owner];
        public Vector2 pos;
        public float Timer2;
        public Vector2 launchDir;
        public Vector2 move;
        private void Orbiting()
        {
            pos = Projectile.Center;
            if ((Owner.Center - pos).Length() > 150f && !check)
                Projectile.velocity = Utils.SafeNormalize(Owner.Center - pos, Vector2.UnitX) * 10f;
            else if ((Owner.Center - pos).Length() <= 150f && !check)
            {
                move = Owner.Center + Vector2.One.RotatedBy(MathHelper.ToRadians((200 * Main.GlobalTimeWrappedHourly) + Projectile.ai[0])) * Main.rand.Next(10, 101);
                Projectile.Move(move, 16, 5);
            }
            if (check)
                Launch();
        }

        private void Launch()
        {
            Projectile.friendly = true;
            if (Timer2++ == 0)
            {
                SoundEngine.PlaySound(SoundID.Zombie83 with { Pitch = -.3f }, Projectile.position);
                rageOpacity = 2f;
                launchDir = Projectile.velocity;
            }
            if (rageOpacity > 0)
                rageOpacity -= .1f;
            if (Timer2 < 20)
                Projectile.velocity = RedeHelper.PolarVector(12, launchDir.ToRotation());
            if (Timer2 > 20)
            {
                if (RedeHelper.ClosestNPC(ref target, 1000, Projectile.Center, true))
                    Projectile.Move(target.Center, 50, 20);
            }
        }
    }
}
