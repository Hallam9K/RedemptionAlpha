using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Tools.PostML;
using Redemption.NPCs.Bastion;
using Redemption.NPCs.Bastion.Balvath;
using Redemption.NPCs.Bastion.Hollowfire;
using Redemption.Textures;
using Redemption.Tiles.Furniture.Templar;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Redemption.NPCs.Templar
{
    [AutoloadBossHead]
    public class HikariteGem : ModRedeNPC
    {
        public static bool LandedActive()
        {
            int n = NPC.FindFirstNPC(NPCType<HikariteGem>());
            if (n >= 0)
                return Main.npc[n].ai[1] >= 0;
            return false;
        }

        public ref float LandingY => ref NPC.ai[0];

        public enum ActionState
        {
            PreFall = -2,
            Fall,
            None,
            Event,
            DemonVictory
        }
        public ActionState AIState
        {
            get => (ActionState)NPC.ai[1];
            set => NPC.ai[1] = (int)value;
        }
        public ref float AITimer => ref NPC.ai[2];

        public override void SetStaticDefaults()
        {
            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.width = 138;
            NPC.height = 370;
            NPC.lifeMax = 280000;
            NPC.damage = 8000;
            NPC.noGravity = true;
            NPC.knockBackResist = 0;
            NPC.noTileCollide = true;
            NPC.aiStyle = -1;
            NPC.HitSound = SoundID.DD2_WitherBeastCrystalImpact;
            NPC.DeathSound = SoundID.Shatter;
            NPC.ShowNameOnHover = false;
            NPC.npcSlots = 0;
            NPC.BossBar = GetInstance<NoHeadHealthBar>();
            if (!Main.dedServ)
                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/HikariteAmbush");

            NPC.hide = true;
            NPC.chaseable = false;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.55f * balance);
        }

        public override void DrawBehind(int index) => Main.instance.DrawCacheNPCsMoonMoon.Add(index);

        public override bool CheckActive() => false;
        public override bool NeedSaving() => true;
        public override void SaveData(TagCompound tag)
        {
            tag["LandingY"] = LandingY;
        }
        public override void LoadData(TagCompound tag)
        {
            LandingY = tag.GetFloat("LandingY");
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life < 0 && CheckDead())
            {
                for (int i = 0; i < 40; i++)
                {
                    ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.SilverBulletSparkle, new ParticleOrchestraSettings
                    {
                        PositionInWorld = RedeHelper.RandomPointInArea(NPC.Hitbox),
                        MovementVector = Vector2.Zero
                    });
                }
            }
            ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.SilverBulletSparkle, new ParticleOrchestraSettings
            {
                PositionInWorld = RedeHelper.RandomPointInArea(NPC.Hitbox),
                MovementVector = Vector2.Zero
            });
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => AIState == ActionState.Fall;
        public override bool CanHitNPC(NPC target) => AIState == ActionState.Fall;

        public override LocalizedText DeathMessage => Language.GetText("Mods.Redemption.StatusMessage.Other.Destroyed");

        public override void OnKill()
        {
            for (int i = -100; i <= 100; i++)
            {
                Point npcPoint = NPC.Bottom.ToTileCoordinates();
                if (Framing.GetTileSafely(npcPoint.X + i, npcPoint.Y + 1).TileType == TileType<TempHolyPlatformTile>())
                    WorldGen.KillTile(npcPoint.X + i, npcPoint.Y + 1);
            }

            if (RedeWorld.GetAlignment() >= 0)
            {
                if (RedeQuest.eymenVar < 9)
                {
                    RedeQuest.templarsUpgraded = true;

                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.NewLocation);

                    RedeWorld.Alignment++;
                    RedeQuest.eymenVar = 9;
                }

                for (int i = 0; i < 8; i++)
                    Item.NewItem(NPC.GetSource_Loot(), NPC.position + new Vector2(Main.rand.Next(0, NPC.width), Main.rand.Next(0, NPC.height / 2)), ItemType<HikariteAlloy>(), Main.rand.Next(16, 24));
            }
            else
            {
                if (AIState is ActionState.DemonVictory)
                {
                    if (RedeQuest.nozaVar < 6)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.NewLocation);

                        RedeWorld.Alignment--;
                        RedeQuest.nozaVar = 6;
                    }
                }
                else
                {
                    if (RedeQuest.nozaVar < 5)
                    {
                        RedeQuest.templarsUpgraded = true;

                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.NewLocation);

                        RedeWorld.Alignment--;
                        RedeQuest.nozaVar = 5;
                    }
                }
            }

            RedeWorld.HikariteSkyActive = false;
            if (Main.netMode != NetmodeID.SinglePlayer)
                NetMessage.SendData(MessageID.WorldData);
        }

        public override bool? CanBeHitByItem(Player player, Item item)
        {
            if (item.type == ItemType<HikaritePickaxe>())
                return null;
            return AIState != ActionState.Event ? null : false;
        }
        public override bool? CanBeHitByProjectile(Projectile projectile) => AIState != ActionState.Event ? null : false;
        public override void ModifyHitByItem(Player player, Item item, ref NPC.HitModifiers modifiers)
        {
            if (item.type == ItemType<HikaritePickaxe>() && AIState is ActionState.None)
                modifiers.FinalDamage *= 4;
        }
        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            if (AIState is ActionState.DemonVictory)
                return;

            if (modifiers.DamageType == GetInstance<HikaritePickaxeClass>())
            {
                if (RedeQuest.eymenVar >= 8)
                {
                    int minerCount = 0;
                    foreach (NPC miner in Main.ActiveNPCs)
                    {
                        if (miner.ModNPC is AnglonTemplar_DHN templar && templar.IsMiner)
                            minerCount++;
                    }

                    switch (minerCount)
                    {
                        default:
                            break;
                        case 3:
                            modifiers.FinalDamage *= .9f;
                            break;
                        case 4:
                            modifiers.FinalDamage *= .8f;
                            break;
                        case 5:
                            modifiers.FinalDamage *= .7f;
                            break;

                    }
                }
                else
                    modifiers.FinalDamage *= .5f;

                if (RedeQuest.DemonHireable)
                {
                    modifiers.FinalDamage *= 5;
                    if (!Main.masterMode && Main.expertMode)
                        modifiers.FinalDamage *= 0.5f;
                    if (!Main.expertMode)
                        modifiers.FinalDamage *= 0.25f;
                }

                SoundEngine.PlaySound(SoundID.Tink, NPC.Center);
                return;
            }
            modifiers.SetMaxDamage(1);
            modifiers.DisableCrit();
            modifiers.HideCombatText();
            CombatText.NewText(NPC.getRect(), Color.Orange, 0, false, true);
            NPC.life++;
        }

        bool swapPortalSide;
        public override void AI()
        {
            NPC.velocity *= 0;

            switch (AIState)
            {
                case ActionState.PreFall:
                    NPC.alpha = 255;
                    //Main.LocalPlayer.position.X = NPC.Center.X;
                    if (AITimer++ >= 1200)
                    {
                        if (Main.LocalPlayer.DistanceSQ(new Vector2(NPC.Center.X, LandingY)) < 2000 * 2000)
                        {
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.HikariteImpact);
                        }
                        else
                        {
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.HikariteImpactFar);
                        }

                        AITimer = 0;
                        AIState = ActionState.Fall;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.Fall:
                    NPC.alpha = 0;
                    AITimer++;

                    NPC.position.Y = MathHelper.Lerp(20 * 16, LandingY - (NPC.height / 2), AITimer / 70f);
                    if (AITimer >= 70)
                    {
                        RedeDraw.SpawnExplosion(NPC.Center, Color.SkyBlue * 75f, DustID.HallowedTorch, 0, 60, 2, 10, false, "Redemption/Textures/BigFlare");
                        RedeDraw.SpawnExplosion(NPC.Center, Color.Pink, DustID.HallowedTorch, 0, 60, 2, 8, false, "Redemption/Textures/BigFlare");
                        RedeDraw.SpawnExplosion(NPC.Center, Color.White, DustID.HallowedTorch, 0, 60, 2, 4, false, "Redemption/Textures/BigFlare");

                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20;
                        if (Main.LocalPlayer.DistanceSQ(NPC.Center) < 1800 * 1800)
                            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 100;

                        WorldGen.Convert((int)NPC.Center.X / 16, (int)NPC.Center.Y / 16, BiomeConversionID.Hallow, 30, true, true);

                        string status = Language.GetTextValue("Mods.Redemption.StatusMessage.Event.HikariteLanded");
                        if (Main.netMode == NetmodeID.Server)
                            ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(status), new Color(50, 255, 130));
                        else if (Main.netMode == NetmodeID.SinglePlayer)
                            Main.NewText(Language.GetTextValue(status), new Color(50, 255, 130));

                        for (int i = -100; i <= 100; i++)
                        {
                            Point npcPoint = NPC.Bottom.ToTileCoordinates();
                            WorldGen.PlaceTile(npcPoint.X + i, npcPoint.Y + 1, TileType<TempHolyPlatformTile>(), true);
                        }

                        AITimer = 0;
                        AIState = 0;
                        NPC.netUpdate = true;
                    }
                    break;
                default:
                    NPC.boss = false;
                    if (!RedeQuest.TemplarsLeft)
                        NPC.life = NPC.lifeMax;

                    if (NPC.position.Y < LandingY - (NPC.height / 2) - 200)
                    {
                        AIState = ActionState.PreFall;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.Event:
                    NPC.boss = true;

                    if (RedeQuest.eymenVar >= 8 && AITimer++ % 180 == 0 && NPC.CountNPCS(NPCType<DemonPortal>()) < 2)
                    {
                        Point16 point = NPC.Center.ToTileCoordinates16();
                        int attempts = 0;
                        bool set = false;
                        while (attempts++ < 1000 && !set)
                        {
                            Point16 offset = RedeHelper.PolarVector(Main.rand.Next(50, 81), swapPortalSide ? Main.rand.NextFloat(MathHelper.Pi, MathHelper.Pi + MathHelper.PiOver4) : Main.rand.NextFloat(0, -MathHelper.PiOver4)).ToPoint16();
                            if (WorldGen.InWorld((point + offset).X, (point + offset).Y) && !Collision.SolidCollision(new Vector2(((point + offset).X * 16) - 50, ((point + offset).Y * 16) - 50), 100, 100) && (point + offset).Y * 16 < NPC.Center.Y)
                            {
                                point += offset;
                                set = true;
                            }
                        }
                        swapPortalSide = !swapPortalSide;
                        if (set)
                        {
                            SoundEngine.PlaySound(SoundID.DD2_EtherianPortalOpen, point.ToWorldCoordinates());
                            RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), point.X * 16, point.Y * 16, NPCType<DemonPortal>(), ai3: NPC.whoAmI);
                        }
                    }

                    if (RedeQuest.nozaVar < 4)
                    {
                        int closestPlayer = NPC.FindClosestPlayer();
                        if (closestPlayer >= 0 && (Main.player[closestPlayer].dead || Main.player[closestPlayer].DistanceSQ(NPC.Center) > 4000 * 4000))
                        {
                            closestPlayer = NPC.FindClosestPlayer();
                            if (closestPlayer >= 0 && (Main.player[closestPlayer].dead || Main.player[closestPlayer].DistanceSQ(NPC.Center) > 4000 * 4000))
                            {
                                Main.BlackFadeIn = 400;
                                foreach (NPC demon in Main.ActiveNPCs)
                                {
                                    if (demon.type != NPCType<Balvath_DHN>() && demon.type != NPCType<ElderBalvath_DHN>() && demon.type != NPCType<WarImp>() && demon.type != NPCType<HollowfireDemon>() && demon.type != NPCType<CinderWitness>())
                                        continue;
                                    if (demon.DistanceSQ(NPC.Center) >= 4000 * 4000)
                                        continue;

                                    demon.active = false;
                                }

                                AITimer = 0;
                                AIState = ActionState.None;
                                NPC.netUpdate = true;
                                break;
                            }
                        }
                    }
                    else
                    {
                        bool allDefeated = true;
                        foreach (NPC templar in Main.ActiveNPCs)
                        {
                            if (templar.type != NPCType<AnglonTemplar_DHN>() || templar.localAI[0] == (int)AnglonTemplar_DHN.ActionState.KnockedDown)
                                continue;

                            allDefeated = false;
                        }
                        if (allDefeated)
                        {
                            NPC.dontTakeDamage = true;
                            AITimer = 0;
                            AIState = ActionState.DemonVictory;
                            NPC.netUpdate = true;
                        }
                    }
                    break;
                case ActionState.DemonVictory:
                    Vector2 portalPos = NPC.Center - new Vector2(0, 400);
                    if (AITimer++ == 5)
                    {
                        if (!Main.dedServ)
                            Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence");

                        if (!FadeEffect.IsFading)
                            FadeEffect.StartFadeOut(0.016, selfDraw: true);

                        SoundEngine.PlaySound(SoundID.DD2_EtherianPortalOpen, portalPos);
                        RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)portalPos.X, (int)portalPos.Y, NPCType<DemonPortal>(), 0, 0, 1, ai3: NPC.whoAmI);
                    }

                    if (AITimer >= 70 && AITimer < 120)
                        FadeEffect.StartFadeIn(0.02, selfDraw: true);

                    if (AITimer == 120)
                    {
                        if (!Main.dedServ)
                            Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/DemonMural");

                        FadeEffect.StartFadeIn(.01, true);

                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 5;
                        Shoot(portalPos - new Vector2(0, 100), ProjectileType<SacredEmber_Proj>(), 0, Vector2.Zero);
                    }

                    if (AITimer >= 120 + 300)
                    {
                        NPC.dontTakeDamage = false;
                        NPC.netUpdate = true;

                        if (Main.netMode != NetmodeID.MultiplayerClient)
                            NPC.StrikeInstantKill();
                    }

                    if (AITimer >= 5 && AITimer < 120)
                    {
                        ScreenPlayer.CutsceneLock(Main.LocalPlayer, portalPos, ScreenPlayer.CutscenePriority.None, 2000, 4000, 0);
                    }
                    break;
            }
        }
        public override bool CheckDead()
        {
            if (AIState is ActionState.Event or ActionState.DemonVictory || RedeQuest.TemplarsLeft)
                return true;
            NPC.life = 1;
            return false;
        }

        Asset<Texture2D> shineTex;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            Asset<Texture2D> flare = CommonTextures.BigFlare;
            shineTex ??= Request<Texture2D>(Texture + "_Shine");

            spriteBatch.Draw(texture.Value, NPC.Center - screenPos, null, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, texture.Size() / 2, NPC.scale, 0, 0);

            /*int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.HallowBossDye);
            spriteBatch.End();
            spriteBatch.BeginAdditive(true);
            GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);*/

            spriteBatch.Draw(shineTex.Value, NPC.Center - screenPos, null, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, texture.Size() / 2, NPC.scale, 0, 0);

            //spriteBatch.End();
            //spriteBatch.BeginDefault();

            if (AIState != ActionState.Fall || AITimer >= 68)
                return false;

            spriteBatch.Draw(flare.Value, NPC.Center + new Vector2(8, 296) - screenPos, null, NPC.GetAlpha(Color.SkyBlue.WithAlpha(0)) * .75f, 0, flare.Size() / 2, 1, 0, 0);
            spriteBatch.Draw(flare.Value, NPC.Center + new Vector2(8, 296) - screenPos, null, NPC.GetAlpha(Color.Pink.WithAlpha(0)), 0, flare.Size() / 2, 0.75f, 0, 0);
            spriteBatch.Draw(flare.Value, NPC.Center + new Vector2(8, 296) - screenPos, null, NPC.GetAlpha(Color.White.WithAlpha(0)), 0, flare.Size() / 2, .5f, 0, 0);
            return false;
        }
    }
}