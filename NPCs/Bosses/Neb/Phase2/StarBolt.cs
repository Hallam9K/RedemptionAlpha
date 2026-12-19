using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Items.Placeable.Furniture.Templar;
using Redemption.Projectiles;
using Redemption.Textures;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Neb.Phase2
{
    public class StarBolt : ModRedeProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Star Bolt");
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjCelestial[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.extraUpdates = 1;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.Redemption().friendlyHostile = true;
        }
        public override bool? CanCutTiles() => false;
        public override void AI()
        {
            NPC npc = Main.npc[(int)Projectile.ai[2]];

            Projectile.alpha -= 10;
            Projectile.rotation = (float)Math.Atan2(Projectile.velocity.Y, Projectile.velocity.X) + 1.57f;
            Projectile.velocity *= 1.01f;
            if (Projectile.localAI[0] == 0)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                    Projectile.NewProjectile(npc.GetSource_FromAI(), Projectile.Center, Projectile.velocity, ProjectileType<NebTeleLine2>(), Projectile.damage, Projectile.knockBack, Main.myPlayer, ai2: npc.whoAmI);
                Projectile.localAI[0] = 1;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Vector2 position = Projectile.Center - Main.screenPosition;
            Vector2 origin = texture.Size() / 2;
            Vector2 drawOrigin = new(texture.Width() / 2, Projectile.height / 2);
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                Color color = Projectile.GetAlpha(Main.DiscoColor) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture.Value, drawPos, null, color, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            }

            Main.EntitySpriteDraw(texture.Value, position, null, lightColor, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Asset<Texture2D> flare = CommonTextures.Star;
            Vector2 origin2 = flare.Size() / 2;
            Vector2 position2 = Projectile.Center - Main.screenPosition;
            Main.EntitySpriteDraw(flare.Value, position2, null, Main.DiscoColor, Projectile.rotation, origin2, 1f, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(flare.Value, position2, null, Main.DiscoColor * 0.4f, Projectile.rotation + MathHelper.PiOver4, origin2, 1f, SpriteEffects.None, 0);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}