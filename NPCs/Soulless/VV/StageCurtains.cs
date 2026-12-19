using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Particles;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Soulless.VV
{
    public class StageCurtains : ModNPC
    {
        public override void SetStaticDefaults()
        {
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.width = 768;
            NPC.height = 368;
            NPC.lifeMax = 1000;
            NPC.immortal = true;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.knockBackResist = 0;
            NPC.aiStyle = -1;
            NPC.ShowNameOnHover = false;
            NPC.hide = true;
            NPC.dontCountMe = true;
        }
        public override void DrawBehind(int index)
        {
            Main.instance.DrawCacheNPCsBehindNonSolidTiles.Add(index);
        }
        public override bool CheckActive() => false;
        public override void AI()
        {
            NPC.velocity *= 0;

            int VVID = NPC.FindFirstNPC(NPCType<VoidVentriloquist>());
            if (VVID >= 0)
            {
                NPC VV = Main.npc[VVID];
                if ((VV.ai[0] != (int)VoidVentriloquist.ActionState.Begin || VV.ai[2] != 0) && NPC.ai[1] < NPC.height)
                {
                    NPC.ai[1] += 1;
                    NPC.ai[0] = MathHelper.Lerp(0, NPC.height, EaseFunction.EaseCubicInOut.Ease(NPC.ai[1] / NPC.height));
                }
            }
            else
            {
                if (NPC.ai[1] > 0)
                {
                    NPC.ai[1] -= 1;
                    NPC.ai[0] = MathHelper.Lerp(0, NPC.height, EaseFunction.EaseCubicInOut.Ease(NPC.ai[1] / NPC.height));
                }
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[NPC.type];
            Vector2 origin = texture.Size() / 2;

            Rectangle rect = texture.Frame();
            rect.Y += (int)NPC.ai[0];
            rect.Height -= (int)NPC.ai[0];
            Vector2 drawPos = NPC.Center - screenPos;

            int horizontalSlices = (int)MathF.Ceiling(rect.Width / 8f);
            int verticalSlices = (int)MathF.Ceiling(rect.Height / 8f);
            for (int x = 0; x < horizontalSlices; x++)
            {
                for (int y = 0; y < verticalSlices; y++)
                {
                    Rectangle slicedFrame = new(x * 8, y * 8, 8, 8);
                    if ((x + 1) * 8 > rect.Width)
                        slicedFrame.Width = rect.Width % 8;
                    if ((y + 1) * 8 > rect.Height)
                        slicedFrame.Height = rect.Height % 8;

                    Vector2 sliceOffset = slicedFrame.Location.ToVector2();
                    Vector2 sliceTileCoords = (drawPos + screenPos + sliceOffset - origin);
                    Vector3 sliceColor = Lighting.GetSubLight(sliceTileCoords);

                    slicedFrame.Y += rect.Y;
                    spriteBatch.Draw(texture.Value, drawPos, slicedFrame, new Color(sliceColor.X, sliceColor.Y, sliceColor.Z), NPC.rotation, origin - sliceOffset, NPC.scale, 0, 0f);
                }
            }
            return false;
        }
    }
}