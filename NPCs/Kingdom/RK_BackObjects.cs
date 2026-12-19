using Microsoft.Xna.Framework.Graphics;
using Redemption.Biomes;
using Redemption.Globals;
using ReLogic.Content;
using System;
using System.Runtime.InteropServices;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Kingdom
{
    public class RK_BackObjects : ModNPC
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
            NPCID.Sets.MustAlwaysDraw[Type] = true;
        }
        public override void SetDefaults()
        {
            NPC.width = 16;
            NPC.height = 16;
            NPC.lifeMax = 1000;
            NPC.immortal = true;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.knockBackResist = 0;
            NPC.aiStyle = -1;
            NPC.npcSlots = 0;
            NPC.ShowNameOnHover = false;
            NPC.hide = true;
            NPC.dontCountMe = true;
        }
        public override void DrawBehind(int index)
        {
            Main.instance.DrawCacheNPCsMoonMoon.Add(index);
        }
        public override bool CheckActive() => false;
        public override void AI()
        {
            NPC.velocity *= 0;
        }

        Asset<Texture2D> treeTex;
        Asset<Texture2D> treeTex2;
        Asset<Texture2D> bridgeTex;
        Asset<Texture2D> SkyTex;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            treeTex ??= Request<Texture2D>("Redemption/Backgrounds/RuinedKingdom_TreePH");
            treeTex2 ??= Request<Texture2D>("Redemption/Backgrounds/RuinedKingdom_TreePHMid");
            bridgeTex ??= Request<Texture2D>("Redemption/Backgrounds/RuinedKingdom_Bridge");
            SkyTex ??= Request<Texture2D>("Redemption/Backgrounds/Skies/SkyTex2");

            int length = 3;
            Color backColor = Main.ColorOfSurfaceBackgroundsBase;
            float bgScale = 2f;

            if (Main.LocalPlayer.InModBiome<RuinedKingdomBiome>() && KingdomArea.PlayerInMines(Main.LocalPlayer))
            {
                Rectangle area = new(((1260 + SoullessArea.Offset.X) * 16) - (int)Main.screenPosition.X, ((584 + SoullessArea.Offset.Y) * 16) - (int)Main.screenPosition.Y, 102 * 16, 136 * 16);

                spriteBatch.Draw(SkyTex.Value, area, Color.OrangeRed * .3f);

                area.Y = ((632 + SoullessArea.Offset.Y) * 16) - (int)Main.screenPosition.Y;
                area.Height = 90 * 16;

                spriteBatch.Draw(SkyTex.Value, area, Color.OrangeRed * .6f);

                area.Y = ((660 + SoullessArea.Offset.Y) * 16) - (int)Main.screenPosition.Y;
                area.Height = 60 * 16;

                spriteBatch.Draw(SkyTex.Value, area, Color.Red);

                float x = (1360 + SoullessArea.Offset.X) * 16;
                float y = (683 + SoullessArea.Offset.Y) * 16;
                spriteBatch.Draw(bridgeTex.Value, new Vector2(x, y) - Main.screenPosition, null, Color.Black, 0f, bridgeTex.Size() / 2, 2f, SpriteEffects.None, 0f);

            }
            if (Main.screenPosition.Y < Main.worldSurface * 16.0 + 16.0)
            {
                float x = (768.5f + SoullessArea.Offset.X) * 16;
                float y = (449.5f + SoullessArea.Offset.Y) * 16;
                spriteBatch.Draw(bridgeTex.Value, new Vector2(x, y) - Main.screenPosition, null, backColor, 0f, bridgeTex.Size() / 2, 2f, SpriteEffects.None, 0f);

                x = (1267f + SoullessArea.Offset.X) * 16;
                y = (279f + SoullessArea.Offset.Y) * 16;
                spriteBatch.Draw(bridgeTex.Value, new Vector2(x, y) - Main.screenPosition, null, backColor, 0f, bridgeTex.Size() / 2, bgScale, SpriteEffects.None, 0f);

                bgScale = 2.4f;
                float bgParallax = 0.3f + 0.2f - (0.1f * length);
                int bgW = (int)(treeTex2.Width() * bgScale);
                int bgH = (int)(treeTex2.Height() * bgScale);
                int bgStart = (int)(-Math.IEEERemainder(Main.screenPosition.X * bgParallax, bgW) - (bgW / 2));
                float bgParallaxY = 0.11f + 0.2f - (0.1f * length);
                int bgStartY = (int)(-Math.IEEERemainder((Main.screenPosition.Y * bgParallaxY) - 800, bgH) - (bgH / 2));
                int bgLoops = 2;
                for (int n = 0; n < bgLoops; n++)
                {
                    spriteBatch.Draw(treeTex2.Value, new Vector2(-bgStart + bgW * n, bgStartY + bgH) + (new Vector2(200 + SoullessArea.Offset.X, 460 + SoullessArea.Offset.Y) * 16) - Main.screenPosition, null, backColor, 0f, treeTex2.Size() / 2, bgScale, SpriteEffects.None, 0f);
                }

                bgScale = 2.2f;
                bgParallax = 0.3f + 0.2f - (0.1f * length);
                bgW = (int)(treeTex2.Width() * bgScale);
                bgH = (int)(treeTex2.Height() * bgScale);
                bgStart = (int)(-Math.IEEERemainder(Main.screenPosition.X * bgParallax, bgW) - (bgW / 2));
                bgParallaxY = 0.11f + 0.2f - (0.1f * length);
                bgStartY = (int)(-Math.IEEERemainder((Main.screenPosition.Y * bgParallaxY) - 800, bgH) - (bgH / 2));
                bgLoops = Main.screenWidth / bgW + 2;
                for (int n = 0; n < 3 - 1; n++)
                {
                    spriteBatch.Draw(treeTex2.Value, new Vector2(-bgStart + bgW * n, bgStartY + bgH) + (new Vector2(520 + SoullessArea.Offset.X, 220 + SoullessArea.Offset.Y) * 16) - Main.screenPosition, null, backColor, 0f, treeTex2.Size() / 2, bgScale, SpriteEffects.None, 0f);
                }
                bgParallax = 0.25f + 0.2f - (0.1f * length);
                bgParallaxY = 0.1f + 0.2f - (0.1f * length);
                bgW = (int)(treeTex.Width() * bgScale);
                bgH = (int)(treeTex.Height() * bgScale);
                bgStart = (int)(-Math.IEEERemainder(Main.screenPosition.X * bgParallax, bgW) - (bgW / 2));
                bgStartY = (int)(-Math.IEEERemainder((Main.screenPosition.Y * bgParallaxY) - 800, bgH) - (bgH / 2));
                spriteBatch.Draw(treeTex.Value, new Vector2(-bgStart + bgW, bgStartY + bgH) + (new Vector2(560 + SoullessArea.Offset.X, 114 + SoullessArea.Offset.Y) * 16) - Main.screenPosition, null, backColor, 0f, treeTex.Size() / 2, 2, SpriteEffects.None, 0f);
            }
            return false;
        }
    }
}