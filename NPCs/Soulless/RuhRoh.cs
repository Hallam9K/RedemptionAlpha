using CollisionLib;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using ReLogic.Utilities;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Soulless
{
    public class RuhRoh : ModNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 2;
            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public CollisionSurface[] colliders = null;
        public override void SetDefaults()
        {
            NPC.width = 90;
            NPC.height = 320;
            NPC.lifeMax = 1000;
            NPC.damage = 100;
            NPC.immortal = true;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.knockBackResist = 0;
            NPC.noTileCollide = true;
            NPC.aiStyle = -1;
            NPC.behindTiles = true;
            NPC.ShowNameOnHover = false;
        }
        public override bool CheckActive() => false;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => NPC.velocity.X < -2;
        public override bool PreAI()
        {
            if (colliders == null || colliders.Length != 3)
            {
                colliders = new CollisionSurface[] {
                    new CollisionSurface(NPC.TopLeft, NPC.BottomLeft, new int[] { 1, 1, 0, 1 }, true),
                    new CollisionSurface(NPC.TopRight, NPC.BottomRight, new int[] { 1, 1, 1, 0 }, true),
                    new CollisionSurface(NPC.BottomLeft, NPC.BottomRight, new int[] { 1, 1, 1, 1 }, true) };
            }
            return true;
        }
        private SlotId _slideSound = SlotId.Invalid;
        private bool Flare;
        private float FlareTimer;
        public override void AI()
        {
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Player player = Main.player[NPC.target];

            bool nearEnd = (NPC.ai[0] != 0 && NPC.spriteDirection == 1 && NPC.Center.X > (NPC.ai[2] * 16) - 200) || (NPC.ai[0] != 0 && NPC.spriteDirection == -1 && NPC.Center.X < (NPC.ai[2] * 16) + 200) || (NPC.ai[0] is 2 && NPC.spriteDirection == 1 && NPC.Center.X < (NPC.ai[3] * 16) + 200) || (NPC.ai[0] is 2 && NPC.spriteDirection == -1 && NPC.Center.X > (NPC.ai[3] * 16) - 200);
            if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 400 * 400)
            {
                for (int i = 0; i < Main.maxPlayers; i++)
                {
                    Player player2 = Main.player[i];
                    if (!player2.active || player2.dead || !player2.Hitbox.Intersects(NPC.Hitbox))
                        continue;

                    if (NPC.velocity.Length() > 2)
                        BaseAI.DamagePlayer(player2, NPC.damage, 3, NPC);

                    if (nearEnd)
                        continue;
                    if (player2.position.Y > NPC.Bottom.Y - 20)
                        player2.position.Y = NPC.position.Y + NPC.height;
                    else if (player2.Bottom.Y < NPC.position.Y + 20)
                        player2.position.Y = NPC.position.Y + -player2.height;
                    else
                        player2.oldPosition.X = NPC.position.X + ((player2.oldPosition + (player.Size / 2)).RightOf(NPC.Center) ? NPC.width : -20);
                }
            }

            if (NPC.velocity.Length() > 2)
                NPC.DamageAnyAttackers(9900, (int)NPC.velocity.Length() * 2);

            if (NPC.ai[1] == 0)
                NPC.spriteDirection = -1;
            else
                NPC.spriteDirection = 1;
            if (Flare)
            {
                FlareTimer++;
                if (FlareTimer > 60)
                {
                    Flare = false;
                    FlareTimer = 0;
                }
            }
            switch (NPC.ai[0])
            {
                case 0:
                    if (!player.dead && player.active && player.position.Y >= NPC.position.Y && player.Bottom.Y <= NPC.Bottom.Y && NPC.Sight(player, 1400, true, true, headOffset: -140))
                    {
                        if (player.DistanceSQ(NPC.Center) > 700 * 700)
                        {
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.Quake with { Pitch = -2f }, NPC.Center);

                            Flare = true;
                            NPC.ai[0] = 1;
                            NPC.netUpdate = true;
                        }
                    }
                    break;
                case 1:
                    NPC.velocity.X += 0.04f * NPC.spriteDirection;
                    NPC.velocity.X = MathHelper.Clamp(NPC.velocity.X, -10, 10);
                    Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity = MathHelper.Max(Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity, 10 - (Main.LocalPlayer.Distance(NPC.Center) / 64));
                    if (NPC.velocity.X >= 2 || NPC.velocity.X <= -2)
                    {
                        Dust.NewDust(new Vector2(NPC.position.X, NPC.Bottom.Y) - Vector2.One, NPC.width, 2, DustType<ShadestoneDust>(), -NPC.velocity.X, -2, Scale: Main.rand.NextFloat(1.4f, 3f));
                        Dust.NewDust(new Vector2(NPC.position.X, NPC.position.Y) - Vector2.One, NPC.width, 2, DustType<ShadestoneDust>(), -NPC.velocity.X, -2, Scale: Main.rand.NextFloat(1.4f, 3f));
                    }

                    if ((NPC.spriteDirection == 1 && NPC.Center.X > NPC.ai[2] * 16) || (NPC.spriteDirection == -1 && NPC.Center.X < NPC.ai[2] * 16))
                    {
                        Rectangle killZone = new((int)NPC.Center.X, (int)NPC.position.Y, NPC.width / 2, NPC.height);
                        if (NPC.spriteDirection == -1)
                            killZone.X -= NPC.width / 2;

                        foreach (Player player2 in Main.ActivePlayers)
                        {
                            if (player2.dead || !player2.Hitbox.Intersects(killZone))
                                continue;

                            player2.KillMe(PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.Redemption.StatusMessage.Death.Squish", player.name)), 1000, -NPC.spriteDirection);
                        }

                        NPC.velocity *= 0;
                        if (!Main.dedServ)
                        {
                            SoundEngine.PlaySound(CustomSounds.EarthBoom with { Pitch = -1f }, NPC.Center);
                            SoundEngine.PlaySound(CustomSounds.Quake with { Pitch = -2f }, NPC.Center);
                        }

                        Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 30;
                        NPC.ai[0] = 2;
                        NPC.netUpdate = true;
                    }
                    Slide();
                    break;
                case 2:
                    NPC.velocity.X -= 0.04f * NPC.spriteDirection;
                    NPC.velocity.X = MathHelper.Clamp(NPC.velocity.X, -20, 20);
                    if (NPC.velocity.X >= 2 || NPC.velocity.X <= -2)
                    {
                        Dust.NewDust(new Vector2(NPC.position.X, NPC.Bottom.Y) - Vector2.One, NPC.width, 2, DustType<ShadestoneDust>(), -NPC.velocity.X / 2, -2, Scale: Main.rand.NextFloat(5f, 10f));
                        Dust.NewDust(new Vector2(NPC.position.X, NPC.position.Y) - Vector2.One, NPC.width, 2, DustType<ShadestoneDust>(), -NPC.velocity.X / 2, 2, Scale: Main.rand.NextFloat(5f, 10f));
                    }

                    if ((NPC.spriteDirection == 1 && NPC.Center.X < NPC.ai[3] * 16) || (NPC.spriteDirection == -1 && NPC.Center.X > NPC.ai[3] * 16))
                    {
                        Rectangle killZone = new((int)NPC.position.X - 100, (int)NPC.position.Y, (NPC.width / 2) + 100, NPC.height);
                        if (NPC.spriteDirection == -1)
                            killZone.X += 62;

                        foreach (Player player2 in Main.ActivePlayers)
                        {
                            if (player2.dead || !player2.Hitbox.Intersects(killZone))
                                continue;

                            player2.KillMe(PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.Redemption.StatusMessage.Death.Squish", player.name)), 1000, -NPC.spriteDirection);
                        }

                        NPC.velocity *= 0;
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.EarthBoom with { Pitch = -1f }, NPC.Center);
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeOrigin = NPC.Center;
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 30;
                        NPC.ai[0] = 0;
                        NPC.netUpdate = true;
                    }
                    Slide();
                    break;
            }

            if (Helpers.MiscHelper.OnScreen(NPC.Center - Main.screenPosition) && colliders != null && colliders.Length == 3 && !nearEnd)
            {
                colliders[0].Update();
                colliders[0].endPoints[0] = NPC.Center + (NPC.TopLeft - NPC.Center).RotatedBy(NPC.rotation);
                colliders[0].endPoints[1] = NPC.Center + (NPC.BottomLeft - NPC.Center).RotatedBy(NPC.rotation);
                colliders[1].Update();
                colliders[1].endPoints[0] = NPC.Center + (NPC.TopRight - NPC.Center).RotatedBy(NPC.rotation);
                colliders[1].endPoints[1] = NPC.Center + (NPC.BottomRight - NPC.Center).RotatedBy(NPC.rotation);
                colliders[2].Update();
                colliders[2].endPoints[0] = NPC.Center + (NPC.BottomLeft - NPC.Center).RotatedBy(NPC.rotation);
                colliders[2].endPoints[1] = NPC.Center + (NPC.BottomRight - NPC.Center).RotatedBy(NPC.rotation);
            }
        }
        void Slide()
        {
            if (!Main.dedServ && !SoundEngine.TryGetActiveSound(_slideSound, out _))
            {
                NPCAudioTracker tracker = new(NPC);
                _slideSound = SoundEngine.PlaySound(CustomSounds.Slide with { Pitch = -1f }, NPC.Center, soundInstance =>
                {
                    soundInstance.Position = NPC.Center;
                    soundInstance.Volume = MathHelper.Clamp(Math.Abs(NPC.velocity.X) / 4f, 0f, 1f);
                    return tracker.IsActiveAndInGame() && NPC.velocity.X != 0 && NPC.velocity.Y == 0f;
                });
            }
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D tex = TextureAssets.Npc[Type].Value;
            Rectangle rect = tex.Frame(1, 2, 0, NPC.spriteDirection == 1 ? 1 : 0);
            Vector2 drawPos = NPC.Center - screenPos;
            Vector2 origin = rect.Size() / 2;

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
                    spriteBatch.Draw(tex, drawPos, slicedFrame, new Color(sliceColor.X, sliceColor.Y, sliceColor.Z), 0f, origin - sliceOffset, 1f, 0, 0f);
                }
            }
            return false;
        }
        public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            spriteBatch.End();
            spriteBatch.BeginAdditive();

            Texture2D flare = Request<Texture2D>("Redemption/Textures/WhiteFlare").Value;
            Rectangle rect = new(0, 0, flare.Width, flare.Height);
            Vector2 origin = new(flare.Width / 2, flare.Height / 2);
            Vector2 position = NPC.Center - screenPos + new Vector2(8 * NPC.spriteDirection, -10 + NPC.gfxOffY);
            Color colour = Color.Lerp(Color.White, Color.White, 1f / FlareTimer * 10f) * (1f / FlareTimer * 10f);
            if (Flare)
            {
                spriteBatch.Draw(flare, position, new Rectangle?(rect), colour, 0, origin, 1.3f, SpriteEffects.None, 0);
                spriteBatch.Draw(flare, position, new Rectangle?(rect), colour * 0.4f, 0, origin, 1.3f, SpriteEffects.None, 0);
            }
            spriteBatch.End();
            spriteBatch.BeginDefault();
        }
        public override void PostAI()
        {
            if (colliders != null)
            {
                foreach (CollisionSurface collider in colliders)
                    collider.PostUpdate();
            }
        }
    }
}
