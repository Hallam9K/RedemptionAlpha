using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Items.Materials.PostML;
using Redemption.Items.Placeable.Furniture.Kingdom;
using Redemption.Items.Tools.PostML;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Furniture.Kingdom
{
    public class AncientSmelteryTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLighted[Type] = true;
            TileID.Sets.HasOutlines[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;
            TileObjectData.newTile.Width = 4;
            TileObjectData.newTile.Height = 6;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.StyleLineSkip = 2;
            TileObjectData.newTile.Direction = TileObjectDirection.PlaceLeft;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.Origin = new Point16(1, 5);
            TileObjectData.newTile.DrawYOffset = 2;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Direction = TileObjectDirection.PlaceRight;
            TileObjectData.addAlternate(1);
            TileObjectData.addTile(Type);
            DustType = DustType<SlateDust>();
            LocalizedText name = CreateMapEntryName();
            //name.SetDefault("Ancient Smeltery");
            AddMapEntry(new Color(58, 57, 59), name);
            MinPick = 5000;
            MineResist = 10f;
            HitSound = SoundID.Tink;
            AnimationFrameHeight = 108;
            AdjTiles = new int[] { TileID.AdamantiteForge };
        }
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
        {
            return !KingdomArea.smelteryLit;
        }
        public override bool RightClick(int i, int j)
        {
            int left = i - Main.tile[i, j].TileFrameX / 16 % 4;
            int top = j - Main.tile[i, j].TileFrameY / 16 % 6;

            Player player = Main.LocalPlayer;
            if (!KingdomArea.smelteryLit)
            {
                int coal = player.FindItem(ItemType<ScorchingCoal>());
                if (coal >= 0)
                {
                    int amt = player.inventory[coal].stack;
                    amt = (int)MathHelper.Min(amt, 120 - KingdomArea.smelteryFuel);
                    player.inventory[coal].stack -= amt;
                    if (player.inventory[coal].stack <= 0)
                        player.inventory[coal] = new Item();
                    SoundEngine.PlaySound(SoundID.Item20, player.position);
                    for (int k = 0; k < 6; k++)
                    {
                        int d = Dust.NewDust(new Vector2((left + 2) * 16 + 12, (top + 5) * 16 + 4), 8, 8, DustID.Torch, -1, 0, 0, default, 2f);
                        Main.dust[d].velocity.X -= 2f;
                        Main.dust[d].noGravity = true;
                    }
                    for (int k = 0; k < 6; k++)
                    {
                        int d = Dust.NewDust(new Vector2((left + 2) * 16 + 12, (top + 5) * 16 + 4), 8, 8, DustID.Torch, 1, 0, 0, default, 2f);
                        Main.dust[d].velocity.X += 2f;
                        Main.dust[d].noGravity = true;
                    }
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        KingdomArea.smelteryFuel += amt;
                        if (KingdomArea.smelteryFuel >= 120)
                        {
                            string status = Mod.GetLocalization("StatusMessage.Progression.AncientSmelteryLit").Value;
                            if (Main.netMode == NetmodeID.Server)
                                ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(status), new Color(50, 255, 130));
                            else if (Main.netMode == NetmodeID.SinglePlayer)
                                Main.NewText(Language.GetTextValue(status), new Color(50, 255, 130));

                            KingdomArea.smelteryLit = true;
                            SoundEngine.PlaySound(CustomSounds.FlameRise);
                            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 20;
                            for (int x = -100; x <= 100; x++)
                            {
                                for (int y = -100; y <= 100; y++)
                                {
                                    int type = Framing.GetTileSafely(left + x, top + y).TileType;
                                    if (type == TileType<EvergoldCogBigTile>() || type == TileType<EvergoldCogGiantTile>() || type == TileType<EvergoldCogMediumTile>() || type == TileType<EvergoldCogSmallTile>())
                                    {
                                        for (int k = 0; k < 6; k++)
                                            Dust.NewDust(new Vector2((left + x) * 16, (top + y) * 16), 16, 16, DustID.MartianSaucerSpark, Scale: 2f);
                                    }
                                }
                            }
                        }
                        if (Main.netMode != NetmodeID.SinglePlayer)
                            NetMessage.SendData(MessageID.WorldData);
                    }
                }
                else
                {
                    if (!Main.projectile.Any(projectile => projectile.type == ProjectileType<TileLine_Proj>() && (projectile.ModProjectile as TileLine_Proj).ParentType == Type && projectile.active))
                    {
                        if (Main.netMode != NetmodeID.MultiplayerClient)
                        {
                            int line = Projectile.NewProjectile(new EntitySource_TileUpdate(i, j), new Vector2((left + 2) * 16, (top + 5) * 16 + 4), Vector2.Zero, ProjectileType<TileLine_Proj>(), 0, 0, Main.myPlayer);
                            (Main.projectile[line].ModProjectile as TileLine_Proj).Parent = Framing.GetTileSafely(left, top);
                            (Main.projectile[line].ModProjectile as TileLine_Proj).ParentType = Type;
                            (Main.projectile[line].ModProjectile as TileLine_Proj).text = Language.GetTextValue("Mods.Redemption.Tiles.AncientSmelteryTile.Inspect");
                        }
                    }
                }
            }
            return true;
        }
        public override void MouseOver(int i, int j)
        {
            Main.LocalPlayer.cursorItemIconEnabled = true;
            Main.LocalPlayer.cursorItemIconID = -1;
            if (KingdomArea.smelteryLit)
                Main.LocalPlayer.cursorItemIconText = "";
            else
                Main.LocalPlayer.cursorItemIconText = Language.GetTextValue("Mods.Redemption.Tiles.AncientSmelteryTile.Fuel") + KingdomArea.smelteryFuel + "/120";
        }
        public override void AnimateTile(ref int frame, ref int frameCounter)
        {
            if (KingdomArea.smelteryLit)
            {
                if (++frameCounter >= 4)
                {
                    frameCounter = 0;
                    frame++;
                    if (frame > 3)
                        frame = 1;
                }
            }
            else
                frame = 0;
        }
        public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            if (!TileDrawing.IsVisible(tile))
                return;
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;
            int height = tile.TileFrameY % AnimationFrameHeight >= 16 ? 18 : 16;
            int animate = Main.tileFrame[Type] * AnimationFrameHeight;

            Texture2D texture = Request<Texture2D>(Texture + "_Glow").Value;
            Rectangle frame = new(tile.TileFrameX, tile.TileFrameY + animate, 16, height);
            ulong randSeed = Main.TileFrameSeed ^ (ulong)((long)j << 32 | (uint)i);
            Color color = new(100, 100, 100, 0);
            for (int k = 0; k < 7; k++)
            {
                float xx = Utils.RandomInt(ref randSeed, -10, 11) * 0.15f;
                float yy = Utils.RandomInt(ref randSeed, -10, 1) * 0.35f;
                Vector2 drawPosition = new Vector2(i * 16 - (int)Main.screenPosition.X + xx, j * 16 - (int)Main.screenPosition.Y + yy) + zero;
                spriteBatch.Draw(texture, drawPosition, frame, color, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
            }
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            if (KingdomArea.smelteryLit)
            {
                r = 1f;
                g = 0.7f;
                b = 0.7f;
            }
        }
        public override bool CanExplode(int i, int j) => false;
        public override bool CanKillTile(int i, int j, ref bool blockDamaged)
        {
            if (Main.LocalPlayer.HeldItem.type == ItemType<NanoAxe2>())
                return true;
            return false;
        }
    }
    public class AncientSmelteryTileSafe : ModTile
    {
        public override string Texture => "Redemption/Tiles/Furniture/Kingdom/AncientSmelteryTile";
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLighted[Type] = true;
            TileObjectData.newTile.Width = 4;
            TileObjectData.newTile.Height = 6;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16, 16 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.Direction = TileObjectDirection.PlaceLeft;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.Origin = new Point16(1, 5);
            TileObjectData.newTile.DrawYOffset = 2;
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Direction = TileObjectDirection.PlaceRight;
            TileObjectData.addAlternate(1);
            TileObjectData.addTile(Type);
            DustType = DustType<SlateDust>();
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(58, 57, 59), name);
            RegisterItemDrop(ItemType<AncientSmeltery>());
            MinPick = 300;
            MineResist = 10f;
            HitSound = SoundID.Tink;
            AnimationFrameHeight = 108;
            AdjTiles = new int[] { TileType<AncientSmelteryTile>() };
        }
        public override void AnimateTile(ref int frame, ref int frameCounter)
        {
            if (++frameCounter >= 4)
            {
                frameCounter = 0;
                frame++;
                if (frame > 3)
                    frame = 1;
            }
        }
        public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            if (!TileDrawing.IsVisible(tile))
                return;
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;
            int height = tile.TileFrameY % AnimationFrameHeight >= 16 ? 18 : 16;
            int animate = Main.tileFrame[Type] * AnimationFrameHeight;

            Texture2D texture = Request<Texture2D>(Texture + "_Glow").Value;
            Rectangle frame = new(tile.TileFrameX, tile.TileFrameY + animate, 16, height);
            ulong randSeed = Main.TileFrameSeed ^ (ulong)((long)j << 32 | (uint)i);
            Color color = new(100, 100, 100, 0);
            for (int k = 0; k < 7; k++)
            {
                float xx = Utils.RandomInt(ref randSeed, -10, 11) * 0.15f;
                float yy = Utils.RandomInt(ref randSeed, -10, 1) * 0.35f;
                Vector2 drawPosition = new Vector2(i * 16 - (int)Main.screenPosition.X + xx, j * 16 - (int)Main.screenPosition.Y + yy) + zero;
                spriteBatch.Draw(texture, drawPosition, frame, color, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
            }
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 1f;
            g = 0.7f;
            b = 0.7f;
        }
        public override bool CanExplode(int i, int j) => false;
    }
    public class AncientSmelteryUnsafe : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/AncientSmeltery";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<AncientSmelteryTile>();
        }
    }
}