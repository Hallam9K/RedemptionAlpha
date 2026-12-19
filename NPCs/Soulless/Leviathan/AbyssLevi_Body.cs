using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.ID;

namespace Redemption.NPCs.Soulless.Leviathan
{
    public class AbyssLevi_Body : ModRedeNPC
    {
        public ref float SegmentParent => ref NPC.ai[1];

        private static Asset<Texture2D> CirrusTexture;
        private static Asset<Texture2D> CirrusGlow;
        private static Asset<Texture2D> FinTexture;
        private static Asset<Texture2D> BackArmTexture;
        private static Asset<Texture2D> FrontArmTexture;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 7;
            NPCID.Sets.CantTakeLunchMoney[Type] = true;
            NPCID.Sets.NPCBestiaryDrawOffset[NPC.type] = new NPCID.Sets.NPCBestiaryDrawModifiers() { Hide = true };
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.lifeMax = 4000000;
            NPC.damage = 8000;
            NPC.defense = 500;
            NPC.width = 214;
            NPC.height = 214;
            NPC.knockBackResist = 0f;
            NPC.lavaImmune = true;
            NPC.noTileCollide = true;
            NPC.netAlways = true;
            NPC.noGravity = true;
            NPC.aiStyle = -1;
            NPC.ShowNameOnHover = false;
            NPC.dontTakeDamage = true;
            NPC.behindTiles = true;
            NPC.dontCountMe = true;
        }

        float UpperArmRotation;
        float LowerArmRotation;
        float HandArmRotation;
        float UpperArm2Rotation;
        float LowerArm2Rotation;
        float HandArm2Rotation;

        float UpperBackArmRotation;
        float LowerBackArmRotation;
        float HandBackArmRotation;
        float UpperBackArm2Rotation;
        float LowerBackArm2Rotation;
        float HandBackArm2Rotation;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            int extraY = 0;
            if (NPC.frame.Y == 492)
            {
                extraY = 32;
            }
            if (NPC.frame.Y == 1508)
            {
                extraY = 30;
            }
            Rectangle rect;
            Vector2 origin;

            if (NPC.frame.Y == 0)
            {
                BackArmTexture ??= Request<Texture2D>(Texture + "_BackArm");

                rect = new(0, 0, 248, 132);
                origin = rect.Size() / 2 + new Vector2(-98 * NPC.spriteDirection, -24);
                Vector2 upperArmPos = RedeHelper.OffsetWithRotation(NPC, -37, -75);
                Main.EntitySpriteDraw(BackArmTexture.Value, NPC.Center + upperArmPos - screenPos, rect, NPC.GetAlpha(drawColor), NPC.rotation + UpperBackArmRotation, origin, NPC.scale, effects, 0);

                rect = new(0, 134, 110, 126);
                origin = rect.Size() / 2 + new Vector2(0 * NPC.spriteDirection, 47);
                Vector2 lowerArmPos = RedeHelper.OffsetWithRotation(NPC.rotation + UpperBackArmRotation, 187 * NPC.spriteDirection, 14);
                Main.EntitySpriteDraw(BackArmTexture.Value, NPC.Center + upperArmPos + lowerArmPos - screenPos, rect, NPC.GetAlpha(drawColor), NPC.rotation + UpperBackArmRotation + LowerBackArmRotation, origin, NPC.scale, effects, 0);

                rect = new(0, 262, 194, 228);
                origin = rect.Size() / 2 + new Vector2(-57 * NPC.spriteDirection, 90);
                Vector2 handArmPos = RedeHelper.OffsetWithRotation(NPC.rotation + UpperBackArmRotation + LowerBackArmRotation, 3 * NPC.spriteDirection, -115);
                Main.EntitySpriteDraw(BackArmTexture.Value, NPC.Center + upperArmPos + lowerArmPos + handArmPos - screenPos, rect, NPC.GetAlpha(drawColor), NPC.rotation + UpperBackArmRotation + LowerBackArmRotation + HandBackArmRotation, origin, NPC.scale, effects, 0);
            }
            if (NPC.frame.Y == 492 && SegmentParent >= 0)
            {
                NPC NPC2 = Main.npc[(int)SegmentParent];

                BackArmTexture ??= Request<Texture2D>(Texture + "_BackArm");
                Vector2 upperArmPos = RedeHelper.OffsetWithRotation(NPC2, -37, -61);
                Vector2 lowerArmPos = RedeHelper.OffsetWithRotation(NPC2.rotation + UpperBackArm2Rotation, 90 * NPC2.spriteDirection, 66);
                Vector2 handArmPos = RedeHelper.OffsetWithRotation(NPC2.rotation + UpperBackArm2Rotation + LowerBackArm2Rotation, 101 * NPC2.spriteDirection, -45);


                rect = new(250, 276, 190, 98);
                origin = rect.Size() / 2 + new Vector2(-78 * NPC2.spriteDirection, 0);
                Main.EntitySpriteDraw(BackArmTexture.Value, NPC2.Center + upperArmPos + lowerArmPos + handArmPos - screenPos, rect, NPC2.GetAlpha(drawColor), NPC2.rotation + UpperBackArm2Rotation + LowerBackArm2Rotation + HandBackArm2Rotation, origin, NPC2.scale, effects, 0);

                rect = new(250, 148, 122, 126);
                origin = rect.Size() / 2 + new Vector2(-39 * NPC2.spriteDirection, 9);
                Main.EntitySpriteDraw(BackArmTexture.Value, NPC2.Center + upperArmPos + lowerArmPos - screenPos, rect, NPC2.GetAlpha(drawColor), NPC2.rotation + UpperBackArm2Rotation + LowerBackArm2Rotation, origin, NPC2.scale, effects, 0);

                rect = new(250, 0, 122, 146);
                origin = rect.Size() / 2 + new Vector2(-41 * NPC2.spriteDirection, -51);
                Main.EntitySpriteDraw(BackArmTexture.Value, NPC2.Center + upperArmPos - screenPos, rect, NPC2.GetAlpha(drawColor), NPC2.rotation + UpperBackArm2Rotation, origin, NPC2.scale, effects, 0);
            }

            rect = new(0, NPC.frame.Y, NPC.frame.Width, 244 + extraY);
            origin = rect.Size() / 2 + new Vector2(0, 121);

            Main.EntitySpriteDraw(Request<Texture2D>(Texture).Value, NPC.Center - screenPos, rect, NPC.GetAlpha(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);

            if (NPC.frame.Y == 0)
            {
                CirrusTexture ??= Request<Texture2D>(Texture + "_Cirrus");
                CirrusGlow ??= Request<Texture2D>(Texture + "_Cirrus_Glow");
                FinTexture ??= Request<Texture2D>(Texture + "_Fin");

                Main.EntitySpriteDraw(CirrusTexture.Value, NPC.Center + RedeHelper.OffsetWithRotation(NPC, -108, -234) - screenPos, CirrusTexture.Frame(2, 1), NPC.GetAlpha(drawColor), NPC.rotation + (0.32f * NPC.spriteDirection) + ((float)Math.Sin(Main.GlobalTimeWrappedHourly) / 30f), CirrusTexture.Size() / 2 + new Vector2(0, -208), NPC.scale, effects, 0);
                Main.EntitySpriteDraw(CirrusGlow.Value, NPC.Center + RedeHelper.OffsetWithRotation(NPC, -108, -234) - screenPos, CirrusTexture.Frame(2, 1), NPC.GetAlpha(RedeColor.COLOR_WHITEFADE3), NPC.rotation + (0.32f * NPC.spriteDirection) + ((float)Math.Sin(Main.GlobalTimeWrappedHourly) / 30f), CirrusTexture.Size() / 2 + new Vector2(0, -208), NPC.scale, effects, 0);

                Main.EntitySpriteDraw(CirrusTexture.Value, NPC.Center + RedeHelper.OffsetWithRotation(NPC, -108, -234) - screenPos, CirrusTexture.Frame(2, 1, 1), NPC.GetAlpha(drawColor), NPC.rotation + (0.52f * NPC.spriteDirection) + ((float)Math.Sin(Main.GlobalTimeWrappedHourly + MathHelper.Pi) / 40f), CirrusTexture.Size() / 2 + new Vector2(0, -208), NPC.scale, effects, 0);
                Main.EntitySpriteDraw(CirrusGlow.Value, NPC.Center + RedeHelper.OffsetWithRotation(NPC, -108, -234) - screenPos, CirrusTexture.Frame(2, 1, 1), NPC.GetAlpha(RedeColor.COLOR_WHITEFADE3), NPC.rotation + (0.52f * NPC.spriteDirection) + ((float)Math.Sin(Main.GlobalTimeWrappedHourly + MathHelper.Pi) / 40f), CirrusTexture.Size() / 2 + new Vector2(0, -208), NPC.scale, effects, 0);

                if (NPC.ai[3] >= 0)
                {
                    NPC Parent = Main.npc[(int)NPC.ai[3]];

                    Main.EntitySpriteDraw(FinTexture.Value, Parent.Center + RedeHelper.OffsetWithRotation(Parent, -19, 134) - screenPos, null, NPC.GetAlpha(drawColor), Parent.rotation, FinTexture.Size() / 2 + new Vector2(0, 109), NPC.scale, effects, 0);
                }

                FrontArmTexture ??= Request<Texture2D>(Texture + "_FrontArm");

                rect = new(0, 0, 238, 138);
                origin = rect.Size() / 2 + new Vector2(-77 * NPC.spriteDirection, -17);
                Vector2 upperArmPos = RedeHelper.OffsetWithRotation(NPC, 7, -3);
                Main.EntitySpriteDraw(FrontArmTexture.Value, NPC.Center + upperArmPos - screenPos, rect, NPC.GetAlpha(drawColor), NPC.rotation + UpperArmRotation, origin, NPC.scale, effects, 0);

                rect = new(0, 140, 100, 172);
                origin = rect.Size() / 2 + new Vector2(-10 * NPC.spriteDirection, 72);
                Vector2 lowerArmPos = RedeHelper.OffsetWithRotation(NPC.rotation + UpperArmRotation, 156 * NPC.spriteDirection, 38);
                Main.EntitySpriteDraw(FrontArmTexture.Value, NPC.Center + upperArmPos + lowerArmPos - screenPos, rect, NPC.GetAlpha(drawColor), NPC.rotation + UpperArmRotation + LowerArmRotation, origin, NPC.scale, effects, 0);

                rect = new(0, 314, 184, 198);
                origin = rect.Size() / 2 + new Vector2(-56 * NPC.spriteDirection, 75);
                Vector2 handArmPos = RedeHelper.OffsetWithRotation(NPC.rotation + UpperArmRotation + LowerArmRotation, 16 * NPC.spriteDirection, -152);
                Main.EntitySpriteDraw(FrontArmTexture.Value, NPC.Center + upperArmPos + lowerArmPos + handArmPos - screenPos, rect, NPC.GetAlpha(drawColor), NPC.rotation + UpperArmRotation + LowerArmRotation + HandArmRotation, origin, NPC.scale, effects, 0);
            }
            if (NPC.frame.Y == 246)
            {
                FrontArmTexture ??= Request<Texture2D>(Texture + "_FrontArm");

                rect = new(240, 0, 114, 152);
                origin = rect.Size() / 2 + new Vector2(-39 * NPC.spriteDirection, -42);
                Vector2 upperArmPos = RedeHelper.OffsetWithRotation(NPC, -9, 33);
                Main.EntitySpriteDraw(FrontArmTexture.Value, NPC.Center + upperArmPos - screenPos, rect, NPC.GetAlpha(drawColor), NPC.rotation + UpperArm2Rotation, origin, NPC.scale, effects, 0);

                rect = new(240, 154, 110, 112);
                origin = rect.Size() / 2 + new Vector2(-41 * NPC.spriteDirection, 6);
                Vector2 lowerArmPos = RedeHelper.OffsetWithRotation(NPC.rotation + UpperArm2Rotation, 72 * NPC.spriteDirection, 58);
                Main.EntitySpriteDraw(FrontArmTexture.Value, NPC.Center + upperArmPos + lowerArmPos - screenPos, rect, NPC.GetAlpha(drawColor), NPC.rotation + UpperArm2Rotation + LowerArm2Rotation, origin, NPC.scale, effects, 0);

                rect = new(240, 268, 188, 100);
                origin = rect.Size() / 2 + new Vector2(-85 * NPC.spriteDirection, 12);
                Vector2 handArmPos = RedeHelper.OffsetWithRotation(NPC.rotation + UpperArm2Rotation + LowerArm2Rotation, 83 * NPC.spriteDirection, -24);
                Main.EntitySpriteDraw(FrontArmTexture.Value, NPC.Center + upperArmPos + lowerArmPos + handArmPos - screenPos, rect, NPC.GetAlpha(drawColor), NPC.rotation + UpperArm2Rotation + LowerArm2Rotation + HandArm2Rotation, origin, NPC.scale, effects, 0);
            }
            return false;
        }

        public override bool PreAI()
        {
            UpperArmRotation = (float)Math.Sin(Main.GlobalTimeWrappedHourly) / 20f;
            LowerArmRotation = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2) / 40f;
            HandArmRotation = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 4) / 50f;

            UpperArm2Rotation = (float)Math.Sin(Main.GlobalTimeWrappedHourly + 10) / 20f;
            LowerArm2Rotation = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2) / 40f;
            HandArm2Rotation = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 4) / 50f;

            UpperBackArmRotation = (float)Math.Sin(Main.GlobalTimeWrappedHourly + MathHelper.Pi) / 20f;
            LowerBackArmRotation = (float)Math.Sin((Main.GlobalTimeWrappedHourly + MathHelper.Pi) * 2) / 40f;
            HandBackArmRotation = (float)Math.Sin((Main.GlobalTimeWrappedHourly + MathHelper.Pi) * 4) / 50f;

            UpperBackArm2Rotation = (float)Math.Sin((Main.GlobalTimeWrappedHourly + MathHelper.Pi) + 10) / 20f;
            LowerBackArm2Rotation = (float)Math.Sin((Main.GlobalTimeWrappedHourly + MathHelper.Pi) * 2) / 40f;
            HandBackArm2Rotation = (float)Math.Sin((Main.GlobalTimeWrappedHourly + MathHelper.Pi) * 4) / 50f;

            NPC Parent = Main.npc[(int)NPC.ai[3]];

            NPC.alpha = Parent.alpha;
            NPC.direction = Parent.direction;
            NPC.spriteDirection = Parent.spriteDirection;

            //kill segment if the head doesnt exist
            if (!Parent.active || (Parent.type != NPCType<AbyssLevi>()))
            {
                NPC.active = false;
                return false;
            }

            NPC SegmentParentNPC = Main.npc[(int)SegmentParent];

            Vector2 SegmentCenter = SegmentParentNPC.Center + SegmentParentNPC.velocity - NPC.Center;

            if (SegmentParentNPC.rotation != NPC.rotation)
            {
                float angle = MathHelper.WrapAngle(SegmentParentNPC.rotation - NPC.rotation);
                SegmentCenter = SegmentCenter.RotatedBy(angle * 0.1f);
            }

            NPC.rotation = SegmentCenter.ToRotation() + 1.57f;

            //how far each segment should be from each other
            if (SegmentCenter != Vector2.Zero)
            {
                float dist = NPC.frame.Y == 770 ? 214f - 16f : 214f;
                if (NPC.frame.Y == 0)
                    dist = 214f;
                if (NPC.frame.Y == 492)
                    dist = 214f + 16f;
                NPC.Center = SegmentParentNPC.Center - SegmentCenter.SafeNormalize(Vector2.Zero) * dist;
            }

            return false;
        }

        public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position) => false;
        public override bool CheckActive() => false;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
    }
}