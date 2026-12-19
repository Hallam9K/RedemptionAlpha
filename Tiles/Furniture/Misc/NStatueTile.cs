using Redemption.Dusts.Tiles;
using Redemption.Globals;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Terraria.UI.Chat;

namespace Redemption.Tiles.Furniture.Misc
{
    public class NStatueTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;
            TileObjectData.newTile.Width = 7;
            TileObjectData.newTile.Height = 7;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16, 16, 22 };
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.StyleWrapLimit = 2;
            TileObjectData.newTile.StyleMultiplier = 2;
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.DrawYOffset = -6;
            TileObjectData.newTile.Direction = TileObjectDirection.PlaceLeft;
            TileObjectData.newTile.Origin = new Point16(2, 4);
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
        public override bool RightClick(int i, int j)
        {
            int left = i - Main.tile[i, j].TileFrameX / 16 % 7;
            int top = j - Main.tile[i, j].TileFrameY / 16 % 7;

            if (!Main.projectile.Any(projectile => projectile.type == ProjectileType<NStatueLine_Proj>() && (projectile.ModProjectile as NStatueLine_Proj).ParentType == Type && projectile.active))
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    int line = Projectile.NewProjectile(new EntitySource_TileUpdate(i, j), new Vector2((left + 6) * 16, (top - 2) * 16 + 4), Vector2.Zero, ProjectileType<NStatueLine_Proj>(), 0, 0, Main.myPlayer);
                    (Main.projectile[line].ModProjectile as NStatueLine_Proj).Parent = Framing.GetTileSafely(left, top);
                    (Main.projectile[line].ModProjectile as NStatueLine_Proj).ParentType = Type;
                }
            }
            return true;
        }
        public override bool CanExplode(int i, int j) => false;
    }
    public class NStatueLine_Proj : ModProjectile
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
        private readonly float[] textOpacity = new float[6];
        public override void AI()
        {
            if (Parent.HasTile)
                Projectile.timeLeft = 2;
            if (Projectile.localAI[1] > 5)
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
            for (int i = 0; i < 6; i++)
            {
                string text = Language.GetTextValue("Mods.Redemption.Tiles.NStatueTile.Inspect" + i);
                ChatManager.DrawColorCodedStringWithShadow(Main.spriteBatch, FontAssets.MouseText.Value, text, Projectile.Center + new Vector2(i % 2 == 0 ? 0 : 30, 30 * i) - Main.screenPosition, new Color(255, 234, 155) * textOpacity[i] * .5f, 0, Vector2.Zero, Vector2.One);
            }
            return false;
        }
    }
}