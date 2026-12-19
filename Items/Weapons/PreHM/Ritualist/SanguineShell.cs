using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Helpers;
using Redemption.Particles;
using Redemption.Projectiles.Ritualist;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using static Redemption.Globals.RedeHelper;

namespace Redemption.Items.Weapons.PreHM.Ritualist
{
    public class SanguineShell : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 34;
            Item.value = Item.sellPrice(0, 0, 20);
            Item.rare = ItemRarityID.Blue;

            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.UseSound = null;
            Item.autoReuse = true;

            Item.DamageType = GetInstance<RitualistClass>();
            Item.damage = 20;
            Item.knockBack = 3;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.channel = true;

            Item.shootSpeed = 1;
            Item.shoot = ProjectileType<SanguineShell_HoldOut>();
        }
        public override bool WeaponPrefix() => true;
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            int tooltipLocation = tooltips.FindIndex(TooltipLine => TooltipLine.Name.Equals("Tooltip1"));
            if (tooltipLocation != -1)
            {
                bool shift = Main.keyState.PressingShift();
                if (!shift)
                {
                    TooltipLine line = new(Mod, "HoldShift", Language.GetTextValue("Mods.Redemption.SpecialTooltips.SpiritLevelViewer"))
                    {
                        OverrideColor = new Color(150, 170, 200),
                    };
                    tooltips.Insert(tooltipLocation + 1, line);
                }
                for (int i = 2; i >= 0; i--)
                {
                    if (shift || RitualistPlayer.SpiritLevelCheck(i + 2))
                        tooltips.Insert(tooltipLocation + 1, new(Mod, "SpiritLevelLine", RitualistPlayer.SpiritLevelString(i + 2, "SanguineShell")) { OverrideColor = RitualistPlayer.SpiritLineColor(i + 2) });
                }
            }
        }
    }
    public class SanguineShell_HoldOut : TrueMeleeProjectile
    {
        public ref float Timer => ref Projectile.ai[0];
        public ref float SpiritLevel => ref Projectile.ai[2];
        public Player Owner => Main.player[Projectile.owner];
        public override string Texture => "Redemption/Items/Weapons/PreHM/Ritualist/SanguineShell";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjBlood[Type] = true;
        }
        public override void SetSafeDefaults()
        {
            Projectile.DamageType = GetInstance<RitualistClass>();
            Projectile.width = 28;
            Projectile.height = 34;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
            positionCache = [];
        }
        private int maxTime;
        public override void OnSpawn(IEntitySource source)
        {
        }
        public override void AI()
        {
            maxTime = Owner.TotalUseTime;
            if (!Owner.channel || Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            if (Projectile.localAI[0]++ % 20 == 0)
                SoundEngine.PlaySound(SoundID.Item95 with { Volume = .5f }, Projectile.position);

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            ProjHelper.HoldOutProj_SlowTurn(Projectile, Owner, playerCenter, 0.08f);

            Projectile.Center = playerCenter + Projectile.velocity * 20;
            Projectile.rotation = Projectile.velocity.RotatedBy(0.5f * Projectile.direction).ToRotation();
            Projectile.spriteDirection = Projectile.direction;
            Projectile.timeLeft = 2;

            Owner.ChangeDir(Projectile.direction);
            Owner.heldProj = Projectile.whoAmI;
            Owner.itemRotation = (float)Math.Atan2(Projectile.velocity.Y * Projectile.direction, Projectile.velocity.X * Projectile.direction);

            SpiritLevel = Owner.GetModPlayer<RitualistPlayer>().SpiritLevel;

            CheckCollide();
            for (int i = positionCache.Length - 1; i > 0; i--)
            {
                Vector2 start = positionCache[i];
                Vector2 end = positionCache[i - 1];
                float dist = start.Distance(end);
                for (int j = 0; j < dist * 0.025f; j++)
                {
                    Vector2 dir = (start - end).SafeNormalize(default);
                    RedeParticleManager.CreateQuadParticle(Vector2.Lerp(start, end, Main.rand.NextFloat()), dir.RotateRandom(1) * 4, Vector2.One * 0.2f, new Color(120, 0, 0, 0), Color.DarkRed.WithAlpha(0), 12);
                    RedeParticleManager.CreateWhiteGlowParticle(Vector2.Lerp(start, end, Main.rand.NextFloat()), dir.RotateRandom(1) * 3, Vector2.One * 0.1f, new Color(120, 0, 0), 16);
                    RedeParticleManager.CreateWhiteGlowParticle(Vector2.Lerp(start, end, Main.rand.NextFloat()), dir.RotateRandom(1) * 6, Vector2.One * 0.05f, new Color(160, 0, 0), 16);
                }
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipVertically;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame();
            Vector2 origin = rect.Size() * 0.5f;
            Vector2 drawPos = Projectile.Center + Projectile.velocity * -10 - Main.screenPosition;
            Vector2 scale = new(BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 20 / 20f, 0.95f, 1.05f, 0.95f), BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 20 / 20f, 1.15f, 1f, 1.15f));
            Main.EntitySpriteDraw(texture, drawPos, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, scale, spriteEffects, 0);
            return false;
        }
        public Vector2[] positionCache;
        public bool pierceCap;
        public float maximumLength;
        public void CheckCollide()
        {
            int pierce = 0;
            float dist = 0;
            List<(float length, NPC target)> collideInfoCache = new();
            List<int> targetCache = new();
            List<Vector2> pathCache = new();

            maximumLength = SpiritLevel < 3 ? MathHelper.Min(600, maximumLength + 15) : MathHelper.Min(600, maximumLength + 30);
            Vector2 lineStart = Projectile.Center;
            Vector2 endPoint = Projectile.Center + Projectile.velocity * maximumLength;
            for (int k = 0; k < maximumLength; k++)
            {
                Vector2 posCheck = Projectile.Center + Projectile.velocity.SafeNormalize(default) * k;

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
            if (SpiritLevel < 2)
            {
                bool collide = false;
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    NPC npc = Main.npc[i];
                    if (!npc.active || npc.dontTakeDamage || npc.friendly || npc.lifeMax <= 5 || npc.Redemption().invisible || npc.immortal)
                        continue;

                    Rectangle hitbox = npc.Hitbox;
                    float point = 0f;
                    collide = Collision.CheckAABBvLineCollision(hitbox.TopLeft(), hitbox.Size(), lineStart, lineEnd, 20, ref point);
                    maximumLength = MathF.Max(maximumLength, point);

                    if (collide)
                    {
                        dist += currentPos.Distance(npc.Center);
                        int damage = (int)(Projectile.damage * (1 + dist / 3000f));
                        if (Projectile.localNPCImmunity[npc.whoAmI] == 0)
                        {
                            BaseAI.DamageNPC(npc, damage, Projectile.knockBack, Projectile, crit: Projectile.HeldItemCrit());
                            Projectile.localNPCImmunity[npc.whoAmI] = maxTime;
                        }
                        collideInfoCache.Add((point, npc));
                        pierce++; 
                    }
                }
                if (pierce >= 3)
                {
                    collideInfoCache = collideInfoCache.OrderBy(a => a.length).ToList();
                    maximumLength = MathF.Min(maximumLength, collideInfoCache[2].length);
                    lineEnd = Projectile.Center + Projectile.velocity * maximumLength;
                }
                pathCache.Add(lineEnd);
                if (SpiritLevel > 0)
                {
                    if (Timer % 20 == 10)
                    {
                        Vector2 lerp = Vector2.Lerp(lineStart, lineEnd, Main.rand.NextFloat());
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), lerp, RedeHelper.Spread(2), ProjectileType<SanguineShell_BloodOrb>(), Projectile.damage / 2, Projectile.knockBack, Projectile.owner);
                    }
                }
            }
            else
            {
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
                    
                    pathCache.Add(Projectile.Center + Projectile.velocity * maximumLength);
                    currentPos = Projectile.Center + Projectile.velocity * maximumLength;

                    int damage = (int)(Projectile.damage * (1 + dist / 3000f));
                    if (Projectile.localNPCImmunity[collideInfoCache[0].target.whoAmI] == 0)
                    {
                        BaseAI.DamageNPC(collideInfoCache[0].target, damage, Projectile.knockBack, Projectile, crit: Projectile.HeldItemCrit());
                        Projectile.localNPCImmunity[collideInfoCache[0].target.whoAmI] = maxTime;
                    }
                    targetCache.Add(collideInfoCache[0].target.whoAmI);
                }
                while (pierceCap)
                {
                    NPC target = null;
                    bool nextExist = CustomClosestNPC(ref target, 200, currentPos, false, -1, (targetted) => !targetCache.Contains(targetted.whoAmI));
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

                    if (nextExist && pierce < 4)
                    {
                        int damage = SpiritLevel < 3 ? (int)(Projectile.damage * (1 + dist / 3000f)) : (int)(Projectile.damage * (1 + dist / 2000f));
                        if (Projectile.localNPCImmunity[target.whoAmI] == 0)
                        {
                            BaseAI.DamageNPC(target, damage, Projectile.knockBack, Projectile, crit: Projectile.HeldItemCrit());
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
                        if (Timer % 60 == 10)
                        {
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), positionCache[^1], RedeHelper.Spread(2), ProjectileType<SanguineShell_BloodOrb>(), Projectile.damage / 2, Projectile.knockBack, Projectile.owner, 0, 0, SpiritLevel);
                        }
                        break;
                    }
                }
                if (!pierceCap)
                {
                    pathCache.Add(lineEnd);
                }
                if (Timer % 20 == 10)
                {
                    Vector2 lerp = Vector2.Lerp(positionCache[^2], positionCache[^1], Main.rand.NextFloat());
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), lerp, RedeHelper.Spread(2), ProjectileType<SanguineShell_BloodOrb>(), Projectile.damage / 2, Projectile.knockBack, Projectile.owner);
                }
            }

            Timer++;

            positionCache = pathCache.ToArray();
        }
        private static bool CustomClosestNPC(ref NPC target, float maxDistance, Vector2 position,
            bool ignoreTiles = false, int overrideTarget = -1, SpecialCondition specialCondition = null)
        {
            specialCondition ??= delegate { return true; };

            bool foundTarget = false;
            if (overrideTarget != -1 && (Main.npc[overrideTarget].Center - position).Length() < maxDistance)
            {
                target = Main.npc[overrideTarget];
                return true;
            }

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                float distance = (npc.Center - position).Length();
                if (!(distance < maxDistance) || !npc.active || npc.dontTakeDamage || npc.friendly || npc.lifeMax <= 5 || npc.Redemption().invisible || npc.immortal || !Collision.CanHitLine(position, 0, 0, npc.Center, 0, 0) && !ignoreTiles || !specialCondition(npc))
                    continue;

                target = npc;
                foundTarget = true;
                maxDistance = (target.Center - position).Length();
            }
            return foundTarget;
        }
    }
}
