using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Effects;
using Redemption.Globals;
using Redemption.Globals.UI;
using Redemption.Items.Usable;
using Redemption.Textures;
using Redemption.UI;
using Redemption.WorldGeneration;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.GameContent;
using Terraria.GameContent.Events;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Friendly
{
    public class Chalice_Intro : ModNPC
    {
        public ref float AITimer => ref NPC.ai[1];
        public ref float TimerRand => ref NPC.ai[2];
        public override string Texture => "Redemption/Items/Usable/AlignmentTeller2";
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Chalice of Alignment");
            Main.npcFrameCount[Type] = 6;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.width = 48;
            NPC.height = 48;
            NPC.damage = 0;
            NPC.lifeMax = 250;
            NPC.knockBackResist = 0;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.dontTakeDamage = true;
            NPC.alpha = 255;
        }
        public override bool CheckActive() => false;
        public Vector2[] extraPos = new Vector2[4];
        public float extraAlpha;
        public float extraAlpha2;
        public float rotSpeed;

        private bool spawned = false;
        private bool skipIntro = false;
        private List<Player> askedPlayers;

        public override void AI()
        {
            if (!spawned)
            {
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.Choir with { Pitch = -.9f }, NPC.position);

                if (Main.netMode != NetmodeID.MultiplayerClient)
                    askedPlayers = Main.player.Where(p => p.active && !p.dead).ToList();

                Main.LocalPlayer.Redemption().yesChoice = false;
                Main.LocalPlayer.Redemption().noChoice = false;
                ChaliceAlignmentUI.DisplayDialogue(Language.GetTextValue("Mods.Redemption.Dialogue.Chalice.Dialogue1"), 260, 30, 0, Color.DarkGoldenrod);
                NPC.velocity.Y = -5;
                spawned = true;
            }

            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Lighting.AddLight(NPC.Center, Color.Lime.ToVector3() * 0.6f * Main.essScale);

            if (NPC.alpha > 0)
                NPC.alpha -= 2;
            switch (TimerRand)
            {
                case 0:
                    NPC.velocity.Y *= 0.97f;
                    if (AITimer++ >= 320)
                    {
                        ChaliceAlignmentUI.DisplayDialogue(Language.GetTextValue("Mods.Redemption.Dialogue.Chalice.Dialogue2"), 800, 30, 0, Color.DarkGoldenrod);
                        YesNoUI.DisplayYesNoButtons(Main.LocalPlayer, Language.GetTextValue("Mods.Redemption.GenericTerms.Choice.Yes"), Language.GetTextValue("Mods.Redemption.GenericTerms.Choice.No"), new Vector2(0, 28), new Vector2(0, 28), .6f, .6f);
                        AITimer = 0;
                        TimerRand = 1;
                    }
                    break;
                case 1:
                    if (Main.netMode != NetmodeID.Server)
                    {
                        if (Main.LocalPlayer.Redemption().noChoice)
                        {
                            if (!skipIntro)
                            {
                                ChaliceAlignmentUI.DisplayDialogue(Language.GetTextValue("Mods.Redemption.Dialogue.Chalice.Dialogue3"), 60, 30, 0, Color.DarkGoldenrod);
                                skipIntro = true;
                            }
                        }
                    }
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        if (askedPlayers.All(p => p.Redemption().noChoice || p.Redemption().yesChoice))
                        {
                            if (askedPlayers.Any(p => p.Redemption().yesChoice))
                            {
                                rotSpeed = 0.005f;
                                AITimer = 0;
                                TimerRand = 2;
                                NPC.netUpdate = true;
                            }
                            else
                            {
                                AITimer = 0;
                                TimerRand = 3;
                                NPC.netUpdate = true;
                            }
                        }
                    }
                    break;
                case 2:
                    if (extraAlpha < 1)
                        extraAlpha += 0.02f;
                    if (AITimer <= 80)
                        rotSpeed += 0.1f;
                    else if (AITimer > 120)
                        rotSpeed -= 0.01f;
                    NPC.localAI[0] += rotSpeed;
                    rotSpeed = MathHelper.Clamp(rotSpeed, 0.5f, 2f);

                    if (NPC.localAI[1] < 50)
                        NPC.localAI[1] += 1;
                    for (int i = 0; i < 3; i++)
                    {
                        extraPos[i] = NPC.Center + Vector2.One.RotatedBy(MathHelper.ToRadians((360 / 3 * i) + NPC.localAI[0])) * NPC.localAI[1];
                    }
                    AITimer++;
                    if (!skipIntro)
                    {
                        if (AITimer == 30 + 60)
                            ChaliceAlignmentUI.DisplayDialogue(Language.GetTextValue("Mods.Redemption.Dialogue.Chalice.Dialogue4"), 300, 20, 0, Color.DarkGoldenrod);
                        if (AITimer == 340 + 60)
                            ChaliceAlignmentUI.DisplayDialogue(Language.GetTextValue("Mods.Redemption.Dialogue.Chalice.Dialogue5"), 400, 20, 0, Color.Green);
                        if (AITimer == 780 + 60)
                            ChaliceAlignmentUI.DisplayDialogue(Language.GetTextValue("Mods.Redemption.Dialogue.Chalice.Dialogue6"), 400, 20, 0, Color.Red);
                        if (AITimer == 1220 + 60)
                            ChaliceAlignmentUI.DisplayDialogue(Language.GetTextValue("Mods.Redemption.Dialogue.Chalice.Dialogue7"), 300, 20, 0, Color.DarkGoldenrod);
                        if (AITimer == 1560 + 60)
                            ChaliceAlignmentUI.DisplayDialogue(Language.GetTextValue("Mods.Redemption.Dialogue.Chalice.Dialogue8"), 300, 20, 0, Color.DarkGoldenrod);
                    }
                    if (AITimer >= 1900 + 60)
                    {
                        if (extraAlpha2 < 1)
                            extraAlpha2 += 0.02f;

                        extraPos[3] = NPC.Center + new Vector2(0, -170);
                    }
                    if (!skipIntro)
                    {
                        if (AITimer == 1900 + 120)
                            ChaliceAlignmentUI.DisplayDialogue(Language.GetTextValue("Mods.Redemption.Dialogue.Chalice.Dialogue9"), 300, 20, 0, Color.Goldenrod);
                        if (AITimer == 2240 + 120)
                            ChaliceAlignmentUI.DisplayDialogue(Language.GetTextValue("Mods.Redemption.Dialogue.Chalice.Dialogue10"), 180, 20, 0, Color.DarkGoldenrod);
                    }
                    if (AITimer >= 2240 + 120)
                    {
                        extraAlpha -= 0.04f;
                        extraAlpha2 -= 0.04f;
                    }
                    if (AITimer >= 2460 + 120)
                    {
                        Despawn();
                    }
                    break;
                case 3:
                    if (AITimer++ >= 62)
                    {
                        Despawn();
                    }
                    break;
            }
            if (RedeConfigClient.Instance.CameraLockDisable || skipIntro)
                return;
            ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC, ScreenPlayer.CutscenePriority.Max, 0, 0, 0);

            if (Main.netMode != NetmodeID.Server)
            {
                VignettePlayer vignettePlayer = Main.LocalPlayer.GetModPlayer<VignettePlayer>();
                vignettePlayer.SetVignette(0f, 300, 1f, Color.Black, NPC.Center);
            }
        }

        private void Despawn()
        {
            SoundEngine.PlaySound(SoundID.Item68, NPC.position);

            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                RedeDraw.SpawnExplosion(NPC.Center, Color.White, scale: 1, noDust: true, tex: "Redemption/Textures/HolyGlow2");

                RedeQuest.adviceSeen[(int)RedeQuest.Advice.Chalice] = true;

                RedeWorld.alignmentGiven = true;
                RedeWorld.SyncData();

                NPC.active = false;
                NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
            }
        }
        public override void FindFrame(int frameHeight)
        {
            if (NPC.frameCounter++ >= 4)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y++;
                if (NPC.frame.Y > 5)
                    NPC.frame.Y = 0;
            }
        }
        private float drawTimer;
        public float flareOpacity;
        Asset<Texture2D> eyeTex;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (flareOpacity > 0)
            {
                spriteBatch.End();
                spriteBatch.BeginAdditive();

                Asset<Texture2D> bigFlareAni = CommonTextures.BigFlare;
                Vector2 origin2 = bigFlareAni.Size() / 2;
                spriteBatch.Draw(bigFlareAni.Value, NPC.Center - screenPos, null, Color.LightGoldenrodYellow, 0, origin2, flareOpacity, 0, 0);
                spriteBatch.Draw(bigFlareAni.Value, NPC.Center - screenPos, null, Color.LightGoldenrodYellow * .7f, 0, origin2, flareOpacity * 1.5f, 0, 0);
                spriteBatch.Draw(bigFlareAni.Value, NPC.Center - screenPos, null, Color.White * .5f, 0, origin2, flareOpacity * 2, 0, 0);

                spriteBatch.End();
                spriteBatch.BeginDefault();
            }
            if (TimerRand >= 4)
                return false;

            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            Rectangle rect = texture.Frame(1, Main.npcFrameCount[Type], 0, NPC.frame.Y);
            Vector2 origin = rect.Size() / 2;

            RedeDraw.DrawTreasureBagEffect(spriteBatch, texture.Value, ref drawTimer, NPC.Center - screenPos, rect, NPC.GetAlpha(Color.White), NPC.rotation, origin, NPC.scale);
            spriteBatch.Draw(texture.Value, NPC.Center - screenPos, rect, NPC.GetAlpha(Color.White), NPC.rotation, origin, NPC.scale, 0, 0);

            eyeTex ??= Request<Texture2D>(Texture + "_Eye");
            rect = eyeTex.Frame(1, Main.npcFrameCount[Type], 0, NPC.frame.Y);
            origin = rect.Size() / 2;

            float offset = (float)Math.Sin(Main.GlobalTimeWrappedHourly * MathHelper.TwoPi / 5f);
            spriteBatch.Draw(eyeTex.Value, NPC.Center - new Vector2(3, 39 + offset) - screenPos, rect, NPC.GetAlpha(Color.White), NPC.rotation, origin, NPC.scale, 0, 0);

            spriteBatch.End();
            spriteBatch.BeginAdditive();
            Asset<Texture2D> flare = CommonTextures.WhiteEyeFlare;
            Vector2 flareOrigin = flare.Size() / 2;
            for (int i = 0; i < 4; i++)
            {
                Color colour = new(54, 193, 59);
                switch (i)
                {
                    case 1:
                        colour = new(226, 45, 28);
                        break;
                    case 2:
                        colour = new(203, 189, 99);
                        break;
                    case 3:
                        flare = Request<Texture2D>("Redemption/Textures/BadRedeEyeFlare");
                        colour = Color.White;
                        break;
                }

                spriteBatch.Draw(flare.Value, extraPos[i] - screenPos, null, colour * (i == 3 ? extraAlpha2 : extraAlpha) * Main.rand.NextFloat(0.7f, 0.8f), NPC.rotation, flareOrigin, 1 * Main.rand.NextFloat(0.95f, 1f), SpriteEffects.None, 0);
                spriteBatch.Draw(flare.Value, extraPos[i] - screenPos, null, colour * (i == 3 ? extraAlpha2 : extraAlpha) * Main.rand.NextFloat(0.7f, 0.8f) * 0.4f, NPC.rotation, flareOrigin, 1.5f * Main.rand.NextFloat(0.95f, 1f), SpriteEffects.None, 0);
            }
            spriteBatch.End();
            spriteBatch.BeginDefault();

            for (int i = 0; i < 4; i++)
            {
                Asset<Texture2D> routeTex = Request<Texture2D>("Redemption/Items/GoodRoute");
                switch (i)
                {
                    case 1:
                        routeTex = Request<Texture2D>("Redemption/Items/BadRoute");
                        break;
                    case 2:
                        routeTex = Request<Texture2D>("Redemption/Items/RedemptionRoute");
                        break;
                    case 3:
                        routeTex = Request<Texture2D>("Redemption/Items/BadRedemptionRoute");
                        break;
                }
                Vector2 origin2 = routeTex.Size() / 2;
                spriteBatch.Draw(routeTex.Value, extraPos[i] - screenPos, null, Color.White * (i == 3 ? extraAlpha2 : extraAlpha), NPC.rotation, origin2, 1, SpriteEffects.None, 0);
            }
            return false;
        }
    }
    public class Chalice_GG : Chalice_Intro
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 6;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        private float vigIntensity = 1.5f;
        private Color vigColour = Color.Black;
        public override bool PreAI()
        {
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Player player = Main.player[NPC.target];
            Lighting.AddLight(NPC.Center, Color.Lime.ToVector3() * 0.6f * Main.essScale);

            if (TimerRand != 4)
            {
                if (NPC.alpha > 0)
                    NPC.alpha -= 2;
            }
            NPC.velocity.Y *= 0.97f;
            switch (TimerRand)
            {
                case 0:
                    if (!RedeWorld.alignmentGiven)
                    {
                        NPC.alpha = 255;
                        NPC.velocity.Y = -5;
                        AITimer = 0;
                        TimerRand = 4;
                        break;
                    }
                    if (RedeWorld.chaliceTalkedGG)
                    {
                        if (AITimer++ == 0)
                        {
                            player.Redemption().yesChoice = false;
                            player.Redemption().noChoice = false;

                            if (!Main.dedServ)
                            {
                                SoundEngine.PlaySound(CustomSounds.Choir with { Pitch = -.9f }, NPC.position);
                                ChaliceAlignmentUI.DisplayDialogue(Language.GetTextValue("Mods.Redemption.Dialogue.Chalice.GGDialogue8B"), 5000, 30, 0, Color.DarkGoldenrod);
                            }
                            NPC.velocity.Y = -5;
                        }
                        if (AITimer >= 60)
                        {
                            YesNoUI.DisplayYesNoButtons(player, Language.GetTextValue("Mods.Redemption.GenericTerms.Choice.Yes"), Language.GetTextValue("Mods.Redemption.GenericTerms.Choice.No"), new Vector2(0, 28), new Vector2(0, 28), .6f, .6f);
                            AITimer = 0;
                            TimerRand = 1;
                        }
                        break;
                    }
                    if (AITimer++ == 0)
                    {
                        player.Redemption().yesChoice = false;
                        player.Redemption().noChoice = false;

                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Choir with { Pitch = -.9f }, NPC.position);

                        ChaliceAlignmentUI.DisplayDialogue(Language.GetTextValue("Mods.Redemption.Dialogue.Chalice.GGDialogue1"), 360, 30, 0, Color.DarkGoldenrod);
                        NPC.velocity.Y = -5;
                    }

                    if (AITimer is 420)
                        ChaliceAlignmentUI.DisplayDialogue(Language.GetTextValue("Mods.Redemption.Dialogue.Chalice.GGDialogue2"), 240, 30, 0, Color.DarkGoldenrod);
                    if (AITimer is 720)
                        ChaliceAlignmentUI.DisplayDialogue(Language.GetTextValue("Mods.Redemption.Dialogue.Chalice.GGDialogue3"), 300, 30, 0, Color.DarkGoldenrod);

                    if (RedeBossDowned.downedPZ && RedeBossDowned.downedWarden && RedeBossDowned.downedADD)
                    {
                        if (AITimer is 1080)
                            ChaliceAlignmentUI.DisplayDialogue(Language.GetTextValue("Mods.Redemption.Dialogue.Chalice.GGDialogue4"), 300, 30, 0, Color.DarkGoldenrod);
                        if (AITimer is 1440)
                            AITimer = 2979;
                    }
                    else
                    {
                        if (AITimer is 1080)
                            ChaliceAlignmentUI.DisplayDialogue(Language.GetTextValue("Mods.Redemption.Dialogue.Chalice.GGDialogue5"), 400, 30, 0, Color.DarkGoldenrod);
                        if (AITimer is 1540)
                        {
                            if (!RedeBossDowned.downedPZ)
                                ChaliceAlignmentUI.DisplayDialogue(Language.GetTextValue("Mods.Redemption.Dialogue.Chalice.GGDialogue5B"), 300, 30, 0, Color.DarkGoldenrod);
                            else
                                AITimer += 360;
                        }
                        if (AITimer is 1900)
                        {
                            if (!RedeBossDowned.downedWarden)
                                ChaliceAlignmentUI.DisplayDialogue(Language.GetTextValue("Mods.Redemption.Dialogue.Chalice.GGDialogue5C"), 300, 30, 0, Color.DarkGoldenrod);
                            else
                                AITimer += 360;
                        }
                        if (AITimer is 2260)
                        {
                            if (!RedeBossDowned.downedADD)
                                ChaliceAlignmentUI.DisplayDialogue(Language.GetTextValue("Mods.Redemption.Dialogue.Chalice.GGDialogue5D"), 300, 30, 0, Color.DarkGoldenrod);
                            else
                                AITimer += 360;
                        }
                        if (AITimer is 2620)
                            ChaliceAlignmentUI.DisplayDialogue(Language.GetTextValue("Mods.Redemption.Dialogue.Chalice.GGDialogue5E"), 300, 30, 0, Color.DarkGoldenrod);
                    }
                    if (AITimer is 2980)
                        ChaliceAlignmentUI.DisplayDialogue(Language.GetTextValue("Mods.Redemption.Dialogue.Chalice.GGDialogue6"), 400, 30, 0, Color.DarkGoldenrod);
                    if (AITimer >= 3440)
                    {
                        ChaliceAlignmentUI.DisplayDialogue(Language.GetTextValue("Mods.Redemption.Dialogue.Chalice.GGDialogue7"), 5000, 30, 0, Color.DarkGoldenrod);
                        YesNoUI.DisplayYesNoButtons(player, Language.GetTextValue("Mods.Redemption.GenericTerms.Choice.Yes"), Language.GetTextValue("Mods.Redemption.GenericTerms.Choice.No"), new Vector2(0, 28), new Vector2(0, 28), .6f, .6f);
                        AITimer = 0;
                        TimerRand = 1;
                    }
                    break;
                case 1:
                    if (player.Redemption().yesChoice)
                    {
                        if (UISystem.IsActive<ChaliceAlignmentUI>())
                            UISystem.SetInactive<ChaliceAlignmentUI>();
                        AITimer = 0;
                        TimerRand = 2;
                    }
                    else if (player.Redemption().noChoice)
                    {
                        if (UISystem.IsActive<ChaliceAlignmentUI>())
                            UISystem.SetInactive<ChaliceAlignmentUI>();
                        AITimer = 0;
                        TimerRand = 3;
                    }
                    break;
                case 2:
                    if (AITimer++ is 2)
                        ChaliceAlignmentUI.DisplayDialogue(Language.GetTextValue("Mods.Redemption.Dialogue.Chalice.GGDialogue9"), 60, 30, 0, Color.DarkGoldenrod);
                    int n = 10;
                    if (RedeWorld.GetAlignment() < 0)
                        n = 11;
                    if (AITimer is 122)
                        ChaliceAlignmentUI.DisplayDialogue(Language.GetTextValue("Mods.Redemption.Dialogue.Chalice.GGDialogue" + n), 300, 30, 0, Color.DarkGoldenrod);
                    if (AITimer is 482)
                        ChaliceAlignmentUI.DisplayDialogue(Language.GetTextValue("Mods.Redemption.Dialogue.Chalice.GGDialogue12"), 120, 30, 0, Color.DarkGoldenrod);

                    if (AITimer >= 662)
                    {
                        SoundEngine.PlaySound(SoundID.Item68, NPC.position);
                        RedeDraw.SpawnExplosion(NPC.Center, Color.White, scale: 1, noDust: true, tex: "Redemption/Textures/HolyGlow2");

                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            RedeWorld.chaliceTalkedGG = true;
                            RedeWorld.SyncData();
                        }
                        AITimer = 0;
                        TimerRand = 4;

                        NPC.ShowNameOnHover = false;
                        NPC.alpha = 255;
                    }
                    break;
                case 3:
                    if (AITimer++ is 2)
                        ChaliceAlignmentUI.DisplayDialogue(Language.GetTextValue("Mods.Redemption.Dialogue.Chalice.GGDialogue8"), 260, 30, 0, Color.DarkGoldenrod);

                    if (AITimer >= 322)
                    {
                        SoundEngine.PlaySound(SoundID.Item68, NPC.position);
                        RedeDraw.SpawnExplosion(NPC.Center, Color.White, scale: 1, noDust: true, tex: "Redemption/Textures/HolyGlow2");

                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            RedeWorld.chaliceTalkedGG = true;
                            RedeWorld.SyncData();
                        }

                        NPC.active = false;
                    }
                    break;
                case 4:
                    NPC.ShowNameOnHover = false;
                    RedeSystem.Silence = true;
                    if (vigIntensity > 0f)
                        vigIntensity -= .001f;
                    Vector2 portalPos = new(((RedeGen.GoldenGatewayPoint.X + 76) * 16) - 12, ((RedeGen.GoldenGatewayPoint.Y + 25) * 16) - 4);
                    if (AITimer++ >= 60)
                        NPC.MoveToVector2(portalPos - new Vector2(4, 90), 5);
                    if (AITimer is 120)
                    {
                        SoundEngine.PlaySound(CustomSounds.Transformation);
                        SoundEngine.PlaySound(CustomSounds.EnergyCharge2 with { Pitch = -1f });
                    }
                    if (AITimer >= 120)
                    {
                        flareOpacity += .005f;
                        Main.LocalPlayer.RedemptionScreen().TimedZoom(new Vector2(2f, 2f), 200, 20);
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity = MathHelper.Max(Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity, (AITimer - 120) / 10);
                    }

                    if (AITimer is 300)
                    {
                        SoundEngine.PlaySound(SoundID.DD2_EtherianPortalOpen);
                        RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)portalPos.X, (int)portalPos.Y, NPCType<GoldenPortal>());
                    }
                    if (AITimer >= 300)
                        MoonlordDeathDrama.RequestLight(400f, NPC.Center);
                    if (AITimer >= 340)
                    {
                        vigColour = Color.White;
                        vigIntensity = 1.5f;
                        for (int p = 0; p < Main.maxPlayers; p++)
                        {
                            Player player2 = Main.player[p];
                            if (!player2.active || player2.dead || player2.DistanceSQ(NPC.Center) > 4000 * 4000)
                                continue;

                            int force = 60;
                            if (player2.Center.X < portalPos.X)
                                force *= -1;
                            player2.AddBuff(BuffType<StunnedDebuff>(), 180);
                            player2.velocity.X = force;
                            player2.velocity.Y = -8;
                        }
                        SoundEngine.PlaySound(CustomSounds.ThunderExplosion with { Volume = 3f });
                        SoundEngine.PlaySound(CustomSounds.FireExplosion with { Volume = 3f });
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 200;
                        SoundEngine.PlaySound(SoundID.Item159);

                        string status = Language.GetTextValue("Mods.Redemption.StatusMessage.Progression.GoldenGateway");
                        if (Main.netMode == NetmodeID.Server)
                            ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(status), Color.Gold);
                        else if (Main.netMode == NetmodeID.SinglePlayer)
                            Main.NewText(Language.GetTextValue(status), Color.Gold);

                        player.ConsumeItem(ItemType<GoldenOfferingADD>());
                        player.ConsumeItem(ItemType<GoldenOfferingPZ>());
                        player.ConsumeItem(ItemType<GoldenOfferingWarden>());

                        RedeQuest.adviceUnlocked[(int)RedeQuest.Advice.StarSerpent] = true;
                        RedeQuest.adviceUnlocked[(int)RedeQuest.Advice.EymenNoza] = true;

                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            RedeWorld.routeLockedGood = RedeWorld.Alignment >= 0;
                            RedeBossDowned.GoldenGateway = true;
                            if (Main.netMode == NetmodeID.Server)
                                NetMessage.SendData(MessageID.WorldData);
                        }

                        AITimer = 0;
                        TimerRand = 5;
                        NPC.netUpdate = true;
                    }
                    break;
                case 5:
                    RedeSystem.Silence = true;
                    MoonlordDeathDrama.RequestLight(400f, NPC.Center);
                    if (AITimer++ < 120)
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity = MathHelper.Max(Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity, 20);
                    if (AITimer >= 180)
                        NPC.active = false;
                    break;
            }
            if (RedeConfigClient.Instance.CameraLockDisable)
                return false;
            if (TimerRand != 5)
                ScreenPlayer.CutsceneLock(Main.LocalPlayer, NPC, ScreenPlayer.CutscenePriority.Max, 0, 0, 0);
            
            if (!Main.dedServ)
            {
                Terraria.Graphics.Effects.Filters.Scene["MoR:FogOverlay"]?.GetShader().UseOpacity(vigIntensity).UseIntensity(TimerRand is 5 ? vigIntensity : 1f).UseColor(vigColour).UseImage(Request<Texture2D>("Redemption/Effects/VignetteImage").Value);
                Main.LocalPlayer.ManageSpecialBiomeVisuals("MoR:FogOverlay", true);
            }
            return false;
        }
    }
}