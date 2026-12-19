using Microsoft.Xna.Framework.Graphics;
using Redemption.Projectiles.Ranged;
using Redemption.Rarities;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class RuneChip : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1000;
        }

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 36;
            Item.maxStack = 99999;
            Item.value = 0;
            Item.ammo = Type;
            Item.notAmmo = true;
            Item.consumable = true;
            Item.shoot = ProjectileType<RuneChipBullet>();
            Item.rare = RarityType<TurquoiseRarity>();
        }

        Asset<Texture2D> numberTex;
        public override void PostDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            numberTex ??= Request<Texture2D>(Texture + "_Number");

            int numberFrame = 0;
            if (Item.stack >= 5)
                numberFrame++;
            if (Item.stack >= 10)
                numberFrame++;
            if (Item.stack >= 100)
                numberFrame++;
            if (Item.stack >= 500)
                numberFrame++;
            if (Item.stack >= 1000)
                numberFrame++;
            Rectangle rect = numberTex.Frame(1, 6, 0, numberFrame);
            Vector2 numOrigin = rect.Size() / 2;

            spriteBatch.Draw(numberTex.Value, position - new Vector2(0, 1), rect, drawColor, 0, numOrigin, scale, 0, 0f);
            return;
        }
        public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
        {
            numberTex ??= Request<Texture2D>(Texture + "_Number");
            int numberFrame = 0;
            if (Item.stack >= 5)
                numberFrame++;
            if (Item.stack >= 10)
                numberFrame++;
            if (Item.stack >= 100)
                numberFrame++;
            if (Item.stack >= 500)
                numberFrame++;
            if (Item.stack >= 1000)
                numberFrame++;
            Rectangle rect = numberTex.Frame(1, 6, 0, numberFrame);
            Vector2 numOrigin = rect.Size() / 2;

            spriteBatch.Draw(numberTex.Value, Item.Center - new Vector2(0, 1) - Main.screenPosition, rect, lightColor, rotation, numOrigin, scale, 0, 0f);
            return;
        }
    }
}