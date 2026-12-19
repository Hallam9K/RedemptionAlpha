using Redemption.Tiles.Tiles;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.Tiles
{
    public class IrradiatedSand : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.SandgunAmmoProjectileData[Type] = new(ProjectileType<IrradiatedSandBallGun>(), 20);
            ItemTrader.ChlorophyteExtractinator.AddOption_OneWay(Type, 1, ItemID.SandBlock, 1);
            Item.ResearchUnlockCount = 100;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<IrradiatedSandTile>(), 0);
            Item.width = 16;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.ammo = AmmoID.Sand;
            Item.notAmmo = true;
        }
    }
}
