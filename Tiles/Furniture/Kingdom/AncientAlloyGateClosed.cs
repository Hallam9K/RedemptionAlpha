using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Items;
using Redemption.NPCs.Kingdom.Alrok;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Kingdom
{
    public class AncientAlloyGateClosed : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileBlockLight[Type] = false;
            Main.tileSolid[Type] = true;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.NotReallySolid[Type] = true;
            TileID.Sets.DrawsWalls[Type] = true;
            RedeTileHelper.CannotMineTileAbove[Type] = true;
            TileObjectData.newTile.Width = 2;
            TileObjectData.newTile.Height = 5;
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16 };
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.AnchorTop = new AnchorData(AnchorType.SolidTile, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            LocalizedText name = CreateMapEntryName();
            //name.SetDefault("Ancient Alloy Gate");
            AddMapEntry(new Color(105, 97, 102), name);
            MinPick = 5000;
            MineResist = 20f;
            HitSound = CustomSounds.MetalHit;
            DustType = DustType<SlateDust>();
            AdjTiles = new int[] { TileID.ClosedDoor };
        }
        public override bool Slope(int i, int j) => false;
        public override bool KillSound(int i, int j, bool fail) => !fail;
        public override void NearbyEffects(int i, int j, bool closer)
        {
            bool alrokGate = j == 875 + SoullessArea.Offset.Y;
            if ((alrokGate || KingdomArea.smelteryLit) && !NPC.AnyNPCs(NPCType<EmeraldKnight>()) && !NPC.AnyNPCs(NPCType<EmeraldKnight_Spirit>()))
            {
                if (i > 1564 + SoullessArea.Offset.X && j > 800 + SoullessArea.Offset.X && !RedeBossDowned.downedAlrok)
                    return;
                int left = i - Main.tile[i, j].TileFrameX / 18 % 2;
                int top = j - Main.tile[i, j].TileFrameY / 18 % 5;
                WorldGen.KillTile(i, j, noItem: true);
                WorldGen.PlaceObject(i, j, TileType<AncientAlloyGateOpen>(), true);
                NetMessage.SendObjectPlacement(-1, i, j, TileType<AncientAlloyGateOpen>(), 0, 0, -1, -1);
                NetMessage.SendTileSquare(-1, left, top + 1, 2);
            }
        }
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ItemType<HintIcon>();
        }
        public override void HitWire(int i, int j)
        {
            int left = i - Main.tile[i, j].TileFrameX / 18 % 2;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 5;
            WorldGen.KillTile(i, j, noItem: true);
            WorldGen.PlaceObject(i, j, TileType<AncientAlloyGateOpen>(), true);
            NetMessage.SendObjectPlacement(-1, i, j, TileType<AncientAlloyGateOpen>(), 0, 0, -1, -1);
            NetMessage.SendTileSquare(-1, left, top + 1, 2);
        }
        public override bool RightClick(int i, int j)
        {
            Player player = Main.LocalPlayer;
            int left = i - Main.tile[i, j].TileFrameX / 16 % 2;
            int top = j - Main.tile[i, j].TileFrameY / 16 % 5;

            if (!Main.projectile.Any(projectile => projectile.type == ProjectileType<TileLine_Proj>() && (projectile.ModProjectile as TileLine_Proj).ParentType == Type && projectile.active))
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    int line = Projectile.NewProjectile(new EntitySource_TileUpdate(i, j), new Vector2((left + 1) * 16, (top + 3) * 16 + 4), Vector2.Zero, ProjectileType<TileLine_Proj>(), 0, 0, Main.myPlayer);
                    (Main.projectile[line].ModProjectile as TileLine_Proj).Parent = Framing.GetTileSafely(left, top);
                    (Main.projectile[line].ModProjectile as TileLine_Proj).ParentType = Type;
                    (Main.projectile[line].ModProjectile as TileLine_Proj).text = Language.GetTextValue("Mods.Redemption.Tiles.AncientAlloyGateClosed.Inspect");
                }
            }
            return true;
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = 1;
        public override bool CanExplode(int i, int j) => false;
    }
    public class AncientAlloyGateOpen : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileBlockLight[Type] = false;
            Main.tileSolid[Type] = false;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.NotReallySolid[Type] = true;
            TileID.Sets.DrawsWalls[Type] = true;
            RedeTileHelper.CannotMineTileAbove[Type] = true;
            TileObjectData.newTile.Width = 2;
            TileObjectData.newTile.Height = 5;
            TileObjectData.newTile.Origin = new Point16(0, 0);
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16 };
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.AnchorTop = new AnchorData(AnchorType.SolidTile, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            LocalizedText name = CreateMapEntryName();
            //name.SetDefault("Ancient Alloy Gate");
            AddMapEntry(new Color(105, 97, 102), name);
            MinPick = 5000;
            MineResist = 20f;
            HitSound = CustomSounds.MetalHit;
            DustType = DustType<SlateDust>();
            AdjTiles = new int[] { TileID.OpenDoor };
        }
        public override bool KillSound(int i, int j, bool fail) => !fail;
        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (NPC.AnyNPCs(NPCType<EmeraldKnight>()) || NPC.AnyNPCs(NPCType<EmeraldKnight_Spirit>()))
            {
                int left = i - Main.tile[i, j].TileFrameX / 18 % 2;
                int top = j - Main.tile[i, j].TileFrameY / 18 % 5;
                WorldGen.KillTile(i, j, noItem: true);
                WorldGen.PlaceObject(i, j, TileType<AncientAlloyGateClosed>(), true);
                NetMessage.SendObjectPlacement(-1, i, j, TileType<AncientAlloyGateClosed>(), 0, 0, -1, -1);
                NetMessage.SendTileSquare(-1, left, top + 1, 2);
            }
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = 1;
        public override bool CanExplode(int i, int j) => false;
    }
    public class AncientAlloyGateItem : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/AncientAlloyGateItem";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<AncientAlloyGateClosed>();
        }
    }
}