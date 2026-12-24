using System;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;

namespace Redemption.NPCs.Bastion.ObsidianWatcher;

public partial class ObsidianWatcher
{
    public enum Animation : byte
    {
        Idle,
        Guard,
        Unguard,

        PrepMagic,
        Magic,

        PrepSpin,
        Spin,
        SpinSlam,

        Slam,

        TakeOff,
        Air,
        Land,

        AerialMagic,

        DashWindup,
        Dash,
        DashWinddown,

        Stab,
        StabPull,

        DefeatFall,
        Defeat,
        DefeatTakeOff,
        DefeatFly,
    }

    public Animation AnimationState
    {
        get => (Animation)NPC.localAI[0];
        set => NPC.localAI[0] = (float)value;
    }

    private static Asset<Texture2D> GlowTexture, WeaponTexture, DefeatTexture, DefeatGlowTexture;
    private readonly Color demon_purple = new(165, 105, 255);

    public override void FindFrame(int frameHeight)
    {
        if (NPC.frameCounter == 0 && AnimationState is Animation.Stab or Animation.Dash)
            NPC.frameCounter = GetAnimationInterval() - 1;

        NPC.frameCounter++;
        NPC.frame.Width = 222;
        var frameY = NPC.frame.Y / frameHeight;
        var frameX = NPC.frame.X / frameHeight;

        if (NPC.frameCounter % GetAnimationInterval() != 0)
            return;
        
        switch (AnimationState)
        {
            case Animation.Idle:
                SetXFrame(0);
                if (NPC.frameCounter <= GetAnimationInterval())
                {
                    SetYFrame(0);
                    break;
                }

                LoopAnimation(0, 3);
                break;
            case Animation.PrepMagic:
                SetXFrame(1);
                if (NPC.frameCounter <= GetAnimationInterval())
                {
                    SetYFrame(0);
                    break;
                }

                if (frameY < 2)
                    PlayAnimation(0, 2);
                else
                    LoopAnimation(2, 3);

                break;
            case Animation.Magic:
                SetXFrame(1);
                if (NPC.frameCounter <= GetAnimationInterval())
                {
                    SetYFrame(3);
                    break;
                }

                PlayAnimation(0, 7, Animation.Idle);
                break;
            case Animation.Guard:
	            SetXFrame(2);
	            if (NPC.frameCounter <= GetAnimationInterval())
	            {
		            SetYFrame(0);
		            break;
	            }

	            PlayAnimation(0, 3);
	            break;

            case Animation.Unguard:
	            SetXFrame(2);
	            if (NPC.frameCounter <= GetAnimationInterval())
	            {
		            SetYFrame(3);
		            break;
	            }

	            PlayAnimation(3, 0);
	            break;
            
            case Animation.PrepSpin:
                SetXFrame(2);
                if (NPC.frameCounter <= GetAnimationInterval())
                {
                    SetYFrame(0);
                    break;
                }

                PlayAnimation(0, 2, Animation.Spin);
                break;
            case Animation.Spin:
                SetXFrame(2);
                if (NPC.frameCounter <= GetAnimationInterval())
                {
                    SetYFrame(3);
                    break;
                }

                LoopAnimation(4, 7);
                break;
            case Animation.SpinSlam:
                SetXFrame(3);
                if (NPC.frameCounter <= GetAnimationInterval())
                {
                    SetYFrame(2);
                    break;
                }

                PlayAnimation(2, 6, Animation.Idle);
                break;
            case Animation.Slam:
                SetXFrame(3);
                if (NPC.frameCounter <= GetAnimationInterval())
                {
                    SetYFrame(0);
                    break;
                }

                if (NPC.frameCounter < 30)
	                PlayAnimation(0, 2);
                else
	                PlayAnimation(3, 8, Animation.Idle);
                break;
            case Animation.TakeOff:
                SetXFrame(4);
                if (NPC.frameCounter <= GetAnimationInterval())
                {
                    SetYFrame(0);
                    break;
                }

                PlayAnimation(0, 3, Animation.Air);
                break;
            case Animation.Air:
                SetXFrame(4);
                if (NPC.frameCounter <= GetAnimationInterval())
                {
                    SetYFrame(5);
                    break;
                }

                PlayAnimation(5, 9);
                break;
            case Animation.Land:
                SetXFrame(4);

                if (Grounded)
                    PlayAnimation(1, 0, Animation.Idle);
                else
                    SetYFrame(7);
                break;
            case Animation.AerialMagic:
                SetXFrame(5);
                if (NPC.frameCounter <= GetAnimationInterval())
                {
                    SetYFrame(0);
                    break;
                }

                if (NPC.frameCounter < 50)
                    PlayAnimation(0, 3);
                else
                    PlayAnimation(3, 7, Animation.Air);
                break;
            case Animation.DashWindup:
                SetXFrame(6);
                if (NPC.frameCounter <= GetAnimationInterval())
                {
                    SetYFrame(0);
                    break;
                }

                PlayAnimation(0, 2, Animation.Dash);
                break;
            case Animation.DashWinddown:
                SetXFrame(6);
                if (NPC.frameCounter <= GetAnimationInterval())
                {
                    SetYFrame(3);
                    break;
                }

                PlayAnimation(3, 0, Animation.Air);
                break;
            case Animation.Dash:
                SetXFrame(6);
                SetYFrame(3);
                break;
            case Animation.Stab:
                SetXFrame(6);
                if (NPC.frameCounter <= GetAnimationInterval())
                {
                    SetYFrame(4);
                    break;
                }

                PlayAnimation(4, 6);
                break;
            case Animation.StabPull:
                SetXFrame(6);
                if (NPC.frameCounter <= GetAnimationInterval())
                {
                    SetYFrame(7);
                    break;
                }

                PlayAnimation(7, 8, Animation.Idle);
                break;
            case Animation.DefeatFall:
                SetXFrame(7);
                SetYFrame(13);
                break;
            case Animation.Defeat:
                SetXFrame(7);
                if (NPC.frameCounter <= GetAnimationInterval())
                {
                    SetYFrame(0);
                    break;
                }

                PlayAnimation(0, 5);
                break;
            case Animation.DefeatTakeOff:
                SetXFrame(7);
                if (NPC.frameCounter <= GetAnimationInterval())
                {
                    SetYFrame(6);
                    break;
                }

                PlayAnimation(6, 13, Animation.DefeatFly);
                break;
            case Animation.DefeatFly:
                SetXFrame(7);
                if (NPC.frameCounter <= GetAnimationInterval())
                {
                    SetYFrame(14);
                    break;
                }

                LoopAnimation(14, 18);
                break;
        }

        return;

        // TODO: probably move these to be general utils
        void SetXFrame(int x)
        {
            NPC.frame.X = NPC.frame.Width * x;
        }

        void SetYFrame(int y)
        {
            NPC.frame.Y = frameHeight * y;
        }

        void LoopAnimation(int start, int end)
        {
            if (frameY < start || frameY > end)
                SetYFrame(start);
            else if ((NPC.frame.Y += frameHeight) / frameHeight > end)
                SetYFrame(start);
        }

        void PlayAnimation(int start, int end, Animation? nextState = null)
        {
            var direction = start > end ? -1 : 1;
            if (start > end ? frameY > start : frameY < start)
            {
                SetYFrame(start);
                return;
            }

            if (start > end ? frameY > end : frameY < end)
                NPC.frame.Y += frameHeight * direction;
            else if (nextState.HasValue)
                SwitchAnimationState(nextState.Value);
        }

        byte GetAnimationInterval()
        {
            if (AnimationState is Animation.Spin or Animation.TakeOff or Animation.DefeatTakeOff)
                return 3;

            if (AnimationState == Animation.Slam)
                return 4;

            if (AnimationState == Animation.PrepSpin)
                return 6;

            if (AnimationState is Animation.Idle or Animation.DashWinddown)
                return 8;

            return 5;
        }
    }

    public void SwitchAnimationState(Animation newState)
    {
        AnimationState = newState;
        NPC.frameCounter = 0;
    }

    public override void ModifyHoverBoundingBox(ref Rectangle boundingBox)
    {
        boundingBox.Offset(88, 54);
        boundingBox.Width = 34;
        boundingBox.Height = 52;
    }

    private float afterImageOpacity;

    public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
    {
        if (!shouldRender && !NPC.IsABestiaryIconDummy)
            return false;

        var texture = TextureAssets.Npc[Type].Value;
        GlowTexture ??= Request<Texture2D>(Texture + "_Glow");
        WeaponTexture ??= Request<Texture2D>(Texture + "_Weapon");
        DefeatTexture ??= Request<Texture2D>(Texture + "_Defeat");
        DefeatGlowTexture ??= Request<Texture2D>(Texture + "_Defeat_Glow");

        var offset = new Vector2(0, NPC.gfxOffY + 6) - screenPos;
        var origin = NPC.frame.Size() / 2f + new Vector2(0, NPC.height / 2f);
        var effects = NPC.direction == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
        var flicker = 0.8f + MathF.Sin((float)Main.timeForVisualEffects * 0.1f) * 0.1f;

        if (NPC.frame.X >= NPC.frame.Width * 7)
        {
            Rectangle rect = DefeatTexture.Frame(1, 19, 0, NPC.frame.Y / NPC.frame.Height);
            origin = rect.Size() / 2;
            offset -= new Vector2(0, 20);
            Main.EntitySpriteDraw(DefeatTexture.Value, NPC.Center + offset, rect, drawColor * NPC.Opacity, NPC.rotation, origin, NPC.scale, effects);
            Main.EntitySpriteDraw(DefeatGlowTexture.Value, NPC.Center + offset, rect, Color.White * flicker * NPC.Opacity, NPC.rotation, origin, NPC.scale, effects);
            return false;
        }
        Main.EntitySpriteDraw(texture, NPC.Center + offset, NPC.frame, drawColor * NPC.Opacity, NPC.rotation, origin, NPC.scale, effects);
        Main.EntitySpriteDraw(GlowTexture.Value, NPC.Center + offset, NPC.frame, Color.White * flicker * NPC.Opacity, NPC.rotation, origin, NPC.scale, effects);
        Main.EntitySpriteDraw(WeaponTexture.Value, NPC.Center + offset, NPC.frame, Color.White * NPC.Opacity, NPC.rotation, origin, NPC.scale, effects);


        for (var i = 1; i < NPC.oldPos.Length; i++)
        {
            var factor = 1f - i / (float)NPC.oldPos.Length;

            for (var j = 0f; j < 1f; j += 0.1f)
            {
                var pos = Vector2.Lerp(NPC.oldPos[i - 1], NPC.oldPos[i], j) + NPC.Size / 2f;
                var afterImageOffset = new Vector2(0, -NPC.height / 2f * (1f - factor));
                Main.EntitySpriteDraw(GlowTexture.Value, pos + offset + afterImageOffset, NPC.frame, Color.White with { A = 0 } * factor * afterImageOpacity * NPC.Opacity, NPC.rotation, origin, NPC.scale * new Vector2(1, factor), effects);
            }
        }

        switch (AnimationState)
        {
            case Animation.Spin:
                for (var i = 0f; i < 1f; i += 0.2f)
                {
                    var time = ((float)Main.timeForVisualEffects * 0.01f + i) % 1f;
                    var spinOffset = new Vector2(0, -15f * time * NPC.localAI[1]);
                    Main.EntitySpriteDraw(WeaponTexture.Value, NPC.Center + offset + spinOffset, NPC.frame, Color.White with { A = 0 } * 0.5f * (1f - time) * NPC.localAI[1] * NPC.Opacity, NPC.rotation, origin, NPC.scale, effects);
                }

                break;
        }

        return false;
    }
}