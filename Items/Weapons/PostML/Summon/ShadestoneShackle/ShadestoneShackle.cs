using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs.NPCBuffs;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using Redemption.Rarities;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Summon.ShadestoneShackle
{
    public class ShadestoneShackle : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.DefaultToWhip(ProjectileType<ShadestoneShackle_Proj>(), 190, 2, 8, 28);

            Item.width = 26;
            Item.height = 60;
            Item.value = Item.sellPrice(0, 10, 0, 0);
            Item.rare = RarityType<SoullessRarity>();

            Item.autoReuse = true;
            Item.channel = true;
        }
        public override bool MeleePrefix() => true;
        public override bool CanUseItem(Player player)
        {
            if (player.ownedProjectileCounts[ProjectileType<ShadestoneShackle_Proj2>()] >= 1)
                return false;
            return true;
        }
    }
    public class ShadestoneShackle_Proj : ModProjectile
    {
        public Player Owner => Main.player[Projectile.owner];

        private int soundTimer;

        public float progress;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.IsAWhip[Type] = true;
            ElementID.ProjShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DefaultToWhip();
            Projectile.Redemption().TechnicallyMelee = true;
            Projectile.WhipSettings.Segments = 26;
            Projectile.WhipSettings.RangeMultiplier = 1;
            Projectile.extraUpdates = 3;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Owner.MinionAttackTargetNPC = target.whoAmI;
            if (soundTimer >= (Owner.TotalUseTime / 2 * Projectile.MaxUpdates))
            {
                Rectangle hitbox1 = target.Hitbox;
                Rectangle hitbox2 = new((int)Projectile.WhipPointsForCollision[^1].X - 16, (int)Projectile.WhipPointsForCollision[^1].Y - 16, 32, 32);

                if (hitbox1.Intersects(hitbox2))
                {
                    if (Projectile.OwnedLocally)
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), Owner.Center, Vector2.Zero, ProjectileType<ShadestoneShackle_Proj2>(), Projectile.damage, Projectile.knockBack, Owner.whoAmI, target.whoAmI);
                    Projectile.Kill();
                }
            }
        }
        public override void PostAI()
        {
            if (soundTimer == (Owner.TotalUseTime / 2 * Projectile.MaxUpdates))
            {
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.ChainHit with { Pitch = -.2f }, Owner.position);
            }
            soundTimer++;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            List<Vector2> list = new();
            Projectile.FillWhipControlPoints(Projectile, list);

            //DrawLine(list);

            SpriteEffects flip = Projectile.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Main.instance.LoadProjectile(Type);
            Texture2D texture = TextureAssets.Projectile[Type].Value;

            Vector2 pos = list[0];

            for (int i = 0; i < list.Count - 1; i++)
            {
                Rectangle frame = new(0, 0, texture.Width, 16);
                Vector2 origin = new(texture.Width / 2, 8);
                float scale = 1;

                if (i == list.Count - 2)
                {
                    frame.Y = 36;
                    frame.Height = 34;
                }
                else if (i > 0)
                {
                    frame.Y = 18;
                    frame.Height = 16;
                }

                Vector2 element = list[i];
                Vector2 diff = list[i + 1] - element;

                float rotation = diff.ToRotation() - MathHelper.PiOver2;
                Color color = Lighting.GetColor(element.ToTileCoordinates());

                Main.EntitySpriteDraw(texture, pos - Main.screenPosition, frame, color, rotation, origin, scale, flip, 0);

                pos += diff;
            }
            return false;
        }

    }
    public class ShadestoneShackle_Proj2 : ModProjectile
    {
        public Player Owner => Main.player[Projectile.owner];
        public ref float Timer => ref Projectile.ai[2];
        public override void SetStaticDefaults()
        {
            ElementID.ProjShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.SummonMeleeSpeed;
            Projectile.Redemption().TechnicallyMelee = true;

            Projectile.width = 16;
            Projectile.height = 14;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.ownerHitCheck = true;
            Projectile.ignoreWater = true;
        }

        public override void AI()
        {
            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            ProjHelper.HoldOutProjBasics(Projectile, Owner, playerCenter);

            Projectile.position = playerCenter - Projectile.Size / 2f;
            Projectile.rotation = Projectile.velocity.ToRotation() + (Projectile.spriteDirection == 1 ? MathHelper.ToRadians(0f) : MathHelper.ToRadians(180f));
            Projectile.spriteDirection = Projectile.direction;
            Projectile.timeLeft = 2;
            Owner.heldProj = Projectile.whoAmI;
            Owner.itemTime = 2;
            Owner.itemAnimation = 2;
            Owner.itemRotation = (float)Math.Atan2(Projectile.velocity.Y * Projectile.direction, Projectile.velocity.X * Projectile.direction);

            if (Projectile.OwnedLocally)
            {
                if (Timer == 0)
                {
                    Projectile.alpha = 0;
                    NPC target = Main.npc[(int)Projectile.ai[0]];
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Vector2.Zero, ProjectileType<ShadestoneShackle_Proj2_End>(), Projectile.damage, Projectile.knockBack, Owner.whoAmI, Projectile.identity, target.whoAmI);
                }
            }

            if (Timer++ >= 2 && Owner.ownedProjectileCounts[ProjectileType<ShadestoneShackle_Proj2_End>()] <= 0)
                Projectile.Kill();
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawOrigin = new(texture.Width / 2, Projectile.height / 2);
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
    public class ShadestoneShackle_Proj2_End : ModProjectile
    {
        public Player Owner => Main.player[Projectile.owner];
        public Projectile Handle => Projectile.GetProjectileByIdentity(Projectile.ai[0]);
        public NPC Target => Main.npc[(int)Projectile.ai[1]];
        public ref float Timer => ref Projectile.ai[2];
        public Vector2 dirVector;
        public Vector2 positionVector;
        public float Rot;
        public float initialLength;
        public float targetLength;
        public float strLength;
        public float length;
        public float progress;
        public int swingDir;
        public bool launch;

        private static Asset<Texture2D> chainTexture;
        public override void Load()
        {
            if (Main.dedServ)
                return;
            chainTexture = Request<Texture2D>("Redemption/Items/Weapons/PostML/Summon/ShadestoneShackle/ShadestoneShackle_Proj2_Chain");
        }
        public override void Unload()
        {
            chainTexture = null;
        }
        public override void SetStaticDefaults()
        {
            ElementID.ProjShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.SummonMeleeSpeed;
            Projectile.Redemption().TechnicallyMelee = true;

            Projectile.width = 38;
            Projectile.height = 34;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write(shouldBeKilled);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            shouldBeKilled = reader.ReadBoolean();
        }

        private bool shouldBeKilled;
        public override void AI()
        {
            if (!Handle.active)
                Projectile.Kill();

            Owner.ChangeDir(Handle.direction);

            Projectile.rotation = (Handle.Center - Projectile.Center).ToRotation() + MathHelper.PiOver2;
            Projectile.timeLeft = 2;

            if (shouldBeKilled)
            {
                Projectile.Move(Handle.Center, 40, 1);
                if (Projectile.DistanceSQ(Handle.Center) < 20 * 20)
                    Projectile.Kill();

                return;
            }

            if (!Target.active || (Projectile.OwnedLocally && !Main.mouseLeft) || Projectile.DistanceSQ(Handle.Center) >= 900 * 900)
            {
                shouldBeKilled = true;
                Projectile.netUpdate = true;
            }

            Projectile.Center = Target.Center;
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            Owner.MinionAttackTargetNPC = target.whoAmI;
            Projectile.NewProjectile(Projectile.GetSource_FromAI(), target.Center, Vector2.Zero, ProjectileType<ShadestoneShackle_Shock>(), Projectile.damage, 0f, Projectile.owner);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = new(0, 0, texture.Width, Projectile.height);
            Vector2 drawOrigin = new(texture.Width / 2, Projectile.height / 2);
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(lightColor), Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            return false;
        }
        public override bool PreDrawExtras()
        {
            int height = chainTexture.Value.Height;
            int width = chainTexture.Value.Width;

            Vector2 handleCenter = Handle.Center;
            Vector2 center = Projectile.Center;
            Vector2 directionToHandle = handleCenter - Projectile.Center;
            float chainRotation = directionToHandle.ToRotation() - MathHelper.PiOver2;
            float distanceToHandle = directionToHandle.Length();

            while (distanceToHandle > 20f && !float.IsNaN(distanceToHandle))
            {
                directionToHandle /= distanceToHandle; //get unit vector
                directionToHandle *= height - 2; //multiply by chain link length

                center += directionToHandle; //update draw position
                directionToHandle = handleCenter - center; //update distance
                distanceToHandle = directionToHandle.Length();

                Color drawColor = Lighting.GetColor((int)center.X / 16, (int)(center.Y / 16));

                Rectangle frame = new(0, 0, width, height);
                Vector2 origin = new(width / 2, height / 2);
                //Draw chain
                if (!launch)
                    Main.EntitySpriteDraw(chainTexture.Value, center - Main.screenPosition, frame, drawColor, chainRotation, origin, 1f, SpriteEffects.None, 0);
            }
            return false;
        }
    }
    public class ShadestoneShackle_Shock : ModProjectile
    {
        public override string Texture => Redemption.PLACEHOLDER_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Summon;
            Projectile.Redemption().ParryBlacklist = true;
            Projectile.height = 100;
            Projectile.width = 100;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }
        public override bool? CanCutTiles() => false;
        public override void AI()
        {
            SoundEngine.PlaySound(SoundID.DD2_BetsyFireballShot with { MaxInstances = 3 }, Projectile.Center);
            for (int k = 1; k < 101; k++)
            {
                Vector2 v;
                float angle = MathF.Tau / 100 * k;
                v.X = MathF.Cos(angle) * 75;
                v.Y = MathF.Sin(angle) * 75;
                RedeParticleManager.CreateAdditiveGlowParticle(Projectile.Center + v, v.RotatedBy(1.57f) / 300f, new Vector2(1f, 0.5f), new Color(125, 125, 125), 12, 0.1f);
                RedeParticleManager.CreateWhiteGlowParticle(Projectile.Center + v, v.RotatedBy(1.57f) / 300f, new Vector2(0.2f, 0.1f), new Color(1, 1, 1), 12, 0.1f);
                RedeParticleManager.CreateWhiteGlowParticle(Projectile.Center, v / 10f, new Vector2(0.3f, 0.1f), new Color(1, 1, 1), 12);
            }
            RedeHelper.NPCRadiusDamage(Projectile.Center, 150, Projectile, Projectile.damage, Projectile.knockBack, 0, -1, false);
            Projectile.Kill();
        }
    }
}
