using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.CrossMod;
using Redemption.Globals;
using Redemption.Textures;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Buffs.Debuffs
{
    public class DamnationDebuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = false;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
            BuffID.Sets.LongerExpertDebuff[Type] = false;
            Main.debuff[Type] = true;

            ThoriumHelper.AddPlayerStatusBuffID(Type);
        }
        public override void Update(Player player, ref int buffIndex)
        {
            player.RedemptionPlayerBuff().judgementScales = true;
            if (RedeWorld.Alignment < 0)
                player.RedemptionPlayerBuff().ElementalResistance[ElementID.Holy] -= 0.2f * Math.Abs(RedeWorld.Alignment);
        }
        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.RedemptionNPCBuff().judgementScales = true;
        }
    }
    public class DamnationPlayerDraw : PlayerDrawLayer
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) => drawInfo.drawPlayer.RedemptionPlayerBuff().judgementScales && RedeWorld.Alignment < 0;
        public override Position GetDefaultPosition() => new AfterParent(PlayerDrawLayers.Head);
        public override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player drawPlayer = drawInfo.drawPlayer;
            if (drawInfo.shadow != 0f)
                return;

            Asset<Texture2D> flareTex = CommonTextures.WhiteFlare;

            Vector2 Position = drawInfo.Position + new Vector2(0, -40);
            Vector2 drawPos = new Vector2((int)(Position.X - drawPlayer.bodyFrame.Width / 2 + drawPlayer.width / 2), (int)(Position.Y + drawPlayer.height - drawPlayer.bodyFrame.Height + 4f)) + drawPlayer.bodyPosition + new Vector2(drawPlayer.bodyFrame.Width / 2, drawPlayer.bodyFrame.Height / 2);

            float rand = Main.rand.NextFloat(.9f, 1.1f);
            DrawData drawData = new(flareTex.Value, drawPos - Main.screenPosition, null, new Color(255, 168, 163, 0) * rand, 0, flareTex.Size() / 2, 1.5f, 0, 0);
            DrawData drawData2 = new(flareTex.Value, drawPos - Main.screenPosition, null, new Color(255, 208, 206, 0) * rand, 0, flareTex.Size() / 2, 1f, 0, 0);
            DrawData drawData3 = new(flareTex.Value, drawPos - Main.screenPosition, null, new Color(255, 255, 255, 0) * rand, 0, flareTex.Size() / 2, .3f, 0, 0);
            drawInfo.DrawDataCache.Add(drawData);
            drawInfo.DrawDataCache.Add(drawData2);
            drawInfo.DrawDataCache.Add(drawData3);
        }
    }
}