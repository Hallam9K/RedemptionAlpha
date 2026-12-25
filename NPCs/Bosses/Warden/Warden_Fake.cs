using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bosses.Warden
{
    [AutoloadBossHead]
    public class Warden_Fake : ModNPC
    {
        public override string Texture => "Redemption/NPCs/Bosses/Warden/Warden";
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 4;
            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 260000;
            NPC.damage = 130;
            NPC.defense = 0;
            NPC.knockBackResist = 0f;
            NPC.width = 72;
            NPC.height = 102;
            NPC.lavaImmune = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.alpha = 255;
            NPC.dontTakeDamage = true;
            NPC.netAlways = true;
            NPC.HitSound = SoundID.NPCHit49;
            NPC.DeathSound = SoundID.NPCDeath51;
            NPC.chaseable = false;
            NPC.boss = true;
            NPC.BossBar = Main.BigBossProgressBar.NeverValid;
            if (!Main.dedServ)
                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossSoulless");
        }
        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * 0.6f * balance);
            NPC.damage = (int)(NPC.damage * 0.6f);
        }
        public override bool CheckActive()
        {
            NPC real = Main.npc[(int)NPC.ai[0]];
            Player player = Main.player[NPC.target];
            if (!player.active || player.dead || real.ai[0] != 3 || real.ai[2] >= 3)
                return true;
            else
                return player.DistanceSQ(NPC.Center) > 3000 * 3000;
        }
        public Vector2 MoveVector2;
        public Vector2 vector;
        public int floatTimer;
        public int frameCounters;
        NPC clearCheck;
        public override void AI()
        {
            NPC.position.Y += (float)Math.Sin(NPC.localAI[0]++ / 15) / 3;
            Player player = Main.player[NPC.target];
            if (NPC.target < 0 || NPC.target >= 255 || player.dead || !player.active)
                NPC.TargetClosest(true);
            if (NPC.DespawnHandler(1, 10))
                return;
            int boss = (int)NPC.ai[0];
            if (boss < 0 || boss >= 200 || (Main.npc[boss].type != NPCType<Warden>() && Main.npc[boss].type != NPCType<Warden_Echo>()))
                NPC.active = false;

            NPC real = Main.npc[boss];
            NPC.lifeMax = real.lifeMax;
            NPC.life = real.life;
            NPC.defense = real.defense;
            if (real.ai[0] != 3 || real.ai[2] >= 3)
            {
                NPC.dontTakeDamage = true;
                NPC.alpha += 10;
                if (NPC.alpha >= 255)
                    NPC.active = false;
                return;
            }
            if (NPC.alpha <= 0)
                NPC.dontTakeDamage = false;
            else
                NPC.dontTakeDamage = true;
            switch (NPC.ai[2])
            {
                case 0:
                    if ((real.ModNPC is Warden warden && warden.finalPhase) || (real.ModNPC is Warden_Echo wardenEcho && wardenEcho.finalPhase))
                    {
                        if (!Main.dedServ)
                            Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossSoulless2");

                        while (NPC.ai[3] == real.ai[3] || NPC.ai[3] == 0)
                            NPC.ai[3] = Warden_FacesFront2.FalseMaskChoice();
                    }
                    else
                        NPC.ai[3] = Main.rand.Next(7);

                    NPC.Shoot(NPC.Center, ProjectileType<WardenBall_Fake>(), 0, Vector2.Zero, NPC.whoAmI);
                    NPC.ai[2] = 1;
                    NPC.netUpdate = true;
                    break;
                case 1:
                    NPC.LookAtEntity(player);
                    NPC.alpha -= 2;
                    if (NPC.alpha <= 0)
                    {
                        NPC.ai[2] = 2;
                        NPC.netUpdate = true;
                    }
                    break;
                case 2:
                    if (ArenaSystem.ArenaPlayerIDs.Contains(Main.LocalPlayer.whoAmI) && Main.LocalPlayer.DistanceSQ(NPC.Center) <= 200f * 200f)
                    {
                        Main.LocalPlayer.RedemptionSubworld().forceZoom = true;
                    }
                    break;
            }
            for (int p = 0; p < Main.maxNPCs; p++)
            {
                clearCheck = Main.npc[p];
                if (!clearCheck.active || clearCheck.whoAmI == NPC.whoAmI || (clearCheck.type != NPCType<Warden>() && clearCheck.type != NPCType<Warden_Echo>() && clearCheck.type != Type) || !NPC.Hitbox.Intersects(clearCheck.Hitbox))
                    continue;

                NPC.Center = Warden.PosPick();
                NPC.ai[1] = 1;
            }
        }
        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter >= 5)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y >= 4 * frameHeight)
                    NPC.frame.Y = 0;
            }
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            NPC real = Main.npc[(int)NPC.ai[0]];
            if (hit.Damage > 1 && real.ai[2] < 3 && real.ai[0] is 3)
            {
                real.ai[2] = 3;
                real.netUpdate = true;
            }
        }
        public override Color? GetAlpha(Color drawColor)
        {
            if (NPC.type == NPCType<Warden_Echo>())
                return Color.White * NPC.Opacity;
            return drawColor * NPC.Opacity;
        }
        public float drawTimer;
        private Asset<Texture2D> faces;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (NPC.ai[0] is -1)
                return false;
            NPC real = Main.npc[(int)NPC.ai[0]];

            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            faces ??= Request<Texture2D>(Texture + "_FalseFaces");
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            if ((real.ModNPC is Warden warden && warden.finalPhase) || (real.ModNPC is Warden_Echo wardenEcho && wardenEcho.finalPhase))
                RedeDraw.DrawTreasureBagEffect(spriteBatch, texture.Value, ref drawTimer, NPC.Center - screenPos, NPC.frame, NPC.GetAlpha(RedeColor.COLOR_GLOWPULSE), NPC.rotation, NPC.frame.Size() / 2, NPC.scale + .1f, effects);

            if (NPC.type == NPCType<Warden_Echo_Fake>())
            {
                int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.WispDye);
                spriteBatch.End();
                spriteBatch.BeginAdditive(true);
                GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);
            }
            spriteBatch.Draw(texture.Value, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);
            if (NPC.type == NPCType<Warden_Echo_Fake>())
            {
                spriteBatch.End();
                spriteBatch.BeginDefault();
            }

            if ((real.ModNPC is Warden warden2 && warden2.finalPhase) || (real.ModNPC is Warden_Echo wardenEcho2 && wardenEcho2.finalPhase))
            {
                Vector2 maskCenter = new(NPC.Center.X + (5 * NPC.spriteDirection), NPC.Center.Y - 35);
                int height = Warden.falseFaces.Height() / 27;
                int y = height * ((int)NPC.ai[3] - 1);
                spriteBatch.Draw(Warden.falseFaces.Value, maskCenter - screenPos, new Rectangle?(new Rectangle(0, y, Warden.falseFaces.Width(), height)), NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, new Vector2(Warden.falseFaces.Width() / 2f, height / 2f), NPC.scale, effects, 0f);
            }
            else
            {
                Vector2 maskCenter = new(NPC.Center.X + (5 * NPC.spriteDirection), NPC.Center.Y - 35);
                int height = faces.Height() / 7;
                int y = height * (int)NPC.ai[3];
                spriteBatch.Draw(faces.Value, maskCenter - screenPos, new Rectangle?(new Rectangle(0, y, faces.Width(), height)), NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, new Vector2(faces.Width() / 2f, height / 2f), NPC.scale, effects, 0f);
            }
            return false;
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
    }
    [AutoloadBossHead]
    public class Warden_Echo_Fake : Warden_Fake
    {
        public override string Texture => "Redemption/NPCs/Bosses/Warden/Warden";
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 4;
            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
    }
}