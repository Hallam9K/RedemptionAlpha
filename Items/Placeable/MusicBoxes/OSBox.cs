using Redemption.Items.Materials.HM;
using Redemption.Tiles.MusicBoxes;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Placeable.MusicBoxes
{
    public class OSBox : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.CanGetPrefixes[Type] = false;
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemID.MusicBox;
            Item.ResearchUnlockCount = 1;

            MusicLoader.AddMusicBox(Mod, MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossOmegaFinal"), ItemType<OSBox>(), TileType<OSBoxTile>());
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<OSBoxTile>(), 0);
            Item.width = 32;
            Item.height = 26;
            Item.rare = ItemRarityID.LightRed;
            Item.accessory = true;
        }

        /*public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.MusicBox)
                .AddIngredient(ItemType<CorruptedXenomite>(), 4)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }*/
    }
    public class OSBox2 : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.CanGetPrefixes[Type] = false;
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemID.MusicBox;
            Item.ResearchUnlockCount = 1;

            MusicLoader.AddMusicBox(Mod, MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossOmegaFinal2"), ItemType<OSBox2>(), TileType<OSBox2Tile>());
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<OSBox2Tile>(), 0);
            Item.width = 32;
            Item.height = 26;
            Item.rare = ItemRarityID.LightRed;
            Item.accessory = true;
        }

        /*public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.MusicBox)
                .AddIngredient(ItemType<CorruptedXenomite>(), 4)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }*/
    }
    public class OSBox3 : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.CanGetPrefixes[Type] = false;
            ItemID.Sets.ShimmerTransformToItem[Type] = ItemID.MusicBox;
            Item.ResearchUnlockCount = 1;

            MusicLoader.AddMusicBox(Mod, MusicLoader.GetMusicSlot(Mod, "Sounds/Music/BossOmegaFinal3B"), ItemType<OSBox3>(), TileType<OSBox3Tile>());
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType<OSBox3Tile>(), 0);
            Item.width = 32;
            Item.height = 26;
            Item.rare = ItemRarityID.LightRed;
            Item.accessory = true;
        }

        /*public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.MusicBox)
                .AddIngredient(ItemType<CorruptedXenomite>(), 4)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }*/
    }

}
