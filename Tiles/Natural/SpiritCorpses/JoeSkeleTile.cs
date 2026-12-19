using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Items;
using Redemption.Items.Armor.Vanity.Joe;
using Redemption.Items.Usable;
using Redemption.NPCs.Kingdom;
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
using static Redemption.Globals.RedeNet;

namespace Redemption.Tiles.Natural.SpiritCorpses
{
    public class JoeSkeleTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            TileID.Sets.HasOutlines[Type] = true;
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;
            TileObjectData.newTile.Width = 4;
            TileObjectData.newTile.Height = 3;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16 };
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.DrawYOffset = 2;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);
            DustType = DustID.Web;
            MinPick = 5000;
            MineResist = 8f;
            AddMapEntry(new Color(153, 153, 117));
        }
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            if (RedeTileHelper.CanDeadRing(player))
                player.cursorItemIconID = ItemType<DeadRinger>();
            else
                player.cursorItemIconID = ItemType<HintIcon>();
        }
        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (Main.tile[i, j].TileFrameX % 72 == 0 && Main.tile[i, j].TileFrameY == 0)
            {
                if (Main.rand.NextBool(20))
                {
                    int d = Dust.NewDust(new Vector2(i * 16, j * 16 + 16), 64, 32, DustID.DungeonSpirit);
                    Main.dust[d].velocity.Y -= 3f;
                    Main.dust[d].noGravity = true;
                }
            }
        }
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
        {
            int left = i - Main.tile[i, j].TileFrameX / 18 % 4;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 3;
            return Main.tile[left, top].TileFrameX == 0 || RedeTileHelper.CanDeadRing(Main.LocalPlayer);
        }
        public override bool RightClick(int i, int j)
        {
            Player player = Main.LocalPlayer;
            int left = i - Main.tile[i, j].TileFrameX / 18 % 4;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 3;
            if (RedeTileHelper.CanDeadRing(player))
            {
                if (RedeBossDowned.foolDeath >= 7 && RedeBossDowned.downedFool)
                {
                    if (!Main.projectile.Any(projectile => projectile.type == ProjectileType<TileLine_Proj>() && (projectile.ModProjectile as TileLine_Proj).ParentType == Type && projectile.active))
                    {
                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            int line = Projectile.NewProjectile(new EntitySource_TileUpdate(i, j), new Vector2((left + 2) * 16, (top + 2) * 16 + 4), Vector2.Zero, ProjectileType<TileLine_Proj>(), 0, 0, Main.myPlayer);
                            (Main.projectile[line].ModProjectile as TileLine_Proj).Parent = Framing.GetTileSafely(left, top);
                            (Main.projectile[line].ModProjectile as TileLine_Proj).ParentType = Type;
                            (Main.projectile[line].ModProjectile as TileLine_Proj).text = Language.GetTextValue("Mods.Redemption.Tiles.HeavyAutomatonRemainsTile.Inspect");
                        }
                    }
                    return true;
                }

                static int GetNPCIndex() => NPCType<SpiritJoe>();

                if (NPC.AnyNPCs(GetNPCIndex()))
                    return false;

                int minus = 0;
                if (Main.tile[left, top].TileFrameX >= 72)
                    minus = 4;
                int offsetX = i + 2 - (Main.tile[i, j].TileFrameX / 18) + minus;
                int offsetY = j + 3 - (Main.tile[i, j].TileFrameY / 18);

                Vector2 pos = new Vector2(offsetX, offsetY).ToWorldCoordinates();

                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.Bell, pos);

                if (Main.netMode == NetmodeID.SinglePlayer)
                    NPC.NewNPC(new EntitySource_TileUpdate(i, j), (int)pos.X, (int)pos.Y, GetNPCIndex());
                else
                    SpawnNPCFromClient(GetNPCIndex(), pos);

                SoundEngine.PlaySound(SoundID.Item74, pos);
                return true;
            }
            else
            {
                if (Main.tile[left, top].TileFrameX == 0)
                {
                    player.QuickSpawnItem(new EntitySource_TileInteraction(player, i, j), ItemType<JoesBanjo>());
                    player.QuickSpawnItem(new EntitySource_TileInteraction(player, i, j), ItemType<JoesHat>());
                    player.QuickSpawnItem(new EntitySource_TileInteraction(player, i, j), ItemType<JoesShirt>());
                    player.QuickSpawnItem(new EntitySource_TileInteraction(player, i, j), ItemType<JoesBoots>());
                    for (int x = left; x < left + 4; x++)
                    {
                        for (int y = top; y < top + 3; y++)
                        {
                            if (Main.tile[x, y].TileFrameX < 72)
                                Main.tile[x, y].TileFrameX += 72;
                        }
                    }
                    return true;
                }
            }
            return false;
        }
        public override void KillMultiTile(int i, int j, int frameX, int frameY)
        {
            int left = i - Main.tile[i, j].TileFrameX / 18 % 4;
            int top = j - Main.tile[i, j].TileFrameY / 18 % 3;
            if (Main.tile[left, top].TileFrameX == 0)
            {
                Player player = Main.LocalPlayer;
                player.QuickSpawnItem(new EntitySource_TileInteraction(player, i, j), ItemType<JoesBanjo>());
                player.QuickSpawnItem(new EntitySource_TileInteraction(player, i, j), ItemType<JoesHat>());
                player.QuickSpawnItem(new EntitySource_TileInteraction(player, i, j), ItemType<JoesShirt>());
                player.QuickSpawnItem(new EntitySource_TileInteraction(player, i, j), ItemType<JoesBoots>());
            }
        }
        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            RedeTileHelper.DrawSpiritFlare(spriteBatch, i, j, 72, 1.8f, 1.8f);
            return true;
        }
        public override bool CanExplode(int i, int j) => false;
    }
    public class JoeSkele : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/JoeSkele";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<JoeSkeleTile>();
        }
    }
}