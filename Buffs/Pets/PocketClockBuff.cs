using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.Dusts;
using Redemption.Projectiles.Pets;
using Redemption.Textures;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Redemption.Buffs.Pets
{
    public class PocketClockBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.lightPet[Type] = true;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            Lighting.AddLight(player.Center, 1.5f, 1.2f, 1.2f);

            player.GetModPlayer<PocketClockPlayer>().Active = true;
            int projType = ProjectileType<DummyPet_Proj>();
            bool unused = false;
            player.BuffHandle_SpawnPetIfNeededAndSetTime(buffIndex, ref unused, projType);
        }
    }
    public class PocketClockPlayer : ModPlayer
    {
        public bool Active;
        public override void ResetEffects()
        {
            Active = false;
        }
    }
    public class PocketClockPlayerDraw : PlayerDrawLayer
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) => drawInfo.drawPlayer.GetModPlayer<PocketClockPlayer>().Active;
        public override Position GetDefaultPosition() => new BeforeParent(PlayerDrawLayers.Wings);
        public override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player drawPlayer = drawInfo.drawPlayer;
            if (drawInfo.shadow != 0f)
                return;

            Asset<Texture2D> magicCircle = CommonTextures.magic_02;
            Asset<Texture2D> handMinute = CommonTextures.magic_hand2;
            Asset<Texture2D> handHour = CommonTextures.magic_hand1;
            Vector2 Position = drawInfo.Position;
            Vector2 drawPos = new Vector2((int)(Position.X - drawPlayer.bodyFrame.Width / 2 + drawPlayer.width / 2), (int)(Position.Y + drawPlayer.height - drawPlayer.bodyFrame.Height + 4f)) + drawPlayer.bodyPosition + new Vector2(drawPlayer.bodyFrame.Width / 2, drawPlayer.bodyFrame.Height / 2);

            float opacity = BaseUtility.MultiLerp(Main.LocalPlayer.miscCounter % 150 / 150f, 0.1f, 0.4f, 0.1f);

            DrawData drawData = new(magicCircle.Value, drawPos - Main.screenPosition, null, new Color(241, 215, 108, 0) * opacity, 0, magicCircle.Size() / 2, .8f, 0, 0);
            DrawData drawData2 = new(handMinute.Value, drawPos - Main.screenPosition, null, new Color(241, 215, 108, 0) * opacity, (-Main.GlobalTimeWrappedHourly * 12) / 6, handMinute.Size() / 2, .8f, 0, 0);
            DrawData drawData3 = new(handHour.Value, drawPos - Main.screenPosition, null, new Color(241, 215, 108, 0) * opacity, -Main.GlobalTimeWrappedHourly / 6, handHour.Size() / 2, .8f, 0, 0);
            drawInfo.DrawDataCache.Add(drawData);
            drawInfo.DrawDataCache.Add(drawData2);
            drawInfo.DrawDataCache.Add(drawData3);
        }
    }
}