using Redemption.Rarities;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Materials.PostML
{
    public class ArtifactFragment1 : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 40;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(0, 10, 0, 0);
            Item.rare = RarityType<SoullessRarity>();
        }
    }
    public class ArtifactFragment2 : ArtifactFragment1
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.width = 34;
            Item.height = 52;
        }
    }
    public class ArtifactFragment3 : ArtifactFragment1
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.width = 24;
            Item.height = 24;
        }
    }
    public class ArtifactFragment4 : ArtifactFragment1
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.width = 28;
            Item.height = 12;
        }
    }
    public class ArtifactFragment5 : ArtifactFragment1
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.width = 16;
            Item.height = 12;
        }
    }
    public class ArtifactFragment6 : ArtifactFragment1
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.width = 30;
            Item.height = 34;
        }
    }
}