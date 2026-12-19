using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;

namespace Redemption.NPCs.Soulless.Leviathan
{
    public class AbyssLevi_Tail : ModRedeNPC
    {
        private static Asset<Texture2D> NPCTexture;
        public ref float SegmentParent => ref NPC.ai[1];

        public override void SetStaticDefaults()
        {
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

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            NPCTexture ??= Request<Texture2D>(Texture);
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            spriteBatch.Draw(NPCTexture.Value, NPC.Center - screenPos, NPC.frame, NPC.GetAlpha(drawColor), NPC.rotation, (NPC.frame.Size() / 2) + new Vector2(0, 172), NPC.scale, effects, 0);

            return false;
        }

        public override bool PreAI()
        {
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
                NPC.Center = SegmentParentNPC.Center - SegmentCenter.SafeNormalize(Vector2.Zero) * (370f - 25f);
            }

            return false;
        }

        public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position) => false;
        public override bool CheckActive() => false;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
    }
}