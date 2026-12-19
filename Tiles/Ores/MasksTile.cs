using Microsoft.Xna.Framework.Graphics;
using Redemption.Biomes;
using Redemption.Dusts;
using Redemption.Dusts.Tiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Tiles.Ores
{
    public class MasksTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = true;
            Main.tileBlockLight[Type] = true;
            DustType = DustType<MaskDust>();
            MinPick = 320;
            MineResist = 6f;
            HitSound = CustomSounds.MaskBreak;
            LocalizedText name = CreateMapEntryName();
            // name.SetDefault("Vessel Fragments");
            AddMapEntry(new Color(210, 200, 191), name);
        }
        public bool breakCheck;
        public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
        {
            if (!fail && !WorldGen.gen)
            {
                if (breakCheck)
                    return;
                breakCheck = true;
                for (int k = i - 2; k <= i + 2; k++)
                {
                    for (int l = j - 2; l <= j + 2; l++)
                    {
                        if ((k != i || l != j) && Main.tile[k, l].HasTile && Main.tile[k, l].TileType == Type && !Main.rand.NextBool(2))
                        {
                            WorldGen.KillTile(k, l, noItem: true);
                            if (Main.netMode == NetmodeID.Server)
                                NetMessage.SendData(MessageID.TileManipulation, -1, -1, null, 0, k, l);
                        }
                    }
                }
                breakCheck = false;
            }
        }
        public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
        {
            if (Main.rand.NextBool(4000) && Main.LocalPlayer.InModBiome<SoullessBiome>())
                Dust.NewDust(new Vector2(i * 16, j * 16), 0, 0, DustType<SoullessScreenDust>());
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
        public override bool CanExplode(int i, int j) => false;
    }
}