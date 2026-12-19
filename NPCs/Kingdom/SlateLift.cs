using CollisionLib;
using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals;
using ReLogic.Content;
using ReLogic.Utilities;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Kingdom
{
    public class SlateLift : ModNPC
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Platform");
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public CollisionSurface[] colliders = null;
        public override void SetDefaults()
        {
            NPC.width = 144;
            NPC.height = 32;
            NPC.lifeMax = 1000;
            NPC.immortal = true;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.knockBackResist = 0;
            NPC.aiStyle = -1;
            NPC.ShowNameOnHover = false;
            NPC.dontCountMe = true;
        }
        public override bool CheckActive() => false;
        public override bool PreAI()
        {
            if (colliders == null || colliders.Length != 8)
            {
                colliders = new CollisionSurface[] {
                    new CollisionSurface(NPC.TopLeft, NPC.TopRight, new int[] { 1, 1, 1, 1 }, true),
                    new CollisionSurface(NPC.TopLeft, NPC.BottomLeft, new int[] { 1, 1, 1, 1 }, true),
                    new CollisionSurface(NPC.TopRight, NPC.BottomRight, new int[] { 1, 1, 1, 1 }, true),
                    new CollisionSurface(NPC.BottomLeft, NPC.BottomRight, new int[] { 1, 1, 1, 1 }, true),
                    new CollisionSurface(NPC.TopLeft - new Vector2(0, 224), NPC.TopRight - new Vector2(0, 224), new int[] { 1, 1, 1, 1 }, true),
                    new CollisionSurface(NPC.TopLeft - new Vector2(0, 224), NPC.TopLeft - new Vector2(0, 224 - 64), new int[] { 1, 1, 1, 1 }, true),
                    new CollisionSurface(NPC.TopRight - new Vector2(0, 224), NPC.TopRight - new Vector2(0, 224 - 64), new int[] { 1, 1, 1, 1 }, true),
                    new CollisionSurface(NPC.TopLeft - new Vector2(0, 224 - 64), NPC.TopRight - new Vector2(0, 224 - 64), new int[] { 1, 1, 1, 1 }, true) };
            }
            return true;
        }
        public float buttonY = 14;
        public float velY;
        public int buttonPressed;
        private SlotId loop;
        private float loopVolume;
        public override void AI()
        {
            if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 300 * 300)
            {
                Rectangle topHitbox = new((int)NPC.position.X + 16, (int)NPC.position.Y - 224, 112, 64);
                for (int i = 0; i < Main.maxPlayers; i++)
                {
                    Player player2 = Main.player[i];
                    if (!player2.active || player2.dead)
                        continue;

                    if (player2.Hitbox.Intersects(topHitbox))
                        player2.position.Y = topHitbox.Y + (player2.Center.Below(topHitbox.Center.ToVector2()) ? topHitbox.Height : -player2.height);
                    if (player2.Hitbox.Intersects(NPC.Hitbox))
                        player2.position.Y = NPC.position.Y + (player2.Below(NPC) ? NPC.height : -player2.height);
                }
            }
            Rectangle buttonRect = new((int)NPC.position.X + 56, (int)NPC.position.Y - 28, 32, 18);
            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player player = Main.player[i];
                if (!player.active || player.dead || buttonPressed != 0 || buttonY < 14)
                    continue;

                if (!player.Hitbox.Intersects(buttonRect))
                    continue;

                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.Switch1, NPC.position);
                if (NPC.position.Y < (NPC.ai[2] - ((NPC.ai[2] / 2) - (NPC.ai[3] / 2))) * 16)
                    buttonPressed = 1;
                else
                    buttonPressed = 2;
            }
            switch (buttonPressed)
            {
                case 0:
                    loopVolume = 0;
                    buttonY += 0.2f;
                    NPC.ai[0] = 0;
                    NPC.ai[1] = 0;
                    break;
                case 1:
                    buttonY -= 0.2f;
                    if (NPC.ai[0]++ == 50)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.ElevatorStart, NPC.position);
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity = 8 - (Main.LocalPlayer.Distance(NPC.Center) / 64);
                    }
                    if (NPC.ai[0] >= 50)
                    {
                        velY += 0.01f;
                        NPC.velocity.Y += velY / 10f;
                        if (NPC.ai[0] >= 160)
                        {
                            loopVolume = 1;
                        }
                        if (NPC.position.Y >= NPC.ai[2] * 16)
                        {
                            loopVolume = 0;
                            if (NPC.ai[1]++ == 0)
                            {
                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.Slam2, NPC.position);
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity = 5 - (Main.LocalPlayer.Distance(NPC.Center) / 64);
                            }
                            NPC.velocity *= 0;
                            velY = 0;
                            for (int i = 0; i < Main.maxPlayers; i++)
                            {
                                Player player = Main.player[i];
                                if (!player.active || player.dead)
                                    continue;

                                if (player.Hitbox.Intersects(buttonRect))
                                    continue;

                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.Switch1, NPC.position);
                                buttonPressed = 0;
                            }
                        }
                    }
                    break;
                case 2:
                    buttonY -= 0.2f;
                    if (NPC.ai[0]++ == 50)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.ElevatorStart, NPC.position);
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity = 8 - (Main.LocalPlayer.Distance(NPC.Center) / 64);
                    }
                    if (NPC.ai[0] >= 50)
                    {
                        velY += 0.01f;
                        NPC.velocity.Y -= velY / 10f;
                        if (NPC.ai[0] >= 160)
                        {
                            loopVolume = 1;
                        }
                        if (NPC.position.Y <= NPC.ai[3] * 16)
                        {
                            loopVolume = 0;
                            if (NPC.ai[1]++ == 0)
                            {
                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.Slam2, NPC.position);
                                Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity = 5 - (Main.LocalPlayer.Distance(NPC.Center) / 64);
                            }
                            NPC.velocity *= 0;
                            velY = 0;
                            for (int i = 0; i < Main.maxPlayers; i++)
                            {
                                Player player = Main.player[i];
                                if (!player.active || player.dead)
                                    continue;

                                if (player.Hitbox.Intersects(buttonRect))
                                    continue;

                                if (!Main.dedServ)
                                    SoundEngine.PlaySound(CustomSounds.Switch1, NPC.position);
                                buttonPressed = 0;
                            }
                        }
                    }
                    break;
            }
            CustomSounds.UpdateLoopingSound(ref loop, CustomSounds.LiftLoop, loopVolume, 0, NPC.position);

            buttonY = MathHelper.Clamp(buttonY, 11, 14);
            velY = MathHelper.Clamp(velY, -0.01f, 0.01f);
            if (Helpers.MiscHelper.OnScreen(NPC.Center - Main.screenPosition) && colliders != null && colliders.Length == 8)
            {
                colliders[0].Update();
                colliders[0].endPoints[0] = NPC.Center + (NPC.TopLeft - NPC.Center).RotatedBy(NPC.rotation);
                colliders[0].endPoints[1] = NPC.Center + (NPC.TopRight - NPC.Center).RotatedBy(NPC.rotation);

                colliders[1].Update();
                colliders[1].endPoints[0] = NPC.Center + (NPC.TopLeft - NPC.Center).RotatedBy(NPC.rotation);
                colliders[1].endPoints[1] = NPC.Center + (NPC.BottomLeft - NPC.Center).RotatedBy(NPC.rotation);

                colliders[2].Update();
                colliders[2].endPoints[0] = NPC.Center + (NPC.TopRight - NPC.Center).RotatedBy(NPC.rotation);
                colliders[2].endPoints[1] = NPC.Center + (NPC.BottomRight - NPC.Center).RotatedBy(NPC.rotation);

                colliders[3].Update();
                colliders[3].endPoints[0] = NPC.Center + (NPC.BottomLeft - NPC.Center).RotatedBy(NPC.rotation);
                colliders[3].endPoints[1] = NPC.Center + (NPC.BottomRight - NPC.Center).RotatedBy(NPC.rotation);

                colliders[4].Update();
                colliders[4].endPoints[0] = NPC.Center + (NPC.TopLeft - new Vector2(0, 224) - NPC.Center).RotatedBy(NPC.rotation);
                colliders[4].endPoints[1] = NPC.Center + (NPC.TopRight - new Vector2(0, 224) - NPC.Center).RotatedBy(NPC.rotation);

                colliders[5].Update();
                colliders[5].endPoints[0] = NPC.Center + (NPC.TopLeft - new Vector2(0, 224) - NPC.Center).RotatedBy(NPC.rotation);
                colliders[5].endPoints[1] = NPC.Center + (NPC.TopLeft - new Vector2(0, 224 - 64) - NPC.Center).RotatedBy(NPC.rotation);

                colliders[6].Update();
                colliders[6].endPoints[0] = NPC.Center + (NPC.TopRight - new Vector2(0, 224) - NPC.Center).RotatedBy(NPC.rotation);
                colliders[6].endPoints[1] = NPC.Center + (NPC.TopRight - new Vector2(0, 224 - 64) - NPC.Center).RotatedBy(NPC.rotation);

                colliders[7].Update();
                colliders[7].endPoints[0] = NPC.Center + (NPC.TopLeft - new Vector2(0, 224 - 64) - NPC.Center).RotatedBy(NPC.rotation);
                colliders[7].endPoints[1] = NPC.Center + (NPC.TopRight - new Vector2(0, 224 - 64) - NPC.Center).RotatedBy(NPC.rotation);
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

        Asset<Texture2D> top;
        Asset<Texture2D> button;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[NPC.type];
            top ??= Request<Texture2D>(Texture + "_Top");
            button ??= Request<Texture2D>(Texture + "_Button");
            Vector2 origin = texture.Size() / 2;
            Main.EntitySpriteDraw(button.Value, NPC.Center - new Vector2(-56, buttonY - 10) - new Vector2(0, NPC.velocity.Y * 2) - screenPos, null, NPC.GetAlpha(drawColor), NPC.rotation, origin, NPC.scale, SpriteEffects.None, 0);

            Rectangle rect = top.Frame();
            Vector2 drawPos = NPC.Center - new Vector2(0, 224 + NPC.velocity.Y * 2) - screenPos;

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
                    spriteBatch.Draw(top.Value, drawPos, slicedFrame, new Color(sliceColor.X, sliceColor.Y, sliceColor.Z), NPC.rotation, origin - sliceOffset, NPC.scale, 0, 0f);
                }
            }
            rect = texture.Frame();
            drawPos = NPC.Center - new Vector2(0, NPC.velocity.Y * 2) - screenPos;

            horizontalSlices = (int)MathF.Ceiling(rect.Width / 8f);
            verticalSlices = (int)MathF.Ceiling(rect.Height / 8f);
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