using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs.NPCBuffs;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Globals.Players;
using Redemption.Helpers;
using Redemption.Items.Weapons.HM.Melee;
using Redemption.Particles;
using Redemption.Projectiles.Ritualist;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.HM.Ritualist
{
    public class MortalCoil : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<CyberChakram>();
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 40;
            Item.value = Item.sellPrice(0, 1, 30);
            Item.rare = ItemRarityID.LightPurple;

            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = 6;
            Item.useAnimation = 6;
            Item.UseSound = null;
            Item.autoReuse = true;

            Item.DamageType = GetInstance<RitualistClass>();
            Item.knockBack = 2;
            Item.damage = 30;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.channel = true;

            Item.shootSpeed = 1;
            Item.shoot = ProjectileType<MortalCoil_HoldOut>();
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<ElectrifiedDebuff>());
        }
        public override bool WeaponPrefix() => true;
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            int tooltipLocation = tooltips.FindIndex(TooltipLine => TooltipLine.Name.Equals("Tooltip2"));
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
                for (int i = 3; i >= 0; i--)
                {
                    if (shift || RitualistPlayer.SpiritLevelCheck(i + 2))
                        tooltips.Insert(tooltipLocation + 1, new(Mod, "SpiritLevelLine", RitualistPlayer.SpiritLevelString(i + 2, "MortalCoil")) { OverrideColor = RitualistPlayer.SpiritLineColor(i + 2) });
                }
            }
        }
    }
    public class MortalCoil_HoldOut : TrueMeleeProjectile
    {
        public ref float Timer => ref Projectile.ai[0];
        public ref float SpiritLevel => ref Projectile.ai[2];
        public Player Owner => Main.player[Projectile.owner];

        public float maxRange;

        public float maxTransferRange;

        public int maxTransferNum;

        public override string Texture => "Redemption/Items/Weapons/HM/Ritualist/MortalCoil";
        public override bool ShouldUpdatePosition() => false;
        public override void SetStaticDefaults()
        {
            ElementID.ProjThunder[Type] = true;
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
            positionCache = [];
        }
        private int maxTime;
        public override void AI()
        {
            maxTime = CombinedHooks.TotalUseTime(Owner.HeldItem.useTime, Owner, Owner.HeldItem);
            Projectile.localNPCHitCooldown = maxTime;
            Projectile.spriteDirection = Owner.direction;
            Projectile.timeLeft = 2;

            Owner.itemTime = 2;
            Owner.itemAnimation = 2;

            if (!Owner.channel || Owner.noItems || Owner.CCed || Owner.dead || !Owner.active)
                Projectile.Kill();

            Vector2 playerCenter = Owner.RotatedRelativePoint(Owner.MountedCenter);
            ProjHelper.HoldOutProj_SlowTurn(Projectile, Owner, playerCenter, 0.1f);

            Projectile.Center = playerCenter + Projectile.velocity * 20;
            Projectile.rotation = Projectile.velocity.RotatedBy(1.57f * Projectile.direction).ToRotation();
            Projectile.spriteDirection = Projectile.direction;

            Owner.ChangeDir(Projectile.direction);
            Owner.heldProj = Projectile.whoAmI;
            Owner.itemRotation = (float)Math.Atan2(Projectile.velocity.Y * Projectile.direction, Projectile.velocity.X * Projectile.direction);

            Owner.GetModPlayer<RitualistPlayer>().ModifySpiritGauge(-0.0001f);
            SpiritLevel = Owner.GetModPlayer<RitualistPlayer>().SpiritLevel;
            maxRange = SpiritLevel < 1 ? 600 : 900;
            maxTransferNum = SpiritLevel < 1 ? 5 : 10;
            maxTransferRange = SpiritLevel < 2 ? 200 : 400;
            Projectile.ArmorPenetration = SpiritLevel < 3 ? 10 : 25;
            CheckCollide();

            if (++Projectile.localAI[0] % 4 == 0)
            {
                SoundEngine.PlaySound(SoundID.Item93, Projectile.position);

                for (int i = positionCache.Length - 1; i > 0; i--)
                {
                    Vector2 start = positionCache[i];
                    Vector2 end = positionCache[i - 1];
                    Vector2 dir = (start - end).SafeNormalize(default);
                    float dist = start.Distance(end);
                    int maxTime = 8;

                    Color c = new(161, 255, 253, 0);
                    RedeParticleManager.CreateDevilsPactParticle(start, Vector2.Zero, 2f, c);

                    ParticleSystem.NewParticle(end, dir * dist, new ElectricSparkParticle(maxTime, 30, 0.4f), c, 1);
                    ParticleSystem.NewParticle(end, dir * dist, new ElectricSparkParticle(maxTime, 40, 0.4f), c, 1);
                }
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffType<ElectrifiedDebuff>(), 30);
            Projectile.localNPCImmunity[target.whoAmI] = maxTime;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipVertically;
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rect = texture.Frame();
            Vector2 origin = rect.Size() * 0.5f;
            Vector2 drawPos = Projectile.Center + Projectile.velocity * -10 - Main.screenPosition;
            Main.EntitySpriteDraw(texture, drawPos, rect, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, 1, spriteEffects, 0);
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

            maximumLength = MathHelper.Min(maxRange, maximumLength + 30);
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

                if (Projectile.localNPCImmunity[collideInfoCache[0].target.whoAmI] == 0)
                {
                    if(SpiritLevel < 4)
                        BaseAI.DamageNPC(collideInfoCache[0].target, Projectile.damage, Projectile.knockBack, Projectile, crit: Projectile.HeldItemCrit());
                    else
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), currentPos, Vector2.Zero, ProjectileType<MortalCoil_Proj>(), Projectile.damage, Projectile.knockBack, Owner.whoAmI);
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
                        if (SpiritLevel < 4)
                            BaseAI.DamageNPC(target, Projectile.damage, Projectile.knockBack, Projectile, crit: Projectile.HeldItemCrit());
                        else
                            Projectile.NewProjectile(Projectile.GetSource_FromAI(), target.Center, Vector2.Zero, ProjectileType<MortalCoil_Proj>(), Projectile.damage, Projectile.knockBack, Owner.whoAmI);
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
        }
    }
}
