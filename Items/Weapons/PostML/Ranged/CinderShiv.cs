using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.Base;
using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Projectiles;
using Redemption.Particles;
using Redemption.Rarities;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PostML.Ranged;

public class CinderShiv : ModItem
{
    public override void SetStaticDefaults()
    {
        ItemID.Sets.IsRangedSpecialistWeapon[Type] = true;
    }
    public override void SetDefaults()
    {
        Item.Size = new Vector2(24, 32);
        Item.damage = 500;
        Item.knockBack = 2;
        Item.DamageType = DamageClass.Ranged;
        Item.value = Item.sellPrice(0, 20);
        Item.rare = RarityType<TurquoiseRarity>();

        Item.useAnimation = 25;
        Item.useTime = 25;
        Item.useStyle = ItemUseStyleID.Shoot;
        Item.channel = true;
        Item.noMelee = true;
        Item.noUseGraphic = true;
        Item.autoReuse = true;

        Item.shootSpeed = 1f;
        Item.shoot = ProjectileType<CinderShivHeld>();
        Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<DemonFlameDebuff>());
    }
    public override bool ReforgePrice(ref int reforgePrice, ref bool canApplyDiscount)
    {
        reforgePrice = Item.value / 3;
        return true;
    }

    public override bool CanUseItem(Player player)
    {
        if (player.ownedProjectileCounts[Item.shoot] < 3)
            return true;

        int count = 0;
        foreach (Projectile projectile in Main.ActiveProjectiles)
        {
            if (projectile.type == Item.shoot && projectile.ai[0] < 2)
                count++;
        }
        return count < 3;
    }

    public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
    {
        position = player.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, velocity.ToRotation());
    }
    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient<Materials.PostML.Shinkite>(10)
            .AddCondition(RedeConditions.ForgedByHollowfire)
            .Register();
    }
}

public class CinderShivHeld : ModProjectile
{
    public override string Texture => "Redemption/Items/Weapons/PostML/Ranged/CinderShiv";

    public override void SetStaticDefaults()
    {
        ProjectileID.Sets.DontCancelChannelOnKill[Type] = true;
        ProjectileID.Sets.TrailCacheLength[Type] = 8;
        ProjectileID.Sets.TrailingMode[Type] = 2;
        ElementID.ProjFire[Type] = true;
    }
    public override void SetDefaults()
    {
        Projectile.Size = new Vector2(24);
        Projectile.DamageType = DamageClass.Ranged;
        Projectile.friendly = true;
        Projectile.hostile = false;
        Projectile.tileCollide = false;
        Projectile.ignoreWater = true;
        Projectile.penetrate = -1;
        Projectile.aiStyle = -1;
        Projectile.usesLocalNPCImmunity = true;
        Projectile.localNPCHitCooldown = 3;
        Projectile.timeLeft = 400;
    }
    private Player Owner => Main.player[Projectile.owner];
    private int maxTime;
    public override void OnSpawn(IEntitySource source)
    {
        maxTime = (int)(Owner.HeldItem.useTime / Owner.GetWeaponAttackSpeed(Owner.HeldItem));
    }
    public override bool ShouldUpdatePosition() => Projectile.ai[0] != 0;
    public override bool? CanDamage() => Projectile.ai[0] != 0;

    float damageGain = 1;
    public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
    {
        modifiers.FinalDamage *= damageGain;
    }

    public override void OnKill(int timeLeft)
    {
        SoundEngine.PlaySound(SoundID.Item74.WithPitchOffset(0.5f), Projectile.Center);

        for (int i = 0; i < 15; i++)
        {
            RedeParticleManager.CreateEmberBurstParticle(Projectile.Center + Main.rand.NextVector2Circular(Projectile.width, Projectile.height) * 0.8f, Main.rand.NextVector2Circular(5, 5), 0.5f, 50);
        }

        if (Main.netMode != NetmodeID.MultiplayerClient)
            for (int i = 0; i < 5; i++)
                Projectile.NewProjectile(Projectile.GetItemSource_FromThis(), Projectile.Center, -Projectile.velocity.RotatedByRandom(.75f) * Main.rand.NextFloat(0.6f), ModContent.ProjectileType<CinderShivEmber>(), Projectile.damage, 0);
    }

    public override bool PreDraw(ref Color lightColor)
    {
        Texture2D tex = TextureAssets.Projectile[Type].Value;

        for (int i = 0; i < Projectile.oldPos.Length; i++)
            Main.EntitySpriteDraw(tex, Vector2.Lerp(Projectile.Center, Projectile.oldPos[i] + Projectile.Size / 2f, alpha) - Main.screenPosition, null, Color.Black * 0.2f * alpha * (1f - i / (float)Projectile.oldPos.Length), Projectile.oldRot[i], Projectile.Size / 2f, Projectile.scale, SpriteEffects.None);

        for (int i = 1; i < Projectile.oldPos.Length; i++)
        {
            Vector2 position = Vector2.Lerp(Projectile.Center, Projectile.oldPos[i] + Projectile.Size / 2f + Main.rand.NextVector2Circular(5, 5), alpha);
            Vector2 prevPosition = Vector2.Lerp(Projectile.Center, Projectile.oldPos[i - 1] + Projectile.Size / 2f + Main.rand.NextVector2Circular(5, 5), alpha);

            if (position.Distance(Projectile.Center) > 500 || Projectile.oldPos[i].Equals(Vector2.Zero) || Projectile.oldPos[i-1].Equals(Vector2.Zero))
                continue;

            for (float j = 0; j < 1f; j += 0.2f)
                Main.EntitySpriteDraw(tex, Vector2.Lerp(prevPosition, position, j) - Main.screenPosition, null, RedeParticleManager.emberColors[0] with { A = (byte)MathHelper.Lerp(255, 0, alpha) } * (1f - i / (float)Projectile.oldPos.Length) * 0.5f, Utils.AngleLerp(Projectile.oldRot[i - 1], Projectile.oldRot[i], j), Projectile.Size / 2f, Projectile.scale, SpriteEffects.None);
        }

        lightColor = Color.White;

        return base.PreDraw(ref lightColor);
    }

    private float alpha;

    public override void AI()
    {

        Lighting.AddLight(Projectile.Center, 0.8f, 0.2f, 0.3f);

        RedeParticleManager.CreateEmberBurstParticle(Projectile.Center + Main.rand.NextVector2Circular(Projectile.width, Projectile.height) * 0.8f, Projectile.velocity.RotatedByRandom(1) * Main.rand.NextFloat(0.4f), 0.2f, 50);

        if (Projectile.ai[0] > 0)
        {
            Projectile.rotation -= MathHelper.ToRadians(7 + 20);

            if (Projectile.timeLeft % 15 == 0)
            {
                SoundEngine.PlaySound(SoundID.DD2_BetsyFireballShot with { Volume = 0.1f, Pitch = 0.5f }, Projectile.Center);
                if (Main.netMode != NetmodeID.MultiplayerClient)
                    Projectile.NewProjectile(Projectile.GetItemSource_FromThis(), Projectile.Center, Main.rand.NextVector2Circular(5, 5), ProjectileType<CinderShivEmber>(), (int)(Projectile.damage / 2 * damageGain), 0);
            }
        }
        else
            Projectile.rotation -= MathHelper.ToRadians(7 + 20 * Projectile.ai[1]);

        // Charge-up
        if (Projectile.ai[0] == 0)
        {
            if (Projectile.OwnedLocally)
            {
                Owner.ChangeDir(Main.MouseWorld.X > Owner.Center.X ? 1 : -1);
                if (Owner.direction != Owner.oldDirection)
                    NetMessage.SendData(MessageID.SyncPlayer, number: Owner.whoAmI);

                Projectile.velocity = (Main.MouseWorld - Owner.Center).SafeNormalize(Vector2.UnitX * Owner.direction);

                if (Projectile.velocity != Projectile.oldVelocity)
                    Projectile.netUpdate = true;
            }

            Owner.heldProj = Projectile.whoAmI;

            maxTime = (int)MathF.Min(Owner.HeldItem.useTime / Owner.GetWeaponAttackSpeed(Owner.HeldItem), maxTime);
            Projectile.ai[1] = MathHelper.Lerp(Projectile.ai[1], 1, 1f / maxTime); // charge up
            alpha = Projectile.ai[1];

            if (Projectile.timeLeft % 10 == 0)
                SoundEngine.PlaySound(SoundID.Item1 with { Pitch = 0.3f, Volume = 0.4f }, Projectile.Center);

            float armRotation = Utils.AngleLerp(Projectile.velocity.ToRotation() - MathHelper.PiOver2, new Vector2(Owner.direction * 0.4f, -6).ToRotation() - MathHelper.PiOver2, Projectile.ai[1]);
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, armRotation);
            Projectile.Center = Owner.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, armRotation);

            if (Projectile.ai[1] > 0.95f)
            {
                SoundEngine.PlaySound(SoundID.Item1, Projectile.Center);
                Projectile.velocity = Projectile.velocity * 23 * Projectile.ai[1] + Owner.velocity;
                Projectile.ai[0] = 1;
                Projectile.ai[2] = Projectile.velocity.ToRotation();
                Projectile.tileCollide = true;
                Owner.channel = false;
            }
        }
        // Thrown
        else if (Projectile.ai[0] <= 1)
        {
            if (Projectile.ai[1] > 0)
                Projectile.ai[1] = MathHelper.Lerp(Projectile.ai[1], 0, 0.2f);

            // Swing 
            float armRotation = Utils.AngleLerp(new Vector2(Owner.direction * 0.4f, -6).ToRotation() - MathHelper.PiOver2, new Vector2(Owner.direction * 0.4f, 6).ToRotation() - MathHelper.PiOver2, 1 - Projectile.ai[1]);
            if (Projectile.ai[1] > 0.1f)
                Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, armRotation);
            else
                Projectile.ai[1]--;

            if (Projectile.OwnedLocally)
            {
                // Lose control
                if (Projectile.Distance(Main.MouseWorld) < 75f || Owner.Distance(Projectile.Center) > 800f || Projectile.ai[1] < -100)
                    Projectile.ai[0] = 2;

                // Adjust trajectory
                damageGain += 0.01f;
                damageGain = MathHelper.Clamp(damageGain, 1, 3);
                Projectile.ai[2] = Utils.AngleLerp(Projectile.ai[2], (Main.MouseWorld - Projectile.Center).ToRotation(), 0.07f);
                Projectile.netUpdate = true;
            }

            Projectile.velocity = new Vector2(Projectile.velocity.Length(), 0).RotatedBy(Projectile.ai[2]);
        }
    }
}

public class CinderShivEmber : ModProjectile
{
    public override string Texture => "Redemption/Empty";

    public override void SetStaticDefaults()
    {
        ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
        ElementID.ProjFire[Type] = true;
    }
    public override void SetDefaults()
    {
        Projectile.width = 15;
        Projectile.height = 15;
        Projectile.friendly = true;
        Projectile.hostile = false;
        Projectile.DamageType = DamageClass.Ranged;
        Projectile.penetrate = 1;
        Projectile.timeLeft = 20;
    }
    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        target.AddBuff(BuffType<DemonFlameDebuff>(), 120);
    }
    public override void AI()
    {
        NPC target = null;
        if (RedeHelper.ClosestNPC(ref target, 500, Projectile.Center))
        {
            Projectile.timeLeft = 20;
            Projectile.Move(target.Center, 32, 20);
        }
        Vector2 pos = Projectile.Center;
        Vector2 vel = Vector2.UnitY.RotatedByRandom(6.28f) * 1;
        float deAcc = target == null ? 0.5f : 1;
        Color c = BaseUtility.MultiLerpColor(Main.rand.NextFloat(), new(240, 149, 46), new(187, 63, 25), new(131, 23, 37));
        if (Projectile.ai[0]++ % 4 == 0)
            ParticleSystem.NewParticle(pos, vel, new FlameParticle3(Projectile, 24, 0.3f, deAcc, afterimage: 10), c, 0.04f);
    }
}