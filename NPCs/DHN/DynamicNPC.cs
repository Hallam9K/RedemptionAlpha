using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;

namespace Redemption.NPCs.DHN
{
    public abstract class DynamicNPC : ModRedeNPC
    {
        protected int _walkingLegFrameCount;
        protected int _walkingArmFrameCount;
        protected int _armBendingFrameCount;
        protected int _bodyTiltingFrameCount;
        protected void SetFrameCounts(int walkingLegFrameCount, int walkingArmFrameCount, int armBendingFrameCount, int bodyTiltingFrameCount)
        {
            _walkingLegFrameCount = walkingLegFrameCount;
            _walkingArmFrameCount = walkingArmFrameCount;
            _armBendingFrameCount = armBendingFrameCount;
            _bodyTiltingFrameCount = bodyTiltingFrameCount;
        }
        protected Vector2 _headOrigin;
        protected Vector2 _bodyOrigin;
        protected Vector2 _armsOrigin;
        protected Vector2? _armsOriginFront;
        protected Vector2 _legsOrigin;
        protected void SetOrigins(Vector2 headOrigin, Vector2 bodyOrigin, Vector2 armsOrigin, Vector2 legsOrigin, Vector2? armsFrontOrigin = null)
        {
            _headOrigin = headOrigin;
            _bodyOrigin = bodyOrigin;
            _armsOrigin = armsOrigin;
            _armsOriginFront = armsFrontOrigin;
            _legsOrigin = legsOrigin;
        }
        protected int _tiltedBodyOffset;
        protected virtual void SetTiltedBodyOffset() { }
        protected virtual void SetHeldOffset() { }
        protected virtual void SetHeldRotationOffset() { }

        protected virtual void PostDrawHead(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) { }
        protected virtual void PostDrawBody(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) { }
        protected virtual void PreDrawBody(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) { }
        protected virtual void PostDrawBackArm(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) { }
        protected virtual void PostDrawFrontArm(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) { }

        public Vector2 HeadPos;
        public Rectangle HeadRect;
        public Vector2 HeadOrigin;
        public Vector2 BodyPos;
        public Rectangle BodyRect;
        public Vector2 BodyOrigin;
        public Vector2 LegsPos;
        public Rectangle LegsRect;
        public Vector2 LegsOrigin;
        public Vector2[] ArmsPos = new Vector2[2];
        public Rectangle[] ArmsRect = new Rectangle[2];
        public Vector2[] ArmsOrigin = new Vector2[2];
        protected void SetHeadParams(Vector2 position, Rectangle rect)
        {
            HeadPos = BodyPos + RedeHelper.OffsetWithRotation(NPC.rotation + BodyRotation, (position.X + _tiltedBodyOffset) * NPC.spriteDirection, position.Y);
            HeadRect = rect;
            HeadOrigin = HeadRect.Size() / 2 + new Vector2(_headOrigin.X * NPC.spriteDirection, _headOrigin.Y); ;
        }
        protected void SetBodyParams(Vector2 position, Rectangle rect)
        {
            BodyPos = RedeHelper.OffsetWithRotation(NPC.rotation, position.X * NPC.spriteDirection, position.Y);
            BodyRect = rect;
            BodyOrigin = BodyRect.Size() / 2 + new Vector2(_bodyOrigin.X * NPC.spriteDirection, _bodyOrigin.Y);
        }
        protected void SetLegsParams(Rectangle rect)
        {
            LegsRect = rect;
            LegsOrigin = LegsRect.Size() / 2 + new Vector2(_legsOrigin.X * NPC.spriteDirection, _legsOrigin.Y);
        }
        protected void SetArmsParams(Vector2 backPosition, Rectangle backRect, Vector2 frontPosition, Rectangle frontRect)
        {
            ArmsPos[0] = BodyPos + RedeHelper.OffsetWithRotation(NPC.rotation + BodyRotation, (backPosition.X + _tiltedBodyOffset) * NPC.spriteDirection, backPosition.Y);
            ArmsPos[1] = BodyPos + RedeHelper.OffsetWithRotation(NPC.rotation + BodyRotation, (frontPosition.X + _tiltedBodyOffset) * NPC.spriteDirection, frontPosition.Y);
            ArmsRect[0] = backRect;
            ArmsRect[1] = frontRect;
            ArmsOrigin[0] = ArmsRect[0].Size() / 2 + new Vector2(_armsOrigin.X * NPC.spriteDirection, _armsOrigin.Y);
            Vector2 arms = _armsOriginFront ?? _armsOrigin;
            ArmsOrigin[1] = ArmsRect[1].Size() / 2 + new Vector2(arms.X * NPC.spriteDirection, arms.Y);
        }

        public sbyte HeadFrame;
        public sbyte BodyFrame = 1;
        /// <summary>
        /// [0] = back, [1] = front
        /// </summary>
        public sbyte[] ArmsFrame = new sbyte[2];
        public sbyte LegsFrame;

        public float HeadRotation;
        public float BodyRotation;
        /// <summary>
        /// [0] = back, [1] = front
        /// </summary>
        public float[] ArmsRotation = new float[2];
        public bool[] ArmsFlipped = new bool[2];

        /// <summary>
        /// Where a weapon's origin will anchor, [0] = back arm, [1] = front arm
        /// </summary>
        public Vector2[] HeldPosition = new Vector2[2];
        /// <summary>
        /// Set to the weapon's HeldOriginOffset.
        /// </summary>
        public Vector2[] WeaponHeldPosition = new Vector2[2];
        /// <summary>
        /// Offsets for the segment's origins
        /// </summary>
        public Vector2[] HeldOffset = new Vector2[2];
        public float[] HeldRotationOffset = new float[2];
        /// <summary>
        /// [0] = held by back arm, [1] = held by front arm
        /// </summary>
        public DynamicNPCWeapon[] Weapon = new DynamicNPCWeapon[2];

        // Will use NPCID.Sets.DangerDetectRange[Type]
        // int AttackDistance; 
        public bool[] MovesetActive = new bool[2];
        public int[] MovesetTimer = new int[2];
        public int[] MovesetCooldown = new int[2];

        public bool ContactImmune;

        public virtual bool PreUpdateMovesetEffects(DynamicNPCWeapon weapon, ref int timer) => true;
        public virtual void PostUpdateMovesetEffects(DynamicNPCWeapon weapon, ref int timer) { }

        /// <summary>
        /// Makes weapon invisible, [0] = back arm, [1] = front arm
        /// </summary>
        public bool[] HideWeapon = new bool[2];

        public const short DRAW_SHIELD = -1, DRAW_DEFAULT = 0, DRAW_ABOVE = 1;
        public int DrawBackWeaponOrder;
        public int DrawFrontWeaponOrder;
        public float AfterimageOpacity;

        public void AddAfterimageOpacity(float newOpacity) => AfterimageOpacity = MathHelper.Max(AfterimageOpacity, newOpacity);

        public void ChooseMoveForFrontWeapon(Entity target, DynamicNPCMoveset custom = null)
        {
            if (Weapon[1] == null || MovesetActive[1] || MovesetCooldown[1] > 0 || (custom == null && Weapon[1].Moveset == null))
                return;

            DynamicNPCMoveset selectedMove = custom ?? Utils.Next(Main.rand, Weapon[1].Moveset);
            bool otherWeaponTwoHanded = Weapon[0]?.CurrentMove != null && Weapon[0].CurrentMove.TwoHanded;
            if (selectedMove.Condition(target) && !otherWeaponTwoHanded)
            {
                MovesetTimer[1] = 0;
                MovesetActive[1] = true;
                Weapon[1].CurrentMove = selectedMove;
                Weapon[1].CurrentMove.Start(target);
            }
        }
        public void ChooseMoveForBackWeapon(Entity target, DynamicNPCMoveset custom = null)
        {
            if (Weapon[0] == null || MovesetActive[0] || MovesetCooldown[0] > 0 || (custom == null && Weapon[0].Moveset == null))
                return;

            DynamicNPCMoveset selectedMove = custom ?? Utils.Next(Main.rand, Weapon[0].Moveset);
            bool otherWeaponTwoHanded = Weapon[1]?.CurrentMove != null && Weapon[1].CurrentMove.TwoHanded;
            if (selectedMove.Condition(target) && !otherWeaponTwoHanded)
            {
                MovesetTimer[0] = 0;
                MovesetActive[0] = true;
                Weapon[0].CurrentMove = selectedMove;
                Weapon[0].CurrentMove.Start(target);
            }
        }

        protected void AddWeaponToFrontHand(DynamicNPCWeapon hand, Vector2 heldPosition)
        {
            Weapon[1] = hand;
            if (Weapon[1] == null)
                return;
            Weapon[1].FrontHand = true;
            Weapon[1].Owner = NPC;
            HeldPosition[1] = heldPosition;
        }
        protected void AddWeaponToBackHand(DynamicNPCWeapon hand, Vector2 heldPosition)
        {
            Weapon[0] = hand;
            if (Weapon[0] == null)
                return;
            Weapon[0].FrontHand = false;
            Weapon[0].Owner = NPC;
            HeldPosition[0] = heldPosition;
        }
        protected void RemoveWeaponFromFrontHand(bool shouldSync = false)
        {
            Weapon[1] = NPCWeaponManager.CreateWeapon<Empty_DNW>(shouldSync);
            if (Weapon[1] == null)
                return;
            Weapon[1].FrontHand = true;
            Weapon[1].Owner = NPC;
            HeldPosition[1] = Vector2.Zero;
        }
        protected void RemoveWeaponFromBackHand(bool shouldSync = false)
        {
            Weapon[0] = NPCWeaponManager.CreateWeapon<Empty_DNW>(shouldSync);
            if (Weapon[0] == null)
                return;
            Weapon[0].FrontHand = false;
            Weapon[0].Owner = NPC;
            HeldPosition[0] = Vector2.Zero;
        }

        public virtual void SafeAI() { }
        public override void AI()
        {
            SafeAI();

            if (MovesetCooldown[0] > 0)
                MovesetCooldown[0]--;
            if (MovesetCooldown[1] > 0)
                MovesetCooldown[1]--;

            if (Weapon[0] != null)
            {
                Weapon[0].MovesetUpdate(Attacker());
                Weapon[0].Update();
            }
            if (Weapon[1] != null)
            {
                Weapon[1].MovesetUpdate(Attacker());
                Weapon[1].Update();
            }
        }
        public override void PostAI()
        {
            AfterimageOpacity -= .02f;
        }
        public override bool CanBeHitByNPC(NPC attacker)
        {
            return !ContactImmune;
        }
        public override void ModifyHoverBoundingBox(ref Rectangle boundingBox)
        {
            boundingBox = NPC.Hitbox;
        }

        protected const short WEAPON = 0, ARM = 1, BODY = 2, LEGS = 3, HEAD = 4;
        public void DrawDynamicNPCPart(int part, Asset<Texture2D> texture, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor, Vector2 drawPosition, float rotation, float scale, int side = 0, bool flippedEffects = false)
        {
            SpriteEffects effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            if (flippedEffects)
                effects = NPC.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            switch (part)
            {
                default:
                    Weapon[side].DrawWeapon(spriteBatch, drawPosition + ArmsPos[side], screenPos, drawColor, side);
                    break;
                case ARM:
                    spriteBatch.Draw(texture.Value, drawPosition + ArmsPos[side], ArmsRect[side], drawColor, rotation + ArmsRotation[side], ArmsOrigin[side], NPC.scale * scale, effects, 0);
                    break;
                case BODY:
                    spriteBatch.Draw(texture.Value, drawPosition + BodyPos, BodyRect, drawColor, rotation + BodyRotation, BodyOrigin, NPC.scale * scale, effects, 0);
                    break;
                case LEGS:
                    spriteBatch.Draw(texture.Value, drawPosition, LegsRect, drawColor, rotation, LegsOrigin, NPC.scale * scale, effects, 0);
                    break;
                case HEAD:
                    spriteBatch.Draw(texture.Value, drawPosition + HeadPos, HeadRect, drawColor, rotation + HeadRotation, HeadOrigin, NPC.scale * scale, effects, 0);
                    break;
            }
        }
        public void DrawDynamicNPC(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor, Vector2 drawPosition, float rotation, bool bodyAboveLegs = false)
        {
            Asset<Texture2D> texture = TextureAssets.Npc[Type];
            DrawDynamicNPC(spriteBatch, texture, screenPos, drawColor, drawPosition, rotation, bodyAboveLegs);
        }
        public void DrawDynamicNPC(SpriteBatch spriteBatch, Asset<Texture2D> texture, Vector2 screenPos, Color drawColor, Vector2 drawPosition, float rotation, bool bodyAboveLegs = false)
        {
            SpriteEffects effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            SpriteEffects armEffects = NPC.spriteDirection == (ArmsFlipped[0] ? 1 : -1) ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            if (DrawBackWeaponOrder is DRAW_SHIELD && Weapon[0] != null && !HideWeapon[0])
                Weapon[0].DrawWeapon(spriteBatch, drawPosition + ArmsPos[0], screenPos, drawColor);

            if (DrawFrontWeaponOrder is DRAW_SHIELD && Weapon[1] != null && !HideWeapon[1])
                Weapon[1].DrawWeapon(spriteBatch, drawPosition + ArmsPos[1], screenPos, drawColor, 1);

            spriteBatch.Draw(texture.Value, drawPosition + ArmsPos[0], ArmsRect[0], drawColor, rotation + ArmsRotation[0], ArmsOrigin[0], NPC.scale, armEffects, 0);
            PostDrawBackArm(spriteBatch, screenPos, drawColor);

            if (DrawBackWeaponOrder is DRAW_DEFAULT && Weapon[0] != null && !HideWeapon[0])
                Weapon[0].DrawWeapon(spriteBatch, drawPosition + ArmsPos[0], screenPos, drawColor);

            PreDrawBody(spriteBatch, screenPos, drawColor);
            if (bodyAboveLegs)
            {
                spriteBatch.Draw(texture.Value, drawPosition, LegsRect, drawColor, rotation, LegsOrigin, NPC.scale, effects, 0);
                spriteBatch.Draw(texture.Value, drawPosition + BodyPos, BodyRect, drawColor, rotation + BodyRotation, BodyOrigin, NPC.scale, effects, 0);
            }
            else
            {
                spriteBatch.Draw(texture.Value, drawPosition + BodyPos, BodyRect, drawColor, rotation + BodyRotation, BodyOrigin, NPC.scale, effects, 0);
                spriteBatch.Draw(texture.Value, drawPosition, LegsRect, drawColor, rotation, LegsOrigin, NPC.scale, effects, 0);
            }
            PostDrawBody(spriteBatch, screenPos, drawColor);

            if (DrawBackWeaponOrder is DRAW_ABOVE && Weapon[0] != null && !HideWeapon[0])
                Weapon[0].DrawWeapon(spriteBatch, drawPosition + ArmsPos[0], screenPos, drawColor);

            spriteBatch.Draw(texture.Value, drawPosition + HeadPos, HeadRect, drawColor, rotation + HeadRotation, HeadOrigin, NPC.scale, effects, 0);
            PostDrawHead(spriteBatch, screenPos, drawColor);

            if (DrawFrontWeaponOrder is DRAW_DEFAULT && Weapon[1] != null && !HideWeapon[1])
                Weapon[1].DrawWeapon(spriteBatch, drawPosition + ArmsPos[1], screenPos, drawColor, 1);

            armEffects = NPC.spriteDirection == (ArmsFlipped[1] ? 1 : -1) ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            spriteBatch.Draw(texture.Value, drawPosition + ArmsPos[1], ArmsRect[1], drawColor, rotation + ArmsRotation[1], ArmsOrigin[1], NPC.scale, armEffects, 0);
            PostDrawFrontArm(spriteBatch, screenPos, drawColor);
        }
    }
}