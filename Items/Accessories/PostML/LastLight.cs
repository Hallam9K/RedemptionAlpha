using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Rarities;
using Redemption.UI.ChatUI;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PostML
{
    public class LastLight : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.ShadowS, ElementID.HolyS);
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.value = Item.sellPrice(0, 2);
            Item.rare = RarityType<KingdomRarity>();
            Item.accessory = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            BuffPlayer modPlayer = player.RedemptionPlayerBuff();
            modPlayer.ElementalResistance[ElementID.Shadow] += 0.1f;
            player.GetModPlayer<LastLight_Player>().Active = true;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            Player player = Main.LocalPlayer;
            int tooltipLocation = tooltips.FindIndex(TooltipLine => TooltipLine.Name.Equals("Tooltip0"));
            if (tooltipLocation != -1)
            {
                int amount = (int)player.GetModPlayer<LastLight_Player>().healingCharge;
                amount = Math.Min(300, amount);
                TooltipLine line = new(Mod, "HealChargeLine", "Spiritual Charge: " + amount + "/300") { OverrideColor = Color.LightBlue };
                tooltips.Insert(tooltipLocation, line);
            }
            if (player.RedemptionAbility().SpiritwalkerActive)
            {
                int tooltipLocation2 = tooltips.FindIndex(TooltipLine => TooltipLine.Name.Equals("Tooltip5"));
                if (tooltipLocation2 != -1)
                {
                    TooltipLine line2 = new(Mod, "HoldShiftSpirit", Language.GetTextValue("Mods.Redemption.Items.LastLight.SpiritWalkLine"))
                    {
                        OverrideColor = new Color(153, 212, 255),
                    };
                    tooltips.Insert(tooltipLocation2 + 1, line2);
                }
            }
            if (Main.keyState.PressingShift())
            {
                int projType = ProjectileType<LastLight_Proj>();
                if (player.RedemptionAbility().SpiritwalkerActive && Main.netMode != NetmodeID.MultiplayerClient && player.ownedProjectileCounts[projType] <= 0)
                {
                    Projectile.NewProjectile(player.GetSource_Accessory(Item), player.Center - new Vector2(0, 120), Vector2.Zero, projType, 0, 0, player.whoAmI);
                }
            }
        }
    }
    public class LastLight_Player : ModPlayer
    {
        public bool Active;
        public float healingCharge = 0;
        public override void ResetEffects()
        {
            if (!Active)
                healingCharge = 0;
            Active = false;
        }
        public override void UpdateDead()
        {
            Active = false;
            healingCharge = 0;
        }
        public override void ModifyHurt(ref Player.HurtModifiers modifiers)
        {
            if (!Active || healingCharge < 300)
                return;

            if (Main.netMode != NetmodeID.MultiplayerClient)
                Projectile.NewProjectile(Player.GetSource_OnHurt(modifiers.DamageSource), Player.Center, new Vector2(0, -8), ProjectileType<LastLight_Proj>(), 0, 0, Main.myPlayer, 0, 0, 1);
          
            modifiers.ModifyHurtInfo += ModifyDamage;
            healingCharge = 0;
        }
        public void ModifyDamage(ref Player.HurtInfo info)
        {
            info.SoundDisabled = true;
            if (!Main.dedServ)
            {
                SoundEngine.PlaySound(CustomSounds.Bell with { Pitch = -1, Volume = .3f }, Player.position);
                SoundEngine.PlaySound(CustomSounds.ClockRing with { Pitch = .5f, Volume = .3f }, Player.position);
            }
            info.Knockback = 0;
            info.Damage = 1;
            Player.statLife++;
        }
        public int oldStatLife;
        public override void PostUpdateMiscEffects()
        {
        }
        public override void PostUpdate()
        {
            if (!Active || Player.lifeRegen <= 0 || Player.statLife >= Player.statLifeMax2)
                return;
            healingCharge += MathF.Max(0, Player.lifeRegen / 120f);
        }
    }
    public class LastLight_Item : GlobalItem
    {
        public override bool? UseItem(Item item, Player player)
        {
            if (item.healLife > 0 && player.GetModPlayer<LastLight_Player>().Active)
            {
                player.GetModPlayer<LastLight_Player>().healingCharge += item.healLife;
            }
            return base.UseItem(item, player);
        }
    }
    public class LastLight_Proj : ModProjectile
    {
        public override string Texture => "Redemption/Items/Accessories/PostML/LastLight";
        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.timeLeft = 3000;
        }
        private static readonly SoundStyle voice = CustomSounds.CuteVoice with { Pitch = .3f, Volume = .2f };

        public override void AI()
        {
            Projectile.velocity *= 0.9f;

            if (Projectile.ai[2] == 1)
            {
                if (Projectile.alpha > 0)
                    Projectile.alpha -= 5;

                Projectile.rotation = (float)Math.Sin(Projectile.localAI[0]++ / 15) / 10;
                Projectile.localAI[0] *= 1.04f;

                if (Projectile.ai[0]++ >= 90)
                {
                    SoundEngine.PlaySound(SoundID.AbigailCry with { Pitch = .5f }, Projectile.position);
                    SoundEngine.PlaySound(SoundID.DD2_KoboldExplosion with { Volume = .4f }, Projectile.position);
                    if (Main.netMode != NetmodeID.Server)
                    {
                        for (int i = 0; i < 4; i++)
                            Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.Center - new Vector2(8, 8), RedeHelper.Spread(7), Find<ModGore>("Redemption/LastLightGore" + (i + 1)).Type);

                        for (int i = 0; i < 30; i++)
                        {
                            int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.AncientLight);
                            Main.dust[d].velocity *= 2;
                        }
                    }
                    Projectile.Kill();
                }
                return;
            }
            Projectile.position.Y += (float)Math.Sin(Projectile.localAI[0]++ / 30) / 4;
            Projectile.rotation = (float)Math.Sin(Projectile.localAI[0]++ / 20) / 15;

            if (Projectile.ai[1] > 0)
            {
                if (++Projectile.alpha >= 255)
                    Projectile.Kill();
                return;
            }
            if (Projectile.alpha > 60)
                Projectile.alpha -= 5;
            else
            {
                Projectile.alpha += Main.rand.Next(-10, 11);
                Projectile.alpha = (int)MathHelper.Clamp(Projectile.alpha, 40, 60);
            }

            Player player = Main.player[Projectile.owner];
            if (player.dead || !player.active)
                Projectile.Kill();

            if (Projectile.ai[0]++ == 60)
            {
                string s1 = Language.GetTextValue("Mods.Redemption.Cutscene.LastLight.0");
                string s2 = Language.GetTextValue("Mods.Redemption.Cutscene.LastLight.1");
                string s3 = Language.GetTextValue("Mods.Redemption.Cutscene.LastLight.2");
                string s4 = Language.GetTextValue("Mods.Redemption.Cutscene.LastLight.3");

                Asset<Texture2D> bubble = Request<Texture2D>(Redemption.EMPTY_TEXTURE);
                DialogueChain chain = new();
                chain.Add(new(Projectile, s1, Color.LightSkyBlue, Color.DarkSlateBlue, voice, .07f, 2f, 0, false, modifier: new Vector2(0, -100), bubble: bubble.Value))
                     .Add(new(Projectile, s2, Color.LightSkyBlue, Color.DarkSlateBlue, voice, .07f, 2f, 0, false, modifier: new Vector2(0, -100), bubble: bubble.Value))
                     .Add(new(Projectile, s3, Color.LightSkyBlue, Color.DarkSlateBlue, voice, .07f, 2f, 0, false, modifier: new Vector2(0, -100), bubble: bubble.Value))
                     .Add(new(Projectile, s4, Color.LightSkyBlue, Color.DarkSlateBlue, voice, .07f, 2f, 0.5f, true, modifier: new Vector2(0, -100), bubble: bubble.Value, endID: 1));
                chain.OnEndTrigger += Chain_OnEndTrigger;
                ChatUI.Display();
                ChatUI.Add(chain);
            }
        }
        private void Chain_OnEndTrigger(Dialogue dialogue, int ID)
        {
            Projectile.ai[1] = 1;
        }
        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White * Projectile.Opacity;
        }
    }
}