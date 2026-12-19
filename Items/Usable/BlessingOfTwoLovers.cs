using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Particles;
using Redemption.Rarities;
using Redemption.Textures;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Usable
{
    public class BlessingOfTwoLovers : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.ArcaneS);
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ItemNoGravity[Item.type] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 90;
            Item.height = 68;
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.UseSound = SoundID.Item4;
            Item.noUseGraphic = true;
            Item.consumable = true;
            Item.rare = RarityType<SoullessRarity>();
        }
        public override bool? UseItem(Player player)
        {
            if (!player.Redemption().usedTwoLoversBlessing)
            {
                player.Redemption().usedTwoLoversBlessing = true;
                player.Redemption().passiveEffectsUISeen = false;
            }
            player.Redemption().twoLoversBlessing = true;
            if (!Main.dedServ)
            {
                SoundEngine.PlaySound(CustomSounds.Magic1, player.position);
                SoundEngine.PlaySound(CustomSounds.EmpyreanAegis.WithPitchOffset(0.5f), player.position);
            }
            for (int i = 0; i < 100; i++)
            {
                RedeParticleManager.CreateQuadParticle2(player.Center + RedeHelper.Spread(300), new Vector2(0, -Main.rand.NextFloat(1, 4)), new Vector2(Main.rand.NextFloat(.5f, 1f)), new Color(182, 255, 253, 0), new Color(135, 198, 212, 0), 120, .96f, 1, Main.rand.NextFloat(.7f, 1.3f));
            }
            return true;
        }
        public override void PostUpdate()
        {
            Lighting.AddLight(Item.Center, Color.Cyan.ToVector3() * Main.essScale);
            if (!Main.rand.NextBool(10))
                return;

            int sparkle = Dust.NewDust(Item.position, Item.width, Item.height,
                DustID.DungeonSpirit, 0, 0, 20);
            Main.dust[sparkle].velocity.X = 0;
            Main.dust[sparkle].velocity.Y = -2;
            Main.dust[sparkle].noGravity = true;
        }
        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White with { A = 100 };
        }
        public override void PostDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            Asset<Texture2D> glow = CommonTextures.BigFlare;
            Vector2 origin2 = glow.Size() / 2;

            float rand = Main.rand.NextFloat(.98f, 1.02f);
            spriteBatch.Draw(glow.Value, position, null, new Color(182, 255, 253, 0) * rand * .5f, 0, origin2, scale * rand * .5f, 0, 0f);
            rand = Main.rand.NextFloat(.98f, 1.02f);
            spriteBatch.Draw(glow.Value, position, null, new Color(135, 198, 212, 0) * rand * .5f, 0, origin2, scale * rand, 0, 0f);
        }
        public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
        {
            Asset<Texture2D> glow = CommonTextures.BigFlare;
            Vector2 origin = glow.Size() / 2;

            float rand = Main.rand.NextFloat(.98f, 1.02f);
            spriteBatch.Draw(glow.Value, Item.Center - Main.screenPosition, null, new Color(182, 255, 253, 0) * rand * .5f, 0, origin, scale * rand * .5f, 0, 0f);
            rand = Main.rand.NextFloat(.98f, 1.02f);
            spriteBatch.Draw(glow.Value, Item.Center - Main.screenPosition, null, new Color(135, 198, 212, 0) * rand * .5f, 0, origin, scale * rand, 0, 0f);
        }
    }
}