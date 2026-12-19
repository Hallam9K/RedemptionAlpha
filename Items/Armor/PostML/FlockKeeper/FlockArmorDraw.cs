using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PostML.FlockKeeper
{
    class FlockArmorDraw_Head : PlayerDrawLayer
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) => drawInfo.drawPlayer.head == EquipLoader.GetEquipSlot(Mod, nameof(FlockHead), EquipType.Head);
        public override Position GetDefaultPosition() => new BeforeParent(PlayerDrawLayers.Head);

        private static Asset<Texture2D> texture;
        public override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player drawPlayer = drawInfo.drawPlayer;

            texture ??= Request<Texture2D>("Redemption/Items/Armor/PostML/FlockKeeper/FlockHead_Head_Back");

            Vector2 pos = new Vector2((int)(drawInfo.Position.X - Main.screenPosition.X) + ((drawPlayer.width - drawPlayer.bodyFrame.Width) / 2), (int)(drawInfo.Position.Y - Main.screenPosition.Y) + drawPlayer.height - drawPlayer.bodyFrame.Height + 4) + drawPlayer.headPosition + drawInfo.rotationOrigin;
            DrawData drawData = new(texture.Value, pos, drawPlayer.bodyFrame, drawInfo.colorArmorHead, drawPlayer.headRotation, drawInfo.rotationOrigin, 1f, drawInfo.playerEffect, 0)
            { shader = drawInfo.cHead };

            drawInfo.DrawDataCache.Add(drawData);
        }
    }
    class FlockArmorDraw_Body : PlayerDrawLayer
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) => drawInfo.drawPlayer.body == EquipLoader.GetEquipSlot(Mod, nameof(FlockBody), EquipType.Body);
        public override Position GetDefaultPosition() => new AfterParent(PlayerDrawLayers.HandOnAcc);

        private static Asset<Texture2D> cape1;
        private static Asset<Texture2D> cape2;
        public override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player drawPlayer = drawInfo.drawPlayer;
            if (drawPlayer.invis)
                return;

            cape1 ??= Request<Texture2D>("Redemption/Items/Armor/PostML/FlockKeeper/FlockBody_Body_Cape1");
            cape2 ??= Request<Texture2D>("Redemption/Items/Armor/PostML/FlockKeeper/FlockBody_Body_Cape2");

            Asset<Texture2D> cape = drawPlayer.direction == 1 ? cape1 : cape2;

            Vector2 pos = new Vector2((int)(drawInfo.Position.X - Main.screenPosition.X - (drawPlayer.bodyFrame.Width / 2) + (drawPlayer.width / 2)), (int)(drawInfo.Position.Y - Main.screenPosition.Y + drawPlayer.height - drawPlayer.bodyFrame.Height + 2)) + drawPlayer.bodyPosition + drawInfo.rotationOrigin;
            Vector2 bobOff = Main.OffsetsPlayerHeadgear[drawPlayer.bodyFrame.Y / drawPlayer.bodyFrame.Height] * drawPlayer.gravDir;
            if (drawPlayer.gravDir == -1)
                bobOff.Y += 4;

            if (drawInfo.usesCompositeTorso)
            {
                DrawData drawData = new(cape.Value, pos + bobOff, drawInfo.compTorsoFrame, drawInfo.colorArmorBody, drawPlayer.bodyRotation, drawInfo.rotationOrigin, 1f, drawInfo.playerEffect)
                { shader = drawInfo.cBody };

                drawInfo.DrawDataCache.Add(drawData);
            }
            else
            {
                DrawData drawData = new(cape.Value, pos + bobOff, drawPlayer.bodyFrame, drawInfo.colorArmorBody, drawPlayer.bodyRotation, drawInfo.rotationOrigin, 1f, drawInfo.playerEffect, 0)
                { shader = drawInfo.cBody };

                drawInfo.DrawDataCache.Add(drawData);
            }
        }
    }
}