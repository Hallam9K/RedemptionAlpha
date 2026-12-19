using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Textures;
using Redemption.Tiles.Furniture.Shade;
using Redemption.UI.ChatUI;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Soulless.VV
{
    public class VV_PuppetCage : ModNPC
    {
        public override void SetStaticDefaults()
        {
            NPCID.Sets.DontDoHardmodeScaling[Type] = true;
            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 4000;
            NPC.damage = 0;
            NPC.defense = 0;
            NPC.knockBackResist = 0f;
            NPC.width = 48;
            NPC.height = 78;
            NPC.lavaImmune = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.dontTakeDamage = true;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath6;
            NPC.dontTakeDamage = true;
            NPC.behindTiles = true;
            NPC.alpha = 255;
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                if (Main.netMode == NetmodeID.Server)
                    return;

                Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/VV_PuppetCageGore1").Type, 1);
                Gore.NewGore(NPC.GetSource_FromThis(), NPC.position, NPC.velocity, Find<ModGore>("Redemption/VV_PuppetCageGore2").Type, 1);
            }
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override bool CanHitNPC(NPC target) => false;

        public readonly Vector2 modifier = new(0, -380);
        public override void AI()
        {
            Lighting.AddLight(NPC.Center, .5f * NPC.Opacity, .5f * NPC.Opacity, .5f * NPC.Opacity);
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            NPC host = Main.npc[(int)NPC.ai[3]];
            if (!host.active || host.type != NPCType<VoidVentriloquist>() || host.ai[0] != 7)
            {
                NPC.alpha += 20;
                if (NPC.alpha >= 255)
                    NPC.active = false;
                return;
            }
            Player player = Main.player[host.target];

            switch (NPC.ai[0])
            {
                default:
                    if (NPC.ai[1] == 0)
                    {
                        tileOrigin = NPC.Center;
                        NPC.ai[1] = 1;
                    }
                    if (NPC.alpha > 0)
                        NPC.alpha -= 2;

                    NPC.position.Y += 1;
                    if (NPC.Center.Y >= VoidVentriloquist.TheatreZone.Center.Y - 110)
                    {
                        NPC.alpha = 0;

                        NPC.ai[1] = 0;
                        NPC.ai[0] = 1;
                        NPC.netUpdate = true;
                    }
                    break;
                case 1:
                    if (host.ai[2] == 4)
                    {
                        NPC.ai[1] = 0;
                        NPC.ai[0] = 2;
                        NPC.netUpdate = true;
                    }
                    break;
                case 2:
                    if (host.ai[2] > 4)
                    {
                        CageBreak();
                        NPC.behindTiles = false;
                        NPC.ai[1] = 0;
                        NPC.ai[0] = 4;
                        NPC.netUpdate = true;
                        break;
                    }
                    NPC.position.Y += .2f;

                    if (NPC.ai[1]++ == 180)
                    {
                        string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.VV.Princess12");
                        Dialogue d1 = new(host, s1, Color.GhostWhite, Color.DarkSlateGray, VoidVentriloquist.voice2, .05f, 2f, .5f, true, bubble: VoidVentriloquist.Bubble, modifier: modifier);
                        ChatUI.Display();
                        ChatUI.Add(d1);
                    }

                    if (NPC.Center.Y >= VoidVentriloquist.TheatreZone.Center.Y + 100)
                    {
                        host.ai[1] = 1;
                        host.netUpdate = true;

                        NPC.velocity.Y -= 9f;
                        NPC.velocity.X += 4f;

                        SoundEngine.PlaySound(SoundID.Item37 with { Pitch = -1f }, NPC.position);
                        CageBreak();

                        NPC.behindTiles = false;
                        NPC.ai[0] = 3;
                        NPC.netUpdate = true;
                    }
                    break;
                case 3:
                    NPC.velocity.Y += .3f;
                    NPC.rotation += NPC.velocity.X / 60;
                    if (NPC.alpha++ >= 255)
                        NPC.active = false;
                    break;
                case 4:
                    NPC.LookAtEntity(player);
                    if (NPC.ai[1]++ >= 120)
                        NPC.MoveToVector2(VoidVentriloquist.TheatreZone.Center.ToVector2() + new Vector2(-20, 8), 3);
                    if (NPC.ai[1] == 240)
                        EmoteBubble.NewBubble(EmoteID.EmotionLove, new WorldUIAnchor(NPC), 180);
                    break;
            }
        }
        void CageBreak()
        {
            SoundEngine.PlaySound(CustomSounds.ChainHit, NPC.position);

            if (Main.netMode != NetmodeID.Server)
            {
                int steps = (int)NPC.Distance(tileOrigin) / 44;
                for (int i = 0; i < steps; i++)
                {
                    bool c = i % 2 == 0;
                    int gore = c ? Find<ModGore>("Redemption/VV_PuppetCageGore4").Type : Find<ModGore>("Redemption/VV_PuppetCageGore3").Type;
                    int width = c ? 12 : 28;
                    Gore.NewGore(NPC.GetSource_FromAI(), Vector2.Lerp(NPC.Center, tileOrigin, (float)i / steps) - new Vector2(width / 2, 0), Vector2.Zero, gore, 1);
                }

                Gore.NewGore(NPC.GetSource_FromAI(), NPC.position, NPC.velocity / 3, Find<ModGore>("Redemption/VV_PuppetCageGore1").Type, 1);
                Gore.NewGore(NPC.GetSource_FromAI(), NPC.BottomLeft - new Vector2(0, 40), NPC.velocity / 3, Find<ModGore>("Redemption/VV_PuppetCageGore2").Type, 1);
            }
        }
        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter >= 7)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y++;
                if (NPC.frame.Y > 3)
                    NPC.frame.Y = 0;
            }
        }
        private Vector2 tileOrigin;

        Asset<Texture2D> puppetDress;
        Asset<Texture2D> cageBack;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            Asset<Texture2D> puppet = TextureAssets.Npc[NPCType<SoullessMarionette_Doll>()];
            Asset<Texture2D> chain = TextureAssets.Tile[TileType<GiantShadesteelChainTile>()];
            puppetDress ??= Request<Texture2D>("Redemption/NPCs/Soulless/VV/SoullessMarionette_Doll_Princess");
            cageBack ??= Request<Texture2D>("Redemption/NPCs/Soulless/VV/VV_PuppetCage_Back");
            Rectangle rect = puppet.Frame(1, 4, 0, NPC.frame.Y);
            Vector2 origin = rect.Size() / 2;
            Vector2 pos = NPC.Center;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            bool noCage = NPC.ai[0] < 3;
            if (noCage)
            {
                Vector2 anchorPos = tileOrigin;
                Vector2 HeadPos = NPC.Center - new Vector2(0, 0);
                Rectangle sourceRectangle = new(0, 0, chain.Value.Width / 2, chain.Value.Height);
                Vector2 chainOrigin = chain.Value.Size() / 4;
                float num1 = chain.Value.Height;
                Vector2 vector2_4 = anchorPos - HeadPos;
                float rotation = (float)Math.Atan2(vector2_4.Y, vector2_4.X) - 1.57f;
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
                        HeadPos += vector2_1 * (num1 - 2);
                        vector2_4 = anchorPos - HeadPos;
                        Color color = Lighting.GetColor((int)HeadPos.X / 16, (int)(HeadPos.Y / 16));
                        spriteBatch.Draw(chain.Value, HeadPos - screenPos, new Rectangle?(sourceRectangle), NPC.GetAlpha(color), rotation, chainOrigin, 1, SpriteEffects.None, 0);
                    }
                }
            }

            if (noCage)
                spriteBatch.Draw(cageBack.Value, pos - Main.screenPosition, null, NPC.GetAlpha(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, 0, 0);
            spriteBatch.Draw(puppet.Value, pos - new Vector2(0, 17) - Main.screenPosition, rect, NPC.GetAlpha(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
            spriteBatch.Draw(puppetDress.Value, pos - new Vector2(0, 17) - Main.screenPosition, rect, NPC.GetAlpha(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
            if (noCage)
                spriteBatch.Draw(texture.Value, pos - Main.screenPosition, null, NPC.GetAlpha(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, 0, 0);

            Asset<Texture2D> spotlight = TextureAssets.Projectile[ProjectileType<VV_Spotlight>()];
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();

            Main.EntitySpriteDraw(spotlight.Value, NPC.Center - Main.screenPosition, null, NPC.GetAlpha(Color.White) * 0.25f, 0, spotlight.Size() / 2, NPC.scale * .9f, 0, 0);
            Main.EntitySpriteDraw(spotlight.Value, NPC.Center - Main.screenPosition, null, NPC.GetAlpha(Color.White) * 0.2f, 0, spotlight.Size() / 2, NPC.scale * 1.4f, 0, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}