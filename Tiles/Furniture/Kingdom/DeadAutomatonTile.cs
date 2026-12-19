using Redemption.Items.Materials.PostML;
using Redemption.NPCs.Kingdom;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Kingdom
{
    public abstract class DeadAutomatonTileBase : ModTile
    {
        public override string Texture => "Redemption/Tiles/Furniture/Kingdom/DeadAutomatonTile";
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileNoAttach[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.CoordinateHeights = new int[] { 50 };
            TileObjectData.newTile.CoordinateWidth = 78;
            TileObjectData.newTile.DrawYOffset = -32;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.newTile.Direction = TileObjectDirection.PlaceLeft;
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Direction = TileObjectDirection.PlaceRight;
            TileObjectData.addAlternate(1);
            TileObjectData.addTile(Type);
            LocalizedText name = CreateMapEntryName();
            //name.SetDefault("Broken Automaton");
            AddMapEntry(new Color(81, 71, 79), name);
            DustType = DustID.Lead;
            MinPick = 350;
            MineResist = 18f;
            HitSound = SoundID.Tink;
        }
    }
    public class DeadAutomatonTileFake : DeadAutomatonTileBase
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            FlexibleTileWand.RubblePlacementMedium.AddVariations(ItemType<AncientAlloy>(), Type, 0);
            RegisterItemDrop(ItemType<AncientAlloy>());
        }
    }
    public class DeadAutomatonTile : DeadAutomatonTileBase
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            TileObjectData.GetTileData(Type, 0).LavaDeath = false;
        }
        public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
        {
            if (!fail)
            {
                Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 16, 16, ItemType<AncientAlloy>(), Main.rand.Next(5, 11));

                if (Main.rand.NextBool(10) && !WorldGen.gen && Main.netMode != NetmodeID.MultiplayerClient)
                {
                    int npc = NPC.NewNPC(new EntitySource_TileBreak(i, j), (i * 16) + 8, (j * 16) + 8, NPCType<Springlet>());
                    Main.npc[npc].netUpdate = true;
                }
            }
        }
    }
    public class DeadAutomaton : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/DeadAutomaton";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<DeadAutomatonTile>();
        }
    }
    public abstract class DeadAutomatonTile_BodyBase : ModTile
    {
        public override string Texture => "Redemption/Tiles/Furniture/Kingdom/DeadAutomatonTile_Body";
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileNoAttach[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.CoordinateHeights = new int[] { 26 };
            TileObjectData.newTile.CoordinateWidth = 86;
            TileObjectData.newTile.DrawYOffset = -8;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.newTile.Direction = TileObjectDirection.PlaceLeft;
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Direction = TileObjectDirection.PlaceRight;
            TileObjectData.addAlternate(1);
            TileObjectData.addTile(Type);
            LocalizedText name = CreateMapEntryName();
            //name.SetDefault("Broken Automaton");
            AddMapEntry(new Color(81, 71, 79), name);
            DustType = DustID.Lead;
            MinPick = 350;
            MineResist = 18f;
            HitSound = SoundID.Tink;
        }
    }
    public class DeadAutomatonTile_BodyFake : DeadAutomatonTile_BodyBase
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            FlexibleTileWand.RubblePlacementMedium.AddVariations(ItemType<AncientAlloy>(), Type, 0);
            RegisterItemDrop(ItemType<AncientAlloy>());
        }
    }
    public class DeadAutomatonTile_Body : DeadAutomatonTile_BodyBase
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            TileObjectData.GetTileData(Type, 0).LavaDeath = false;
        }
        public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
        {
            if (!fail)
            {
                Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 16, 16, ItemType<AncientAlloy>(), Main.rand.Next(5, 11));

                if (Main.rand.NextBool(10) && !WorldGen.gen && Main.netMode != NetmodeID.MultiplayerClient)
                {
                    int npc = NPC.NewNPC(new EntitySource_TileBreak(i, j), (i * 16) + 8, (j * 16) + 8, NPCType<Springlet>());
                    Main.npc[npc].netUpdate = true;
                }
            }
        }
    }
    public class DeadAutomaton_Body : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/DeadAutomaton_Body";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<DeadAutomatonTile_Body>();
        }
    }
    public abstract class DeadAutomatonTile_DrillBase : ModTile
    {
        public override string Texture => "Redemption/Tiles/Furniture/Kingdom/DeadAutomatonTile_Drill";

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileNoAttach[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.CoordinateHeights = new int[] { 42 };
            TileObjectData.newTile.CoordinateWidth = 44;
            TileObjectData.newTile.DrawYOffset = -24;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.newTile.Direction = TileObjectDirection.PlaceLeft;
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Direction = TileObjectDirection.PlaceRight;
            TileObjectData.addAlternate(1);
            TileObjectData.addTile(Type);
            LocalizedText name = CreateMapEntryName();
            //name.SetDefault("Broken Automaton");
            AddMapEntry(new Color(81, 71, 79), name);
            DustType = DustID.Lead;
            MinPick = 350;
            MineResist = 18f;
            HitSound = SoundID.Tink;
        }
    }
    public class DeadAutomatonTile_DrillFake : DeadAutomatonTile_DrillBase
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            FlexibleTileWand.RubblePlacementMedium.AddVariations(ItemType<AncientAlloy>(), Type, 0);
            RegisterItemDrop(ItemType<AncientAlloy>());
        }
    }
    public class DeadAutomatonTile_Drill : DeadAutomatonTile_DrillBase
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            TileObjectData.GetTileData(Type, 0).LavaDeath = false;
        }
        public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
        {
            if (!fail)
            {
                Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 16, 16, ItemType<AncientAlloy>(), Main.rand.Next(5, 11));

                if (Main.rand.NextBool(10) && !WorldGen.gen && Main.netMode != NetmodeID.MultiplayerClient)
                {
                    int npc = NPC.NewNPC(new EntitySource_TileBreak(i, j), (i * 16) + 8, (j * 16) + 8, NPCType<Springlet>());
                    Main.npc[npc].netUpdate = true;
                }
            }
        }
    }
    public class DeadAutomaton_Drill : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/DeadAutomaton_Drill";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<DeadAutomatonTile_Drill>();
        }
    }
    public abstract class DeadAutomatonTile_BigBase : ModTile
    {
        public override string Texture => "Redemption/Tiles/Furniture/Kingdom/DeadAutomatonTile_Big";

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileNoAttach[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.CoordinateHeights = new int[] { 120 };
            TileObjectData.newTile.CoordinateWidth = 148;
            TileObjectData.newTile.DrawYOffset = -102;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.newTile.Direction = TileObjectDirection.PlaceLeft;
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Direction = TileObjectDirection.PlaceRight;
            TileObjectData.addAlternate(1);
            TileObjectData.addTile(Type);
            LocalizedText name = CreateMapEntryName();
            //name.SetDefault("Deactivated Giant Automaton");
            AddMapEntry(new Color(81, 71, 79), name);
            DustType = DustID.Lead;
            MinPick = 350;
            MineResist = 40f;
            HitSound = SoundID.Tink;
        }
    }
    public class DeadAutomatonTile_BigFake : DeadAutomatonTile_BigBase
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            FlexibleTileWand.RubblePlacementLarge.AddVariations(ItemType<AncientAlloy>(), Type, 0);
            RegisterItemDrop(ItemType<AncientAlloy>());
        }
    }
    public class DeadAutomatonTile_Big : DeadAutomatonTile_BigBase
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            TileObjectData.GetTileData(Type, 0).LavaDeath = false;
        }
        public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
        {
            if (!fail)
            {
                Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 16, 16, ItemType<AncientAlloy>(), Main.rand.Next(30, 40));

                if (Main.rand.NextBool(10) && !WorldGen.gen && Main.netMode != NetmodeID.MultiplayerClient)
                {
                    int npc = NPC.NewNPC(new EntitySource_TileBreak(i, j), (i * 16) + 8, (j * 16) + 8, NPCType<Springlet>());
                    Main.npc[npc].netUpdate = true;
                }
            }
        }
    }
    public class DeadAutomaton_Big : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/DeadAutomaton_Big";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<DeadAutomatonTile_Big>();
        }
    }
    public abstract class HangingAutomatonTileBase : ModTile
    {
        public override string Texture => "Redemption/Tiles/Furniture/Kingdom/HangingAutomatonTile";

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileNoAttach[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.CoordinateHeights = new int[] { 44 };
            TileObjectData.newTile.CoordinateWidth = 36;
            TileObjectData.newTile.DrawYOffset = -4;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.AnchorTop = new AnchorData(AnchorType.SolidTile, TileObjectData.newTile.Width, 0);
            TileObjectData.newTile.AnchorBottom = AnchorData.Empty;
            TileObjectData.addTile(Type);
            LocalizedText name = CreateMapEntryName();
            //name.SetDefault("Hanging Automaton");
            AddMapEntry(new Color(81, 71, 79), name);
            DustType = DustID.Lead;
            MinPick = 350;
            MineResist = 18f;
            HitSound = SoundID.Tink;
        }
    }
    public class HangingAutomatonTileFake : HangingAutomatonTileBase
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            FlexibleTileWand.RubblePlacementMedium.AddVariations(ItemType<AncientAlloy>(), Type, 0);
            RegisterItemDrop(ItemType<AncientAlloy>());
        }
    }
    public class HangingAutomatonTile : HangingAutomatonTileBase
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            TileObjectData.GetTileData(Type, 0).LavaDeath = false;
        }
        public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
        {
            if (!fail)
            {
                Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 16, 16, ItemType<AncientAlloy>(), Main.rand.Next(3, 7));

                if (Main.rand.NextBool(10) && !WorldGen.gen && Main.netMode != NetmodeID.MultiplayerClient)
                {
                    int npc = NPC.NewNPC(new EntitySource_TileBreak(i, j), (i * 16) - 74, (j * 16) + 8, NPCType<Springlet>());
                    Main.npc[npc].netUpdate = true;
                }
            }
        }
    }
    public class HangingAutomaton : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/HangingAutomaton";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<HangingAutomatonTile>();
        }
    }
    public abstract class HangingAutomatonTile2Base : ModTile
    {
        public override string Texture => "Redemption/Tiles/Furniture/Kingdom/HangingAutomatonTile2";
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileNoAttach[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.CoordinateHeights = new int[] { 88 };
            TileObjectData.newTile.CoordinateWidth = 42;
            TileObjectData.newTile.DrawYOffset = -4;
            TileObjectData.newTile.CoordinatePadding = 0;
            TileObjectData.newTile.AnchorTop = new AnchorData(AnchorType.SolidTile, TileObjectData.newTile.Width, 0);
            TileObjectData.newTile.AnchorBottom = AnchorData.Empty;
            TileObjectData.addTile(Type);
            LocalizedText name = CreateMapEntryName();
            //name.SetDefault("Hanging Automaton");
            AddMapEntry(new Color(81, 71, 79), name);
            DustType = DustID.Lead;
            MinPick = 350;
            MineResist = 18f;
            HitSound = SoundID.Tink;
        }
    }
    public class HangingAutomatonTile2Fake : HangingAutomatonTile2Base
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            FlexibleTileWand.RubblePlacementMedium.AddVariations(ItemType<AncientAlloy>(), Type, 0);
            RegisterItemDrop(ItemType<AncientAlloy>());
        }
    }
    public class HangingAutomatonTile2 : HangingAutomatonTile2Base
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            TileObjectData.GetTileData(Type, 0).LavaDeath = false;
        }
        public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
        {
            if (!fail)
            {
                Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 16, 16, ItemType<AncientAlloy>(), Main.rand.Next(3, 7));

                if (Main.rand.NextBool(10) && !WorldGen.gen && Main.netMode != NetmodeID.MultiplayerClient)
                {
                    int npc = NPC.NewNPC(new EntitySource_TileBreak(i, j), (i * 16) + 8, (j * 16) + 8, NPCType<Springlet>());
                    Main.npc[npc].netUpdate = true;
                }
            }
        }
    }
    public class HangingAutomaton2 : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/HangingAutomaton2";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<HangingAutomatonTile2>();
        }
    }
}