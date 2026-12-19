using Redemption.Base;
using Redemption.Globals;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Redemption.NPCs.Bosses.Fool.P2
{
    public partial class FoolBoss_P2
    {
        private int CalculateDirection(bool closestWall = false)
        {
            //set direction based on old velocity
            int dir = MathF.Sign(NPC.oldVelocity.X);

            //don't change the direction if the boss already walljumped
            if (wallJumped)
                return dir;

            //set direction to the closest wall on certain situation
            if (closestWall || NPC.oldVelocity.X == 0)
                dir = NPC.Center.X > ArenaSystem.ArenaOriginWorld.X ? 1 : -1;

            //if the boss was on wall, flip the direction
            if (wallClinged)
                dir *= -1;

            return dir;
        }
        private bool Landing(bool changeAIState = true)
        {
            NPC.noGravity = false;
            if (suspension >= 0)
                return false;

            int attemptToPreventClip = 0;
            while (Collision.SolidCollision(NPC.position, NPC.width, NPC.height, false) && attemptToPreventClip < 32)
            {
                NPC.position -= NPC.oldVelocity.SafeNormalize(default);
                attemptToPreventClip++;
            }

            bool landed = false;
            bool left = BaseAI.HitTileOnSide(NPC, 0, false, false);
            bool right = BaseAI.HitTileOnSide(NPC, 1, false, false);
            bool up = BaseAI.HitTileOnSide(NPC, 2, false, false);
            bool down = BaseAI.HitTileOnSide(NPC, 3, false, false);

            if (!left && !right && up && !down)
            {
                NPC.velocity.Y *= -0.5f;
                NPC.position.Y += NPC.gravity;
            }
            if (!left && !right && !up && down)
            {
                if (changeAIState)
                    AIState = ActionState.Idle;

                inAir = false;
                wallClinged = false;
                landed = true;
            }
            if ((left || right) && !up && !down)
            {
                if (changeAIState)
                    AIState = ActionState.Wall_Idle;

                ClingToWall();
                inAir = true;
                landed = true;
            }
            if ((left || right) && (up || down))
            {
                if (wallClinged)
                {
                    if (changeAIState)
                        AIState = ActionState.Wall_Idle;

                    ClingToWall();
                    inAir = true;
                    landed = true;
                }
                if (NPC.velocity.Y == 0)
                {
                    if (changeAIState)
                        AIState = ActionState.Idle;

                    inAir = false;
                    wallClinged = false;
                    landed = true;
                }
                if (NPC.velocity == Collision.SlopeCollision(NPC.position, NPC.velocity, NPC.width, NPC.height, NPC.gravity).ZW())
                {
                    if (changeAIState)
                        AIState = ActionState.Idle;

                    inAir = false;
                    wallClinged = false;
                    landed = true;
                }
                if (NPC.velocity.X == 0)
                {
                    if (changeAIState)
                        AIState = ActionState.Wall_Idle;

                    ClingToWall();
                    inAir = true;
                    landed = true;
                }
            }
            //Main.NewText(NPC.velocity);
            return landed;
        }
        bool wallClinged;
        private void ClingToWall()
        {
            if (!wallClinged)
            {
                wallClinged = true;
                wallJumped = false;
                if(aniType != WALL_CAST_END)
                    SwapAnimation(WALL_IDLE);

                NPC.direction = BaseAI.HitTileOnSide(NPC, 0, false, false) ? 1 : -1;
                NPC.spriteDirection = NPC.direction;

                CoordinateAdjustment();

                Vector2 v = default;
                bool nothingToGrabL = NPC.spriteDirection == 1 && (!BaseAI.HitTileOnSide(NPC.TopLeft, 2, NPC.height / 3, 0, ref v));
                bool nothingToGrabR = NPC.spriteDirection == -1 && (!BaseAI.HitTileOnSide(NPC.TopRight - new Vector2(2, 0), 2, NPC.height / 3, 1, ref v));
                if (nothingToGrabL || nothingToGrabR)
                {
                    wallClinged = false;
                    NPC.velocity.X *= -0.25f;
                    if (AIState == ActionState.Wall_Idle)
                        AIState = ActionState.MidairMove;
                    SwapAnimation(IDLE);
                    return;
                }
            }
            NPC.rotation = 0;
            NPC.velocity *= 0;
            NPC.noGravity = true;
        }
        private void CoordinateAdjustment()
        {
            int attemptToPreventClip = 0;
            while (Collision.SolidCollision(NPC.position, NPC.width, NPC.height, false) && attemptToPreventClip < 40)
            {
                if (BaseAI.HitTileOnSide(NPC, 0, false, false) && !BaseAI.HitTileOnSide(NPC, 1, false, false))
                {
                    NPC.position.X += 2;
                }
                if (!BaseAI.HitTileOnSide(NPC, 0, false, false) && BaseAI.HitTileOnSide(NPC, 1, false, false))
                {
                    NPC.position.X -= 2;
                }
                attemptToPreventClip++;
            }
            int attemptToCling = 0;
            while (!Collision.SolidCollision(NPC.position, NPC.width, NPC.height, false) && attemptToCling < 40)
            {
                if (BaseAI.HitTileOnSide(NPC, 0, false, false) && !BaseAI.HitTileOnSide(NPC, 1, false, false))
                    NPC.position.X -= 2;

                if (!BaseAI.HitTileOnSide(NPC, 0, false, false) && BaseAI.HitTileOnSide(NPC, 1, false, false))
                    NPC.position.X += 2;

                attemptToCling++;
            }
        }
        int suspension;
        private void JumpTo(int variant = 0)
        {
            NPC.noGravity = false;
            wallClinged = false;
            suspension = 4;
            switch (variant)
            {
                case -1: //relocate position on certain situation
                    if (ArenaSystem.ArenaActive)
                    {
                        SoundEngine.PlaySound(SoundID.Item56 with { Pitch = -.5f }, NPC.position);
                        float minHeight = MathHelper.Clamp(NPC.Center.Y - attacker.Center.Y, 0, 60);
                        float x = ArenaSystem.ArenaBoundsWorld.Center().X;
                        float y = MathHelper.Lerp(ArenaSystem.ArenaBoundsWorld.Center().Y, attacker.Center.Y, 0.5f);
                        NPC.velocity = RedeHelper.GetArcVel(NPC, new(x, y), .2f, minHeight, 600, 20);
                        NPC.velocity.X *= 1.5f;
                        StompEffect();
                    }
                    NPC.LookByVelocity();
                    break;
                default: //jump to arena center
                    if (ArenaSystem.ArenaActive)
                    {
                        float y = BaseWorldGen.GetFirstTileFloor((int)ArenaSystem.ArenaOriginWorld.X / 16, ArenaSystem.ArenaBoundsWorld.Center.Y / 16) * 16;
                        afterimageOpacity = 1;

                        SoundEngine.PlaySound(SoundID.Item56 with { Pitch = -.5f }, NPC.position);

                        NPC.velocity = RedeHelper.GetArcVel(NPC, new Vector2(ArenaSystem.ArenaOriginWorld.X, y), .2f, 20, 80, 20);
                        StompEffect();
                    }
                    NPC.LookByVelocity();
                    break;
            }

        }
        bool wallJumped;
        private void JumpToWall(int direction)
        {
            NPC.noGravity = false;
            wallClinged = false;
            wallJumped = true;
            suspension = 4;
            switch (direction)
            {
                default: //jump to left wall
                    NPC.LookByVelocity(true);
                    if (ArenaSystem.ArenaActive)
                    {
                        afterimageOpacity = 1;

                        SoundEngine.PlaySound(SoundID.Item56 with { Pitch = -.5f }, NPC.position);

                        float x = ArenaSystem.ArenaBoundsWorld.Left;
                        float y = ArenaSystem.ArenaBoundsWorld.Center.Y + 50;
                        NPC.velocity = RedeHelper.GetArcVel(NPC, new Vector2(x, y), 0.4f, 25, 600, 15);
                    }
                    break;
                case 1: //jump to right wall
                    NPC.LookByVelocity(true);
                    if (ArenaSystem.ArenaActive)
                    {
                        afterimageOpacity = 1;

                        SoundEngine.PlaySound(SoundID.Item56 with { Pitch = -.5f }, NPC.position);

                        float x = ArenaSystem.ArenaBoundsWorld.Right;
                        float y = ArenaSystem.ArenaBoundsWorld.Center.Y - 100;
                        NPC.velocity = RedeHelper.GetArcVel(NPC, new Vector2(x, y), 0.4f, 25, 600, 15);
                    }
                    break;
            }

        }
    }
}