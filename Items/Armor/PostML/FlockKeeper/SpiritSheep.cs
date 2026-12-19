using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.NPCs;
using Redemption.Particles;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace Redemption.Items.Armor.PostML.FlockKeeper
{
    public class SpiritSheep : ModRedeNPC
    {
        public enum ActionState
        {
            Idle,
            Alert,
            Retreat
        }
        public ActionState AIState
        {
            get => (ActionState)NPC.ai[0];
            set => NPC.ai[0] = (int)value;
        }
        public ref float AITimer => ref NPC.ai[1];
        public ref float TimerRand => ref NPC.ai[2];

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 15;
            NPCID.Sets.TrailCacheLength[NPC.type] = 5;
            NPCID.Sets.TrailingMode[NPC.type] = 1;

            NPCID.Sets.UsesNewTargetting[Type] = true;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);

            ElementID.NPCArcane[Type] = true;
        }
        public override void SetDefaults()
        {
            NPC.friendly = true;
            NPC.aiStyle = -1;
            NPC.lavaImmune = true;
            NPC.width = 34;
            NPC.height = 32;
            NPC.damage = 200;
            NPC.defense = 0;
            NPC.lifeMax = 1000;
            NPC.HitSound = SoundID.NPCHit3;
            NPC.DeathSound = SoundID.NPCDeath15;
            NPC.knockBackResist = 0f;
            NPC.ShowNameOnHover = false;
            NPC.Redemption().friendlyFixedProjDamage = true;
        }

        public override bool SpecialNPCTargets(NPC target) => !target.friendly;
        public override bool CheckActive() => false;

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 20; i++)
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.DungeonSpirit, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);
            }
            Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustID.DungeonSpirit, NPC.velocity.X * 0.5f, NPC.velocity.Y * 0.5f);
        }
        public override void ModifyTypeName(ref string typeName)
        {
            if (NPC.ai[3] != -1)
                typeName = Main.player[(int)NPC.ai[3]].name + "'s " + Lang.GetNPCNameValue(Type);
        }
        public override void AI()
        {
            Player player = Main.player[(int)NPC.ai[3]];
            Entity attacker = Attacker();
            if (!player.active || player.dead || !CheckActive(player))
                NPC.SimpleStrikeNPC(9999, 1);

            NPC.LookByVelocity();

            Lighting.AddLight(NPC.Center, .3f * NPC.Opacity, .3f * NPC.Opacity, .4f * NPC.Opacity);
            switch (AIState)
            {
                case ActionState.Idle:
                    NPC.noGravity = false;

                    if (player.HasMinionAttackTargetNPC)
                    {
                        NPC.target = Main.npc[player.MinionAttackTargetNPC].WhoAmIToTargettingIndex;
                        AITimer = 0;
                        AIState = ActionState.Alert;
                        NPC.netUpdate = true;
                        break;
                    }

                    if (NPC.velocity.X == 0 || NPC.DistanceSQ(player.Center) >= 800 * 800)
                        AITimer++;

                    // Swag through tiles
                    if (AITimer >= 10)
                    {
                        if (NPC.velocity.Y == 0 || BaseAI.HitTileOnSide(NPC, 3, false) || Collision.SolidCollision(NPC.position, NPC.width, NPC.height))
                        {
                            NPC.noTileCollide = true;
                            NPC.velocity = NPC.GetArcVel(player.Center, .3f, 20, 300, 10);
                        }

                        if (!Collision.SolidCollision(NPC.position - new Vector2(16), NPC.width + 8, NPC.height + 8))
                            AITimer = 0;
                    }
                    else
                        NPC.noTileCollide = false;

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, (moveTo.Y - 32) * 16);
                    if (player.DistanceSQ(NPC.Center) >= 100 * 100)
                        NPCHelper.HorizontallyMove(NPC, player.Center, 0.2f, 5f * GetMoveSpeed(), 24, 24, NPC.Center.Y > player.Center.Y * 16, player);

                    float overlapVelocity = 0.4f;
                    foreach (NPC other in Main.ActiveNPCs)
                    {
                        if (other.whoAmI != NPC.whoAmI && other.type == NPC.type && Math.Abs(NPC.position.X - other.position.X) + Math.Abs(NPC.position.Y - other.position.Y) < NPC.width + 20)
                        {
                            if (NPC.position.X < other.position.X)
                                NPC.velocity.X -= overlapVelocity;
                            else
                                NPC.velocity.X += overlapVelocity;
                        }
                    }
                    break;
                case ActionState.Alert:
                    if (!player.HasMinionAttackTargetNPC || NPC.HasPlayerTarget || !NPC.HasValidTarget)
                    {
                        AITimer = 0;
                        AIState = ActionState.Idle;
                        NPC.netUpdate = true;
                        break;
                    }
                    NPC.LookAtEntity(attacker);

                    NPC.DamageAnyAttackers(0, 4);

                    if (NPC.velocity.X == 0 || NPC.DistanceSQ(attacker.Center) >= 800 * 800)
                        AITimer++;

                    // Swag through tiles
                    if (AITimer >= 10)
                    {
                        if (NPC.velocity.Y == 0 || BaseAI.HitTileOnSide(NPC, 3, false) || Collision.SolidCollision(NPC.position, NPC.width, NPC.height))
                        {
                            NPC.noTileCollide = true;
                            NPC.velocity = NPC.GetArcVel(attacker.Center, .3f, 20, 300, 10);
                        }

                        if (!Collision.SolidCollision(NPC.position - new Vector2(16), NPC.width + 8, NPC.height + 8))
                            AITimer = 0;
                    }
                    else
                        NPC.noTileCollide = false;

                    NPC.PlatformFallCheck(ref NPC.Redemption().fallDownPlatform, 20, (moveTo.Y - 32) * 16);
                    if (player.DistanceSQ(NPC.Center) >= 100 * 100)
                        NPCHelper.HorizontallyMove(NPC, attacker.Center, 0.5f, 10f * GetMoveSpeed(), 40, 40, NPC.Center.Y > attacker.Center.Y * 16, attacker);

                    if (NPC.velocity.Y == 0 && NPC.velocity.X != 0)
                    {
                        NPC.velocity.Y -= Main.rand.NextFloat(2, 6);
                    }
                    break;
                case ActionState.Retreat:
                    NPC.noGravity = true;
                    NPC.noTileCollide = true;

                    if (player.DistanceSQ(NPC.Center) >= 150 * 150)
                        NPC.Move(player.Center, 20, 20);

                    if (AITimer++ % 30 == 0 && NPC.life < NPC.lifeMax)
                    {
                        NPC.life += 50;
                        NPC.HealEffect(50);
                    }
                    if (NPC.life >= NPC.lifeMax)
                    {
                        NPC.life = NPC.lifeMax;
                    }
                    break;
            }
            NPC.alpha += Main.rand.Next(-10, 11);
            if (AIState == ActionState.Alert)
                NPC.alpha = (int)MathHelper.Clamp(NPC.alpha, 20, 60);
            else
                NPC.alpha = (int)MathHelper.Clamp(NPC.alpha, 100, 160);

            if (Main.myPlayer == player.whoAmI && NPC.DistanceSQ(player.Center) > 2000 * 2000)
            {
                NPC.Center = player.Center;
                NPC.velocity *= 0.1f;
                NPC.netUpdate = true;
            }

            if (!Main.rand.NextBool(80))
                return;
            RedeParticleManager.CreateSpiritParticle(NPC.RandAreaInEntity(), RedeHelper.Spread(2), 0.5f, Main.rand.Next(30, 61));
        }
        public static bool CheckActive(Player owner)
        {
            if (!owner.GetModPlayer<FlockKeeper_Player>().Active)
                return false;
            return true;
        }

        public override bool? CanFallThroughPlatforms() => NPC.Redemption().fallDownPlatform;
        public override void FindFrame(int frameHeight)
        {
            if (AIState == ActionState.Retreat)
            {
                NPC.rotation += NPC.velocity.X * 0.05f;
                if (NPC.frame.Y < 10 * frameHeight)
                    NPC.frame.Y = 10 * frameHeight;

                if (++NPC.frameCounter >= 5)
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y += frameHeight;
                    if (NPC.frame.Y > 14 * frameHeight)
                        NPC.frame.Y = 10 * frameHeight;
                }
                return;
            }
            NPC.rotation = 0;
            if (NPC.collideY || NPC.velocity.Y == 0)
            {
                if (NPC.velocity.X == 0)
                {
                    if (++NPC.frameCounter >= 7)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 5 * frameHeight)
                            NPC.frame.Y = 0;
                    }
                }
                else
                {
                    if (NPC.frame.Y < 6 * frameHeight)
                        NPC.frame.Y = 6 * frameHeight;

                    NPC.frameCounter += NPC.velocity.X * 0.5f;
                    if (NPC.frameCounter is >= 3 or <= -3)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > 9 * frameHeight)
                            NPC.frame.Y = 6 * frameHeight;
                    }
                }
            }
            else
            {
                NPC.frame.Y = 7 * frameHeight;
            }
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Color color = Color.White.WithAlpha(0.7f);

            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            var effects = NPC.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            for (int i = 0; i < NPCID.Sets.TrailCacheLength[Type]; i++)
            {
                Vector2 oldPos = NPC.oldPos[i];
                spriteBatch.Draw(texture.Value, oldPos + NPC.Size / 2f - screenPos + new Vector2(0, -4 + NPC.gfxOffY), NPC.frame, NPC.GetAlpha(color) * 0.2f, NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);
            }

            spriteBatch.Draw(texture.Value, NPC.Center - new Vector2(0, 4) - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(color), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0f);

            return false;
        }
        public override bool CanHitNPC(NPC target) => AIState == ActionState.Alert;
        public override bool CanBeHitByNPC(NPC attacker) => false;
        public override bool? CanBeHitByItem(Player player, Item item) => false;
        public override bool? CanBeHitByProjectile(Projectile projectile) => AIState == ActionState.Alert ? null : false;
        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            modifiers.FinalDamage *= .5f;
        }
        public override void SafeModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            ApplyWhipEffect(NPC, target, ref modifiers);
        }
    }
}