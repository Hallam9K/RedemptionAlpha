using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.Base;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using Redemption.Rarities;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Ritualist
{
    public class SmolderingCenser : ModItem
    {
        public int orbCount;
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 44;
            Item.height = 50;
            Item.value = Item.buyPrice(1, 0, 0, 0);
            Item.rare = RarityType<KingdomRarity>();

            Item.useStyle = ItemUseStyleID.Thrust;
            Item.holdStyle = 1;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.UseSound = null;
            Item.autoReuse = true;

            Item.DamageType = GetInstance<RitualistClass>();
            Item.damage = 444;
            Item.knockBack = 2;
            Item.noMelee = true;
            Item.channel = true;
            Item.noUseGraphic = true;

            Item.shootSpeed = 0;
            Item.shoot = ProjectileType<SmolderingCenser_HoldOut>();
        }
        public override bool WeaponPrefix() => true;
        public override bool CanUseItem(Player player) => false;
        public override void HoldItem(Player player)
        {
            orbCount = Counting();
            if (player.ownedProjectileCounts[ProjectileType<SmolderingCenser_HoldOut>()] < 1)
                Projectile.NewProjectile(player.GetSource_FromThis(), player.Center, Vector2.Zero, ProjectileType<SmolderingCenser_HoldOut>(), (int)player.GetTotalDamage(Item.DamageType).ApplyTo(Item.damage), Item.knockBack, player.whoAmI);
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            int tooltipLocation = tooltips.FindIndex(TooltipLine => TooltipLine.Name.Equals("Tooltip0"));
            if (tooltipLocation != -1)
            {
                bool shift = Main.keyState.PressingShift();
                if (!shift)
                {
                    TooltipLine line = new(Mod, "HoldShift", Language.GetTextValue("Mods.Redemption.SpecialTooltips.SpiritLevelViewer"))
                    {
                        OverrideColor = new Color(150, 170, 200),
                    };
                    tooltips.Insert(tooltipLocation + 1, line);
                }
                for (int i = 5; i >= 3; i--)
                {
                    if (shift || RitualistPlayer.SpiritLevelCheck(i + 2))
                        tooltips.Insert(tooltipLocation + 1, new(Mod, "SpiritLevelLine", RitualistPlayer.SpiritLevelString(i + 2, "SmolderingCenser")) { OverrideColor = RitualistPlayer.SpiritLineColor(i + 2) });
                }
            }
        }
        public int Counting()
        {
            int num = 0;
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile proj = Main.projectile[i];
                if (proj.type == ProjectileType<SmolderingCenser_Proj2>() && proj.ai[0] == 0)
                {
                    num++;
                }
            }
            return num;
        }
    }
    public class SmolderingCenser_HoldOut : ModProjectile
    {
        private ref float Timer => ref Projectile.ai[0];
        private Player Owner => Main.player[Projectile.owner];
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjHoly[Type] = true;
            ElementID.ProjCelestial[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 22;
            Projectile.height = 22;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60;
        }
        public int maxTime;
        public override void OnSpawn(IEntitySource source)
        {
        }
        public override void AI()
        {
            maxTime = Owner.TotalUseTime;

            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active || Owner.HeldItem.type != ItemType<SmolderingCenser>())
                Projectile.Kill();

            Projectile.timeLeft = 2;
            Projectile.direction = Main.MouseWorld.X > Owner.MountedCenter.X ? 1 : -1;
            Projectile.spriteDirection = Projectile.direction;

            Owner.heldProj = Projectile.whoAmI;
            Owner.itemRotation = 1.57f;

            Vector2 armCenter = Owner.RotatedRelativePoint(Owner.MountedCenter) + new Vector2(6 * Owner.direction, 0);
            Projectile.rotation = Utils.GetLerpValue(0, 0.5f, Owner.velocity.Length() * 0.01f, true) * Owner.velocity.SafeNormalize(default).X;
            positionVector = Vector2.UnitY.RotatedBy(Projectile.rotation) * 28;
            Projectile.Center = armCenter + positionVector;

            if (Owner.controlUseItem)
            {
                Vector2 pos = Projectile.Center;
                Vector2 vel = Vector2.One.RotateRandom(6.28f) * Main.rand.NextFloat(2, 3);

                if (Timer > maxTime * 4)
                {
                    Timer = Owner.GetModPlayer<RitualistPlayer>().SpiritLevel <= 5 ? maxTime * 3 : maxTime * 3.5f;
                    Owner.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.005f);
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, vel, ProjectileType<SmolderingCenser_Proj>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, 0, Owner.GetModPlayer<RitualistPlayer>().SpiritLevel);
                }
                float scale = 0.5f * Main.rand.NextFloat(0.5f, 1f);
                Vector2 v = Vector2.UnitY.RotateRandom(0.1f) * -3 + Vector2.UnitX * Owner.velocity.X * 0.2f;
                ParticleSystem.NewParticle(pos, v, new MistParticle(90, 1, 0.98f), new Color(100, 100, 100), scale);
                Timer++;
            }
            else
            {
                if (Timer > 0)
                    Timer--;
            }

        }
        public Vector2 positionVector;
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 drawOrigin = rect.Size() / 2;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, spriteEffects, 0);
            DrawChain(lightColor);
            DrawLight();
            return false;
        }
        public void DrawChain(Color lightColor)
        {
            Texture2D texture = Request<Texture2D>("Redemption/Items/Weapons/PostML/Ritualist/SmolderingCenser_Proj_Chain").Value;
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Rectangle rect = new(0, 0, texture.Width, texture.Height);
            Vector2 drawOrigin = rect.Size() / 2;
            for (int i = 0; i < 1; i++)
            {
                Vector2 pos = Projectile.Center - positionVector * 0.6f + positionVector.RotatedBy(1.57f) * 0.2f;
                Main.EntitySpriteDraw(texture, pos - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, spriteEffects, 0);
                pos = Projectile.Center - positionVector * 0.6f - positionVector.RotatedBy(1.57f) * 0.2f;
                Main.EntitySpriteDraw(texture, pos - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, spriteEffects, 0);
            }
        }
        public void DrawLight()
        {
            Texture2D glow = Request<Texture2D>("Redemption/Textures/BigFlare").Value;
            Rectangle rect2 = glow.Frame();
            Vector2 origin2 = rect2.Size() * 0.5f;

            float opacity = Utils.GetLerpValue(0, maxTime * 3, Timer, true);
            float scale = 0.05f;
            Color c = BaseUtility.MultiLerpColor(Main.rand.NextFloat(), new Color(40, 255, 40), new Color(40, 255, 200));
            Color edge = c;
            Color core = Color.White;
            Vector2 position = Projectile.Center - Main.screenPosition;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), edge * opacity, 0, origin2, 2 * scale, 0, 0);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);
        }
    }
    public class SmolderingCenser_Proj : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float Timer => ref Projectile.ai[0];
        private ref float Timer2 => ref Projectile.ai[1];
        private ref float SL => ref Projectile.ai[2];
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjHoly[Type] = true;
            ElementID.ProjCelestial[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;

            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.hostile = false;
            Projectile.friendly = false;

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
        }
        private int maxPenetration;
        public override void OnSpawn(IEntitySource source)
        {
            maxPenetration = SL <= 3 ? 2 : 3;
            Timer = Main.rand.Next(10) * -1;
        }
        public Color c;
        public NPC target;
        public bool channeled = true;
        public Vector2 lastPos;
        private NPC targetFound;
        private bool targetted;
        public override void AI()
        {
            c = BaseUtility.MultiLerpColor(Main.rand.NextFloat(), new Color(200, 200, 40), new Color(255, 40, 100));
            Lighting.AddLight(Projectile.Center, .5f, .5f, .5f);
            Projectile.timeLeft = 2;

            if (Timer < 40)
            {
                Projectile.position.Y += 3 * MathF.Sin(Timer * 0.05f);
                Timer++;
            }
            else
            {
                Projectile.friendly = true;

                if (hitNum < maxPenetration)
                {
                    if (RedeHelper.ClosestNPC(ref target, 1000, Projectile.Center, true))
                    {
                        targetFound = target;
                    }
                    targetted = targetFound != null && targetFound.active && targetFound.CanBeChasedBy();

                    if (targetted)
                    {
                        Projectile.extraUpdates = 5;
                        Projectile.UniformMotion(targetFound.Center, 5, Utils.GetLerpValue(0, 120, Timer2) * 0.08f);
                        if (Timer2++ == 0)
                            RedeParticleManager.CreateImpactParticle(Projectile.Center, Projectile.velocity, .5f, c);
                    }
                    else
                    {
                        targetFound = null;
                        Projectile.extraUpdates = 0;
                        Projectile.position.Y += 3 * MathF.Sin(Timer * 0.05f);
                        Projectile.velocity *= 0.98f;
                        Timer2 = 0;
                        Timer++;
                    }
                }
                else
                {
                    Projectile.friendly = false;
                    Projectile.extraUpdates = 0;
                    Projectile.velocity *= 0.5f;
                    if (SL >= 5)
                    {
                        if (Projectile.localAI[0]++ == 0)
                        {
                            Owner.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.01f);
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Projectile.velocity, ProjectileType<SmolderingCenser_Proj2>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, targettedNPC.whoAmI, Owner.GetModPlayer<RitualistPlayer>().SpiritLevel);
                        }
                    }
                    if (Projectile.alpha >= 255)
                        Projectile.Kill();

                    Projectile.alpha += 5;
                }
            }
            if (Timer > 300)
                Projectile.Kill();

            Projectile.rotation = Projectile.velocity.ToRotation();
            if(Timer2 == 0)
            {
                for (int k = oldPos.Length - 1; k >= 0; k--)
                {
                    oldPos[k] = Projectile.Center;
                    oldRot[k] = Projectile.rotation;
                }
            }
            for (int k = oldPos.Length - 1; k > 0; k--)
            {
                oldPos[k] = oldPos[k - 1];
                oldRot[k] = oldRot[k - 1];
            }
            oldPos[0] = Projectile.Center;
            oldRot[0] = Projectile.rotation;
        }
        public int hitNum;
        public NPC targettedNPC;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            RedeDraw.SpawnWarningSign(Projectile.Center, c, Vector2.Zero, 0.5f, 0.25f);
            RedeParticleManager.CreateSimpleStarParticle(Projectile.Center, Vector2.One.RotateRandom(6.28f) * Main.rand.NextFloat(2, 5), Main.rand.NextFloat(0.1f, 0.3f), c, deceleration: 0.9f);
            RedeParticleManager.CreateSimpleStarParticle(Projectile.Center, Vector2.One.RotateRandom(6.28f) * Main.rand.NextFloat(2, 5), Main.rand.NextFloat(0.1f, 0.3f), c, deceleration: 0.9f);

            hitNum++;
            Timer2 = 1;
            Projectile.Opacity *= 0.75f;
            targettedNPC = target;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindProjectiles.Add(index);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D glow = Request<Texture2D>("Redemption/Textures/SoftGlow").Value;
            Rectangle rect2 = glow.Frame();
            Vector2 origin2 = rect2.Size() * 0.5f;

            float opacity = Utils.GetLerpValue(0, 20, Timer, true) * Utils.GetLerpValue(600, 580, Timer, true);
            float scale = 0.5f * Projectile.Opacity;
            Color edge = Projectile.GetAlpha(c);
            Color core = Projectile.GetAlpha(Color.White);
            Vector2 position = Projectile.Center - Main.screenPosition;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            if(Timer2 > 0)
                DrawTrail();

            for (int i = 0; i < 1; i++)
            {
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), edge * opacity, 0, origin2, 2 * scale, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core * opacity, 0, origin2, 1 * scale, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core * opacity, 0, origin2, 1 * scale, 0, 0);
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
        public float[] oldRot = new float[60];
        public Vector2[] oldPos = new Vector2[60];
        private void DrawTrail()
        {
            Texture2D glow = Request<Texture2D>("Redemption/Textures/Spotlight").Value;
            Rectangle rect2 = glow.Frame();
            Vector2 origin2 = rect2.Size() * 0.5f;

            Color edge = Projectile.GetAlpha(c);
            for (int k = 0; k < oldPos.Length; k++)
            {
                Color color = edge;
                Vector2 scale = new Vector2(0.2f, 0.1f) * Projectile.Opacity * (1 - k / (float)oldPos.Length);
                Main.EntitySpriteDraw(glow, oldPos[k] - Main.screenPosition, null, color, oldRot[k], origin2, scale, 0, 0);
            }
        }
    }
    public class SmolderingCenser_Proj2 : ModProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float AttackState => ref Projectile.ai[0];
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjHoly[Type] = true;
            ElementID.ProjCelestial[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;

            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.hostile = false;
            Projectile.friendly = false;

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }
        public Color col;
        public Vector2 lastPos;
        public override void AI()
        {
            NPC targettedNPC = Main.npc[(int)Projectile.ai[1]];
            if (!RedeHelper.AttachToNPC(targettedNPC))
                AttackState = 2;

            col = BaseUtility.MultiLerpColor(Main.rand.NextFloat(), new Color(200, 200, 40), new Color(255, 40, 100));
            Lighting.AddLight(Projectile.Center, .5f, .5f, .5f);
            Projectile.timeLeft = 2;

            if (Projectile.alpha < 100)
                Projectile.alpha += 20;

            if (Owner.HeldItem.ModItem is SmolderingCenser censer)
            {
                if (AttackState == 0)
                {
                    Vector2 targetPos = targettedNPC.Center + Projectile.velocity.SafeNormalize(default).RotatedBy(0.2f) * 50;
                    if (Projectile.Distance(targetPos) > 50)
                        Projectile.Move(targetPos, 16);
                    else
                        Projectile.velocity *= 1.1f;

                    if (censer.orbCount < 10 && Owner.GetModPlayer<RitualistPlayer>().SpiritLevel >= 5) { }
                    else
                    {
                        if (Projectile.Distance(targetPos) > 200)
                        {
                            AttackState = 1;
                        }
                    }
                }
            }
            else
            {
                AttackState = 1;
            }
            if (AttackState == 1)
            {
                Projectile.velocity *= 0.94f;
                Projectile.scale += 0.05f;
                if(Projectile.scale >= 2)
                {
                    if (Projectile.OwnedLocally)
                    {
                        Vector2 pos = Projectile.Center;
                        Vector2 vel = pos.DirectionTo(targettedNPC.Center);
                        SoundEngine.PlaySound(CustomSounds.QuickBlade.WithPitchOffset(.5f).WithPitchVariance(.5f).WithVolumeScale(.3f) with { MaxInstances = 7 }, Projectile.position);
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), pos, vel * 32, ProjectileType<SmolderingCenser_Laser>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, 0, Owner.GetModPlayer<RitualistPlayer>().SpiritLevel);
                    }
                    Projectile.Kill();
                }
            }
            if (AttackState == 2)
            {
                Projectile.velocity *= 0.94f;

                Projectile.alpha += 20;
                if (Projectile.alpha >= 255)
                    Projectile.Kill();
            }
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCs.Add(index);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D glow = Request<Texture2D>("Redemption/Textures/SoftGlow").Value;
            Rectangle rect2 = glow.Frame();
            Vector2 origin2 = rect2.Size() * 0.5f;

            float opacity = 1;
            float scale = Projectile.scale * 0.5f * Projectile.Opacity;
            Color edge = Projectile.GetAlpha(col);
            Color core = Projectile.GetAlpha(Color.White);
            Vector2 position = Projectile.Center - Main.screenPosition;

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            for (int i = 0; i < 1; i++)
            {
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), edge * opacity, 0, origin2, 2 * scale, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core * opacity, 0, origin2, 1 * scale, 0, 0);
                Main.spriteBatch.Draw(glow, position, new Rectangle?(rect2), core * opacity, 0, origin2, 1 * scale, 0, 0);
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
    public class SmolderingCenser_Laser : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjHoly[Type] = true;
            ElementID.ProjCelestial[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 6;
            Projectile.height = 6;
            Projectile.scale = Main.rand.NextFloat(4, 6);
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.timeLeft = 60;
            Projectile.penetrate = 1;
        }
        public override void AI()
        {
            Vector2 pos = Projectile.Center;
            Vector2 vel = Projectile.velocity;
            Color c = new Color(255, 155, 100);
            if (Projectile.timeLeft == 60)
            {
                RedeParticleManager.CreateSimpleStarParticle(Projectile.Center, Vector2.One.RotateRandom(6.28f) * Main.rand.NextFloat(2, 5), Main.rand.NextFloat(0.1f, 0.3f), c, deceleration: 0.9f);
                RedeParticleManager.CreateSimpleStarParticle(Projectile.Center, Vector2.One.RotateRandom(6.28f) * Main.rand.NextFloat(2, 5), Main.rand.NextFloat(0.1f, 0.3f), c, deceleration: 0.9f);
                RedeParticleManager.CreateSlashParticle(pos, vel.SafeNormalize(default) * 20, Projectile.scale * 0.2f, c, 12);
                RedeParticleManager.CreateSlashParticle(pos, vel.SafeNormalize(default).RotatedBy(1.57f) * 10, Projectile.scale * 0.2f, c, 12);
            }
            if (Projectile.timeLeft < 60)
            {
                Projectile.extraUpdates = 100;
                Projectile.friendly = true;
                RedeParticleManager.CreateLaserParticle(pos - vel, vel.SafeNormalize(default), Projectile.scale * .5f, c, 12, move: true);
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Vector2 positionInWorld = Main.rand.NextVector2FromRectangle(target.Hitbox);
            ParticleOrchestraSettings particleOrchestraSettings = default;
            particleOrchestraSettings.PositionInWorld = positionInWorld;
            ParticleOrchestraSettings settings = particleOrchestraSettings;
            ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.Excalibur, settings, Projectile.owner);
        }
    }
}
