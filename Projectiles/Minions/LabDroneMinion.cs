using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.Minions;
using Redemption.Buffs.NPCBuffs;
using Redemption.Globals;
using Redemption.Helpers;
using Redemption.Particles;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Projectiles.Minions
{
    public class LabDroneMinion : ModProjectile
    {
        public override string Texture => "Redemption/NPCs/Lab/LabSentryDrone";
        public override void SetStaticDefaults()
        {
            Main.projPet[Projectile.type] = true;
            Main.projFrames[Projectile.type] = 4;

            ElementID.ProjThunder[Type] = true;

            ProjectileID.Sets.MinionSacrificable[Projectile.type] = true;
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 36;
            Projectile.height = 36;
            Projectile.tileCollide = false;

            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.minionSlots = 1f;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            maxTime = 60;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = maxTime;
            positionCache = [];

            maxRange = 800;
            maxTransferNum = 7;
            maxTransferRange = 300;
            Projectile.ArmorPenetration = 10;
        }

        public override bool? CanCutTiles() => false;

        public ref float Timer => ref Projectile.ai[1];

        private NPC target;
        Vector2 AttackPos;
        private int attackPosition;
        public Vector2 MoveVector2;
        public Vector2 pos = new(0, -5);

        public float maxRange;

        public float maxTransferRange;

        public int maxTransferNum;

        private int maxTime;
        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 4)
                    Projectile.frame = 0;
            }

            if (!CheckActive(owner))
                return;
            ProjHelper.OverlapCheck(Projectile);

            if (Projectile.ai[2]-- <= 0 && (RedeHelper.ClosestNPC(ref target, 2000, Projectile.Center, false, owner.MinionAttackTargetNPC) ||
                RedeHelper.ClosestNPC(ref target, 200, Projectile.Center, true, owner.MinionAttackTargetNPC)))
            {
                Projectile.ai[2] = 60;
            }

            if (target != null && target.active && target.CanBeChasedBy())
            {
                if (!Collision.CanHitLine(Projectile.position - new Vector2(0, 20), Projectile.width, Projectile.height, target.position, target.width, target.height))
                {
                    Projectile.localAI[0] = 0;
                    AttackPos = Vector2.Zero;
                }
                else
                {
                    if (attackPosition == 0 || Projectile.localAI[0]++ % 120 == 0)
                    {
                        attackPosition = Main.rand.Next(target.width + 40, target.width + 180);
                        AttackPos = new(attackPosition * Projectile.RightOfDir(target), Main.rand.NextFloat(-attackPosition, attackPosition));
                    }
                }

                Projectile.Move(target.Center + AttackPos, 16, 30);
                //Projectile.LookAtEntity(target);
                Projectile.rotation = Projectile.DirectionTo(target.Center).ToRotation();

                CheckCollide();
            }
            else
            {
                Projectile.rotation = MathHelper.PiOver2 + (Projectile.velocity.X * .1f);
                Projectile.ai[0] = 0;
                Projectile.ai[2] = 0;
                attackPosition = 0;
                Projectile.AI_GetMyGroupIndexAndFillBlackList(null, out int index, out int _);

                Vector2 homePos = new(owner.Center.X + (20 + index * 40) * -owner.direction, owner.Center.Y - 42);

                Projectile.Move(homePos, 16, 60);
            }

            if (Main.myPlayer == owner.whoAmI && Projectile.DistanceSQ(owner.Center) > 2000 * 2000)
            {
                Projectile.position = owner.Center;
                Projectile.velocity *= 0.1f;
                Projectile.netUpdate = true;
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<ElectrifiedDebuff>(), 30);
        }

        private bool CheckActive(Player owner)
        {
            if (owner.dead || !owner.active)
            {
                owner.ClearBuff(BuffType<LabDroneMinionBuff>());

                return false;
            }

            if (owner.HasBuff(BuffType<LabDroneMinionBuff>()))
                Projectile.timeLeft = 2;

            return true;
        }
        Asset<Texture2D> headTex;
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            headTex ??= Request<Texture2D>(Texture + "_Head");
            Rectangle rect = texture.Frame(1, 4, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() / 2;
            var effects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, rect, Projectile.GetAlpha(lightColor), 0, drawOrigin, Projectile.scale, effects, 0);
            Main.EntitySpriteDraw(headTex.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), Projectile.rotation, headTex.Size() / 2, Projectile.scale, effects, 0);
            return false;
        }
        public Vector2[] positionCache;
        public bool pierceCap;
        public float maximumLength;
        public void CheckCollide()
        {
            int pierce = 0;
            float dist = 0;
            bool hit = false;
            List<(float length, NPC target)> collideInfoCache = new();
            List<int> targetCache = new();
            List<Vector2> pathCache = new();

            maximumLength = MathHelper.Min(maxRange, maximumLength + 30);
            Vector2 direction = RedeHelper.PolarVector(maximumLength, Projectile.rotation);

            Vector2 lineStart = Projectile.Center;
            Vector2 endPoint = Projectile.Center + direction;
            for (int k = 0; k < maximumLength; k++)
            {
                Vector2 posCheck = Projectile.Center + direction.SafeNormalize(default) * k;

                if (MiscHelper.PointInTile(posCheck) || k == (int)maximumLength - 1)
                {
                    endPoint = posCheck;
                    break;
                }
            }
            Vector2 lineEnd = endPoint;
            Vector2 currentPos = lineStart;
            pathCache.Add(currentPos);
            pierceCap = false;
            bool collide = false;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (!npc.active || npc.dontTakeDamage || npc.friendly || npc.lifeMax <= 5 || npc.Redemption().invisible || npc.immortal)
                    continue;

                Rectangle hitbox = npc.Hitbox;
                float point = 0f;
                collide = Collision.CheckAABBvLineCollision(hitbox.TopLeft(), hitbox.Size(), lineStart, lineEnd, 20, ref point);
                maximumLength = point != 0 ? MathF.Min(maximumLength, point) : MathF.Max(maximumLength, point);

                if (collide)
                {
                    dist += currentPos.Distance(npc.Center);
                    collideInfoCache.Add((point, npc));
                    pierceCap = true;
                }
            }
            if (pierceCap)
            {
                collideInfoCache = collideInfoCache.OrderBy(a => a.length).ToList();
                maximumLength = MathF.Min(maximumLength, collideInfoCache[0].length);

                pathCache.Add(Projectile.Center + direction);
                currentPos = Projectile.Center + direction;

                if (Projectile.localNPCImmunity[collideInfoCache[0].target.whoAmI] == 0)
                {
                    hit = true;
                    BaseAI.DamageNPC(collideInfoCache[0].target, Projectile.damage, Projectile.knockBack, Projectile, crit: Projectile.HeldItemCrit());
                    Projectile.localNPCImmunity[collideInfoCache[0].target.whoAmI] = maxTime;
                }
                targetCache.Add(collideInfoCache[0].target.whoAmI);
            }
            while (pierceCap)
            {
                NPC target = null;
                bool nextExist = RedeHelper.ClosestNPC(ref target, maxTransferRange, currentPos, false, -1, (target) => !targetCache.Contains(target.whoAmI));
                if (nextExist && pierce < maxTransferNum + 1)
                {
                    if (Projectile.localNPCImmunity[target.whoAmI] == 0)
                    {
                        hit = true;
                        BaseAI.DamageNPC(target, Projectile.damage, Projectile.knockBack, Projectile, crit: Projectile.HeldItemCrit());
                        Projectile.localNPCImmunity[target.whoAmI] = maxTime;
                    }
                    targetCache.Add(target.whoAmI);
                    pathCache.Add(target.Center);
                    dist += currentPos.Distance(target.Center);
                    currentPos = target.Center;
                    pierce++;
                }
                else
                {
                    break;
                }
            }
            if (!pierceCap)
            {
                pathCache.Add(lineEnd);
            }
            Timer++;

            positionCache = pathCache.ToArray();

            if (hit)
            {
                SoundEngine.PlaySound(SoundID.Item93, Projectile.position);

                for (int i = positionCache.Length - 1; i > 0; i--)
                {
                    Vector2 start = positionCache[i];
                    Vector2 end = positionCache[i - 1];
                    Vector2 dir = (start - end).SafeNormalize(default);
                    float dist2 = start.Distance(end);
                    int maxTime = 8;

                    Color c = new(161, 255, 253, 0);
                    RedeParticleManager.CreateDevilsPactParticle(start, Vector2.Zero, 2f, c);

                    //ParticleSystem.NewParticle(end, dir * dist2, new ElectricSparkParticle(maxTime, 30, 0.4f), c, 1);
                    ParticleSystem.NewParticle(end, dir * dist2, new ElectricSparkParticle(maxTime, 40, 0.4f), c, 1);
                }
            }
        }
    }
}