using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Items.Usable;
using Redemption.NPCs.Friendly;
using Redemption.NPCs.HM;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ObjectData;
using static Redemption.Globals.RedeNet;

namespace Redemption.Tiles.Natural
{
    public class DemonSkullRemainsTile : SkeletonRemainsTile1
    {
        public override string Texture => "Redemption/Tiles/Natural/DemonSkullRemainsTile";
        public override string HighlightTexture => "Redemption/Tiles/Natural/DemonSkullRemainsTile_Highlight";
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.HasOutlines[Type] = true;
            TileObjectData.newTile.Width = 4;
            TileObjectData.newTile.Height = 3;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.DrawYOffset = 4;
            TileObjectData.newTile.Origin = new Point16(1, 2);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            HitSound = CustomSounds.BoneHit;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;
            Main.tileLighted[Type] = true;
            DustType = DustID.InfernoFork;
            MinPick = 5000;
            MineResist = 50;
            LocalizedText name = CreateMapEntryName();
            // name.SetDefault("Skeletal Remains");
            AddMapEntry(new Color(129, 129, 95), name);
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.6f;
            g = 0.3f;
            b = 0.3f;
        }
        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (Main.tile[i, j].TileFrameX == 0 && Main.tile[i, j].TileFrameY == 0)
            {
                if (Main.rand.NextBool(20))
                {
                    int d = Dust.NewDust(new Vector2(i * 16 + 12, j * 16 + 16), 54, 14, DustID.InfernoFork);
                    Main.dust[d].velocity.Y -= 3f;
                    Main.dust[d].noGravity = true;
                }
            }
        }
        public override bool CanExplode(int i, int j) => false;
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            if (RedeTileHelper.CanDeadRing(player))
                player.cursorItemIconID = ItemType<DeadRinger>();
            else
            {
                player.cursorItemIconEnabled = false;
                player.cursorItemIconID = ItemID.None;
            }
        }
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => RedeTileHelper.CanDeadRing(Main.LocalPlayer);
        public override bool RightClick(int i, int j)
        {
            Player player = Main.LocalPlayer;
            if (RedeQuest.DemonSpiritLeftFort)
            {
                int left = i - Main.tile[i, j].TileFrameX / 16 % 4;
                int top = j - Main.tile[i, j].TileFrameY / 16 % 3;

                if (!Main.projectile.Any(projectile => projectile.type == ProjectileType<TileLine_Proj>() && (projectile.ModProjectile as TileLine_Proj).ParentType == Type && projectile.active))
                {
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        int line = Projectile.NewProjectile(new EntitySource_TileUpdate(i, j), new Vector2((left + 2) * 16, (top + 2) * 16 + 4), Vector2.Zero, ProjectileType<TileLine_Proj>(), 0, 0, Main.myPlayer);
                        (Main.projectile[line].ModProjectile as TileLine_Proj).Parent = Framing.GetTileSafely(left, top);
                        (Main.projectile[line].ModProjectile as TileLine_Proj).ParentType = Type;
                        (Main.projectile[line].ModProjectile as TileLine_Proj).text = Language.GetTextValue("Mods.Redemption.Tiles.DemonSkullRemainsTile.Inspect");
                    }
                }
                return true;
            }
            if (RedeTileHelper.CanDeadRing(player))
            {
                static int GetNPCIndex() => NPCType<DemonSpirit>();

                if (NPC.AnyNPCs(GetNPCIndex()))
                    return false;

                int offsetY = j + 3 - (Main.tile[i, j].TileFrameY / 18);
                Vector2 pos = new Vector2(i, offsetY).ToWorldCoordinates();

                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.Bell, pos);

                if (Main.netMode == NetmodeID.SinglePlayer)
                    NPC.NewNPC(new EntitySource_TileUpdate(i, j), (int)pos.X, (int)pos.Y, GetNPCIndex());
                else
                    SpawnNPCFromClient(GetNPCIndex(), pos);

                SoundEngine.PlaySound(SoundID.Item74, pos);
            }
            return true;
        }
        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            RedeTileHelper.DrawSpiritFlare(spriteBatch, i, j, 0, 1.5f, 2.2f);
            return true;
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
    }
    public class DemonSkullRemains : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/DemonSkullRemains";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<DemonSkullRemainsTile>();
        }
    }
}