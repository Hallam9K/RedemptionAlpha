using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Terraria.UI.Chat;

namespace Redemption.Tiles.Furniture.Misc
{
    public class HKStatueTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;
            TileObjectData.newTile.Width = 6;
            TileObjectData.newTile.Height = 10;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16, 16, 16, 16, 16, 20 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.DrawYOffset = -4;
            TileObjectData.newTile.StyleWrapLimit = 2;
            TileObjectData.newTile.StyleMultiplier = 2;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.Direction = TileObjectDirection.PlaceLeft;
            TileObjectData.newTile.Origin = new Point16(2, 9);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
            TileObjectData.newAlternate.Direction = TileObjectDirection.PlaceRight;
            TileObjectData.newAlternate.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, 4, 1);
            TileObjectData.addAlternate(1);
            TileObjectData.addTile(Type);
            DustType = DustType<SlateDust>();
            HitSound = CustomSounds.StoneHit;
            MinPick = 5000;
            MineResist = 15f;
            AddMapEntry(new Color(104, 91, 83));
        }
        public override bool IsTileDangerous(int i, int j, Player player) => true;
        public override void NearbyEffects(int i, int j, bool closer)
        {
            Player player = Main.LocalPlayer;
            if (player.active && !player.dead)
                player.AddBuff(BuffType<HKStatueBuff>(), 20);
            if (closer)
                player.Redemption().foundHall = true;
        }
        public override bool RightClick(int i, int j)
        {
            int left = i - Main.tile[i, j].TileFrameX / 16 % 6;
            int top = j - Main.tile[i, j].TileFrameY / 16 % 10;

            if (!Main.projectile.Any(projectile => projectile.type == ProjectileType<HKStatueLine_Proj>() && (projectile.ModProjectile as HKStatueLine_Proj).ParentType == Type && projectile.active))
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    int line = Projectile.NewProjectile(new EntitySource_TileUpdate(i, j), new Vector2((left + 6) * 16, (top - 2) * 16 + 4), Vector2.Zero, ProjectileType<HKStatueLine_Proj>(), 0, 0, Main.myPlayer);
                    (Main.projectile[line].ModProjectile as HKStatueLine_Proj).Parent = Framing.GetTileSafely(left, top);
                    (Main.projectile[line].ModProjectile as HKStatueLine_Proj).ParentType = Type;
                }
            }
            return true;
        }
        public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
        {
            if (!Main.LocalPlayer.RedemptionAbility().SpiritwalkerActive)
                return;

            Tile tile = Framing.GetTileSafely(i, j);
            if (!TileDrawing.IsVisible(tile))
                return;
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;

            int height = tile.TileFrameY == 36 ? 18 : 16;
            Main.spriteBatch.Draw(Request<Texture2D>(Texture + "_Glow").Value, new Vector2((i * 16) - (int)Main.screenPosition.X, (j * 16) - 4 - (int)Main.screenPosition.Y) + zero, new Rectangle(tile.TileFrameX, tile.TileFrameY, 16, height), Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        }
        public override bool CanExplode(int i, int j) => false;
    }
    public class HKStatueLine_Proj : ModProjectile
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 600;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            overPlayers.Add(index);
        }
        public Tile Parent;
        public int ParentType;
        private readonly float[] textOpacity = new float[4];
        public override void AI()
        {
            if (Parent.HasTile)
                Projectile.timeLeft = 2;
            if (Projectile.localAI[1] > 3)
            {
                for (int i = 0; i < textOpacity.Length; i++)
                    textOpacity[i] -= .005f;
                if (textOpacity[0] < 0)
                    Projectile.Kill();
                return;
            }
            if (Projectile.localAI[0]++ < 0)
                return;
            textOpacity[(int)Projectile.localAI[1]] += 0.01f;
            if (textOpacity[(int)Projectile.localAI[1]] > .6f)
            {
                Projectile.localAI[0] = -60;
                Projectile.localAI[1]++;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            for (int i = 0; i < 4; i++)
            {
                string text = Language.GetTextValue("Mods.Redemption.Tiles.HKStatueTile.Inspect" + i);
                ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, FontAssets.MouseText.Value, text, Projectile.Center + new Vector2(i % 2 == 0 ? 0 : 30, 30 * i) - Main.screenPosition, new Color(255, 234, 155) * textOpacity[i] * .5f, 0, Vector2.Zero, Vector2.One);
            }
            return false;
        }
    }
}