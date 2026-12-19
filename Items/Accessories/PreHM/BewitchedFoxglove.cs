using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.Players;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PreHM
{
    public class BewitchedFoxglove : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.NatureS);
        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 42;
            Item.value = Item.sellPrice(0, 0, 80);
            Item.rare = ItemRarityID.Green;
            Item.accessory = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            BuffPlayer modPlayer = player.RedemptionPlayerBuff();
            modPlayer.bewitchedFoxglove = true;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            int fairyCount = Main.LocalPlayer.RedemptionPlayerBuff().bewitchedFoxgloveCount;
            TooltipLine tooltip1Line = new(Mod, "Tooltip3", Language.GetTextValue("Mods.Redemption.Items.BewitchedFoxglove.SpecialTooltip", fairyCount));
            int tooltipLocation = tooltips.FindIndex(TooltipLine => TooltipLine.Name.Equals("Tooltip2"));
            if (tooltipLocation != -1)
                tooltips.Insert(tooltipLocation + 1, tooltip1Line);
        }
    }
    public class BewitchedFoxglove_Player : ModPlayer
    {
        public int fairyTimer;
        public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (fairyTimer <= 0 && Player.RedemptionPlayerBuff().bewitchedFoxgloveCount > 0)
            {
                int fairyCount = Player.RedemptionPlayerBuff().bewitchedFoxgloveCount;
                int damage = (int)(damageDone * (fairyCount * 0.25f));
                damage = (int)MathHelper.Max(damage, 1);
                Projectile.NewProjectile(item.GetSource_FromThis(), target.Center, Vector2.Zero, ProjectileType<BewitchedFoxglove_Proj>(), damage, 0, Main.myPlayer, fairyCount, target.whoAmI);
                fairyTimer = 60;
            }
        }
        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (fairyTimer <= 0 && Player.RedemptionPlayerBuff().bewitchedFoxgloveCount > 0)
            {
                int fairyCount = Player.RedemptionPlayerBuff().bewitchedFoxgloveCount;
                int damage = (int)(damageDone * (fairyCount * 0.25f));
                damage = (int)MathHelper.Max(damage, 1);
                Projectile.NewProjectile(proj.GetSource_FromThis(), target.Center, Vector2.Zero, ProjectileType<BewitchedFoxglove_Proj>(), damage, 0, proj.owner, fairyCount, target.whoAmI);
                fairyTimer = 60;
            }
        }
        public override void UpdateEquips()
        {
            if (Player.miscCounter % 5 == 0)
            {
                for (int i = 0; i < fairyFrame.Length; i++)
                {
                    if (++fairyFrame[i] > 3)
                        fairyFrame[i] = 0;
                }
            }

            if (fairyTimer > 0)
                fairyTimer--;

            FairyMovement();

            Player.RedemptionPlayerBuff().bewitchedFoxgloveCount = 0;
        }
        public Vector2[] fairyPos = new Vector2[10];
        public Vector2[] fairyVel = new Vector2[10];
        public int[] fairyFrame = new int[10];
        //beetle armor beetle draw code, modified
        private void FairyMovement()
        {
            int num = Player.RedemptionPlayerBuff().bewitchedFoxgloveCount;

            for (int m = 0; m < num; m++)
            {
                fairyPos[m] += fairyVel[m];
                fairyVel[m].X += (float)Main.rand.Next(-100, 101) * 0.002f;
                fairyVel[m].Y += (float)Main.rand.Next(-100, 101) * 0.002f;
                float x = fairyPos[m].X;
                float y = fairyPos[m].Y;
                float speed = (float)Math.Sqrt(x * x + y * y);
                if (speed > 100f)
                {
                    speed = 20f / speed;
                    x *= 0f - speed;
                    y *= 0f - speed;
                    int num15 = 40;
                    fairyVel[m].X = (fairyVel[m].X * (float)(num15 - 1) + x) / (float)num15;
                    fairyVel[m].Y = (fairyVel[m].Y * (float)(num15 - 1) + y) / (float)num15;
                }
                else if (speed > 30f)
                {
                    speed = 5f / speed;
                    x *= 0f - speed;
                    y *= 0f - speed;
                    int num16 = 40;
                    fairyVel[m].X = (fairyVel[m].X * (float)(num16 - 1) + x) / (float)num16;
                    fairyVel[m].Y = (fairyVel[m].Y * (float)(num16 - 1) + y) / (float)num16;
                }
                x = fairyVel[m].X;
                y = fairyVel[m].Y;
                speed = (float)Math.Sqrt(x * x + y * y);
                if (speed > 2f)
                {
                    fairyVel[m] *= 0.98f;
                }
                fairyPos[m] -= Player.velocity * 0.25f;
            }
        }
    }
    public class BewitchedFoxglove_DrawLayer : PlayerDrawLayer
    {
        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) => !(!drawInfo.drawPlayer.RedemptionPlayerBuff().bewitchedFoxglove || drawInfo.shadow != 0f || drawInfo.drawPlayer.dead);
        public override Position GetDefaultPosition() => new BeforeParent(PlayerDrawLayers.BeetleBuff);
        //beetle armor beetle draw code, modified
        public override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player drawPlayer = drawInfo.drawPlayer;
            BuffPlayer modPlayer = drawPlayer.RedemptionPlayerBuff();
            BewitchedFoxglove_Player fairyDataPlayer = drawPlayer.GetModPlayer<BewitchedFoxglove_Player>();

            if (drawPlayer.invis)
                return;

            int x = (int)(drawInfo.Position.X - Main.screenPosition.X + (drawInfo.drawPlayer.width / 2));
            int y = (int)(drawInfo.Position.Y - Main.screenPosition.Y + (drawInfo.drawPlayer.height / 2));

            for (int i = 0; i < modPlayer.bewitchedFoxgloveCount; i++)
            {
                var spriteEffect = fairyDataPlayer.fairyVel[i].X > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
                Texture2D texture = Request<Texture2D>("Redemption/Items/Accessories/PreHM/BewitchedFoxglove_Fairy_" + i % 3).Value;
                Rectangle rect = texture.Frame(1, 4, 0, fairyDataPlayer.fairyFrame[i]);
                Vector2 origin = rect.Size() / 2;
                float fadeInOut = BaseUtility.MultiLerp(fairyDataPlayer.fairyTimer / 60f, 1, 1, 0, 0, 0, 0, 0, 1);
                DrawData item;
                //afterimage
                for (int j = 0; j < 5; j++)
                {
                    Color colorArmorBody = drawInfo.colorArmorBody;
                    float opacity = 0.5f - j * 0.1f;
                    colorArmorBody *= opacity;
                    colorArmorBody *= fadeInOut;

                    Vector2 vel = -fairyDataPlayer.fairyVel[i] * j;
                    item = new DrawData(texture, new Vector2(x, y) + fairyDataPlayer.fairyPos[i] + vel, (Rectangle?)rect, colorArmorBody.WithAlpha(0), 0f, origin, 1f, drawInfo.playerEffect, 0f);
                    drawInfo.DrawDataCache.Add(item);
                }
                item = new DrawData(texture, new Vector2(x, y) + fairyDataPlayer.fairyPos[i], (Rectangle?)rect, drawInfo.colorArmorBody.WithAlpha(0) * fadeInOut, 0f, origin, 1f, drawInfo.playerEffect, 0f);
                drawInfo.DrawDataCache.Add(item);
            }
        }
    }
    public class BewitchedFoxglove_Proj : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            ElementID.ProjNature[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Generic;
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }
        public override bool ShouldUpdatePosition() => false;
        private float rand;
        public override void OnSpawn(IEntitySource source)
        {
            rand = Main.rand.NextFloat();
        }
        private ref float FairyCount => ref Projectile.ai[0];
        private ref float Timer1 => ref Projectile.localAI[0];
        private ref float Timer2 => ref Projectile.localAI[1];
        private ref float Timer3 => ref Projectile.localAI[2];
        public override void AI()
        {
            if (Timer1 < 20)
            {
                NPC target = Main.npc[(int)Projectile.ai[1]];
                if (target.active)
                    Projectile.Center = target.Center;
                Timer1++;
            }
            else
            {
                if (Timer2 == 0)
                {
                    Projectile.friendly = true;
                    ParticleOrchestraSettings particleOrchestraSettings = default;
                    particleOrchestraSettings.PositionInWorld = Projectile.Center;
                    particleOrchestraSettings.MovementVector = Vector2.Zero;
                    ParticleOrchestraSettings settings = particleOrchestraSettings;
                    ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.TerraBlade, settings, Projectile.owner);
                    for (int i = 0; i < 12; i++)
                    {
                        Vector2 direction = Vector2.UnitX.RotateRandom(6.28f) * Main.rand.NextFloat(4, 8);
                        Dust newDust = Dust.NewDustPerfect(Projectile.Center, DustID.Clentaminator_Green);
                        newDust.velocity = direction;
                        newDust.noGravity = true;
                        newDust.scale = Main.rand.NextFloat(0.75f, 1.25f);
                    }
                }
                Timer2++;
            }
            Timer3++;
        }
        private Player Owner => Main.player[Projectile.owner];
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            List<float> classList =
            [
                Owner.GetTotalDamage(DamageClass.Melee).Additive * Owner.GetTotalDamage(DamageClass.Melee).Multiplicative,
                Owner.GetTotalDamage(DamageClass.Ranged).Additive * Owner.GetTotalDamage(DamageClass.Ranged).Multiplicative,
                Owner.GetTotalDamage(DamageClass.Magic).Additive * Owner.GetTotalDamage(DamageClass.Magic).Multiplicative,
                Owner.GetTotalDamage(DamageClass.Summon).Additive * Owner.GetTotalDamage(DamageClass.Summon).Multiplicative,
                Owner.GetTotalDamage(GetInstance<RitualistClass>()).Additive * Owner.GetTotalDamage(GetInstance<RitualistClass>()).Multiplicative
            ];
            float maxBonus = classList.Max();
            modifiers.FinalDamage.Base *= maxBonus;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            BewitchedFoxglove_Player fairyDataPlayer = Main.LocalPlayer.GetModPlayer<BewitchedFoxglove_Player>();
            Vector2 dir = Vector2.UnitX.RotatedBy(6.28f * rand + Timer3 * 0.02f);
            Main.spriteBatch.End();
            Main.spriteBatch.BeginAdditive();
            for (int i = 0; i < FairyCount; i++)
            {
                Texture2D texture = Request<Texture2D>("Redemption/Items/Accessories/PreHM/BewitchedFoxglove_Fairy_" + i % 3).Value;
                Rectangle rect = texture.Frame(1, 4, 0, fairyDataPlayer.fairyFrame[i]);
                Vector2 origin = rect.Size() / 2;
                float dist = 70 - 20 * EaseFunction.EaseQuinticOut.Ease(Timer1 / 20f) + 40 * EaseFunction.EaseQuinticOut.Ease(Timer2 / 30f);
                Vector2 pos = dir.RotatedBy(i / FairyCount * 6.28f) * dist;
                float rotation = pos.ToRotation() + 3.14f;
                Color c = Color.White * EaseFunction.EaseQuinticOut.Ease(1 - Timer2 / 30f);

                Main.spriteBatch.Draw(texture, Projectile.Center + pos - Main.screenPosition, rect, c, rotation, origin, 1, 0, 0);
                Main.spriteBatch.Draw(texture, Projectile.Center + pos - Main.screenPosition, rect, c, rotation, origin, 1, 0, 0);
                Main.spriteBatch.Draw(texture, Projectile.Center + pos - Main.screenPosition, rect, c, rotation, origin, 1, 0, 0);
            }
            Main.spriteBatch.End();
            Main.spriteBatch.BeginDefault();
            return false;
        }
    }
}
