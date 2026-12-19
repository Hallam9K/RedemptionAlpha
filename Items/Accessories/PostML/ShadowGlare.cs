using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Projectiles;
using Redemption.Rarities;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PostML
{
    public class ShadowGlare : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.ShadowS, ElementID.PsychicS);
        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 42;
            Item.value = Item.sellPrice(0, 8);
            Item.rare = RarityType<SoullessRarity>();
            Item.accessory = true;
            Item.shoot = ProjectileType<ShadowZap_Proj>();
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<ShadowGlareEnchantPlayer>().Active = true;
            player.RedemptionPlayerBuff().ElementalDamage[ElementID.Psychic] += 0.1f;
            player.RedemptionPlayerBuff().ElementalResistance[ElementID.Shadow] += 0.1f;
        }
    }
    public class ShadowZap_Proj : ModRedeProjectile
    {
        public override string Texture => "Redemption/NPCs/Kingdom/AncientAutomaton/GoldZap_Proj";
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Energy Zap");
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            ElementID.ProjThunder[Type] = true;
            ElementID.ProjArcane[Type] = true;
            ElementID.ProjShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
            Projectile.extraUpdates = 2;
            Projectile.tileCollide = true;
            Projectile.alpha = 255;
        }
        public override bool? CanCutTiles() => false;
        public override void AI()
        {
            Projectile.alpha -= 10;
            Projectile.rotation = Projectile.velocity.ToRotation() + 1.57f;
        }
        public override Color? GetAlpha(Color lightColor)
        {
            return BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, Color.BlueViolet, Color.Purple, Color.BlueViolet);
        }
        public override void OnKill(int timeLeft)
        {
            int pieCut = 8;
            for (int m = 0; m < pieCut; m++)
            {
                int dustID = Dust.NewDust(Projectile.Center - Vector2.One, 2, 2, DustID.ShadowbeamStaff, 0f, 0f, 100, Color.White);
                Main.dust[dustID].velocity = BaseUtility.RotateVector(default, new Vector2(2f, 0f), m / (float)pieCut * 6.28f);
                Main.dust[dustID].noLight = false;
                Main.dust[dustID].noGravity = true;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 position = Projectile.Center - Main.screenPosition;
            Vector2 origin = new(texture.Width / 2, texture.Height / 2);
            Vector2 drawOrigin = new(texture.Width / 2, Projectile.height / 2);
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                Color color = Projectile.GetAlpha(lightColor) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, null, color, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            }
            Main.EntitySpriteDraw(texture, position, null, lightColor, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None, 0);

            Asset<Texture2D> flare = Request<Texture2D>("Redemption/Textures/YellowTinyFlare");
            Vector2 origin2 = flare.Size() / 2;
            Main.EntitySpriteDraw(flare.Value, position, null, Color.LightBlue.WithAlpha(0f), Projectile.rotation, origin2, 1f, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(flare.Value, position, null, Color.LightBlue.WithAlpha(0f) * 0.4f, Projectile.rotation + MathHelper.PiOver4, origin2, 1f, SpriteEffects.None, 0);
            return false;
        }
    }
    public class ShadowGlareEnchantPlayer : ModPlayer
    {
        public bool Active = false;
        public int ShotCount = 0;
        public override void ResetEffects()
        {
            Active = false;
            ShotCount--;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Active && target.life <= 0 && damageDone > 0)
            {
                if (ShotCount < 0)
                    ShotCount = 0;
                ShotCount += 6 * 3;
                if (ShotCount > 40 * 6)
                    ShotCount = 40 * 6;
            }
        }
        public override void PostUpdateEquips()
        {
            if (!Active)
                return;

            if (ShotCount > 0 && ShotCount % 3 == 0)
            {
                Vector2 spawnPos = Player.Center - new Vector2(0, 12);
                int closestNPC = RedeHelper.GetNearestNPC(Player.Center, canBeChasedBy: true);
                if (closestNPC >= 0 && Collision.CanHitLine(spawnPos - Vector2.One, 2, 2, Main.npc[closestNPC].position, Main.npc[closestNPC].width, Main.npc[closestNPC].height))
                {
                    if (Player.direction == -1 && Main.npc[closestNPC].Center.X > Player.Center.X)
                        return;
                    if (Player.direction == 1 && Main.npc[closestNPC].Center.X < Player.Center.X)
                        return;

                    SoundEngine.PlaySound(CustomSounds.Laser2.WithVolumeScale(.5f), Player.Center);
                    Projectile.NewProjectile(Player.GetSource_Accessory(new Item(ItemType<ShadowGlare>())), spawnPos, RedeHelper.PolarVector(8, (Main.npc[closestNPC].Center - spawnPos).ToRotation()), ProjectileType<ShadowZap_Proj>(), 200, 0, Main.myPlayer);
                }
            }
        }

        public override void MeleeEffects(Item item, Rectangle hitbox)
        {
            if (Active && item.HasElement(ElementID.Shadow) && !item.noMelee && !item.noUseGraphic)
            {
                if (Main.rand.NextBool(6))
                {
                    Color c = BaseUtility.MultiLerpColor(Main.rand.NextFloat(), Color.Purple, Color.BlueViolet);
                    ParticleSystem.NewParticle(RedeHelper.RandomPointInArea(hitbox), RedeHelper.Spread(1, 2), new FlameParticle2(30, 1f, 0.1f), c, 0.04f);
                }
            }
        }

        public override void EmitEnchantmentVisualsAt(Projectile projectile, Vector2 boxPosition, int boxWidth, int boxHeight)
        {
            if (Active && projectile.HasElement(ElementID.Shadow) && !projectile.noEnchantments && projectile.owner == Player.whoAmI && projectile.friendly && !projectile.hostile && projectile.alpha < 255)
            {
                if (Main.rand.NextBool(6))
                {
                    Color c = BaseUtility.MultiLerpColor(Main.rand.NextFloat(), Color.Purple, Color.BlueViolet);
                    ParticleSystem.NewParticle(boxPosition + new Vector2(Main.rand.Next(0, boxWidth), Main.rand.Next(0, boxHeight)), RedeHelper.Spread(1, 2), new FlameParticle2(30, 1f, 0.1f), c, 0.04f);
                }
            }
        }
    }
}