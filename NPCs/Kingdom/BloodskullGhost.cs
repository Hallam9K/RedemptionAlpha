using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.CrossMod;
using Redemption.Globals;
using Redemption.Projectiles;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Kingdom
{
    public class BloodskullGhost : ModRedeNPC
    {
        public float[] oldrot = new float[8];
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Blood Apparition");
            Main.npcFrameCount[NPC.type] = 4;
            NPCID.Sets.TrailCacheLength[NPC.type] = 8;
            NPCID.Sets.TrailingMode[NPC.type] = 1;
            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
            ElementID.NPCBlood[Type] = true;
            ElementID.NPCArcane[Type] = true;

            SpiritHelper.AddUndead(Type);
        }
        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 4000;
            NPC.damage = 90;
            NPC.defense = 0;
            NPC.knockBackResist = 1f;
            NPC.width = 32;
            NPC.height = 44;
            NPC.friendly = false;
            NPC.lavaImmune = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit49;
            NPC.DeathSound = SoundID.NPCDeath51;
            NPC.chaseable = false;
            NPC.alpha = 20;
            SpawnModBiomes = new int[1] { GetInstance<RuinedKingdomBiome>().Type };
            NPC.Redemption().visionRange = 700;
            NPC.Redemption().EvEDamageScale = 10;
        }
        public override void ModifyTypeName(ref string typeName)
        {
            if (NPC.ai[3] != -1)
                typeName = Main.player[(int)NPC.ai[3]].name + "'s Blood Apparition";
        }
        public override void AI()
        {
            Player player2 = Main.player[(int)NPC.ai[0]];
            Player player = Main.player[NPC.target];
            if (NPC.target < 0 || NPC.target >= 255 || player.dead || !player.active)
                NPC.TargetClosest();
            for (int k = 0; k < Main.maxNPCs; k++)
            {
                NPC npc2 = Main.npc[k];
                if (!npc2.active || npc2.type != NPCType<BloodskullGhost>() || npc2.ai[0] != player2.whoAmI || npc2.whoAmI >= NPC.whoAmI)
                    continue;

                NPC.ai[1] = 10;
            }
            Lighting.AddLight(NPC.Center, .6f * NPC.Opacity, .1f * NPC.Opacity, .1f * NPC.Opacity);
            NPC.LookByVelocity();
            switch (NPC.ai[1])
            {
                case 10:
                    NPC.alpha += 5;
                    NPC.velocity *= .92f;
                    if (NPC.alpha >= 255)
                    {
                        for (int i = 0; i < 18; i++)
                        {
                            int dustIndex = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.LifeDrain, 0f, 0f, 100, default, 2f);
                            Main.dust[dustIndex].velocity *= 3f;
                        }
                        NPC.active = false;
                    }
                    break;
                case 0:
                    if (!player.dead && player.active && NPC.ai[1] is 0 && NPC.Sight(player, NPC.GetVisionRange(player), false, true, true))
                    {
                        NPC.ai[1] = 1;
                        NPC.netUpdate = true;
                    }
                    break;
                case 1:
                    NPC.chaseable = true;
                    if (player.dead || !player.active)
                    {
                        NPC.velocity *= 0f;
                        NPC.ai[1] = 0;
                        NPC.ai[2] = 0;
                        break;
                    }
                    if (NPC.ai[2] == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Zombie83, NPC.position);
                        int steps = 10;
                        for (int i = 0; i < steps; i++)
                        {
                            Dust dust = Dust.NewDustDirect(Vector2.Lerp(NPC.Center, player.Center, (float)i / steps), 2, 2, DustID.LifeDrain, Scale: 2);
                            dust.velocity *= 0f;
                        }
                        NPC.ai[2] = 1;
                    }
                    NPC.Move(player.Center, 20, 80);
                    if (Main.rand.NextBool(600))
                        SoundEngine.PlaySound(SoundID.Zombie82, NPC.position);
                    if (NPC.DistanceSQ(player.Center) > 80 * 80 && NPC.ai[2] < 100)
                    {
                        NPC.ai[2]++;
                        if (NPC.ai[2] > 80)
                            NPC.ai[2] = 100;
                    }
                    if (NPC.ai[2] >= 100)
                    {
                        if (NPC.ai[2]++ % 15 == 0)
                            Shoot(NPC.Center, ProjectileType<BloodskullGhost_Shard>(), (int)(NPC.damage * .9f), RedeHelper.PolarVector(12, (NPC.Center - player.Center).ToRotation()), SoundID.Item101);
                        if (NPC.ai[2] > 145)
                            NPC.ai[2] = 1;
                    }
                    break;
            }
            NPC.position.Y += (float)Math.Sin(NPC.localAI[0]++ / 15) / 3;
            for (int k = NPC.oldPos.Length - 1; k > 0; k--)
                oldrot[k] = oldrot[k - 1];
            oldrot[0] = NPC.rotation;
        }
        public override void FindFrame(int frameHeight)
        {
            NPC.rotation = NPC.velocity.X * 0.07f;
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
            if (NPC.ai[1] is 0)
                NPC.ai[1] = 1;
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 18; i++)
                {
                    int dustIndex = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.LifeDrain, 0f, 0f, 100, default, 2f);
                    Main.dust[dustIndex].velocity *= 3f;
                }
            }
        }
        public override bool CheckActive() => NPC.ai[1] is -1;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = TextureAssets.Npc[Type].Value;
            Texture2D trail = Request<Texture2D>(Texture + "_Glow").Value;
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            spriteBatch.End();
            spriteBatch.BeginAdditive();

            for (int i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
            {
                Vector2 oldPos = NPC.oldPos[i];
                spriteBatch.Draw(trail, oldPos + NPC.Size / 2f - screenPos + new Vector2(0, NPC.gfxOffY), NPC.frame, NPC.GetAlpha(RedeColor.VlitchGlowColour) * 0.4f, oldrot[i], NPC.frame.Size() / 2f, NPC.scale, effects, 0f);
            }

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.NonPremultiplied, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);

            spriteBatch.Draw(texture, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);

            spriteBatch.End();
            spriteBatch.BeginDefault();
            return false;
        }
    }
    public class BloodskullGhost_Shard : ModRedeProjectile
    {
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Blood Shard");
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjBlood[Type] = true;
            ElementID.ProjArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 18;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 200;
        }
        public override void AI()
        {
            if (++Projectile.frameCounter >= 3)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 4)
                    Projectile.frame = 0;
            }
            Projectile.velocity = Projectile.velocity.RotatedBy(Main.rand.NextFloat(-1f, 1f));
            Lighting.AddLight(Projectile.Center, 0.7f * Projectile.Opacity, 0f, 0f);
            Projectile.rotation = Projectile.velocity.ToRotation() + 1.57f;
            if (Projectile.timeLeft > 120)
                Projectile.velocity *= 0.96f;
            else
                Projectile.velocity *= 1.04f;
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info) => Projectile.Kill();
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item27, Projectile.position);
            for (int i = 0; i < 10; i++)
                Dust.NewDust(new Vector2(Projectile.position.X, Projectile.position.Y), Projectile.width, Projectile.height, DustID.LifeDrain, Scale: 1.2f);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 drawOrigin = new(TextureAssets.Projectile[Type].Value.Width * 0.5f, Projectile.height * 0.5f);
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                Color color = Projectile.GetAlpha(RedeColor.VlitchGlowColour) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(TextureAssets.Projectile[Type].Value, drawPos, null, color, Projectile.rotation, drawOrigin, Projectile.scale, 0, 0);
            }
            return true;
        }
    }
}