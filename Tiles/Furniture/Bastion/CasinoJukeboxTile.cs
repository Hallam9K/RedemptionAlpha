using Humanizer;
using Redemption.Globals;
using Redemption.Items;
using Redemption.NPCs.Templar;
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
    public class CasinoJukeboxTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = false;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.HasOutlines[Type] = true;
            TileObjectData.newTile.Width = 6;
            TileObjectData.newTile.Height = 5;

            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleWrapLimit = 2;
            TileObjectData.newTile.StyleMultiplier = 2;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.Origin = new Point16(2, 4);
            TileObjectData.newTile.DrawYOffset = 2;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            MinPick = 10;
            MineResist = 7f;

            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(184, 85, 50), name);
        }
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => true;
        public override bool CreateDust(int i, int j, ref int type) => false;
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ItemType<HintIcon>();
        }
        public override bool CanExplode(int i, int j) => false;
        public override bool RightClick(int i, int j)
        {
            int left = i - Main.tile[i, j].TileFrameX / 18 % 6;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 5;

            bool canUse = (!RedeQuest.AfterSewers && !RedeBossDowned.downedEymen) || RedeQuest.TemplarsLeft;
            if (!canUse)
            {
                if (!Main.projectile.Any(projectile => projectile.type == ProjectileType<TileLine_Proj>() && (projectile.ModProjectile as TileLine_Proj).ParentType == Type && projectile.active))
                {
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        int line = Projectile.NewProjectile(new EntitySource_TileUpdate(i, j), new Vector2((left + 3) * 16, (top + 3) * 16 + 4), Vector2.Zero, ProjectileType<TileLine_Proj>(), 0, 0, Main.myPlayer);
                        (Main.projectile[line].ModProjectile as TileLine_Proj).Parent = Framing.GetTileSafely(left, top);
                        (Main.projectile[line].ModProjectile as TileLine_Proj).ParentType = Type;
                        (Main.projectile[line].ModProjectile as TileLine_Proj).text = Language.GetTextValue("Mods.Redemption.Tiles.CasinoJukeboxTile.Inspect");
                    }
                }
                return true;
            }

            if (BastionArea.jukeboxCounter <= 0)
            {
                SoundEngine.PlaySound(SoundID.Mech);
                BastionArea.jukeboxCounter = 600 + 180;
            }
            return true;

        }
        public override void EmitParticles(int i, int j, Tile tileCache, short tileFrameX, short tileFrameY, Color tileLight, bool visible)
        {
            if (!visible || tileFrameX != 18 || tileFrameY != 18 || BastionArea.jukeboxCounter <= 180 || (int)Main.timeForVisualEffects % 7 != 0 || !Main.rand.NextBool(3))
                return;

            int MusicNote = Main.rand.Next(570, 573);
            Vector2 SpawnPosition = new(i * 16 + 8, j * 16 - 8);
            Vector2 NoteMovement = new(Main.WindForVisuals * 2f, -0.5f);
            NoteMovement.X *= Main.rand.NextFloat(0.5f, 1.5f);
            NoteMovement.Y *= Main.rand.NextFloat(0.5f, 1.5f);
            switch (MusicNote)
            {
                case 572:
                    SpawnPosition.X -= 8f;
                    break;
                case 571:
                    SpawnPosition.X -= 4f;
                    break;
            }

            Gore.NewGore(new EntitySource_TileUpdate(i, j), SpawnPosition, NoteMovement, MusicNote, 0.8f);
        }
    }
}