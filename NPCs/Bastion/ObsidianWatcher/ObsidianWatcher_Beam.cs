using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Particles;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bastion.ObsidianWatcher;

public class ObsidianWatcher_Beam : ModProjectile
{
	public override string Texture => Redemption.EMPTY_TEXTURE;

	private const int max_time = 180;
	private const int beam_length = 750;
	private float baseInstability;
	private readonly Color demon_purple = new(165, 105, 255);
	private float Progress => 1f - Projectile.timeLeft / (float)max_time;

    public override void SetStaticDefaults()
    {
        ElementID.ProjArcane[Type] = true;
        ElementID.ProjFire[Type] = true;
        ElementID.ProjShadow[Type] = true;
    }

    public override void SetDefaults()
	{
		Projectile.Size = new Vector2(16);
		Projectile.aiStyle = -1;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.hostile = true;
		Projectile.friendly = false;
		Projectile.timeLeft = max_time;
		Projectile.Opacity = 0;
	}


	public override void AI()
	{
		if (Projectile.timeLeft > max_time - 30 && Projectile.ai[2] > 0)
			Projectile.timeLeft -= 30;
		
		Lighting.AddLight(Projectile.Center, demon_purple.ToVector3() * Projectile.Opacity);

		var attempts = 0;
		while (!Collision.SolidTiles(Projectile.position, Projectile.width, Projectile.height) && attempts++ < 200)
			Projectile.Center += new Vector2(0, 8);


		if (Projectile.timeLeft < max_time / 2)
			Projectile.Opacity = 1f - MathF.Pow(1f - MathF.Sin(Progress * MathF.PI), 2);
		else
			Projectile.Opacity = MathHelper.Lerp(Projectile.Opacity, 1f, 0.1f);

		if (Projectile.timeLeft < max_time / 2 && Projectile.ai[1] == 0)
		{
			SoundEngine.PlaySound(SoundID.DD2_GhastlyGlaiveImpactGhost, Projectile.Center);

			SoundEngine.PlaySound(CustomSounds.Swoosh1 with { Pitch = -.5f }, Projectile.position);
			SoundEngine.PlaySound(SoundID.Item20 with { Pitch = -0.5f });
			SoundEngine.PlaySound(SoundID.DD2_BetsyFireballShot, Projectile.Center);

			baseInstability = 0.7f;
			for (var i = 0; i < 30; i++)
				RedeParticleManager.CreateEmberBurstParticle(Projectile.Center + new Vector2(Main.rand.NextFloat(-60, 60), 0), new Vector2(0, Main.rand.NextFloat(-10, -2)), 1.2f, Color.White, demon_purple * 0.5f, Color.OrangeRed * 0.2f, 20);

			for (var i = 0; i < 10; i++)
				RedeParticleManager.CreateEmberBurstParticle(Projectile.Center, new Vector2(0, Main.rand.NextFloat(-6, -2)).RotatedByRandom(1.5f), 1.2f, Color.White, demon_purple * 0.5f, Color.OrangeRed * 0.2f, 40);

			Projectile.ai[1] += 0.01f;
			Projectile.netUpdate = true;
		}

		if (Projectile.ai[1] > 0)
		{
			baseInstability = MathHelper.Lerp(baseInstability, 0.2f, 0.1f);
			Projectile.ai[1] = MathF.Min(1f, Projectile.ai[1] + 0.02f + Projectile.ai[1] * 0.015f);

			if (Main.rand.NextBool())
			{
				var pos = Projectile.Center - new Vector2(Main.rand.NextFloat(-50, 50), Main.rand.NextFloat(60, 200));
				RedeParticleManager.CreateChargeParticle(new Vector2(pos.X, Projectile.Center.Y), pos + Main.rand.NextVector2Circular(32, 2), 1.8f, demon_purple, 15, Projectile);
			}

			RedeParticleManager.CreateEmberBurstParticle(Projectile.Center + new Vector2(Main.rand.NextFloat(-60, 60), 0), new Vector2(0, Main.rand.NextFloat(-10, -2)), 1f, Color.White, demon_purple * 0.5f, Color.OrangeRed * 0.2f, 20);
		}
		else
		{
			baseInstability = Main.rand.NextFloat(-Progress, Progress) * 0.5f;
			if (Projectile.timeLeft > max_time / 2 + 7)
				for (var i = 0; i < Main.rand.NextBool(4).ToInt() + Progress * 3; i++)
				{
					var pos = Projectile.Center - new Vector2(Main.rand.NextFloat(-70, 70) * MathF.Pow(1f - Progress, 4), Main.rand.NextFloat(60, 100 - Progress * 50) * MathHelper.SmoothStep(0.2f, 1.8f, 1f - Progress));
					RedeParticleManager.CreateChargeParticle(pos + Main.rand.NextVector2Circular(32, 2) * MathF.Pow(1f - Progress, 3), new Vector2(pos.X, Projectile.Bottom.Y), .5f + Progress * 5, demon_purple * MathHelper.Clamp(Progress * 2, 0, 1f), 15, Projectile, 20f);
				}
		}
	}

	public override bool ShouldUpdatePosition() => false;

	public override bool? CanDamage() => Projectile.ai[1] > 0;

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		var a = 0f;
		return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Bottom, Projectile.Bottom - new Vector2(0, beam_length), MathHelper.Clamp(16 + Projectile.ai[2], 16, float.MaxValue) / 8f, ref a);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		var glow = Request<Texture2D>("Redemption/Particles/RainbowParticle2").Value;
		var trail = Request<Texture2D>("Redemption/Textures/Trails/Trail_3").Value;
		var trail2 = Request<Texture2D>("Redemption/Textures/Trails/Trail_1").Value;

		var scale = new Vector2(Projectile.scale * (1f + Projectile.ai[2] / glow.Width) * Projectile.Opacity + baseInstability, Projectile.scale);
		Main.EntitySpriteDraw(glow, Projectile.Center - Main.screenPosition, null, demon_purple with { A = 0 } * 0.5f * Projectile.Opacity, Projectile.rotation, glow.Size() / 2f, scale * 1.4f, SpriteEffects.None);
		Main.EntitySpriteDraw(glow, Projectile.Center - Main.screenPosition, null, Color.OrangeRed with { A = 0 } * 0.5f * Projectile.Opacity, Projectile.rotation, glow.Size() / 2f, scale, SpriteEffects.None);
		Main.EntitySpriteDraw(glow, Projectile.Center - Main.screenPosition, null, Color.White with { A = 0 } * Projectile.Opacity, Projectile.rotation, glow.Size() / 2f, scale * 0.58f, SpriteEffects.None);

		var vertices = new List<VertexPositionColorTexture>();

		var startWidth = 127f + Projectile.ai[2];
		var endWidth = 72f + Projectile.ai[2];
		var start = Projectile.Bottom - new Vector2(0, 6);
		var end = Projectile.Bottom - new Vector2(0, 6) - new Vector2(0, beam_length / 2f + Projectile.ai[2]) * Projectile.ai[1];
		var texCoord = (float)Main.timeForVisualEffects * -0.07f;
		for (var i = 0f; i < 1f; i += 0.025f)
		{
			var pos = new Vector3(Vector2.Lerp(start, end, i) - Main.screenPosition, 0);
			var col = Color.OrangeRed * MathF.Pow(1f - i, 2) * MathHelper.Clamp(i * 45, 0, 2.5f);

			for (var j = -1; j < 2; j += 2)
				vertices.Add(new VertexPositionColorTexture(pos + new Vector3(MathHelper.Lerp(startWidth, endWidth, i) * Projectile.Opacity * -j, 0, 0), col with { A = 0 }, new Vector2(i + texCoord, MathHelper.Clamp(j, 0, 1))));
		}

		if (vertices.Count >= 3)
		{
			var ss = Main.spriteBatch.SaveState();
			Main.spriteBatch.End();
			Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointWrap, ss.DepthStencilState, RasterizerState.CullNone, null, ss.Matrix);

			Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
			Main.graphics.GraphicsDevice.Textures[0] = trail;
			Main.graphics.GraphicsDevice.DrawUserPrimitives(PrimitiveType.TriangleStrip, vertices.ToArray(), 0, vertices.Count - 2);

			for (var i = 0; i < vertices.Count; i++)
			{
				var v = vertices[i];
				v.Color = Color.Lerp(Color.White, demon_purple, MathHelper.Clamp((v.TextureCoordinate.X - texCoord) * 2, 0, 1)) with { A = 0 } * (1f - (v.TextureCoordinate.X - texCoord)) * MathHelper.Clamp((v.TextureCoordinate.X - texCoord) * 100, 0, 1) * Projectile.Opacity;
				vertices[i] = v;
			}

			Main.graphics.GraphicsDevice.Textures[0] = trail2;
			Main.graphics.GraphicsDevice.DrawUserPrimitives(PrimitiveType.TriangleStrip, vertices.ToArray(), 0, vertices.Count - 2);
			Main.graphics.GraphicsDevice.DrawUserPrimitives(PrimitiveType.TriangleStrip, vertices.ToArray(), 0, vertices.Count - 2);

			Main.spriteBatch.End();
			Main.spriteBatch.Begin(ss);
		}

		return false;
	}
}