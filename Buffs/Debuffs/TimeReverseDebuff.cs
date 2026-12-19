using Microsoft.Xna.Framework.Graphics;
using ParticleLibrary.Core;
using ParticleLibrary.Utilities;
using Redemption.BaseExtension;
using Redemption.Particles;
using Redemption.Projectiles.Misc;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Buffs.Debuffs
{
    public class TimeReverseDebuff : ModBuff
    {
        public override string Texture => "Redemption/Buffs/Debuffs/TimeFrozenDebuff";
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.debuff[Type] = true;
            Main.pvpBuff[Type] = false;
            Main.buffNoTimeDisplay[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
            BuffID.Sets.LongerExpertDebuff[Type] = false;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            player.GetModPlayer<TimeReversePlayer>().timeReverse = true;
        }
    }
    public class TimeReversePlayer : ModPlayer
    {
        public bool timeReverse;
        private int Duration;
        private int MaxDuration;
        private float HandRotation;
        private float HandOpacity;
        private readonly List<Vector2> oldPositions = new();
        private readonly List<int> oldBodyFrame = new();
        private readonly List<int> oldLegsFrame = new();
        private readonly List<int> oldDir = new();
        public override void ResetEffects()
        {
            timeReverse = false;
        }
        public override void UpdateDead()
        {
            timeReverse = false;
        }
        public void StartReverse(int time)
        {
            oldPositions.Clear();
            oldBodyFrame.Clear();
            oldLegsFrame.Clear();
            oldDir.Clear();
            HandRotation = 0;
            HandOpacity = 0;
            MaxDuration = time;
            Duration = MaxDuration;
        }
        public float GetHandRotation() => HandRotation;
        public float GetHandOpacity() => HandOpacity;
        public override void UpdateEquips()
        {
            if (!timeReverse)
                return;
            if (Duration <= MaxDuration / 2)
            {
                Player.wingTimeMax = 0;
                Player.wingTime = 0;
                Player.wings = 0;
                Player.wingsLogic = 0;
                Player.noFallDmg = true;
                Player.noBuilding = true;

                Player.controlJump = false;
                Player.controlDown = false;
                Player.controlLeft = false;
                Player.controlRight = false;
                Player.controlUp = false;
                Player.controlUseItem = false;
                Player.controlUseTile = false;
                Player.controlThrow = false;
                Player.gravDir = 1f;
                for (int i = 0; i < 4; i++)
                    Player.doubleTapCardinalTimer[i] = 0;

                Player.velocity *= 0;
                Player.sandStorm = false;
                Player.blockExtraJumps = true;
                if (Player.mount.Active)
                    Player.mount.Dismount(Player);
            }
        }
        public override void PostUpdate()
        {
            HandOpacity -= .05f;
            HandOpacity = MathHelper.Max(HandOpacity, 0);
            if (!timeReverse)
                return;

            HandOpacity += .06f;
            HandOpacity = MathHelper.Min(HandOpacity, .5f);

            if (--Duration > MaxDuration / 2)
            {
                if (!Main.dedServ && Duration % 30 == 0)
                    SoundEngine.PlaySound(CustomSounds.ClockTicking with { Volume = 3 }, Player.position);

                oldPositions.Add(Player.position);
                oldBodyFrame.Add(Player.bodyFrame.Y);
                oldLegsFrame.Add(Player.legFrame.Y);
                oldDir.Add(Player.direction);

                HandRotation += 0.005f;
            }
            else
            {
                if (oldPositions.Count <= 1 || oldBodyFrame.Count <= 1 || oldLegsFrame.Count <= 1 || oldDir.Count <= 1)
                {
                    oldPositions.Clear();
                    oldBodyFrame.Clear();
                    oldLegsFrame.Clear();
                    oldDir.Clear();
                    Duration = 0;
                    Player.ClearBuff(BuffType<TimeReverseDebuff>());
                    return;
                }
                if (Duration == MaxDuration / 2)
                {
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.ClockRing, Player.position);

                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        int succ = Projectile.NewProjectile(Player.GetSource_Misc("Reverse"), Player.Center, Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 60f, 200f);

                        Scream succModProj = (Scream)Main.projectile[succ].ModProjectile;
                        succModProj.effectColor = Color.Gold;
                    }

                    Player.RedemptionScreen().ScreenShakeIntensity = 40;
                    Player.AddBuff(BuffType<Stunned2Debuff>(), 80);
                }
                if (Duration < MaxDuration / 2 - 80)
                {
                    if (!Main.dedServ && Duration % 30 == 0)
                        SoundEngine.PlaySound(CustomSounds.ClockTicking with { Volume = 3 }, Player.position);

                    HandRotation -= 0.005f;

                    oldPositions.RemoveAt(oldPositions.Count - 1);
                    oldBodyFrame.RemoveAt(oldBodyFrame.Count - 1);
                    oldLegsFrame.RemoveAt(oldLegsFrame.Count - 1);
                    oldDir.RemoveAt(oldDir.Count - 1);
                    Player.position = oldPositions[^1];
                    Player.bodyFrame.Y = oldBodyFrame[^1];
                    Player.legFrame.Y = oldLegsFrame[^1];
                    Player.direction = oldDir[^1];
                }
            }

            if (oldPositions.Count > 0 && oldPositions != null)
            {
                for (int i = 0; i < oldPositions.Count; i++)
                {
                    RedeParticleManager.CreateQuadParticle2(oldPositions[i] + (Player.Size / 2), Vector2.Zero, new Vector2(.6f, 1.2f), new Color(241, 215, 108).WithAlpha(0f) * .1f, new Color(201, 96, 28).WithAlpha(0f) * 0, 4);
                }
            }
        }
    }
    public class TimeReverseDraw : PlayerDrawLayer
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) => drawInfo.drawPlayer.GetModPlayer<TimeReversePlayer>().GetHandOpacity() > 0;
        public override Position GetDefaultPosition() => new BeforeParent(PlayerDrawLayers.Wings);
        public override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player drawPlayer = drawInfo.drawPlayer;
            if (drawInfo.shadow != 0f)
                return;

            TimeReversePlayer timePlayer = drawPlayer.GetModPlayer<TimeReversePlayer>();

            Texture2D handMinute = Request<Texture2D>("Redemption/Textures/magic_hand2").Value;
            Texture2D handHour = Request<Texture2D>("Redemption/Textures/magic_hand1").Value;
            Vector2 Position = drawInfo.Position;
            Vector2 drawPos = new Vector2((int)(Position.X - drawPlayer.bodyFrame.Width / 2 + drawPlayer.width / 2), (int)(Position.Y + drawPlayer.height - drawPlayer.bodyFrame.Height + 4f)) + drawPlayer.bodyPosition + new Vector2(drawPlayer.bodyFrame.Width / 2, drawPlayer.bodyFrame.Height / 2);

            DrawData drawData = new(handMinute, drawPos - Main.screenPosition, null, new Color(241, 215, 108, 0) * timePlayer.GetHandOpacity(), timePlayer.GetHandRotation() * 12, handMinute.Size() / 2, 3, 0, 0);
            DrawData drawData2 = new(handHour, drawPos - Main.screenPosition, null, new Color(241, 215, 108, 0) * timePlayer.GetHandOpacity(), timePlayer.GetHandRotation(), handHour.Size() / 2, 3, 0, 0);
            drawInfo.DrawDataCache.Add(drawData);
            drawInfo.DrawDataCache.Add(drawData2);
        }
    }
}