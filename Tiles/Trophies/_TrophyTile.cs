using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Helpers;
using Redemption.Items.Placeable.Trophies;
using Redemption.Items.Quest.KingSlayer;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.Trophies
{
    public abstract class BaseTrophyTile : ModTile
    {
        public virtual void SetSafeStaticDefaults() { }
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = true;
            TileID.Sets.FramesOnKillWall[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3Wall);
            TileObjectData.addTile(Type);

            AddMapEntry(new Color(120, 85, 60), Language.GetText("MapObject.Trophy"));
            DustType = DustID.WoodFurniture;
            SetSafeStaticDefaults();
        }
    }
    public class AkanKirvesTrophyTile : BaseTrophyTile { }
    public class BasanTrophyTile : BaseTrophyTile
    {
        public override void SetSafeStaticDefaults()
        {
            Main.tileLighted[Type] = true;
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.4f;
            g = 0.2f;
            b = 0.1f;
        }
        public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
        {
            RedeTileHelper.SimpleGlowmask(i, j, RedeColor.COLOR_GLOWPULSE, Texture);
        }
    }
    public class CockatriceTrophyTile : BaseTrophyTile { }
    public class EaglecrestGolemTrophyTile : BaseTrophyTile { }
    public class ErhanTrophyTile : BaseTrophyTile { }
    public class FowlEmperorTrophyTile : BaseTrophyTile { }
    public class KeeperTrophyTile : BaseTrophyTile { }
    public class KS3TrophyTile : BaseTrophyTile { }
    public class NebuleusTrophyTile : BaseTrophyTile { }
    public class OmegaCleaverTrophyTile : BaseTrophyTile { }
    public class OmegaGigaporaTrophyTile : BaseTrophyTile { }
    public class OmegaObliteratorTrophyTile : BaseTrophyTile { }
    public class PZTrophyTile : BaseTrophyTile { }
    public class SkullDiggerTrophyTile : BaseTrophyTile { }
    public class SoITrophyTile : BaseTrophyTile { }
    public class ThornTrophyTile : BaseTrophyTile { }
    public class UkonKirvesTrophyTile : BaseTrophyTile { }
    public class WardenTrophyTile : BaseTrophyTile
    {
        public override void SetSafeStaticDefaults()
        {
            AnimationFrameHeight = 54;
        }
        public override void AnimateTile(ref int frame, ref int frameCounter)
        {
            if (++frameCounter >= 4)
            {
                frameCounter = 0;
                frame++;
                if (frame > 3)
                    frame = 0;
            }
        }
    }
    public class AlrokTrophyTile : BaseTrophyTile { }
    public class AncientAutomatonTrophyTile : BaseTrophyTile { }
    public class VentriloquistTrophyTile : BaseTrophyTile
    {
        public override void SetSafeStaticDefaults()
        {
            RegisterItemDrop(ItemType<VentriloquistTrophy>());
        }
        bool swap;
        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (!swap && !MiscHelper.OnScreen((new Vector2(i, j) * 16) - Main.screenPosition, new Vector2(48, 48)))
            {
                swap = true;
                int left = i - Main.tile[i, j].TileFrameX / 18 % 3;
                int top = j - Main.tile[i, j].TileFrameY / 18 % 3;
                for (int x = left; x < left + 3; x++)
                {
                    for (int y = top; y < top + 3; y++)
                    {
                        if (Main.tile[x, y].TileFrameX >= 54)
                            Main.tile[x, y].TileFrameX -= 54;
                        else
                            Main.tile[x, y].TileFrameX += 54;
                    }
                }
            }
            else
            {
                swap = false;
            }
        }
    }
    public class FoolTrophyTile : BaseTrophyTile { }
    public class NozaTrophyTile : BaseTrophyTile { }
    public class EymenTrophyTile : BaseTrophyTile { }
    public class OmegaSlayerTrophyTile : BaseTrophyTile
    {
        public override void SetSafeStaticDefaults()
        {
            Main.tileLighted[Type] = true;
            AnimationFrameHeight = 54;
        }
        public override void AnimateTile(ref int frame, ref int frameCounter)
        {
            if (++frameCounter >= 8)
            {
                frameCounter = 0;
                frame++;
                if (frame > 6)
                    frame = 0;
            }
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.8f;
            g = 0.0f;
            b = 0.0f;
        }
        public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
        {
            RedeTileHelper.SimpleGlowmask(i, j, Color.White, Texture, 54, Type);
        }
    }
    public class ObsidianWatcherTrophyTile : BaseTrophyTile { }
}