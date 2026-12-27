using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Globals.Projectiles;
using Redemption.NPCs.Bosses.Obliterator;
using Redemption.Projectiles;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.OmegaSlayer
{
    public class OS_Crosshair : ModRedeProjectile
    {
        public override string Texture => "Redemption/NPCs/Bosses/Obliterator/OO_Crosshair";
        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 22;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 600;
            DrawOffsetX = -18;
            DrawOriginOffsetY = -18;
        }

        public override void AI()
        {
            Projectile.rotation += 0.1f;
            Lighting.AddLight(Projectile.Center, 1 * Projectile.Opacity, 0.4f * Projectile.Opacity, 0.4f * Projectile.Opacity);

            NPC npc = Main.npc[(int)Projectile.ai[2]];
            if (!npc.active || npc.ModNPC is not OS)
            {
                Projectile.Kill();
                return;
            }
            Projectile.localAI[1]++;
            if (Projectile.localAI[1] == 60 && Projectile.OwnedLocally)
            {
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.MissileFire1, npc.position);

                Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, new Vector2(15 * npc.spriteDirection, -10), ProjectileType<OO_BarrageMissile>(), Projectile.damage, Projectile.knockBack, Projectile.owner, Projectile.whoAmI, ai2: npc.whoAmI);
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Vector2 origin = new(texture.Width / 2f, texture.Width / 2f);

            Main.EntitySpriteDraw(texture, position, null, Projectile.GetAlpha(Color.White) * 0.7f, -Projectile.rotation, origin, Projectile.scale + 0.4f, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(texture, position, null, Projectile.GetAlpha(Color.White), Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);

            return false;
        }
    }
}