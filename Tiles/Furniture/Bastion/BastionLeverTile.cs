using Redemption.Biomes;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Items.Placeable.Furniture.Bastion;
using Redemption.NPCs.Templar;
using Redemption.WorldGeneration;
using SubworldLibrary;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Bastion
{
    public class BastionLeverTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileSolid[Type] = false;
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.HasOutlines[Type] = true;
            TileObjectData.newTile.Width = 5;
            TileObjectData.newTile.Height = 3;
            TileObjectData.newTile.CoordinateHeights = new[] { 16, 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.DrawYOffset = 2;
            TileObjectData.newTile.Origin = new Point16(2, 2);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            DustType = DustType<ShinkiteDust>();
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(121, 46, 46), name);
            RegisterItemDrop(ItemType<BastionLever>());
        }
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => true;
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ItemType<BastionLever>();
        }

        public override bool CanExplode(int i, int j) => false;
        public override bool RightClick(int i, int j)
        {
            int left = i - Main.tile[i, j].TileFrameX / 18 % 5;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 3;

            if (SubworldSystem.IsActive<InnerSewerSubworld>() && Main.LocalPlayer.InModBiome<InnerSewerBiome>())
            {
                bool canUse = false;

                int priestID = NPC.FindFirstNPC(NPCType<TemplarPriest>());
                if (priestID >= 0)
                {
                    if (Main.npc[priestID].ai[2] >= 12)
                        canUse = true;
                }
                if (!canUse)
                {
                    if (!Main.projectile.Any(projectile => projectile.type == ProjectileType<TileLine_Proj>() && (projectile.ModProjectile as TileLine_Proj).ParentType == Type && projectile.active))
                    {
                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            int line = Projectile.NewProjectile(new EntitySource_TileUpdate(i, j), new Vector2((left + 2) * 16, (top + 2) * 16 + 4), Vector2.Zero, ProjectileType<TileLine_Proj>(), 0, 0, Main.myPlayer);
                            (Main.projectile[line].ModProjectile as TileLine_Proj).Parent = Framing.GetTileSafely(left, top);
                            (Main.projectile[line].ModProjectile as TileLine_Proj).ParentType = Type;
                            (Main.projectile[line].ModProjectile as TileLine_Proj).text = Language.GetTextValue("Mods.Redemption.Tiles.BastionLeverTile.Inspect");
                        }
                    }
                    return true;
                }
            }

            SoundEngine.PlaySound(SoundID.Mech, new Vector2(i * 16, j * 16));
            SoundEngine.PlaySound(CustomSounds.Switch1, new Vector2(i * 16, j * 16));

            Wiring.TripWire(left, top, 5, 3);
            for (int x = left; x < left + 5; x++)
            {
                for (int y = top; y < top + 3; y++)
                {
                    if (Main.tile[x, y].TileFrameX >= 90)
                        Main.tile[x, y].TileFrameX -= 90;
                    else
                        Main.tile[x, y].TileFrameX += 90;
                }
            }
            if (Main.netMode != NetmodeID.SinglePlayer)
                NetMessage.SendTileSquare(-1, left, top, 5, 3);

            return true;
        }
    }
}