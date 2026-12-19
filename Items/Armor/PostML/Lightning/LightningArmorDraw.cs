using Microsoft.Xna.Framework.Graphics;
using Redemption.Buffs;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PostML.Lightning
{
    class LightningArmorDraw_Head : PlayerDrawLayer
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) => drawInfo.drawPlayer.head == EquipLoader.GetEquipSlot(Mod, nameof(LightningQuartzVisor), EquipType.Head) && drawInfo.drawPlayer.HasBuff<LightningChargedBuff>();
        public override Position GetDefaultPosition() => new AfterParent(PlayerDrawLayers.Head);
        public override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player drawPlayer = drawInfo.drawPlayer;
            Color color = drawPlayer.GetImmuneAlphaPure(drawInfo.headGlowColor, drawInfo.shadow);

            Texture2D texture = Request<Texture2D>("Redemption/Items/Armor/PostML/Lightning/LightningQuartzVisor_Head_Charged").Value;
            Vector2 Position = drawInfo.Position;
            Vector2 origin = new(texture.Width * 0.5f, texture.Height * 0.5f);
            Vector2 drawPos = new Vector2((int)(Position.X - drawPlayer.bodyFrame.Width / 2 + drawPlayer.width / 2), (int)(Position.Y + drawPlayer.height - drawPlayer.bodyFrame.Height + 4f)) + drawPlayer.bodyPosition + new Vector2(drawPlayer.bodyFrame.Width / 2, drawPlayer.bodyFrame.Height / 2);
            drawPos.X += drawPlayer.direction == 1 ? -2 : 2;
            drawPos.Y -= 18 * drawPlayer.gravDir;
            DrawData drawData = new(texture, drawPos + (Main.OffsetsPlayerHeadgear[drawInfo.drawPlayer.bodyFrame.Y / drawInfo.drawPlayer.bodyFrame.Height] * drawPlayer.gravDir) - Main.screenPosition, new Rectangle?(), color, drawInfo.drawPlayer.headRotation, origin, 1, drawInfo.playerEffect, 0)
            {
                shader = drawInfo.cHead
            };
            drawInfo.DrawDataCache.Add(drawData);
        }
    }
    class LightningArmorDraw_Body : PlayerDrawLayer
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) => drawInfo.drawPlayer.body == EquipLoader.GetEquipSlot(Mod, nameof(LightningQuartzBreastplate), EquipType.Body) && drawInfo.drawPlayer.HasBuff<LightningChargedBuff>();
        public override Position GetDefaultPosition() => new AfterParent(PlayerDrawLayers.ArmOverItem);
        public override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player drawPlayer = drawInfo.drawPlayer;
            if (drawPlayer.invis)
                return;
            Texture2D texture = Request<Texture2D>("Redemption/Items/Armor/PostML/Lightning/LightningQuartzBreastplate_Body_Charged").Value;

            Vector2 pos = new Vector2((int)(drawInfo.Position.X - Main.screenPosition.X - (drawPlayer.bodyFrame.Width / 2) + (drawPlayer.width / 2)), (int)(drawInfo.Position.Y - Main.screenPosition.Y + drawPlayer.height - drawPlayer.bodyFrame.Height + 2)) + drawPlayer.bodyPosition + drawInfo.rotationOrigin;
            Vector2 bobOff = Main.OffsetsPlayerHeadgear[drawPlayer.bodyFrame.Y / drawPlayer.bodyFrame.Height] * drawPlayer.gravDir;
            if (drawPlayer.gravDir == -1)
                bobOff.Y += 4;

            if (drawInfo.usesCompositeTorso)
            {
                DrawData drawData = new(texture, pos + bobOff, drawInfo.compTorsoFrame, drawInfo.bodyGlowColor, drawPlayer.bodyRotation, drawInfo.rotationOrigin, 1f, drawInfo.playerEffect)
                { shader = drawInfo.cBody };

                drawInfo.DrawDataCache.Add(drawData);
            }
            else
            {
                DrawData drawData = new(texture, pos + bobOff, drawPlayer.bodyFrame, drawInfo.bodyGlowColor, drawPlayer.bodyRotation, drawInfo.rotationOrigin, 1f, drawInfo.playerEffect, 0)
                { shader = drawInfo.cBody };

                drawInfo.DrawDataCache.Add(drawData);
            }
        }
    }
}