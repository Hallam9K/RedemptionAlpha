using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.DamageClasses;
using Redemption.Effects.Trails;
using Redemption.Effects.Trails.Tips;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Materials.PreHM;
using Redemption.Items.Usable;
using Redemption.NPCs.Friendly;
using Redemption.NPCs.PostML;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Tools.PreHM
{
    public class SoulSucker : ModItem
    {
        public override void Load()
        {
            if (Main.netMode != NetmodeID.Server)
            {
                EquipLoader.AddEquipTexture(Mod, $"{Texture}_{EquipType.Back}", EquipType.Back, Item.ModItem, null, new EquipTexture());
            }
        }
        private void SetupDrawing()
        {
            if (Main.netMode != NetmodeID.Server)
            {
                EquipLoader.GetEquipSlot(Mod, Name, EquipType.Back);
            }
        }
        public override void SetStaticDefaults()
        {
            ItemID.Sets.SkipsInitialUseSound[Item.type] = true;
            SetupDrawing();
        }
        public override void SetDefaults()
        {
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.width = 50;
            Item.height = 38;
            Item.value = Item.buyPrice(0, 15, 0, 0);
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 8;
            Item.useTime = 8;
            Item.rare = ItemRarityID.Orange;
            Item.shoot = ProjectileType<SoulSucker_Proj>();
            Item.shootSpeed = 20;
            Item.autoReuse = true;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.channel = true;
        }
        public override void HoldItem(Player player)
        {
            var p = player.GetModPlayer<SoulSuckerPlayer>();
            p.VanityOn = true;
        }
    }
    public class SoulSucker_Proj : TrueMeleeProjectile
    {
        private Player Player => Main.player[Projectile.owner];
        private ref float CollisionLength => ref Projectile.ai[0];
        public override void SetSafeDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();

            Projectile.width = 22;
            Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.ignoreWater = true;

            InitializeTrail();
        }
        public override void OnSpawn(IEntitySource source)
        {
            SoundEngine.PlaySound(CustomSounds.WindLong, Projectile.position);
            Projectile.damage = 1;
        }
        public override void AI()
        {
            CollisionLength = 700;

            Vector2 vector = Player.RotatedRelativePoint(Player.MountedCenter);
            ProjHelper.HoldOutProj_SlowTurn(Projectile, Player, vector, 0.5f);
            Projectile.Center = vector + Projectile.velocity * 2;
            Projectile.spriteDirection = Projectile.direction;
            Projectile.timeLeft = 2;
            Projectile.rotation = Projectile.velocity.ToRotation() + (Projectile.spriteDirection == 1 ? 0 : MathHelper.Pi);

            Player.ChangeDir(Projectile.direction);
            Player.heldProj = Projectile.whoAmI;
            Player.itemTime = 2;
            Player.itemAnimation = 2;
            Player.itemRotation = (float)Math.Atan2(Projectile.velocity.Y * Projectile.direction, Projectile.velocity.X * Projectile.direction);

            if (Projectile.OwnedLocally)
            {
                if (Player.channel)
                {
                    NumPoints = (int)MathF.Min(200, NumPoints + 9);

                    DrawDust();

                    ItemGrab();
                }
                else
                {
                    NumPoints -= 15;
                    if (NumPoints < 0)
                        Projectile.Kill();
                }
                TrailSetUp();
            }
        }
        public override bool? CanHitNPC(NPC target) => target.ModNPC is LostSoulNPC or ShadesoulNPC;
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float coneLength = CollisionLength * (NumPoints / 200f);
            float maxAngle = MathHelper.ToRadians(6000 / CollisionLength);
            float rotation = Projectile.velocity.ToRotation();
            Vector2 collisionStart = Player.Center;
            if (targetHitbox.IntersectsConeSlowMoreAccurate(collisionStart, MathF.Max(30, coneLength), rotation, maxAngle))
                return true;
            return false;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 origin = texture.Frame().Size() * 0.5f;
            Vector2 scale = new(BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 25 / 25f, 0.95f, 1.05f, 0.95f), BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 25 / 25f, 1.1f, 1f, 1.1f));

            DrawTrail();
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

            int d = Dust.NewDust(position, 1, 1, DustID.Cloud, vel.X, vel.Y, 0, Color.White, Main.rand.NextFloat(0.5f, 1.5f));
            Main.dust[d].velocity = vel;
            Main.dust[d].noGravity = true;
        }
        public void ItemGrab()
        {
            foreach (Item spirit in Main.ActiveItems)
            {
                if (spirit.ModItem is not RitSpirit and not LostSoul and not Shadesoul)
                    continue;
                float coneLength = CollisionLength * (NumPoints / 200f);
                float maxAngle = MathHelper.ToRadians(6000 / CollisionLength);
                float rotation = Projectile.velocity.ToRotation();
                Vector2 collisionStart = Player.Center;

                if (spirit.Hitbox.IntersectsConeSlowMoreAccurate(collisionStart, MathF.Max(30, coneLength), rotation, maxAngle))
                {
                    spirit.velocity = Player.Center.DirectionFrom(spirit.Center) * 20f;
                    spirit.beingGrabbed = true;
                    continue;
                }
            }
        }
        #region draw trail
        private List<Vector2> cache = new();
        private DanTrail trail;
        private int NumPoints = 3;
        public void TrailSetUp()
        {
            if (NumPoints > 0)
                ManageCache();
            if (cache.Count > 3)
                ManageTrail();
        }
        public void ManageCache()
        {
            Vector2 Center = Projectile.Center - Projectile.velocity * 2;

            cache = new List<Vector2>();

            for (float i = 0; i < NumPoints; i++)
            {
                float progress = i / NumPoints;
                Vector2 wave = Vector2.UnitY * progress * MathF.Sin(progress * 5f + Main.GameUpdateCount * 0.05f) * 60 * NumPoints / 200;
                Vector2 result = Vector2.UnitX * 10 + Vector2.UnitX * i * CollisionLength / 200 * 1.1f + wave;
                result = result.RotatedBy(Projectile.rotation + (Projectile.spriteDirection == 1 ? 0 : MathHelper.Pi));
                cache.Add(Center + result);
            }
        }

        public void InitializeTrail()
        {
            trail = new DanTrail(RedeGraphics.Instance.Primitives, new NoTip(),
            factor =>
            {
                float width = BaseUtility.MultiLerp(factor, 0, 1) * MathF.Pow(NumPoints / 200f, 0.5f);
                float wave = factor * MathF.Sin(MathHelper.TwoPi + Main.GameUpdateCount * .1f);
                float thickness = width * 120 + wave * 0;
                return thickness;
            },
            factor =>
            {
                Color color1 = new(185, 235, 255, 0);
                Color color2 = new(116, 193, 240, 0);
                Color c = BaseUtility.MultiLerpColor(factor.X, color1, color2);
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
            Main.spriteBatch.BeginDefault();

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
            effect.Parameters["intensity"]?.SetValue(0.1f);
            trail?.Render(effect);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);
        }
        #endregion
    }
    public class SoulSuckerPlayer : ModPlayer
    {
        public bool VanityOn;

        public override void ResetEffects()
        {
            VanityOn = false;
        }
        public override void FrameEffects()
        {
            if (VanityOn)
            {
                var item = GetInstance<SoulSucker>();
                Player.backpack = (sbyte)EquipLoader.GetEquipSlot(Mod, item.Name, EquipType.Back);
            }
        }
    }
}
