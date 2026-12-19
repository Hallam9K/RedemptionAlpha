using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs.Debuffs;
using Redemption.CrossMod;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Items.Placeable.Banners;
using Redemption.Tiles.Tiles;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Kingdom
{
    public class BloodBludgeon : ModNPC
    {
        private static Asset<Texture2D> chainTexture;
        private static Asset<Texture2D> chain2Texture;
        private static Asset<Texture2D> chainStartTexture;
        public override void Load()
        {
            if (Main.dedServ)
                return;
            chainTexture = Request<Texture2D>("Redemption/NPCs/Kingdom/BloodBludgeon_Chain");
            chain2Texture = Request<Texture2D>("Redemption/NPCs/Kingdom/BloodBludgeon_Chain2");
            chainStartTexture = Request<Texture2D>("Redemption/NPCs/Kingdom/BloodBludgeon_ChainStart");
        }
        public override void Unload()
        {
            chainTexture = null;
            chain2Texture = null;
            chainStartTexture = null;
        }

        public ref float AITimer => ref NPC.ai[1];
        public ref float TimerRand => ref NPC.ai[2];
        public override void SetStaticDefaults()
        {
            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Inorganic);
            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                CustomTexturePath = "Redemption/Textures/Bestiary/BloodBludgeon_Bestiary",
                Position = new Vector2(0f, -24f),
                PortraitPositionXOverride = 0f,
                PortraitPositionYOverride = -12f
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
            ElementID.NPCBlood[Type] = true;
            ElementID.NPCEarth[Type] = true;

            SpiritHelper.AddUndead(Type);
        }
        public override void SetDefaults()
        {
            NPC.width = 48;
            NPC.height = 46;
            NPC.friendly = false;
            NPC.damage = 110;
            NPC.defense = 200;
            NPC.lifeMax = 12000;
            NPC.HitSound = CustomSounds.StoneHit;
            NPC.DeathSound = SoundID.DD2_SkeletonDeath;
            NPC.aiStyle = -1;
            NPC.value = 0;
            NPC.knockBackResist = 0f;
            NPC.alpha = 255;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.lavaImmune = true;
            NPC.behindTiles = true;
            NPC.dontTakeDamage = true;
            SpawnModBiomes = new int[1] { GetInstance<RuinedKingdomBiome>().Type };
            Banner = NPC.type;
            BannerItem = ItemType<BloodBludgeonBanner>();

            NPC.Redemption().EvEDamageScale = 10;
        }
        private Vector2 tileOrigin;
        private int floorDist;
        public override bool PreAI()
        {
            if (NPC.ai[0] is 0)
            {
                int ceiling = BaseWorldGen.GetFirstTileCeiling((int)NPC.Center.X / 16, (int)NPC.Center.Y / 16);
                int[] slate = new int[] { TileType<AncientSlateBrickTile>(), TileType<AncientSlateTile>(), TileType<AncientSlateBeamTile>(), TileType<AncientSlatePillarTile>() };
                tileOrigin = BaseTile.GetClosestTileType((int)NPC.Center.X / 16, ceiling, slate, 4, true) * 16;
                if (!Framing.GetTileSafely((int)tileOrigin.X / 16, (int)tileOrigin.Y / 16).HasUnactuatedTile)
                    NPC.active = false;
                floorDist = (int)NPC.Center.Y - (ceiling * 16);
                if (floorDist < 16 * 8)
                    NPC.active = false;
                NPC.Center = tileOrigin;
                floorDist = (int)MathHelper.Clamp(floorDist, 16 * 6, 16 * 9);
                floorDist -= Main.rand.Next(0, 16 * 5);
                NPC.ai[0] = 1;
                return false;
            }
            else if (NPC.ai[0] is 1)
            {
                int closePlayer = RedeHelper.GetNearestAlivePlayer(NPC);
                if (closePlayer > -1)
                {
                    Player player = Main.player[closePlayer];
                    if (player.DistanceSQ(NPC.Center) >= 900 * 900)
                    {
                        NPC.dontTakeDamage = false;
                        NPC.alpha = 0;
                        NPC.ai[0] = 2;
                        NPC.netUpdate = true;
                        if (Main.netMode == NetmodeID.Server && NPC.whoAmI < Main.maxNPCs)
                            NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
                    }
                }
                return false;
            }
            return true;
        }
        public override void AI()
        {
            Player player = Main.player[NPC.target];
            NPC.TargetClosest();
            Lighting.AddLight(NPC.Center, .2f * NPC.Opacity, 0, 0);

            switch (TimerRand)
            {
                default:
                    float angleMod = (float)Math.Sin(NPC.ai[3]++ / 60);

                    NPC.Move(tileOrigin + new Vector2(8, 0) + new Vector2(0f, floorDist).RotatedBy(MathHelper.ToRadians(5f * angleMod)), 4, 4);
                    if (!Framing.GetTileSafely(tileOrigin).HasTile)
                        TimerRand = 1;

                    if (player.Center.X > NPC.Center.X - (52 + Math.Abs(player.velocity.X)) && player.Center.X < NPC.Center.X + (52 + Math.Abs(player.velocity.X)) && player.Center.Y > NPC.Center.Y && Collision.CanHit(player.position, player.width, player.height, NPC.position, NPC.width, NPC.height))
                        TimerRand = 1;

                    break;
                case 1:
                    SoundEngine.PlaySound(SoundID.DD2_SkeletonHurt, NPC.position);
                    int steps = (int)NPC.Distance(tileOrigin) / 20;
                    for (int i = 0; i < steps; i++)
                    {
                        for (int j = 0; j < 20; j++)
                            Dust.NewDust(Vector2.Lerp(NPC.Center, tileOrigin, (float)i / steps) - new Vector2(12, 12), 24, 24, DustType<SlateDust>(), Scale: 2f);
                    }
                    TimerRand = 2;
                    break;
                case 2:
                    NPC.velocity.Y += 0.3f;
                    NPC.velocity.Y = MathHelper.Min(NPC.velocity.Y, 20);
                    NPC.noTileCollide = false;
                    if (BaseAI.HitTileOnSide(NPC, 3, false))
                    {
                        player.GetModPlayer<ScreenPlayer>().ScreenShakeOrigin = NPC.Center;
                        player.GetModPlayer<ScreenPlayer>().ScreenShakeIntensity += NPC.velocity.Y + 1;
                        SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, NPC.position);
                        for (int i = 0; i < 20; i++)
                        {
                            int dustIndex = Dust.NewDust(NPC.BottomLeft, NPC.width, 1, DustType<SlateDust>(), 0f, 0f, 100, default, 2f);
                            Main.dust[dustIndex].velocity.Y -= 6;
                            Main.dust[dustIndex].velocity.X *= 0.1f;
                            dustIndex = Dust.NewDust(NPC.BottomLeft, NPC.width, 1, DustID.LifeDrain);
                            Main.dust[dustIndex].velocity.Y -= 6;
                            Main.dust[dustIndex].velocity.X *= 0.1f;
                        }
                        if (Main.netMode != NetmodeID.MultiplayerClient)
                            NPC.StrikeInstantKill();
                    }
                    break;
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (tileOrigin == Vector2.Zero)
                return false;
            Vector2 anchorPos = tileOrigin + new Vector2(8, 20);
            Vector2 HeadPos = NPC.Center;
            if (TimerRand is 0)
            {
                Rectangle sourceRectangle = new(0, 0, chainTexture.Value.Width, chainTexture.Value.Height);
                Rectangle sourceRectangle2 = new(0, 0, chainStartTexture.Value.Width, chainStartTexture.Value.Height);
                Vector2 origin = new(chainTexture.Value.Width * 0.5f, chainTexture.Value.Height * 0.5f);
                Vector2 origin2 = new(chainStartTexture.Value.Width * 0.5f, chainStartTexture.Value.Height * 0.5f);
                float num1 = chainTexture.Value.Height;
                Vector2 vector2_4 = anchorPos - HeadPos;
                float rotation = (float)Math.Atan2(vector2_4.Y, vector2_4.X) - 1.57f;
                bool swapChainTex = false;
                bool flag = true;
                if (float.IsNaN(HeadPos.X) && float.IsNaN(HeadPos.Y))
                    flag = false;
                if (float.IsNaN(vector2_4.X) && float.IsNaN(vector2_4.Y))
                    flag = false;
                while (flag)
                {
                    if (vector2_4.Length() < num1 + 1.0)
                        flag = false;
                    else
                    {
                        Vector2 vector2_1 = vector2_4;
                        vector2_1.Normalize();
                        HeadPos += vector2_1 * num1;
                        vector2_4 = anchorPos - HeadPos;
                        Color color2 = Lighting.GetColor((int)HeadPos.X / 16, (int)(HeadPos.Y / 16));
                        Texture2D chainTex = chainTexture.Value;
                        if (swapChainTex)
                            chainTex = chain2Texture.Value;

                        Main.EntitySpriteDraw(chainTex, HeadPos - screenPos, new Rectangle?(sourceRectangle), NPC.GetAlpha(color2), rotation, origin, 1, SpriteEffects.None, 0);

                        swapChainTex = !swapChainTex;
                    }
                }
                Color color = Lighting.GetColor((int)HeadPos.X / 16, (int)(HeadPos.Y / 16));
                Main.EntitySpriteDraw(chainStartTexture.Value, tileOrigin + new Vector2(8, 20) - screenPos, new Rectangle?(sourceRectangle2), NPC.GetAlpha(color), 0, origin2, 1, SpriteEffects.None, 0);
            }

            spriteBatch.Draw(TextureAssets.Npc[Type].Value, NPC.Center + RedeHelper.PolarVector(0, (HeadPos - NPC.Center).ToRotation()) - screenPos, NPC.frame, NPC.GetAlpha(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, SpriteEffects.None, 0);
            return false;
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => NPC.velocity.Length() > 0;
        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            if (Main.rand.NextBool(2) || Main.expertMode)
                target.AddBuff(BuffType<StunnedDebuff>(), Main.rand.Next(120, 180));
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 30; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustType<SlateDust>(), Scale: 2f);
                    Main.dust[dustIndex].velocity *= 2f;
                }
                if (TimerRand is 0)
                {
                    int steps = (int)NPC.Distance(tileOrigin) / 20;
                    for (int i = 0; i < steps; i++)
                    {
                        for (int j = 0; j < 20; j++)
                            Dust.NewDust(Vector2.Lerp(NPC.Center, tileOrigin, (float)i / steps) - new Vector2(12, 12), 24, 24, DustType<SlateDust>(), Scale: 2f);
                    }
                }
                if (Main.netMode == NetmodeID.Server)
                    return;

                Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/BloodBludgeonGore1").Type, 1);
                Gore.NewGore(NPC.GetSource_FromThis(), NPC.position + new Vector2(NPC.width / 2, 0), NPC.velocity, Find<ModGore>("Redemption/BloodBludgeonGore2").Type, 1);
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<SlateDust>(), NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.UIInfoProvider = new CustomCollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[Type], false, 25);
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.BloodBludgeon"))
            });
        }
    }
}