using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.Items.Weapons.PreHM.Melee;
using Redemption.Projectiles.Magic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Weapons.PreHM.Magic
{
    public class Icefall : ModItem
    {
        public override void SetStaticDefaults()
        {
            ElementID.ItemIce[Type] = true;
            ElementID.ItemArcane[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 38;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 7;
            Item.width = 30;
            Item.height = 34;
            Item.useTime = 5;
            Item.useAnimation = 60;
            Item.useLimitPerAnimation = 4;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.noMelee = true;
            Item.autoReuse = true;
            Item.knockBack = 2;
            Item.value = Item.sellPrice(0, 3, 50, 0);
            Item.rare = ItemRarityID.Orange;
            Item.shootSpeed = 0;
            Item.shoot = ProjectileType<Icefall_Mist>();
            Item.UseSound = CustomSounds.IceMist;
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<PureChillDebuff>());
        }
        public override bool CanUseItem(Player player)
        {
            Tile tile = Framing.GetTileSafely(Player.tileTargetX, Player.tileTargetY);
            if (tile.HasUnactuatedTile && Main.tileSolid[tile.TileType] && !Main.tileCut[tile.TileType])
                return false;

            return true;
        }

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            position = Main.MouseWorld;
            velocity = new Vector2(Main.rand.NextFloat(-2, 2), 0);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Mistfall>()
                .AddCondition(RedeConditions.ForgedByCalavia)
                .Register();
        }
    }
}