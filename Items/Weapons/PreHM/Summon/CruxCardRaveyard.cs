using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Buffs.Debuffs;
using Redemption.Globals;
using Redemption.Globals.Items;
using Redemption.NPCs.Friendly.SpiritSummons;
using Terraria;
using Terraria.ID;

namespace Redemption.Items.Weapons.PreHM.Summon
{
    public class CruxCardRaveyard : BaseCruxCard
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.Spears[Type] = true;
        }
        public override void SafeSetDefaults()
        {
            SpiritTypes = new int[8] { NPCType<EpidotrianSkeleton_SS>(), NPCType<SkeletonAssassin_SS>(), NPCType<SkeletonWanderer_SS>(), NPCType<SkeletonDuelist_SS>(), NPCType<SkeletonWarden_SS>(), NPCType<SkeletonFlagbearer_SS>(), NPCType<SkeletonNoble_SS>(), NPCType<Asher_SS>() };
            SoulCost = 32;
            //MoveCost = 10;
            SpiritHealth = new int[8] { 108, 116, 116, 124, 120, 92, 144, 418 };
            SpiritDefense = new int[8] { 7, 8, 8, 8, 11, 9, 15, 10 };
            SpiritDamage = new int[8] { 18, 23, 20, 22, 18, 10, 28, 23 };
            SpawnDustSize = 2.5f;
            Item.knockBack = 9;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(0, 4, 33, 0);
            Item.Redemption().CanSwordClash = true;
            Item.Redemption().TechnicallyAxe = true;
            Item.Redemption().TechnicallySlash = true;

            Item.GetGlobalItem<RedeExtraTooltip>().BuffEffect.Add(BuffType<DirtyWoundDebuff>());
        }
        public override void SpawnSpirits(Player player)
        {
            for (int i = 0; i < SpiritTypes.Length; i++)
            {
                NewSpirit(player, (int)player.Center.X + 10, (int)player.Center.Y + 10, i);
            }
            for (int i = 0; i < 2; i++)
            {
                NewSpirit(player, (int)player.Center.X + 10, (int)player.Center.Y + 10, i + 2);
            }
            for (int i = 0; i < 2; i++)
            {
                NewSpirit(player, (int)player.Center.X + 10, (int)player.Center.Y + 10, 1);
            }
            NewSpirit(player, (int)player.Center.X + 10, (int)player.Center.Y + 10, 0);
        }
        public override void PostDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            Texture2D glow = Request<Texture2D>(Texture + "_Glow").Value;
            spriteBatch.Draw(glow, position, new Rectangle(0, 0, glow.Width, glow.Height), Main.DiscoColor, 0, origin, scale, SpriteEffects.None, 0f);
        }
        public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
        {
            Texture2D glow = Request<Texture2D>(Texture + "_Glow").Value;
            Rectangle frame;
            if (Main.itemAnimations[Item.type] != null)
                frame = Main.itemAnimations[Item.type].GetFrame(glow, Main.itemFrameCounter[whoAmI]);
            else
                frame = glow.Frame();

            Vector2 origin = frame.Size() / 2f;
            spriteBatch.Draw(glow, Item.Center - Main.screenPosition, frame, Main.DiscoColor, rotation, origin, scale, SpriteEffects.None, 0f);
        }
    }
}