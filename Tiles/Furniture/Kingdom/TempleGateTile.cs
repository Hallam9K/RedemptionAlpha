using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Items;
using Redemption.Items.Tools.PostML;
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
    public class TempleGateTile : ModTile
    {
        private bool _activated = false;
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;
            TileObjectData.newTile.Width = 8;
            TileObjectData.newTile.Height = 9;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16, 16, 16, 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.Origin = new Point16(3, 8);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            DustType = DustType<SlateDust>();
            AddMapEntry(new Color(17, 16, 17));
            AnimationFrameHeight = 162;
        }
        public override void AnimateTile(ref int frame, ref int frameCounter)
        {
            if (_activated)
                frame = 1;
            else
                frame = 0;
        }

        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ItemType<HintIcon>();
        }
        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (KingdomArea.smelteryLit)
                _activated = true;
            else
                _activated = false;
        }
        public override bool RightClick(int i, int j)
        {
            Player player = Main.LocalPlayer;
            if (!_activated)
            {
                int left = i - Main.tile[i, j].TileFrameX / 16 % 8;
                int top = j - Main.tile[i, j].TileFrameY / 16 % 9;

                if (!Main.projectile.Any(projectile => projectile.type == ProjectileType<TileLine_Proj>() && (projectile.ModProjectile as TileLine_Proj).ParentType == Type && projectile.active))
                {
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        int line = Projectile.NewProjectile(new EntitySource_TileUpdate(i, j), new Vector2((left + 4) * 16, (top + 8) * 16 + 4), Vector2.Zero, ProjectileType<TileLine_Proj>(), 0, 0, Main.myPlayer);
                        (Main.projectile[line].ModProjectile as TileLine_Proj).Parent = Framing.GetTileSafely(left, top);
                        (Main.projectile[line].ModProjectile as TileLine_Proj).ParentType = Type;
                        (Main.projectile[line].ModProjectile as TileLine_Proj).text = Language.GetTextValue("Mods.Redemption.Tiles.AncientAlloyGateClosed.Inspect");
                    }
                }
                return true;
            }

            if (Main.netMode != NetmodeID.MultiplayerClient)
                player.GetModPlayer<PlayerTransition>().ActivatePosTransition(new Vector2((173 + SoullessArea.Offset.X) * 16, (556.5f + SoullessArea.Offset.Y) * 16));
            return true;
        }
        public override bool CanExplode(int i, int j) => false;
        public override bool CanKillTile(int i, int j, ref bool blockDamaged)
        {
            if (Main.LocalPlayer.HeldItem.type == ItemType<NanoAxe2>())
                return true;
            return false;
        }
    }
    public class TempleGate : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/TempleGate";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<TempleGateTile>();
        }
    }
    public class TempleGateTile2 : ModTile
    {
        public override string Texture => "Redemption/Tiles/Furniture/Kingdom/TempleGateTile";

        private bool _activated = false;
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;
            TileObjectData.newTile.Width = 8;
            TileObjectData.newTile.Height = 9;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16, 16, 16, 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.Origin = new Point16(3, 8);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            DustType = DustType<SlateDust>();
            AddMapEntry(new Color(17, 16, 17));
            AnimationFrameHeight = 162;
        }
        public override void AnimateTile(ref int frame, ref int frameCounter)
        {
            if (_activated)
                frame = 1;
            else
                frame = 0;
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override void MouseOver(int i, int j)
        {
            if (!_activated)
                return;

            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ItemType<HintIcon>();
        }
        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (KingdomArea.smelteryLit)
                _activated = true;
            else
                _activated = false;
        }
        public override bool RightClick(int i, int j)
        {
            if (!_activated)
                return false;

            Player player = Main.LocalPlayer;
            if (Main.netMode != NetmodeID.MultiplayerClient)
                player.GetModPlayer<PlayerTransition>().ActivatePosTransition(new Vector2((547 + SoullessArea.Offset.X) * 16, (290.5f + SoullessArea.Offset.Y) * 16));
            return true;
        }
        public override bool CanExplode(int i, int j) => false;
        public override bool CanKillTile(int i, int j, ref bool blockDamaged)
        {
            if (Main.LocalPlayer.HeldItem.type == ItemType<NanoAxe2>())
                return true;
            return false;
        }
    }
    public class TempleGate2 : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/TempleGate";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<TempleGateTile2>();
        }
    }
}