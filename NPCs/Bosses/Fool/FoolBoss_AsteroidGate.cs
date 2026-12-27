using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Effects;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.Projectiles;
using Redemption.Textures;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.Fool
{
    public class FoolBoss_AsteroidGate : ModRedeProjectile
    {
        public override string Texture => "Redemption/Textures/DarkSoulTex";
        public override void SetStaticDefaults()
        {
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjEarth[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 122;
            Projectile.height = 122;
            Projectile.penetrate = -1;
            Projectile.hostile = true;
            Projectile.friendly = true;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 680;
            Projectile.alpha = 255;
            Projectile.scale = .01f;
            Projectile.Redemption().friendlyHostile = true;
        }
        private float flareScale;
        private float flareOpacity;
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, .5f, 1, .5f);
            NPC npc = Main.npc[(int)Projectile.ai[2]];
            if (!npc.active || npc.ModNPC == null || npc.ModNPC is not FoolBoss || npc.ai[0] == (int)FoolBoss.ActionState.Defeat)
                Projectile.ai[1] = 2;

            switch (Projectile.ai[1])
            {
                case 0:
                    if (Projectile.scale < 1)
                        Projectile.scale += 0.04f;
                    Projectile.alpha -= 6;
                    if (Projectile.alpha <= 0)
                    {
                        Projectile.ai[1] = 1;
                        Projectile.scale = 1;
                        Projectile.alpha = 0;
                    }
                    break;
                case 1:
                    if (npc.ai[0] is not 8 and not 16)
                    {
                        if (Projectile.timeLeft < 500 && Projectile.timeLeft % 7 == 0 && !Main.rand.NextBool(3) && Projectile.OwnedLocally)
                        {
                            SoundEngine.PlaySound(SoundID.Item88, Projectile.position);
                            Projectile.NewProjectile(Terraria.Entity.InheritSource(npc), Projectile.Center, new Vector2(Main.rand.NextFloat(-6, 7), Main.rand.NextFloat(8, 14)), ProjectileType<FoolBoss_EmeraldAsteroid>(), Projectile.damage, Projectile.knockBack, Main.myPlayer, ai2: npc.whoAmI);
                        }
                    }
                    if (Projectile.timeLeft <= 80)
                        Projectile.ai[1] = 2;
                    break;
                case 2:
                    if (Projectile.scale > 0)
                        Projectile.scale -= 0.02f;
                    Projectile.alpha += 5;
                    if (Projectile.alpha >= 255 || Projectile.scale <= 0.01f)
                        Projectile.active = false;
                    break;
            }
            Projectile.rotation += .04f;

            flareScale += Main.rand.NextFloat(-.02f, .02f);
            flareScale = MathHelper.Clamp(flareScale, .9f, 1.1f);
            flareOpacity += Main.rand.NextFloat(-.1f, .1f);
            flareOpacity = MathHelper.Clamp(flareOpacity, 0.6f, 0.8f);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault(true);
            DrawPortal(texture.Value, Projectile.Center, Projectile.GetAlpha(Color.LightGreen with { A = 0 }) * 0.6f, Projectile.rotation, Projectile.scale);
            DrawPortal(texture.Value, Projectile.Center, Projectile.GetAlpha(Color.LightGreen with { A = 0 }) * 0.4f, -Projectile.rotation, Projectile.scale * 1.4f);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            //Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.LightGreen with { A = 0 }) * 0.6f, Projectile.rotation, texture.Size() / 2, Projectile.scale, 0, 0);
            //Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.LightGreen with { A = 0 }) * 0.4f, -Projectile.rotation, texture.Size() / 2, Projectile.scale * 1.4f, 0, 0);

            Asset<Texture2D> flare = CommonTextures.BigFlare;
            Vector2 origin = flare.Size() / 2;

            Main.EntitySpriteDraw(flare.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.LightGreen with { A = 0 }) * flareOpacity, 0, origin, (Projectile.scale + flareScale) * 0.7f, 0, 0);
            Main.EntitySpriteDraw(flare.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.LightGreen with { A = 0 }) * flareOpacity * 0.75f, 0, origin, Projectile.scale + flareScale, 0, 0);
            Main.EntitySpriteDraw(flare.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.LightGreen with { A = 0 }) * flareOpacity * 0.5f, 0, origin, (Projectile.scale + flareScale) * 1.2f, 0, 0);
            return false;
        }
        private void DrawPortal(Texture2D tex, Vector2 pos, Color col, float rotation, float scale)
        {
            Effect effect = Request<Effect>("Redemption/Effects/Portal").Value;
            effect.Parameters["uTexture"]?.SetValue(tex);
            effect.Parameters["uRotation"]?.SetValue(rotation);
            effect.Parameters["uColor"]?.SetValue(col.ToVector4());

            TetragonPrimitive tetra = new()
            {
                Position = pos - Main.screenPosition,
                Rotation = 1.57f,
                Width = 50 * scale,
                Height = 200 * scale,
                Color = Color.White,
            };
            PrimitiveRenderer.DrawPrimitiveShape(tetra, effect);
        }

    }
}