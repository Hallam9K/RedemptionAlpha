using CollisionLib;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using ReLogic.Utilities;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Soulless
{
    public class ShadestoneLift : ModNPC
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
            NPC.width = 96;
            NPC.height = 26;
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
            if (colliders == null || colliders.Length != 4)
            {
                colliders = new CollisionSurface[] {
                    new CollisionSurface(NPC.TopLeft, NPC.TopRight, new int[] { 1, 1, 1, 1 }, true),
                    new CollisionSurface(NPC.TopLeft, NPC.BottomLeft, new int[] { 1, 1, 1, 1 }, true),
                    new CollisionSurface(NPC.TopRight, NPC.BottomRight, new int[] { 1, 1, 1, 1 }, true),
                    new CollisionSurface(NPC.BottomLeft, NPC.BottomRight, new int[] { 1, 1, 1, 1 }, true) };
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
            if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 100 * 100)
            {
                foreach (Player player2 in Main.ActivePlayers)
                {
                    if (player2.dead || !player2.Hitbox.Intersects(NPC.Hitbox))
                        continue;

                    player2.position.Y = NPC.position.Y + (player2.Below(NPC) ? NPC.height : -player2.height);
                }
            }
            Rectangle buttonRect = new((int)NPC.position.X + 32, (int)NPC.position.Y - 14, 32, 18);
            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player player = Main.player[i];
                if (!player.active || player.dead || buttonPressed != 0 || buttonY < 14)
                    continue;

                if (!player.Hitbox.Intersects(buttonRect))
                    continue;

                if (player.Bottom.Y - player.velocity.Y - NPC.Top.Y > 0)
                    continue;

                if (NPC.ai[1] == 2 && NPC.position.Y > (NPC.ai[2] - ((NPC.ai[2] / 2) - (NPC.ai[3] / 2))) * 16)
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
                    if (NPC.ai[1] != 2)
                        buttonY += 0.2f;
                    NPC.ai[0] = 0;
                    NPC.localAI[1] = 0;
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
                        NPC.velocity.Y += velY / 10;
                        if (NPC.ai[0] >= 160)
                        {
                            loopVolume = 1;
                        }
                        if (NPC.position.Y >= NPC.ai[2] * 16)
                        {
                            loopVolume = 0;
                            if (NPC.localAI[1]++ == 0)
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
                        NPC.velocity.Y -= velY / 10;
                        if (NPC.ai[0] >= 160)
                        {
                            loopVolume = 1;
                        }
                        if (NPC.position.Y <= NPC.ai[3] * 16)
                        {
                            loopVolume = 0;
                            if (NPC.localAI[1]++ == 0)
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
                                if (NPC.ai[1] == 1)
                                    buttonPressed = 1;
                                else
                                    buttonPressed = 0;
                            }
                        }
                    }
                    break;
            }
            CustomSounds.UpdateLoopingSound(ref loop, CustomSounds.LiftLoop, loopVolume, 0, NPC.position);

            buttonY = MathHelper.Clamp(buttonY, 11, 14);
            velY = MathHelper.Clamp(velY, -0.03f, 0.03f);
            if (Helpers.MiscHelper.OnScreen(NPC.Center - Main.screenPosition) && colliders != null && colliders.Length == 4)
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
            Texture2D texture = TextureAssets.Npc[NPC.type].Value;
            Texture2D button = Request<Texture2D>(NPC.ModNPC.Texture + "_Button").Value;
            Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 2);
            Main.EntitySpriteDraw(button, NPC.Center - new Vector2(-32, buttonY - 10) - new Vector2(0, NPC.velocity.Y * 2) - screenPos, null, NPC.GetAlpha(drawColor), NPC.rotation, drawOrigin, NPC.scale, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(texture, NPC.Center - new Vector2(0, NPC.velocity.Y * 2) - screenPos, null, NPC.GetAlpha(drawColor), NPC.rotation, drawOrigin, NPC.scale, SpriteEffects.None, 0);
            return false;
        }
    }
    public class ShadestoneLift2 : ShadestoneLift
    {
        public override string Texture => "Redemption/NPCs/Soulless/ShadestoneLift";
        public override bool PreAI()
        {
            if (colliders == null || colliders.Length != 4)
            {
                colliders = new CollisionSurface[] {
                    new CollisionSurface(NPC.TopLeft, NPC.TopRight, new int[] { 1, 1, 1, 1 }, true),
                    new CollisionSurface(NPC.TopLeft, NPC.BottomLeft, new int[] { 1, 1, 1, 1 }, true),
                    new CollisionSurface(NPC.TopRight, NPC.BottomRight, new int[] { 1, 1, 1, 1 }, true),
                    new CollisionSurface(NPC.BottomLeft, NPC.BottomRight, new int[] { 1, 1, 1, 1 }, true) };
            }
            return true;
        }
        public override void AI()
        {
            if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 100 * 100)
            {
                for (int i = 0; i < Main.maxPlayers; i++)
                {
                    Player player2 = Main.player[i];
                    if (!player2.active || player2.dead || !player2.Hitbox.Intersects(NPC.Hitbox))
                        continue;

                    player2.position.Y = NPC.position.Y + (player2.Below(NPC) ? NPC.height : -player2.height);
                }
            }
            Rectangle buttonRect = new((int)NPC.position.X + 32, (int)NPC.position.Y - 14, 32, 18);
            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player player = Main.player[i];
                if (!player.active || player.dead || buttonPressed != 0 || buttonY < 14)
                    continue;

                if (!player.Hitbox.Intersects(buttonRect))
                    continue;

                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.Switch1, NPC.position);
                buttonPressed = 1;
            }
            switch (buttonPressed)
            {
                case 0:
                    buttonY += 0.2f;
                    NPC.ai[0] = 0;
                    NPC.localAI[1] = 0;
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
                        NPC.velocity.Y += velY / 10;
                        if (NPC.ai[0] == 160 && NPC.ai[0] < 260)
                        {
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.LiftLoop, NPC.position);
                        }
                        if (NPC.ai[0] == 260 && !Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.ElevatorBreak, NPC.position);
                        if (NPC.ai[0] == 480)
                        {
                            Rectangle fallRect = new((int)NPC.position.X, (int)NPC.position.Y - 40, NPC.width, NPC.height + 40);
                            for (int i = 0; i < Main.maxPlayers; i++)
                            {
                                Player player = Main.player[i];
                                if (!player.active || player.dead)
                                    continue;

                                if (!player.Hitbox.Intersects(fallRect))
                                    continue;

                                player.RedemptionScreen().cutscene = true;
                                player.AddBuff(BuffType<StunnedDebuff>(), 260);
                            }
                            if (Main.netMode != NetmodeID.Server)
                            {
                                for (int g = 0; g < 6; g++)
                                {
                                    int goreIndex = Gore.NewGore(NPC.GetSource_FromThis(), RedeHelper.RandAreaInEntity(NPC), default, Main.rand.Next(61, 64));
                                    Main.gore[goreIndex].velocity *= 0.1f;
                                }
                            }
                            NPC.velocity.Y += 7;
                            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity = 12 - (Main.LocalPlayer.Distance(NPC.Center) / 64);
                        }
                        if (NPC.ai[0] >= 480)
                        {
                            NPC.velocity.Y += 0.1f;
                            NPC.rotation += 0.004f;
                        }
                        if (NPC.position.Y >= NPC.ai[2] * 16)
                        {
                            Main.spawnTileY = 1024 + SoullessArea.Offset.Y;
                            Main.spawnTileX = 509 + SoullessArea.Offset.X;

                            for (int i = 0; i < Main.maxNPCs; i++)
                            {
                                NPC ded = Main.npc[i];
                                if (!ded.active || !NPCLists.Soulless.Contains(ded.type) || ded.type == NPCType<TwinfaceSoulless>())
                                    continue;
                                ded.active = false;
                            }
                            if (Main.netMode != NetmodeID.MultiplayerClient)
                            {
                                SoullessArea.soullessBools[2] = true;
                                if (Main.netMode == NetmodeID.Server)
                                    NetMessage.SendData(MessageID.WorldData);
                            }

                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.ElevatorImpact, NPC.position);

                            //if player avoided stunned cutscene, skip blackout
                            if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 600 * 600)
                            {
                                FadeEffect.ResetFade();
                                FadeEffect.StartFadeIn(0.002, selfDraw: true);
                            }

                            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity = 14 - (Main.LocalPlayer.Distance(NPC.Center) / 64);
                            if (Main.netMode != NetmodeID.Server)
                            {
                                for (int g = 0; g < 6; g++)
                                {
                                    int goreIndex = Gore.NewGore(NPC.GetSource_FromThis(), RedeHelper.RandAreaInEntity(NPC), default, Main.rand.Next(61, 64));
                                    Main.gore[goreIndex].velocity *= 2f;
                                }
                            }
                            NPC.active = false;
                        }
                    }
                    break;
            }
            buttonY = MathHelper.Clamp(buttonY, 11, 14);
            velY = MathHelper.Clamp(velY, -0.03f, 0.03f);
            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player player = Main.player[i];
                if (!player.active || player.dead || !player.InModBiome<SoullessBiome>())
                    continue;

                if (!player.HasBuff<StunnedDebuff>())
                    continue;

                player.RedemptionScreen().cutscene = true;
            }
            if (NPC.ai[0] < 480)
            {
                if (Helpers.MiscHelper.OnScreen(NPC.Center - Main.screenPosition) && colliders != null && colliders.Length == 4)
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
                }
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
    }
}