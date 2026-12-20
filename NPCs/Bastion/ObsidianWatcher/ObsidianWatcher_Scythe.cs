using System;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Particles;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bastion.ObsidianWatcher;

public class ObsidianWatcher_Scythe : ModProjectile
{
	public override void SetStaticDefaults()
	{
		ProjectileID.Sets.TrailCacheLength[Type] = 5;
		ProjectileID.Sets.TrailingMode[Type] = 2;

		ElementID.ProjArcane[Type] = true;
		ElementID.ProjShadow[Type] = true;
	}

	public override void SetDefaults()
	{
		Projectile.Size = new Vector2(48);
		Projectile.hostile = true;
		Projectile.friendly = false;
		Projectile.aiStyle = -1;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
		Projectile.ignoreWater = true;
		Projectile.timeLeft = 400;
		Projectile.scale = 0;
	}

	public override void AI()
	{
		Projectile.scale = MathHelper.Lerp(Projectile.scale, 1, 0.07f);
		Projectile.Resize(48, 48);
		if (Projectile.velocity.Length() < 25f)
			Projectile.velocity *= 1.02f;

		if (Projectile.ai[1]++ < 100)
			Projectile.velocity = Projectile.velocity.RotatedBy(Projectile.ai[0]);

		Projectile.rotation += 0.3f + Projectile.velocity.Length() * 0.01f * Projectile.scale * (MathF.Sign(Projectile.ai[0]) > 0 ? 1 : -1);

		if (Projectile.timeLeft > 30 && Projectile.timeLeft % 2 == 0)
			RedeParticleManager.CreateEmberBurstParticle(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Projectile.velocity * 0.5f, 0.25f, RedeParticleManager.purpleColors, Main.rand.Next(20, 40), 0.85f);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		var alpha = MathHelper.Clamp(Projectile.timeLeft / 60f, 0, 1);

		lightColor = Color.White with { A = 0 } * alpha;

		for (var i = 1; i < Projectile.oldPos.Length; i++)
		{
			var factor = 1f - i / (float)Projectile.oldPos.Length;
			Main.EntitySpriteDraw(TextureAssets.Projectile[Type].Value, Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition, null, Color.White with { A = 0 } * factor * 0.5f * alpha, Projectile.oldRot[i], Projectile.Size / 2f, Projectile.scale, SpriteEffects.None);
		}

		return true;
	}
}