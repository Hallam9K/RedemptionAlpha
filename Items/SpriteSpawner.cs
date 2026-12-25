using Microsoft.Xna.Framework.Graphics;
using Redemption.UI.ChatUI;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using static Redemption.Effects.RenderTargets.BasicLayer;

namespace Redemption.Items
{
    public class SpriteSpawner : ModItem, IBasicSprite
    {
        public static int x;
        public static int y;
        public int divisions;
        public Vector2 offset = new(0f, 0f);
        public bool active = x != 0 && y != 0;
        public bool Active { get => Item.active; set => Item.active = value; }
        public float progress;
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Sprite Spawner");
            /* Tooltip.SetDefault("Spawns sprites at the cursor and continuously draws them at that location.\n" +
                               "Can be used to test shaders. You should use Edit and Continue to do this."); */
        }
        public override void SetDefaults()
        {
            Item.width = 44;
            Item.height = 44;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.rare = ItemRarityID.Purple;
        }
        public override bool AltFunctionUse(Player player) => true;
        public int ge;
        public override bool? UseItem(Player player)
        {
            Mod mod = Redemption.Instance;

            /*Dictionary<Color, int> colorToTile = new()
            {
                [new Color(127, 0, 0)] = ModContent.TileType<ShinkiteBrickTile>(),
                [new Color(255, 216, 0)] = ModContent.TileType<ShinkiteBeamTile>(),
                [new Color(0, 0, 255)] = ModContent.TileType<DarkShinkiteBrickTile>(),
                [new Color(255, 100, 0)] = TileID.HellstoneBrick,
                [new Color(255, 0, 255)] = TileID.ObsidianBrick,
                [new Color(255, 100, 255)] = TileID.SapphireGemspark,
                [new Color(0, 100, 255)] = TileID.Chain,
                [new Color(0, 255, 255)] = ModContent.TileType<ShinkiteTile2>(),
                [new Color(0, 255, 0)] = TileID.Grate,
                [new Color(150, 150, 150)] = -2,
                [Color.Black] = -1
            };
            Dictionary<Color, int> colorToWall = new()
            {
                [new Color(0, 0, 255)] = ModContent.WallType<ShinkiteBrickWallTileUnsafe>(),
                [new Color(0, 0, 100)] = ModContent.WallType<DarkShinkiteBrickWallTile>(),
                [new Color(255, 255, 0)] = ModContent.WallType<FlowingLavafallWallTile>(),
                [new Color(255, 100, 0)] = WallID.HellstoneBrickUnsafe,
                [new Color(255, 0, 255)] = WallID.ObsidianBrickUnsafe,
                [new Color(150, 150, 150)] = -2,
                [Color.Black] = -1
            };

            TexGenData tex = TexGen.GetTextureForGen("Redemption/WorldGeneration/BlazingBastion/innersewer");
            TexGenData texWall = TexGen.GetTextureForGen("Redemption/WorldGeneration/BlazingBastion/innersewer_Walls");
            TexGenData texLiquid = TexGen.GetTextureForGen("Redemption/WorldGeneration/BlazingBastion/innersewer_Liquid");
            TexGenData texSlope = TexGen.GetTextureForGen("Redemption/WorldGeneration/BlazingBastion/innersewer_Slopes");
            TexGen gen = TexGen.GetTexGenerator(tex, colorToTile, texWall, colorToWall, texLiquid, texSlope);
            Point16 origin = new((int)Main.MouseWorld.X / 16, (int)Main.MouseWorld.Y / 16);
            gen.Generate(origin.X, origin.Y, true, false);

            WorldGen.PlaceObject(origin.X + 30, origin.Y + 36, TileType<InnerSewerGateTile>(), false, direction: 1);
            WorldGen.PlaceObject(origin.X + 511, origin.Y + 219, TileType<BoroMuralTile>());

            for (int x = origin.X; x < origin.X + 650; x++)
                for (int y = origin.Y; y < origin.Y + 300; y++)
                {
                    switch (Framing.GetTileSafely(x, y).TileType)
                    {
                        case TileID.SapphireGemspark:
                            Framing.GetTileSafely(x, y).ClearTile();
                            WorldGen.PlaceTile(x, y, TileID.Platforms, true, false, -1, 13);
                            break;
                    }

                    if (Framing.GetTileSafely(x, y).TileType == TileType<ShinkiteBeamTile>() && WorldGen.InWorld(x, y))
                        Framing.GetTileSafely(x, y).TileColor = PaintID.BlackPaint;
                    if (Framing.GetTileSafely(x, y).TileType == TileID.Grate && WorldGen.InWorld(x, y))
                        Framing.GetTileSafely(x, y).TileColor = PaintID.BlackPaint;
                }*/

            //Point16 origin = new((int)Main.MouseWorld.X / 16, (int)Main.MouseWorld.Y / 16);
            //WorldGen.PlaceObject(origin.X, origin.Y, TileType<BoroMuralTile>());

            return true;
        }
        private void Chain_OnSymbolTrigger(Dialogue dialogue, string signature)
        {
            Talk(signature, Color.LightGreen);
        }
        public static void Talk(string message, Color color) => Main.NewText(message, color.R, color.G, color.B);
        public void Draw(SpriteBatch spriteBatch)
        {
            //float sin = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 6f) + 1f / 4f + 1f;

            //progress += 1f;

            //if(progress % Main.rand.Next(18, 20) == 0)
            //    ParticleSystem.NewParticle(new Vector2(x * 16, y * 16), Vector2.Zero, new EmberParticle(), Color.White, 1f);

            // Draw code here.
            //Effect effect = ModContent.Request<Effect>("Redemption/Effects/Circle").Value;
            //effect.Parameters["uColor"]?.SetValue(new Vector4(1f, 1f, 1f, 1f));
            //effect.Parameters["uOpacity"]?.SetValue(1f);
            //effect.Parameters["uProgress"]?.SetValue(progress / 100f);
            //effect.CurrentTechnique.Passes[0].Apply();

            //Texture2D circle = ModContent.Request<Texture2D>("Redemption/Textures/EmptyPixel").Value;

            //spriteBatch.Draw(circle, new Vector2(x * 16, y * 16) - Main.screenPosition, Color.White);
            //spriteBatch.Draw(circle, new Vector2(x * 16, y * 16) - Main.screenPosition - new Vector2(progress * 0.5f * sin, progress * 0.5f * sin), new Rectangle(0, 0, 1, 1), Color.White, 0f, Vector2.Zero, progress * sin, SpriteEffects.None, 0f);
        }
    }
}
