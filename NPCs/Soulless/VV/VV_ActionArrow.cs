using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.Globals;
using Redemption.Projectiles;
using Redemption.Textures;
using Redemption.UI;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.NPCs.Soulless.VV
{
    public class VV_ActionArrow : ModRedeProjectile
    {
        public override string Texture => "Redemption/Textures/TinyArrow";
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.hide = true;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCs.Add(index);
        }
        public override void AI()
        {
            NPC puppetHand = Main.npc[(int)Projectile.ai[2]];
            if (!puppetHand.active || puppetHand.type != NPCType<VoidVentriloquist_Hand>())
            {
                Projectile.Kill();
                return;
            }
            if (puppetHand.ai[0] != 5 && puppetHand.ai[0] != 6)
            {
                Projectile.alpha += 5;
                if (Projectile.alpha >= 255)
                    Projectile.Kill();
                return;
            }

            Player player = Main.player[puppetHand.target];
            if (player == null || !player.active || player.dead)
                return;

            Projectile.timeLeft = 600;

            Vector2 puppetPos = puppetHand.Center + new Vector2(0, 90);
            switch (Projectile.localAI[0])
            {
                case 0:
                    Projectile.rotation = (puppetPos - Projectile.Center).ToRotation();
                    if (puppetHand.ai[0] == 6)
                    {
                        Projectile.localAI[0] = 1;
                        Projectile.netUpdate = true;
                    }
                    break;
                case 1:
                    break;
                case 2:
                    break;
            }
        }
        public override Color? GetAlpha(Color lightColor)
        {
            Color color = Color.White;
            if (Projectile.localAI[0] is 2)
                color = Color.LightSeaGreen;
            if (Projectile.localAI[1] is 1)
                color = Color.DarkSeaGreen * .4f;

            NPC puppetHand = Main.npc[(int)Projectile.ai[2]];
            if (puppetHand.ai[0] == 8)
                color = Color.DarkRed;

            float faded = 1;
            if (puppetHand.ai[0] is 5)
                faded = .4f;
            return color * Projectile.Opacity * faded;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> tex = TextureAssets.Projectile[Type];
            float fade = BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, 0.05f, 0.1f, 0.05f);
            if (Projectile.ai[0] is 0)
            {
                if (Projectile.localAI[0] != 2)
                {
                    Main.EntitySpriteDraw(TextureAssets.Extra[ExtrasID.KeybrandRing].Value, Projectile.Center - Main.screenPosition, null, Color.LightSteelBlue.WithAlpha(0) * fade, Projectile.rotation, TextureAssets.Extra[ExtrasID.KeybrandRing].Size() / 2, Projectile.scale * 1f, 0);

                    for (int i = 0; i < 4; i++)
                        Main.EntitySpriteDraw(tex.Value, Projectile.Center + RedeHelper.PolarVector(20 + ((float)Math.Sin(Main.GlobalTimeWrappedHourly * 10f) * 5f), Main.GlobalTimeWrappedHourly + (i * MathHelper.ToRadians(90f))) - Main.screenPosition, null, Color.LightSteelBlue, Main.GlobalTimeWrappedHourly + (i * MathHelper.ToRadians(90f)) + MathHelper.Pi, tex.Size() / 2, Projectile.scale, 0);
                }

                tex = CommonTextures.TinyDiamond;
            }
            if (Projectile.localAI[0] is 2 && Projectile.localAI[1] != 1)
            {
                Main.EntitySpriteDraw(TextureAssets.Extra[ExtrasID.KeybrandRing].Value, Projectile.Center - Main.screenPosition, null, Color.LightSteelBlue.WithAlpha(0) * fade, Projectile.rotation, TextureAssets.Extra[ExtrasID.KeybrandRing].Size() / 2, Projectile.scale * 1f, 0);
            }

            Main.EntitySpriteDraw(tex.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, tex.Size() / 2, Projectile.scale, 0);
            return false;
        }
    }
}