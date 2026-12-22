using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Globals.Projectiles;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Ritualist
{
    public class PirateHook : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            // Common Properties
            Item.width = 28;
            Item.height = 26;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(0, 3, 20);

            // Use Properties
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 12;
            Item.useTime = 12;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            // Weapon Properties
            Item.DamageType = GetInstance<RitualistDaggerClass>();
            Item.Redemption().RitDagger = true;
            Item.Redemption().SpiritScale = 80;
            Item.damage = 68;
            Item.knockBack = 5;
            Item.noMelee = true;
            Item.noUseGraphic = true;

            // Projectile Properties
            Item.shootSpeed = 5f;
            Item.shoot = ProjectileType<PirateHook_Slash>();

            Item.Redemption().TechnicallySlash = true;
        }
        public override bool WeaponPrefix() => true;
        public override bool AltFunctionUse(Player player) => player.ownedProjectileCounts[ProjectileType<PirateHook_Chain>()] <= 0;
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2 && player.ownedProjectileCounts[ProjectileType<PirateHook_Chain>()] <= 0)
                Projectile.NewProjectile(source, position, velocity * 2, ProjectileType<PirateHook_Chain>(), damage, knockback, player.whoAmI);
            else
                Projectile.NewProjectile(source, position, velocity, ProjectileType<PirateHook_Slash>(), damage, knockback, player.whoAmI);
            return false;
        }
    }
    public class PirateHook_Slash : RitDaggerProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
        }
        public override void SetSafeDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.scale = 1.5f;
            slashLength = 250;
            slicePitch = -0.2f;
            particleColor = Color.WhiteSmoke;
            particleScale = 1;
            dustType = 158;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ProjHelper.Decapitation(target, ref damageDone, ref hit.Crit);
        }
    }
    public class PirateHook_Chain : ModProjectile
    {
        private static Asset<Texture2D> chainTexture;
        public override void Load()
        {
            if (Main.dedServ)
                return;
            chainTexture = Request<Texture2D>("Redemption/Items/Weapons/PreHM/Melee/ChompingChains_Proj_Chain");
        }
        public override void Unload()
        {
            chainTexture = null;
        }

        public override void SetDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistDaggerClass>();
            Projectile.Redemption().RitDagger = true;

            Projectile.width = 14;
            Projectile.height = 28;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }
        public override void OnSpawn(IEntitySource source)
        {
            Projectile.velocity *= 10f;
        }
        NPC nommed;
        Vector2 locked;
        public float charge;
        public Vector2 spawnPoint;
        private Player Owner => Main.player[Projectile.owner];
        public override void AI()
        {
            if (Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            if (Projectile.localAI[0] is 1 or 3)
                Owner.GetModPlayer<PlatformPlayer>().fallSpeedIncrease += 60;

            Projectile.timeLeft = 2;
            Projectile.rotation = Owner.Center.DirectionTo(Projectile.Center).ToRotation() + MathHelper.PiOver2;

            if (Projectile.localAI[1]++ == 0)
                spawnPoint = Owner.Center;
            Projectile.localAI[1] = MathHelper.Min(Projectile.localAI[1], 181);

            bool stuck = IsStuck();
            if (Projectile.localAI[1] % 5 == 0 && !stuck)
                SoundEngine.PlaySound(CustomSounds.ChainHit with { Volume = 0.25f }, Owner.position);

            bool cancel = HookCancel();
            if (Projectile.OwnedLocally)
            {
                switch (Projectile.localAI[0])
                {
                    case 0: //launch
                        if (Projectile.DistanceSQ(spawnPoint) >= 600 * 600 || Projectile.DistanceSQ(Owner.Center) >= 600 * 600)
                            Projectile.localAI[0] = 2;
                        break;
                    case 1: //move to the target
                        Projectile.tileCollide = false;
                        Projectile.Center = nommed.Center + locked;

                        Owner.Move(Projectile.Center, 20, 1);

                        if (cancel || !nommed.active)
                            Projectile.Kill();

                        if (Owner.Hitbox.Intersects(Projectile.Hitbox))
                        {
                            Owner.immune = true;
                            Owner.immuneTime = (int)MathHelper.Max(Owner.immuneTime, 30);
                            Projectile.Kill();
                        }
                        break;
                    case 2: //recoil
                        Projectile.friendly = false;
                        Projectile.tileCollide = false;
                        Projectile.Move(Owner.Center, 40, 1);
                        if (Owner.Center.Distance(Projectile.Center) < 40)
                            Projectile.Kill();
                        break;
                    case 3: //move to the tile
                        Projectile.tileCollide = false;
                        Projectile.velocity *= 0;
                        Owner.Move(Projectile.Center, 20, 1);
                        if (Owner.Center.Distance(Projectile.Center) < 30 || cancel)
                            Projectile.Kill();
                        break;
                }
            }
        }
        public bool HookCancel()
        {
            Player player = Main.player[Projectile.owner];
            if (Projectile.localAI[0] is 1 or 3)
            {
                if (PlayerInput.Triggers.JustPressed.KeyStatus["Jump"])
                    return true;
            }
            return false;

        }
        public bool IsStuck()
        {
            Player player = Main.player[Projectile.owner];

            Vector2 positionChange = player.position - player.oldPosition;
            if ((Projectile.localAI[0] == 1 || Projectile.localAI[0] == 3) && positionChange.Length() < 1)
                return true;
            return false;
        }
        public override bool? CanHitNPC(NPC target)
        {
            if (Projectile.localAI[0] == 1)
                return target == nommed ? null : false;
            return null;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.localAI[0] == 0)
            {
                nommed = target;
                locked = Projectile.Center - target.Center - Projectile.velocity;
                Projectile.localAI[0] = 1;
            }
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.localAI[0] == 0)
            {
                Projectile.friendly = false;
                SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
                Projectile.localAI[0] = 3;
            }
            return false;
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = height = 2;
            return true;
        }
        public override bool PreDrawExtras()
        {
            Player player = Main.player[Projectile.owner];
            Vector2 handleCenter = player.Center;
            Vector2 center = Projectile.Center;
            Vector2 directionToHandle = handleCenter - Projectile.Center;
            float chainRotation = directionToHandle.ToRotation() - MathHelper.PiOver2;
            float distanceToHandle = directionToHandle.Length();

            while (distanceToHandle > 20f && !float.IsNaN(distanceToHandle))
            {
                directionToHandle /= distanceToHandle; //get unit vector
                directionToHandle *= chainTexture.Height(); //multiply by chain link length

                center += directionToHandle; //update draw position
                directionToHandle = handleCenter - center; //update distance
                distanceToHandle = directionToHandle.Length();

                Color drawColor = Lighting.GetColor((int)center.X / 16, (int)(center.Y / 16));

                //Draw chain
                Main.EntitySpriteDraw(chainTexture.Value, center - Main.screenPosition,
                    chainTexture.Value.Bounds, drawColor, chainRotation,
                    chainTexture.Size() * 0.5f, 1f, SpriteEffects.None, 0);
            }
            return false;
        }
    }
}