using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Rarities;
using Redemption.Textures;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Usable.Summons
{
    public class HeavensCore : ModItem
    {
        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(4, 4));
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 32;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(0, 20);
            Item.rare = RarityType<TurquoiseRarity>();
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.noMelee = true;
            Item.consumable = true;
            Item.autoReuse = false;
            Item.UseSound = CustomSounds.HeavyMagic1;
        }
        public override bool CanUseItem(Player player)
        {
            return RedeQuest.HikariteSkyValid && !RedeWorld.HikariteSkyActive;
        }
        public override bool? UseItem(Player player)
        {
            if (RedeWorld.HikariteSkyActive)
                return false;

            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                RedeWorld.HikariteSkyActive = true;
                RedeWorld.SyncData();
            }

            string status = Language.GetTextValue("Mods.Redemption.StatusMessage.Event.HikariteSky");
            if (Main.netMode == NetmodeID.Server)
                ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(status), new Color(50, 255, 130));
            else if (Main.netMode == NetmodeID.SinglePlayer)
                Main.NewText(Language.GetTextValue(status), new Color(50, 255, 130));
            return true;
        }
        public override void PostUpdate()
        {
            if (Item.timeSinceItemSpawned >= 1200)
            {
                for (int i = 0; i < 10; i++)
                {
                    ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.SilverBulletSparkle, new ParticleOrchestraSettings
                    {
                        PositionInWorld = RedeHelper.RandomPointInArea(Item.Hitbox),
                        MovementVector = Vector2.Zero
                    });
                }

                Item.active = false;
                NetMessage.SendData(MessageID.SyncItem, -1, -1, null, Item.whoAmI);
            }

            if (!Main.rand.NextBool(5))
                return;

            int sparkle = Dust.NewDust(Item.position, Item.width, Item.height, DustID.PlatinumCoin, 0, 0, 10);
            Main.dust[sparkle].velocity *= 0;
            Main.dust[sparkle].noGravity = true;
        }
    }
    public class HeavensCore_Proj : ModProjectile
    {
        public override string Texture => "Redemption/Items/Usable/Summons/HeavensCore";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 30;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }
        public override void SetDefaults()
        {
            Projectile.width = 28;
            Projectile.height = 32;
            Projectile.penetrate = -1;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = false;
            Projectile.timeLeft = 1200;
            Projectile.extraUpdates = 5;
        }
        public override void AI()
        {
            if (++Projectile.frameCounter >= 4)
            {
                if (++Projectile.frame >= 4)
                    Projectile.frame = 0;
            }
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
            if (Main.rand.NextBool(20))
            {
                ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.SilverBulletSparkle, new ParticleOrchestraSettings
                {
                    PositionInWorld = RedeHelper.RandomPointInArea(Projectile.Hitbox),
                    MovementVector = Vector2.Zero
                });
            }

            if (Projectile.soundDelay <= 0)
            {
                SoundEngine.PlaySound(SoundID.Item9, Projectile.position);
                Projectile.soundDelay = 40;
            }
        }
        public override void OnKill(int timeLeft)
        {
            Item.NewItem(Projectile.GetItemSource_DropAsItem(), Projectile.Hitbox, ItemType<HeavensCore>());

            SoundEngine.PlaySound(CustomSounds.CrystalHit, Projectile.position);
            SoundEngine.PlaySound(SoundID.Item4, Projectile.position);

            RedeDraw.SpawnExplosion(Projectile.Center, Color.White, DustID.HallowedTorch, 0, 10, 1, .5f, false, "Redemption/Textures/BigFlare");

            for (int i = 0; i < 10; i++)
            {
                ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.SilverBulletSparkle, new ParticleOrchestraSettings
                {
                    PositionInWorld = RedeHelper.RandomPointInArea(Projectile.Hitbox),
                    MovementVector = Vector2.Zero
                });
            }
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Collision.HitTiles(Projectile.position, oldVelocity, Projectile.width, Projectile.height);
            return true;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> texture = TextureAssets.Projectile[Type];
            Rectangle rect = texture.Frame(1, 4, 0, Projectile.frame);
            Vector2 drawOrigin = rect.Size() / 2;
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                Color color = Projectile.GetAlpha(Color.White.WithAlpha(0)) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture.Value, drawPos, new Rectangle?(rect), color * .2f, Projectile.rotation, drawOrigin, Projectile.scale * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length), SpriteEffects.None, 0);
            }

            Main.EntitySpriteDraw(texture.Value, Projectile.Center - Main.screenPosition, new Rectangle?(rect), Projectile.GetAlpha(Color.White), Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);

            Asset<Texture2D> flare = CommonTextures.WhiteFlare;
            Main.EntitySpriteDraw(flare.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.SkyBlue.WithAlpha(0)) * .5f, Main.GlobalTimeWrappedHourly, flare.Size() / 2, 1, 0, 0);
            Main.EntitySpriteDraw(flare.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.Pink.WithAlpha(0)), -Main.GlobalTimeWrappedHourly, flare.Size() / 2, 0.5f, 0, 0);
            Main.EntitySpriteDraw(flare.Value, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(Color.White.WithAlpha(0)), Main.GlobalTimeWrappedHourly / 2, flare.Size() / 2, 1f, 0, 0);
            return false;
        }
    }
}