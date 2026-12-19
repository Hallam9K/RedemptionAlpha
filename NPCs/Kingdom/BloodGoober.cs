using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.CrossMod;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Items.Placeable.Banners;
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
    public class BloodGoober : ModRedeNPC
    {
        public enum ActionState
        {
            Roll,
            Emerge,
            Alert
        }
        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 10;
            NPCID.Sets.TrailCacheLength[NPC.type] = 5;
            NPCID.Sets.TrailingMode[NPC.type] = 1;
            NPCID.Sets.UsesNewTargetting[Type] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Velocity = 1f };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
            ElementID.NPCBlood[Type] = true;

            SpiritHelper.AddUndead(Type);
        }
        public override void SetDefaults()
        {
            NPC.width = 28;
            NPC.height = 34;
            NPC.damage = 60;
            NPC.friendly = false;
            NPC.defense = 90;
            NPC.lifeMax = 3000;
            NPC.HitSound = SoundID.DD2_SkeletonHurt;
            NPC.DeathSound = SoundID.DD2_SkeletonDeath;
            NPC.knockBackResist = 0.5f;
            NPC.aiStyle = -1;
            NPC.lavaImmune = true;
            SpawnModBiomes = new int[1] { GetInstance<RuinedKingdomBiome>().Type };

            Banner = NPC.type;
            BannerItem = ItemType<BloodGooberBanner>();

            NPC.Redemption().EvEDamageScale = 10;
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                if (Main.netMode == NetmodeID.Server)
                    return;

                for (int i = 0; i < 10; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<SlateDust>(), NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);
                for (int i = 0; i < 6; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.LifeDrain, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);

                Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/BloodSkeletonGore1").Type, 1);
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<SlateDust>(), NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);
        }

        public override void AI()
        {
            TargetPlayerByDefault();
            Entity attacker = Attacker();

            NPC.LookByVelocity();

            Lighting.AddLight(NPC.Center, .4f * NPC.Opacity, .1f * NPC.Opacity, .1f * NPC.Opacity);
            if (Main.rand.NextBool(1500) && !Main.dedServ)
            {
                switch (Main.rand.Next(3))
                {
                    default:
                        SoundEngine.PlaySound(SoundID.Zombie23 with { Pitch = 1 }, NPC.position);
                        break;
                    case 1:
                        SoundEngine.PlaySound(SoundID.Zombie21 with { Pitch = 1 }, NPC.position);
                        break;
                    case 2:
                        SoundEngine.PlaySound(SoundID.Zombie3 with { Pitch = .8f }, NPC.position);
                        break;
                }
            }
            switch (AIState)
            {
                case ActionState.Roll:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= .96f;

                    if (NPC.velocity.Length() < 2)
                    {
                        AIState = ActionState.Emerge;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.Emerge:
                    if (NPC.velocity.Y == 0)
                        NPC.velocity.X *= .96f;

                    NPC.rotation.SlowRotation(0, (float)Math.PI / 60);

                    if (NPC.ai[1]++ >= 60 || NPC.rotation == 0)
                    {
                        NPC.ai[1] = 0;
                        AIState = ActionState.Alert;
                        NPC.netUpdate = true;
                    }
                    break;
                case ActionState.Alert:
                    NPC.ai[1]--;

                    if (NPC.velocity.Y != 0)
                        NPC.DamageAttackers(0, 3);

                    if (NPC.Sight(attacker, 120, true, true) && NPC.ai[1] <= 0 && BaseAI.HitTileOnSide(NPC, 3))
                    {
                        NPC.velocity.X *= 2.4f;
                        NPC.velocity.Y = -Main.rand.NextFloat(2f, 5f);
                        NPC.ai[1] = Main.rand.Next(30, 61);
                        NPC.netUpdate = true;
                    }

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 12, attacker.Center.Y);
                    NPCHelper.HorizontallyMove(NPC, (attacker is NPC amalgam && amalgam.type == NPCType<BloodAmalgam>()) ? NPCHelper.RunAwayVector(NPC, attacker) : attacker.Center, 0.2f, 7f * GetMoveSpeed(), 18, 12, NPC.Center.Y > attacker.Center.Y, attacker);
                    break;
            }
        }

        public override bool? CanFallThroughPlatforms() => NPC.Redemption().fallDownPlatform;
        public override void FindFrame(int frameHeight)
        {
            if (!NPC.IsABestiaryIconDummy && (AIState is ActionState.Roll or ActionState.Emerge))
            {
                NPC.rotation += NPC.velocity.X * 0.07f;
                NPC.frame.Y = 0;
                return;
            }
            if (NPC.collideY || NPC.velocity.Y == 0)
            {
                NPC.rotation.SlowRotation(0, (float)Math.PI / 20);
                if (NPC.velocity.X == 0)
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y = frameHeight;
                }
                else
                {
                    if (NPC.frame.Y < frameHeight)
                        NPC.frame.Y = frameHeight;

                    NPC.frameCounter += NPC.velocity.X * 0.5f;
                    if (NPC.frameCounter is >= 3 or <= -3)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 9 * frameHeight)
                            NPC.frame.Y = frameHeight;
                    }
                }
            }
            else
            {
                NPC.rotation = -NPC.velocity.X * 0.07f;
                NPC.frame.Y = 9 * frameHeight;
            }
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            for (int i = 0; i < NPCID.Sets.TrailCacheLength[Type]; i++)
            {
                Vector2 oldPos = NPC.oldPos[i];
                spriteBatch.Draw(texture.Value, oldPos + NPC.Size / 2f - screenPos + new Vector2(0, NPC.gfxOffY), NPC.frame, NPC.GetAlpha(RedeColor.VlitchGlowColour with { A = 0 }) * 0.4f, NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);
            }

            spriteBatch.Draw(texture.Value, NPC.Center + new Vector2(0, 0) - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);
            return false;
        }
        public override bool CanHitNPC(NPC target) => NPC.velocity.Y != 0;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => NPC.velocity.Y != 0;
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.BloodGoober"))
            });
        }
    }
}