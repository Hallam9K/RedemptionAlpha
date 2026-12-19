using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Globals.Hooks;
using Redemption.Globals.Players;
using Redemption.Textures;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PostML.Hikarite
{
    class HikariteArmorDraw : PlayerDrawLayer
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) => drawInfo.drawPlayer.head == EquipLoader.GetEquipSlot(Mod, nameof(HikariteHelmet), EquipType.Head) || drawInfo.drawPlayer.RedemptionPlayerBuff().hikariteBonus;
        public override Position GetDefaultPosition() => new AfterParent(PlayerDrawLayers.HeadBack);

        Asset<Texture2D> texture;
        float opacity;
        public override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player drawPlayer = drawInfo.drawPlayer;
            Color color = drawPlayer.GetImmuneAlphaPure(drawInfo.colorArmorHead, drawInfo.shadow);

            texture ??= Request<Texture2D>("Redemption/Items/Armor/PostML/Hikarite/HikariteHelmet_Ring");
            Vector2 Position = drawInfo.Position;
            Vector2 origin = new(texture.Width() * 0.5f, texture.Height() * 0.5f);
            Vector2 drawPos = new Vector2((int)(Position.X - drawPlayer.bodyFrame.Width / 2 + drawPlayer.width / 2), (int)(Position.Y + drawPlayer.height - drawPlayer.bodyFrame.Height + 4f)) + drawPlayer.bodyPosition + new Vector2(drawPlayer.bodyFrame.Width / 2, drawPlayer.bodyFrame.Height / 2);

            bool visible = drawInfo.drawPlayer.head == EquipLoader.GetEquipSlot(Mod, nameof(HikariteHelmet), EquipType.Head);
            if ((drawPlayer.RedemptionPlayerBuff().hikariteBonus && drawPlayer.RedemptionPlayerBuff().hikariteCharge >= HikariteHolyShield.MAX_BASH) || drawPlayer.GetModPlayer<HolySword_Player>().holySwordOn)
            {
                opacity += 0.01f;
            }
            else
                opacity -= .01f;
            opacity = MathHelper.Clamp(opacity, 0f, 1f);

            if (opacity > 0)
            {
                color = drawPlayer.GetImmuneAlphaPure(Color.White.WithAlpha(0), drawInfo.shadow);
                drawPos.Y -= 12 * drawPlayer.gravDir;

                Asset<Texture2D> glow = CommonTextures.HolyGlow2;

                float pulse = (float)Math.Sin(Main.GlobalTimeWrappedHourly * MathHelper.TwoPi / 5f) / 5f;
                float pulse2 = (float)Math.Sin(Main.GlobalTimeWrappedHourly * MathHelper.TwoPi / 6f) / 4f;
                float pulse3 = (float)Math.Sin(Main.GlobalTimeWrappedHourly * MathHelper.TwoPi / 7f) / 3f;

                DrawData drawDataGlow = new(glow.Value, drawPos + (Main.OffsetsPlayerHeadgear[drawInfo.drawPlayer.bodyFrame.Y / drawInfo.drawPlayer.bodyFrame.Height] * drawPlayer.gravDir) - Main.screenPosition, new Rectangle?(), color * opacity, drawInfo.drawPlayer.headRotation + Main.GlobalTimeWrappedHourly, glow.Size() / 2, .5f + pulse, drawInfo.playerEffect, 0);
                drawInfo.DrawDataCache.Add(drawDataGlow);
                drawDataGlow = new(glow.Value, drawPos + (Main.OffsetsPlayerHeadgear[drawInfo.drawPlayer.bodyFrame.Y / drawInfo.drawPlayer.bodyFrame.Height] * drawPlayer.gravDir) - Main.screenPosition, new Rectangle?(), color * .5f * opacity, drawInfo.drawPlayer.headRotation - Main.GlobalTimeWrappedHourly, glow.Size() / 2, .6f + pulse2, drawInfo.playerEffect, 0);
                drawInfo.DrawDataCache.Add(drawDataGlow);
                drawDataGlow = new(glow.Value, drawPos + (Main.OffsetsPlayerHeadgear[drawInfo.drawPlayer.bodyFrame.Y / drawInfo.drawPlayer.bodyFrame.Height] * drawPlayer.gravDir) - Main.screenPosition, new Rectangle?(), color * .3f * opacity, drawInfo.drawPlayer.headRotation + Main.GlobalTimeWrappedHourly, glow.Size() / 2, 0.7f + pulse3, drawInfo.playerEffect, 0);
                drawInfo.DrawDataCache.Add(drawDataGlow);
            }

            if (visible)
            {
                color = drawPlayer.GetImmuneAlphaPure(drawInfo.colorArmorHead, drawInfo.shadow);
                drawPos = new Vector2((int)(Position.X - drawPlayer.bodyFrame.Width / 2 + drawPlayer.width / 2), (int)(Position.Y + drawPlayer.height - drawPlayer.bodyFrame.Height + 4f)) + drawPlayer.bodyPosition + new Vector2(drawPlayer.bodyFrame.Width / 2, drawPlayer.bodyFrame.Height / 2);
                drawPos.X += drawPlayer.direction == 1 ? -2 : 2;
                drawPos.Y -= 21 * drawPlayer.gravDir;
                DrawData drawData = new(texture.Value, drawPos + (Main.OffsetsPlayerHeadgear[drawInfo.drawPlayer.bodyFrame.Y / drawInfo.drawPlayer.bodyFrame.Height] * drawPlayer.gravDir) - Main.screenPosition, new Rectangle?(), color, drawInfo.drawPlayer.headRotation, origin, 1, drawInfo.playerEffect, 0)
                {
                    shader = drawInfo.cHead
                };
                drawInfo.DrawDataCache.Add(drawData);
            }
        }
    }
}