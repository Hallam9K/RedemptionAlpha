using CollisionLib;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Soulless.VV
{
    public class VV_Platform : ModNPC
    {
        public override void SetStaticDefaults()
        {
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public CollisionSurface[] colliders = null;
        public override void SetDefaults()
        {
            NPC.width = 512;
            NPC.height = 16;
            NPC.lifeMax = 1;
            NPC.immortal = true;
            NPC.dontTakeDamage = true;
            NPC.noTileCollide = true;
            NPC.noGravity = true;
            NPC.knockBackResist = 0;
            NPC.aiStyle = -1;
            NPC.behindTiles = true;
            NPC.ShowNameOnHover = false;
        }
        public override bool CheckActive() => true;
        public override bool PreAI()
        {
            if (colliders == null || colliders.Length != 4)
            {
                colliders = new CollisionSurface[] {
                    new CollisionSurface(NPC.TopLeft, NPC.TopRight, new int[] { 1, 0, 0, 0 }, true),
                    new CollisionSurface(NPC.TopLeft, NPC.BottomLeft, new int[] { 0, 0, 0, 1 }, true),
                    new CollisionSurface(NPC.TopRight, NPC.BottomRight, new int[] { 0, 0, 1, 0 }, true),
                    new CollisionSurface(NPC.BottomLeft, NPC.BottomRight, new int[] { 0, 1, 0, 0 }, true) };
            }
            return true;
        }
        public override void AI()
        {
            NPC host = Main.npc[(int)NPC.ai[3]];
            if (!host.active || host.type != NPCType<VoidVentriloquist>())
            {
                NPC.alpha += 20;
                if (NPC.alpha >= 255)
                    NPC.active = false;
                return;
            }

            switch (NPC.ai[0])
            {
                default:
                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity = Math.Max(Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity, 2);
                    Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                    NPC.position.Y -= 1;
                    if (NPC.Center.Y <= VoidVentriloquist.TheatreZone.Center.Y + 41)
                    {
                        NPC.ai[0] = 1;
                    }
                    break;
                case 1:
                    if (host.ai[2] == 5)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Quake with { Pitch = -.5f }, NPC.Center);

                        NPC.ai[0] = 2;
                        NPC.netUpdate = true;
                    }
                    break;
                case 2:
                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity = Math.Max(Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity, 2);
                    Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;

                    NPC.position.Y += 2;
                    if (NPC.Center.Y >= VoidVentriloquist.TheatreZone.Center.Y + 350)
                    {
                        NPC.active = false;
                    }
                    break;
            }

            if (NPC.ai[0] >= 2 && NPC.Center.Y >= VoidVentriloquist.TheatreZone.Center.Y + 160)
                return;
            if (Helpers.MiscHelper.OnScreen(NPC.Center - Main.screenPosition) && colliders != null && colliders.Length == 4)
            {
                colliders[0].Update();
                colliders[0].endPoints[0] = NPC.Center + (NPC.TopLeft - NPC.Center);
                colliders[0].endPoints[1] = NPC.Center + (NPC.TopRight - NPC.Center);

                colliders[1].Update();
                colliders[1].endPoints[0] = NPC.Center + (NPC.TopLeft - NPC.Center);
                colliders[1].endPoints[1] = NPC.Center + (NPC.BottomLeft - NPC.Center);

                colliders[2].Update();
                colliders[2].endPoints[0] = NPC.Center + (NPC.TopRight - NPC.Center);
                colliders[2].endPoints[1] = NPC.Center + (NPC.BottomRight - NPC.Center);

                colliders[3].Update();
                colliders[3].endPoints[0] = NPC.Center + (NPC.BottomLeft - NPC.Center);
                colliders[3].endPoints[1] = NPC.Center + (NPC.BottomRight - NPC.Center);
            }
        }
        public override void PostAI()
        {
            if (colliders != null)
            {
                foreach (CollisionSurface collider in colliders)
                    collider.PostUpdate();
            }
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            Rectangle rect = tex.Frame();
            Vector2 drawPos = NPC.Center - screenPos;
            Vector2 origin = rect.Size() / 2 - new Vector2(0, 32);

            int horizontalSlices = (int)MathF.Ceiling(rect.Width / 16f);
            int verticalSlices = (int)MathF.Ceiling(rect.Height / 16f);
            for (int x = 0; x < horizontalSlices; x++)
            {
                for (int y = 0; y < verticalSlices; y++)
                {
                    Rectangle slicedFrame = new(x * 16, y * 16, 16, 16);
                    if ((x + 1) * 16 > rect.Width)
                        slicedFrame.Width = rect.Width % 16;
                    if ((y + 1) * 16 > rect.Height)
                        slicedFrame.Height = rect.Height % 16;

                    Vector2 sliceOffset = slicedFrame.Location.ToVector2();
                    Point sliceTileCoords = (drawPos + screenPos + sliceOffset - origin).ToTileCoordinates();
                    Color sliceColor = Lighting.GetColor(sliceTileCoords);

                    slicedFrame.Y += rect.Y;
                    spriteBatch.Draw(tex, drawPos, slicedFrame, sliceColor, 0f, origin - sliceOffset, 1f, 0, 0f);
                }
            }
            return false;
        }
    }
}