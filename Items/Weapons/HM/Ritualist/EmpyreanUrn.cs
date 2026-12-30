using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.DamageClasses;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Items.Materials.PreHM;
using Redemption.Particles;
using Redemption.Projectiles.Ritualist;
using Redemption.Textures;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Ritualist
{
    public class EmpyreanUrn : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 36;
            Item.value = Item.sellPrice(0, 3, 60);
            Item.rare = ItemRarityID.LightRed;

            Item.useStyle = ItemUseStyleID.Shoot;
            Item.UseSound = null;
            Item.useTime = 18;
            Item.useAnimation = 18;
            Item.autoReuse = true;

            Item.DamageType = GetInstance<RitualistClass>();
            Item.damage = 50;
            Item.knockBack = 10;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.channel = true;

            Item.shootSpeed = 10;
            Item.shoot = ProjectileType<EmpyreanUrn_Proj>();
        }
        public override bool WeaponPrefix() => true;
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            int tooltipLocation = tooltips.FindIndex(TooltipLine => TooltipLine.Name.Equals("Tooltip1"));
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
                for (int i = 3; i >= 0; i--)
                {
                    if (shift || RitualistPlayer.SpiritLevelCheck(i + 2))
                        tooltips.Insert(tooltipLocation + 1, new(Mod, "SpiritLevelLine", RitualistPlayer.SpiritLevelString(i + 2, "EmpyreanUrn")) { OverrideColor = RitualistPlayer.SpiritLineColor(i + 2) });
                }
            }
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.SunplateBlock, 20)
                .AddIngredient(ItemID.SoulofFlight, 10)
                .AddIngredient<LostSoul>(6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
    public class EmpyreanUrn_Proj : TrueMeleeProjectile
    {
        private Player Owner => Main.player[Projectile.owner];
        private ref float CollisionLength => ref Projectile.ai[0];
        private ref float Timer => ref Projectile.ai[1];
        private ref float Level => ref Projectile.ai[2];

        private float charge;
        private float cloudCount;
        private float cloudLimit;
        private float shotVelocity;
        private float shotSpread;
        private float fadeOut;
        public override string Texture => "Redemption/Items/Weapons/HM/Ritualist/EmpyreanUrn";
        public override void SetStaticDefaults()
        {
            ElementID.ProjWind[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetSafeDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.ignoreWater = true;
            Projectile.ownerHitCheck = false;
            Projectile.usesLocalNPCImmunity = true;

            InitializeTrail();
            SetCloudParticles();
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write(charge);
            writer.Write(cloudCount);
            writer.Write(cloudLimit);
            writer.Write(fadeOut);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            charge = reader.ReadSingle();
            cloudCount = reader.ReadSingle();
            cloudLimit = reader.ReadSingle();
            fadeOut = reader.ReadSingle();
        }
        private int maxTime;
        private int fadeTimer;
        public override void AI()
        {
            if (maxTime <= 0)
            {
                maxTime = Owner.TotalUseTime;
                SoundEngine.PlaySound(CustomSounds.WindLong, Projectile.position);
            }
            Level = Owner.GetModPlayer<RitualistPlayer>().SpiritLevel;
            Owner.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.0005f);

            Vector2 vector = Owner.RotatedRelativePoint(Owner.MountedCenter);
            ProjHelper.HoldOutProj_SlowTurn(Projectile, Owner, vector, 0.5f);
            Projectile.Center = vector + Projectile.velocity * 2;
            Projectile.spriteDirection = Projectile.direction;
            Projectile.timeLeft = 2;
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            Owner.ChangeDir(Projectile.direction);
            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Owner.itemRotation = (float)Math.Atan2(Projectile.velocity.Y * Projectile.direction, Projectile.velocity.X * Projectile.direction);

            #region properties by level
            cloudLimit = 1;
            shotVelocity = 1f;
            shotSpread = 0.25f;
            CollisionLength = 300;
            switch (Level)
            {
                case 0:
                    cloudLimit = 1;
                    Projectile.localNPCHitCooldown = maxTime;
                    break;
                case 1:
                    cloudLimit = 3;
                    Projectile.localNPCHitCooldown = maxTime;
                    break;
                case 2:
                    cloudLimit = 6;
                    shotVelocity = 1.5f;
                    Projectile.localNPCHitCooldown = maxTime;
                    break;
                case 3:
                    cloudLimit = 9;
                    shotVelocity = 1.5f;
                    CollisionLength = 400;
                    Projectile.localNPCHitCooldown = (int)(maxTime * .8f);
                    break;
                case 4 or 5 or 6:
                    cloudLimit = 12;
                    shotVelocity = 2f;
                    CollisionLength = 400;
                    Projectile.localNPCHitCooldown = (int)(maxTime * .6f);
                    break;
            }
            #endregion

            if (Owner.channel)
            {
                NumPoints = (int)MathF.Min(200, NumPoints + 9);
                cloudCount = (int)MathHelper.Clamp(charge / 2, 0, cloudLimit);
                if (cloudCount >= cloudLimit)
                {
                    Vector2 drawPos = Projectile.Center + Projectile.velocity * 2;
                    Vector2 direction = Projectile.velocity.SafeNormalize(default);
                    for (int i = 0; i < 4; i++)
                    {
                        float randomRotation = Main.rand.NextFloat(6.28f);
                        float randomVel = Main.rand.NextFloat(1f, 2f) * 2;
                        Vector2 glowVel = direction.RotatedBy(randomRotation) * randomVel;

                        //TODO : increase duration from 1 to 12 when particle library issue is fixed
                        RedeParticleManager.CreateAdditiveGlowParticle(drawPos, glowVel, Vector2.One * 0.4f, Color.White * 0.75f, 1, 0.85f, entity: Projectile);
                    }
                }
                else
                {
                    DrawDust();

                    ItemGrab();
                    if (Level >= 1)
                        EnemyGrab();
                }
            }
            else
            {
                if (Timer == 0)
                {
                    if (cloudCount >= 1)
                    {
                        Vector2 position = Projectile.Center;
                        Vector2 direction = Projectile.velocity.SafeNormalize(default);
                        Vector2 vel = Projectile.velocity * shotVelocity;
                        for (int i = 0; i < 8; i++)
                        {
                            float randomRotation = Main.rand.NextFloat(-0.4f, 0.4f);
                            float randomVel = Main.rand.NextFloat(1f, 3f) * 15;
                            Vector2 glowPos = position + direction.RotatedBy(randomRotation) * 30;
                            Vector2 glowVel = direction.RotatedBy(randomRotation) * randomVel;
                            RedeParticleManager.CreateAdditiveGlowParticle(glowPos, glowVel, new Vector2(1.3f, 0.7f) * 1.1f, Color.LightBlue, 14, 0.91f);
                            RedeParticleManager.CreateAdditiveGlowParticle(glowPos, glowVel, new Vector2(1.3f, 0.7f) * 1f, Color.GhostWhite, 14, 0.91f);
                        }
                        SoundEngine.PlaySound(SoundID.Item20, Projectile.position);
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), position, vel * 1.5f, ProjectileType<EmpyreanUrn_Cloud>(), Projectile.damage * 3, Projectile.knockBack, Projectile.owner, Level);
                        for (int i = 1; i < cloudCount; i++)
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), position, vel.RotateRandom(shotSpread) * Main.rand.NextFloat(0.9f, 1.2f) * 1.5f, ProjectileType<EmpyreanUrn_Cloud>(), Projectile.damage * 3, Projectile.knockBack, Projectile.owner, Level);
                        cloudCount = 0;
                    }
                }
                if (Timer++ > 30)
                    Projectile.Kill();
            }
            if (cloudCount >= cloudLimit || !Owner.channel)
            {
                Projectile.friendly = false;
                fadeOut = EaseFunction.EaseQuinticOut.Ease(fadeTimer++ / 30f);
            }
            TrailSetUp();

            for (int i = 0; i < _cloudParticles.Length; i++)
                _cloudParticles[i].DrawProgress += 0.1f;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float coneLength = CollisionLength * (NumPoints / 200f);
            float maxAngle = MathHelper.ToRadians(6000 / CollisionLength);
            float rotation = Projectile.velocity.ToRotation();
            Vector2 collisionStart = Owner.Center;
            if (targetHitbox.IntersectsConeSlowMoreAccurate(collisionStart, MathF.Max(30, coneLength), rotation, maxAngle))
                return true;
            return false;
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.DisableKnockback();
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            charge++;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 origin = texture.Frame().Size() * 0.5f;
            Vector2 scale = new(BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 25 / 25f, 0.95f, 1.05f, 0.95f), BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 25 / 25f, 1.1f, 1f, 1.1f));

            DrawCloudParticles(Projectile.Center, Projectile.velocity.ToRotation());
            DrawTrail();
            DrawCloud(lightColor);
            Main.EntitySpriteDraw(texture, Projectile.Center - Projectile.velocity * 2 - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, scale, spriteEffects, 0);
            return false;
        }
        public void DrawDust()
        {
            float length = CollisionLength * (NumPoints / 200f);
            float angle = Projectile.velocity.ToRotation();
            float randomRotation = Main.rand.NextFloat(-0.35f, 0.35f);
            float randomVel = Main.rand.NextFloat(1.6f, 1.8f) * 2;
            Vector2 position = Projectile.Center - Projectile.velocity * 2 + RedeHelper.PolarVector(length * Main.rand.NextFloat(0.35f, 1.25f), angle + randomRotation);
            Vector2 dir = position.DirectionTo(Projectile.Center - Projectile.velocity * 2);
            Vector2 vel = dir * randomVel * length / 200;

            int d = Dust.NewDust(position, 1, 1, DustID.WhiteTorch, vel.X, vel.Y, 0, Color.White, Main.rand.NextFloat(0.5f, 1.5f));
            Main.dust[d].velocity = vel;
            Main.dust[d].noGravity = true;
        }
        public void ItemGrab()
        {
            foreach (Item item in Main.ActiveItems)
            {
                float coneLength = CollisionLength * (NumPoints / 200f);
                float maxAngle = MathHelper.ToRadians(6000 / CollisionLength);
                float rotation = Projectile.velocity.ToRotation();
                Vector2 collisionStart = Owner.Center;

                if (item.Hitbox.IntersectsConeSlowMoreAccurate(collisionStart, MathF.Max(30, coneLength), rotation, maxAngle))
                {
                    item.velocity = Owner.Center.DirectionFrom(item.Center) * 10f;
                    if (Main.netMode == NetmodeID.MultiplayerClient)
                        NetMessage.SendData(MessageID.SyncItem, -1, -1, null, item.whoAmI, 1);
                }
            }
        }
        public void EnemyGrab()
        {
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (npc.dontTakeDamage || !npc.active || npc.boss || npc.friendly || npc.immortal || npc.lifeMax <= 5 || npc.GetGlobalNPC<RedeNPC>().invisible)
                    continue;

                float coneLength = CollisionLength * (NumPoints / 200f);
                float maxAngle = MathHelper.ToRadians(6000 / CollisionLength);
                float rotation = Projectile.velocity.ToRotation();
                Vector2 collisionStart = Owner.Center;
                if (npc.Hitbox.IntersectsConeSlowMoreAccurate(collisionStart, MathF.Max(30, coneLength), rotation, maxAngle))
                {
                    Vector2 direction = npc.Center - Projectile.Center;
                    npc.Move(Projectile.Center + direction.SafeNormalize(Vector2.One) * CollisionLength / 2, 10 * npc.knockBackResist, 5);

                    Vector2 spawnPos = Main.rand.NextVector2FromRectangle(npc.getRect());
                    if (Main.rand.NextBool(3))
                    {
                        for (int i = 0; i < _cloudParticles.Length; i++)
                        {
                            if (_cloudParticles[i].DrawProgress < 1)
                                continue;

                            _cloudParticles[i].DrawProgress = 0;
                            _cloudParticles[i].Position = spawnPos;
                            _cloudParticles[i].Rotation = direction.ToRotation();
                            break;
                        }
                    }
                }
            }
        }
        public void DrawCloud(Color c)
        {
            Texture2D cloud = TextureAssets.Item[751].Value;
            Vector2 origin = cloud.Frame().Size() * 0.5f;
            Vector2 drawPos = Projectile.Center + Projectile.velocity * 1;

            if (Owner.channel)
            {
                for (int i = 0; i < cloudCount; i++)
                {
                    float dist = cloudCount <= 1 ? 0 : 7.5f;
                    float angle = cloudCount <= 1 ? 0 : Main.GameUpdateCount * 0.03f + MathHelper.ToRadians(360) / cloudCount * i;
                    float rotation = Main.GameUpdateCount * (0.01f + i * 0.01f);
                    Main.EntitySpriteDraw(cloud, drawPos + RedeHelper.PolarVector(dist, angle) - Main.screenPosition, null, Projectile.GetAlpha(c), rotation, origin, Projectile.scale * 0.75f, 0, 0);
                }
            }
        }

        public struct CloudParticles
        {
            public Vector2 Position;
            public Vector2 Scale;
            public float Rotation;
            public float DrawProgress;
        }
        public CloudParticles[] _cloudParticles;
        private void SetCloudParticles()
        {
            _cloudParticles = new CloudParticles[20];
            for (int i = 0; i < _cloudParticles.Length; i++)
            {
                _cloudParticles[i].Position = Vector2.Zero;
                _cloudParticles[i].Scale = Vector2.Zero;
                _cloudParticles[i].Rotation = 0;
                _cloudParticles[i].DrawProgress = 1;
            }
        }
        private void DrawCloudParticles(Vector2 endPos, float rotation)
        {
            Texture2D texture = CommonTextures.WhiteGlow.Value;
            Vector2 origin = texture.Frame().Size() / 2f;
            for (int i = 0; i < _cloudParticles.Length; i++)
            {
                if (_cloudParticles[i].DrawProgress >= 1)
                    continue;

                Vector2 startPos = _cloudParticles[i].Position;
                Vector2 stopover = endPos + rotation.ToRotationVector2() * startPos.Distance(endPos);
                Vector2 Position(float p) { return Vector2.Lerp(Vector2.Lerp(startPos, stopover, p * 0.5f), Vector2.Lerp(stopover, endPos, p), p); }
                Vector2 pos = Position(_cloudParticles[i].DrawProgress);
                Vector2 vel = Position(_cloudParticles[i].DrawProgress).DirectionTo(Position(_cloudParticles[i].DrawProgress + 0.01f));
                _cloudParticles[i].Scale = new Vector2(1, 0.1f) * 0.2f;
                _cloudParticles[i].Rotation = vel.ToRotation();// MathHelper.Lerp(vel.ToRotation(), rotation + 1.57f, _cloudParticles[i].DrawProgress);
                Color col = Color.Lerp(Color.White, Color.Transparent, _cloudParticles[i].DrawProgress);
                Main.EntitySpriteDraw(texture, pos - Main.screenPosition, null, col.WithAlpha(0), _cloudParticles[i].Rotation, origin, _cloudParticles[i].Scale, 0, 0);
            }
        }

        #region draw trail
        private List<Vector2> cache = new();
        private DanTrail trail;
        private int NumPoints = 3;
        public void TrailSetUp()
        {
            if (!Main.dedServ)
            {
                if (NumPoints > 0)
                    ManageCache();
                if (cache.Count > 3)
                    ManageTrail();
            }
        }
        public void ManageCache()
        {
            Vector2 Center = Projectile.Center - Projectile.velocity * 2 + Projectile.velocity * 3 * fadeOut;

            cache = new List<Vector2>();

            for (float i = 0; i < NumPoints; i++)
            {
                float progress = i / NumPoints;
                Vector2 wave = Vector2.UnitY * progress * MathF.Sin(progress * 9f + Main.GameUpdateCount * .05f) * 10;
                Vector2 result = Vector2.UnitX * 10 + wave + Vector2.UnitX * i * CollisionLength / 200 * 1.1f;
                result = result.RotatedBy(Projectile.rotation - 1.57f);
                cache.Add(Center + result);
            }
        }

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float x = factor;
                float t = x;
                float width = BaseUtility.MultiLerp(factor, fadeOut * 0.2f, 1 + fadeOut) * MathF.Pow(NumPoints / 200f, 2f);
                float wave = MathF.Sin(factor * MathHelper.Pi * 4 + Main.GameUpdateCount * .5f);
                float thickness = width * 120;
                return thickness;
            },
            factor =>
            {
                Color color1 = new(255, 255, 255, 0);
                Color color2 = new(255, 255, 255, 0);
                Color c = BaseUtility.MultiLerpColor(factor.X, color1, color2) * (1 - fadeOut);
                return c;
            });
        }

        public void ManageTrail()
        {
            trail.SetPositions(cache.ToArray(), Projectile.Center + Projectile.velocity);
        }
        public void DrawTrail()
        {
            Main.spriteBatch.End();

            Effect effect = Request<Effect>("Redemption/Effects/UrnWind").Value;

            Matrix world = Matrix.CreateTranslation(-Main.screenPosition.Vec3());
            Matrix view = Main.GameViewMatrix.ZoomMatrix;
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);

            //c Trail_3 Trail_2
            Texture2D tex0 = Request<Texture2D>("Redemption/Textures/Trails/Trail_2").Value;
            Texture2D tex1 = Request<Texture2D>("Redemption/Textures/Trails/VerticalTrail_1").Value;

            effect.Parameters["transformMatrix"]?.SetValue(world * view * projection);
            effect.Parameters["uTexture0"]?.SetValue(tex0);
            effect.Parameters["uTexture1"]?.SetValue(tex1);
            effect.Parameters["uTime"]?.SetValue(Main.GameUpdateCount * 0.01f);
            effect.Parameters["repeats"]?.SetValue(2);
            effect.Parameters["intensity"]?.SetValue(0.1f * (1 - fadeOut));
            trail?.Render(effect);

            Main.spriteBatch.BeginDefault();
        }
        #endregion
    }
}