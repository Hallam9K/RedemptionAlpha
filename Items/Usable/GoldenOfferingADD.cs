using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Rarities;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class GoldenOfferingADD : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 30;
            Item.maxStack = 1;
            Item.rare = RarityType<TurquoiseRarity>();
        }
        public override void PostUpdate()
        {
            Lighting.AddLight(Item.Center, Color.Yellow.ToVector3() * 0.6f * Main.essScale);
        }
        private float drawTimer;
        public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            Texture2D texture = TextureAssets.Item[Item.type].Value;
            Texture2D glow = Request<Texture2D>(Texture + "_Glow").Value;
            RedeDraw.DrawTreasureBagEffect(spriteBatch, glow, ref drawTimer, position, new Rectangle(0, 0, texture.Width, texture.Height), drawColor, 0, origin, scale);
            spriteBatch.Draw(glow, position, new Rectangle(0, 0, texture.Width, texture.Height), Color.White, 0, origin, scale, 0, 0f);
            spriteBatch.Draw(texture, position, new Rectangle(0, 0, texture.Width, texture.Height), drawColor, 0, origin, scale, 0, 0f);
            return false;
        }
        public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
        {
            Texture2D texture = TextureAssets.Item[Item.type].Value;
            Texture2D glow = Request<Texture2D>(Texture + "_Glow").Value;
            Rectangle frame;
            if (Main.itemAnimations[Item.type] != null)
                frame = Main.itemAnimations[Item.type].GetFrame(texture, Main.itemFrameCounter[whoAmI]);
            else
                frame = texture.Frame();
            Vector2 origin = frame.Size() / 2f;

            RedeDraw.DrawTreasureBagEffect(spriteBatch, glow, ref drawTimer, Item.Center - Main.screenPosition, frame, lightColor, rotation, origin, scale);
            spriteBatch.Draw(glow, Item.Center - Main.screenPosition, frame, Color.White, rotation, origin, scale, SpriteEffects.None, 0f);
            spriteBatch.Draw(texture, Item.Center - Main.screenPosition, frame, lightColor, rotation, origin, scale, SpriteEffects.None, 0f);
            return false;
        }
    }
    public class GoldenOfferingPZ : GoldenOfferingADD
    {
        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 26;
            Item.maxStack = 1;
            Item.rare = RarityType<TurquoiseRarity>();
        }
        public override void PostUpdate()
        {
            Lighting.AddLight(Item.Center, Color.Green.ToVector3() * 0.6f * Main.essScale);
        }
    }
    public class GoldenOfferingWarden : GoldenOfferingADD
    {
        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 42;
            Item.maxStack = 1;
            Item.rare = RarityType<TurquoiseRarity>();
        }
        public override void PostUpdate()
        {
            Lighting.AddLight(Item.Center, Color.Gray.ToVector3() * 0.6f * Main.essScale);
        }
    }
}