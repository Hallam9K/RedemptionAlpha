using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Buffs;
using Redemption.Globals;
using Redemption.Globals.Items;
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
    public class BlessingOfTheDepths : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(ElementID.EarthS);
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ItemNoGravity[Item.type] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 98;
            Item.height = 118;
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.UseSound = SoundID.Item4;
            Item.noUseGraphic = true;
            Item.consumable = true;
            Item.rare = RarityType<KingdomRarity>();
            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<DepthAngelBuff>());
        }
        public override bool? UseItem(Player player)
        {
            if (!player.Redemption().usedDepthBlessing)
            {
                player.Redemption().usedDepthBlessing = true;
                player.Redemption().passiveEffectsUISeen = false;
            }
            player.Redemption().depthBlessing = true;
            if (!Main.dedServ)
            {
                SoundEngine.PlaySound(CustomSounds.Magic1, player.position);
                SoundEngine.PlaySound(CustomSounds.EmpyreanAegis.WithPitchOffset(0.5f), player.position);
            }
            for (int i = 0; i < 100; i++)
            {
                RedeParticleManager.CreateQuadParticle2(player.Center + RedeHelper.Spread(300), new Vector2(0, -Main.rand.NextFloat(1, 4)), new Vector2(Main.rand.NextFloat(.5f, 1f)), new Color(242, 245, 191, 0), new Color(251, 196, 37, 0), 120, .96f, 1, Main.rand.NextFloat(.7f, 1.3f));
            }
            return true;
        }
        public override void PostUpdate()
        {
            Lighting.AddLight(Item.Center, Color.Yellow.ToVector3() * Main.essScale);
            if (!Main.rand.NextBool(10))
                return;

            int sparkle = Dust.NewDust(Item.position, Item.width, Item.height,
                DustID.Sandnado, 0, 0, 20);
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
            spriteBatch.Draw(glow.Value, position, null, new Color(242, 245, 191, 0) * rand * .5f, 0, origin2, scale * rand * .5f, 0, 0f);
            rand = Main.rand.NextFloat(.98f, 1.02f);
            spriteBatch.Draw(glow.Value, position, null, new Color(251, 196, 37, 0) * rand * .5f, 0, origin2, scale * rand, 0, 0f);
        }
        public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
        {
            Asset<Texture2D> glow = CommonTextures.BigFlare;
            Vector2 origin = glow.Size() / 2;

            float rand = Main.rand.NextFloat(.98f, 1.02f);
            spriteBatch.Draw(glow.Value, Item.Center - Main.screenPosition, null, new Color(242, 245, 191, 0) * rand * .5f, 0, origin, scale * rand * .5f, 0, 0f);
            rand = Main.rand.NextFloat(.98f, 1.02f);
            spriteBatch.Draw(glow.Value, Item.Center - Main.screenPosition, null, new Color(251, 196, 37, 0) * rand * .5f, 0, origin, scale * rand, 0, 0f);
        }
    }
}