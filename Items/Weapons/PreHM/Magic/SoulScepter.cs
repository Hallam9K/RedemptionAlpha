using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.Buffs.Tooltips;
using Redemption.Globals.Items;
using Redemption.Items.Weapons.HM.Magic;
using Redemption.Items.Weapons.PreHM.Melee;
using Redemption.Projectiles.Magic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PreHM.Magic
{
    public class SoulScepter : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.staff[Item.type] = true;
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemType<KeepersClaw>();
            Item.ResearchUnlockCount = 1;
        }
        public override void SetDefaults()
        {
            Item.damage = 19;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 10;
            Item.width = 38;
            Item.height = 44;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 1;
            Item.value = 2000;
            Item.channel = true;
            Item.value = Item.sellPrice(gold: 1);
            Item.rare = ItemRarityID.Green;
            Item.UseSound = SoundID.Item9 with { Volume = 0 };
            Item.autoReuse = true;
            Item.shoot = ProjectileType<SoulScepter_ChargeS>();
            Item.shootSpeed = 1;
            if (Item.type == ItemType<SoulScepter>())
                Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<AttunementBuff_SoulScepter>());
        }
        public override bool CanShoot(Player player)
        {
            return player.ownedProjectileCounts[Item.shoot] < 1;
        }
        public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
        {
            Texture2D glow = Request<Texture2D>("Redemption/Textures/WhiteGlow").Value;
            BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, scale, scale * 0.8f, scale);
            Color color = BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, new Color(46, 32, 54), new Color(111, 83, 188), new Color(46, 32, 54));
            Vector2 origin = new(glow.Width / 2, glow.Height / 2);

            spriteBatch.End();
            spriteBatch.BeginAdditive();

            spriteBatch.Draw(glow, Item.Center - Main.screenPosition, new Rectangle(-32, 34, glow.Width, glow.Height), color * 0.4f, rotation, origin, scale * 0.3f, SpriteEffects.None, 0f);

            spriteBatch.End();
            spriteBatch.BeginDefault();
            return true;

        }
    }
    public class SoulScepter_Mournful : SoulScepter
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.mana = 20;
            Item.useTime = 4;
            Item.useAnimation = 60;
            Item.useLimitPerAnimation = 5;
            Item.UseSound = CustomSounds.Ghost2 with { Volume = 0.5f, MaxInstances = 0 };
            Item.shoot = ProjectileType<SoulScepter_Charge_Mournful>();
            Item.shootSpeed = 12;
        }
        public override bool CanShoot(Player player) => true;
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            Vector2 Offset = Vector2.Normalize(velocity) * 40f;
            if (Collision.CanHit(position, 16, 16, position + Offset, 16, 16))
            {
                position += Offset;
            }
        }
        public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
        {
            Texture2D glow = Request<Texture2D>("Redemption/Textures/WhiteGlow").Value;
            BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 100 / 100f, scale, scale * 0.8f, scale);
            Color color = BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, new Color(46, 32, 54), new Color(111, 83, 188), new Color(46, 32, 54));
            Vector2 origin = new(glow.Width / 2, glow.Height / 2);

            spriteBatch.End();
            spriteBatch.BeginAdditive();

            spriteBatch.Draw(glow, Item.Center - Main.screenPosition, new Rectangle(-32, 34, glow.Width, glow.Height), color * 0.4f, rotation, origin, scale * 0.3f, SpriteEffects.None, 0f);

            spriteBatch.End();
            spriteBatch.BeginDefault();
            return true;
        }
    }
}