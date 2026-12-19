using Microsoft.Xna.Framework.Graphics;
using Redemption.Biomes;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Items.Placeable.Trophies;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Soulless.VV
{
    public class VV_KingPuppet : ModRedeNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 10;

            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Inorganic);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffType<BlackenedHeartDebuff>()] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.NPCBestiaryDrawModifiers value = new()
            {
                Position = new Vector2(0, -46),
                PortraitPositionYOverride = -46
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 35000;
            NPC.damage = 120;
            NPC.defense = 40;
            NPC.knockBackResist = 0f;
            NPC.width = 52;
            NPC.height = 72;
            NPC.lavaImmune = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.dontTakeDamage = true;
            NPC.HitSound = SoundID.NPCHit48;
            NPC.DeathSound = SoundID.NPCDeath50;
            if (!NPC.IsABestiaryIconDummy)
                NPC.alpha = 255;
            NPC.behindTiles = true;
            SpawnModBiomes = new int[1] { GetInstance<SoullessBiome>().Type };
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ItemType<KingPuppetFigurine>()));
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            int associatedNPCType = NPCType<VoidVentriloquist>();
            bestiaryEntry.UIInfoProvider = new CommonEnemyUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[associatedNPCType], quickUnlock: true);

            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.KingPuppet"))
            });
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.6f * balance);
            NPC.damage = (int)(NPC.damage * 0.6f);
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 30; i++)
                {
                    int dustIndex2 = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<VoidFlame>(), Scale: 2);
                    Main.dust[dustIndex2].velocity *= 3f;
                }
            }
        }
        public override bool CanHitNPC(NPC target) => false;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override void AI()
        {
            Lighting.AddLight(NPC.Center, .2f * NPC.Opacity, .2f * NPC.Opacity, .2f * NPC.Opacity);

            NPC host = Main.npc[(int)NPC.ai[3]];
            if (!host.active || host.type != NPCType<VoidVentriloquist>() || host.ai[2] > 4 || host.ai[0] != 7)
            {
                NPC.alpha += 5;
                if (NPC.alpha >= 255)
                    NPC.active = false;
                return;
            }
            int extend = 4;
            Rectangle newRect = new((int)NPC.Center.X - 20, (int)NPC.Center.Y + 18, 32 + extend, 62);
            if (NPC.spriteDirection == 1)
                newRect.X += extend;

            NPC.target = host.target;
            Player player = Main.player[NPC.target];
            NPC.LookAtEntity(player);

            switch (NPC.ai[0])
            {
                default:
                    NPC.position.Y += 1;
                    if (NPC.alpha > 0)
                        NPC.alpha -= 2;

                    if (NPC.Center.Y >= VoidVentriloquist.TheatreZone.Center.Y - 90)
                    {
                        NPC.alpha = 0;
                        NPC.ai[0] = 1;
                        NPC.netUpdate = true;
                    }
                    break;
                case 1:
                    if (host.ai[2] == 4)
                    {
                        NPC.dontTakeDamage = false;
                        NPC.ai[1] = 0;
                        NPC.ai[0] = 2;
                        NPC.netUpdate = true;
                    }
                    break;
                case 2:
                    if (host.ai[1] > 0)
                    {
                        NPC.dontTakeDamage = true;
                        NPC.ai[1] = 0;
                        NPC.ai[0] = 4;
                        NPC.netUpdate = true;
                    }

                    if (NPC.ai[2] == 0)
                    {
                        Point p = VoidVentriloquist.TheatreZone.Center + new Point(60, -20);
                        if (NPC.DistanceSQ(p.ToVector2()) < 50 * 50)
                            NPC.ai[2] = 1;
                        NPC.Move(p.ToVector2(), 3);
                    }
                    else
                    {
                        Point p = VoidVentriloquist.TheatreZone.Center + new Point(60, -230);
                        if (NPC.DistanceSQ(p.ToVector2()) < 50 * 50)
                            NPC.ai[2] = 0;
                        NPC.Move(p.ToVector2(), 3);
                    }
                    if (NPC.ai[1]++ >= 180)
                    {
                        NPC.ai[1] = 0;
                        NPC.ai[0] = 3;
                        NPC.netUpdate = true;
                    }
                    break;
                case 3:
                    if (host.ai[1] > 0)
                    {
                        NPC.dontTakeDamage = true;
                        NPC.ai[1] = 0;
                        NPC.ai[0] = 4;
                        NPC.netUpdate = true;
                        break;
                    }

                    NPC.velocity.Y *= .85f;
                    NPC.velocity.X *= .95f;
                    if (NPC.frame.Y == 6)
                    {
                        int extend2 = -14;
                        Rectangle newRect2 = new((int)NPC.Center.X - 46, (int)NPC.Center.Y + 44, 46 + extend2, 12);
                        if (NPC.spriteDirection == 1)
                            newRect2.X += newRect2.Width - (extend2 * 2);
                        DamageInHitbox(newRect2, NPC.damage);

                        SoundEngine.PlaySound(SoundID.Item1 with { Pitch = .1f }, NPC.position);
                        NPC.velocity = NPC.DirectionTo(player.Center) * 6;
                    }
                    if (NPC.frame.Y == 5 && NPC.frameCounter == 0 && Main.rand.NextBool(3))
                        NPC.frameCounter = -33;
                    if (NPC.ai[1]++ >= 120)
                    {
                        NPC.ai[1] = 0;
                        NPC.ai[0] = 2;
                        NPC.netUpdate = true;
                    }
                    break;
                case 4:
                    NPC.spriteDirection = 1;
                    NPC.velocity *= .9f;
                    break;
                case 5:
                    NPC.velocity.Y += .3f;
                    NPC.rotation += NPC.velocity.X / 60;
                    NPC.alpha += 5;
                    if (NPC.alpha >= 255)
                        NPC.active = false;
                    break;
            }
            if (NPC.ai[0] is 2 or 3)
                DamageInHitbox(newRect, NPC.damage);
        }
        public override bool CheckDead()
        {
            if (NPC.ai[0] != 5)
            {
                NPC.NPCLoot();
            }
            NPC.life = 1;
            NPC.ai[0] = 5;
            NPC.ai[1] = 0;
            NPC.dontTakeDamage = true;
            NPC.netUpdate = true;
            return false;
        }
        int crossFrame;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            Asset<Texture2D> cross = TextureAssets.Npc[NPCType<SoullessMarionette_Cross>()];
            Rectangle rect = texture.Frame(1, 10, 0, NPC.frame.Y);
            Rectangle crossRect = cross.Frame(1, 4, 0, crossFrame);
            Vector2 origin = rect.Size() / 2;
            Vector2 crossOrigin = crossRect.Size() / 2;
            Vector2 pos = NPC.Center;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;


            spriteBatch.Draw(texture.Value, pos + new Vector2(13 * NPC.spriteDirection, 50) - screenPos, rect, NPC.GetAlpha(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
            if (NPC.ai[0] < 5)
                spriteBatch.Draw(cross.Value, pos - screenPos, crossRect, NPC.GetAlpha(drawColor), NPC.rotation, crossOrigin, NPC.scale, effects, 0);

            //spriteBatch.Draw(TextureAssets.BlackTile.Value, newRect.TopLeft() - Main.screenPosition, newRect, Color.Red * .5f);
            //spriteBatch.Draw(TextureAssets.BlackTile.Value, newRect2.TopLeft() - Main.screenPosition, newRect2, Color.Red * .5f);
            return false;
        }
        public override void FindFrame(int frameHeight)
        {
            if (NPC.ai[0] == 3)
            {
                if (NPC.frame.Y < 4)
                    NPC.frame.Y = 4;

                if (++NPC.frameCounter >= 7)
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y++;
                    if (NPC.frame.Y > 9)
                        NPC.frame.Y = 4;

                    crossFrame++;
                    if (crossFrame > 3)
                        crossFrame = 0;
                }
                return;
            }
            if (++NPC.frameCounter >= 7)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y++;
                if (NPC.frame.Y > 3)
                    NPC.frame.Y = 0;

                crossFrame++;
                if (crossFrame > 3)
                    crossFrame = 0;
            }
        }
    }
}