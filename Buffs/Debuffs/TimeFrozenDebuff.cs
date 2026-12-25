using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Globals.Hooks;
using Redemption.Globals.Players;
using Redemption.Items.Weapons.PostML.Ranged;
using Redemption.Textures;
using ReLogic.Content;
using System;
using System.Runtime.InteropServices;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Buffs.Debuffs
{
    public class TimeFrozenDebuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            //DisplayName.SetDefault("Time Frozen");
            //Description.SetDefault("You are frozen in time");
            Main.buffNoSave[Type] = true;
            Main.debuff[Type] = true;
            Main.pvpBuff[Type] = false;
            Main.buffNoSave[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
            BuffID.Sets.LongerExpertDebuff[Type] = false;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            player.controlLeft = false;
            player.controlRight = false;
            player.controlJump = false;
            player.controlDown = false;
            player.controlUseItem = false;
            player.controlUseTile = false;
            player.controlHook = false;
            player.controlMount = false;
            player.eocDash = 0;
            for (int i = 0; i < 4; i++)
                player.doubleTapCardinalTimer[i] = 15;
            player.velocity *= 0;
            player.velocity.Y = 0.00001f;
            player.gravity = 0;
            //player.position = player.oldPosition;
            player.SetCCed();

            if (player.lifeRegen > 0)
                player.lifeRegen = 0;

            if (player.lifeRegenCount > 0)
                player.lifeRegenCount = 0;

            player.lifeRegenTime = 0;

            if (player.buffTime[buffIndex] <= 1)
                player.GetModPlayer<TimeStopPlayer>().ResetRotation();
            else
                player.GetModPlayer<TimeStopPlayer>().timeFrozen = true;
        }

        public override void Update(NPC npc, ref int buffIndex)
        {
            if (npc.buffTime[buffIndex] <= 1)
                npc.GetGlobalNPC<TimeStopNPC>().ResetRotation();
            else
                npc.GetGlobalNPC<TimeStopNPC>().timeFrozen = true;
        }
    }
    public class TimeStopPlayer : ModPlayer
    {
        public override void Load()
        {
            if (Main.dedServ)
                return;

            PlayerEvents.PreDrawEvent += TimeStop_PreDrawEvent;
        }
        public override void Unload()
        {
            if (Main.dedServ)
                return;

            PlayerEvents.PreDrawEvent -= TimeStop_PreDrawEvent;
        }
        private void TimeStop_PreDrawEvent(Player player, SpriteBatch spriteBatch, ref bool hideNormalDraw)
        {
            if (!PlayerTarget.canUseTarget || !player.HasBuff<TimeFrozenDebuff>())
                return;

            GraphicsDevice gD = Main.graphics.GraphicsDevice;
            Texture2D target = PlayerTarget.Target;

            bool active = player.active && !player.outOfRange && !player.dead;
            if (Main.dedServ || spriteBatch == null || gD == null || target == null || !active)
                return;

            Effect effect = Request<Effect>("Redemption/Effects/ChronoFreeze", AssetRequestMode.ImmediateLoad).Value;

            if (effect != null)
            {
                effect.Parameters["Mask"]?.SetValue(target);
                effect.Parameters["Time"]?.SetValue(Main.GameUpdateCount);
                effect.Parameters["Strength"]?.SetValue(0.1f);
                effect.Parameters["MaskStrength"]?.SetValue(1);
                effect.Parameters["OffsetR"]?.SetValue(new Vector2(0.1f, 0.2f) * 10);
                effect.Parameters["OffsetG"]?.SetValue(new Vector2(0.005f, 0f) * 10);
                effect.Parameters["OffsetB"]?.SetValue(new Vector2(-0.1f, -0.2f) * 10);
                Main.graphics.GraphicsDevice.Textures[1] = Request<Texture2D>("Redemption/Textures/Noise/seamlessNoise").Value;

                spriteBatch.End();
                spriteBatch.Begin(default, default, Main.DefaultSamplerState, default, RasterizerState.CullNone, effect, Main.GameViewMatrix.ZoomMatrix);

                effect.CurrentTechnique.Passes[0].Apply();

                spriteBatch.Draw(target, PlayerTarget.getPlayerTargetPosition(player.whoAmI), PlayerTarget.getPlayerTargetSourceRectangle(player.whoAmI), Color.White);

                spriteBatch.End();
                spriteBatch.Begin(default, default, Main.DefaultSamplerState, default, Main.Rasterizer, default, Main.GameViewMatrix.TransformationMatrix);

                hideNormalDraw = true;
            }
        }

        public bool timeFrozen;
        private float handRotStart = .04f;
        private float handRot;
        public float GetHandRot() => handRot;
        public void ResetRotation()
        {
            handRotStart = .04f;
            handRot = RedeHelper.RandomRotation();
        }
        public override void ResetEffects()
        {
            timeFrozen = false;
        }
        public override void PostUpdateBuffs()
        {
            if (!timeFrozen)
                return;

            handRotStart *= .9f;
            handRot += handRotStart;
        }
    }
    public class TimeStopPlayerDraw : PlayerDrawLayer
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) => drawInfo.drawPlayer.GetModPlayer<TimeStopPlayer>().timeFrozen;
        public override Position GetDefaultPosition() => new BeforeParent(PlayerDrawLayers.Wings);
        public override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player drawPlayer = drawInfo.drawPlayer;
            if (drawInfo.shadow != 0f)
                return;

            TimeStopPlayer timePlayer = drawPlayer.GetModPlayer<TimeStopPlayer>();

            Texture2D handMinute = Request<Texture2D>("Redemption/Textures/magic_hand2").Value;
            Texture2D handHour = Request<Texture2D>("Redemption/Textures/magic_hand1").Value;
            Vector2 Position = drawInfo.Position;
            Vector2 drawPos = new Vector2((int)(Position.X - drawPlayer.bodyFrame.Width / 2 + drawPlayer.width / 2), (int)(Position.Y + drawPlayer.height - drawPlayer.bodyFrame.Height + 4f)) + drawPlayer.bodyPosition + new Vector2(drawPlayer.bodyFrame.Width / 2, drawPlayer.bodyFrame.Height / 2);

            DrawData drawData = new(handMinute, drawPos - Main.screenPosition, null, new Color(241, 215, 108, 0) * .5f, timePlayer.GetHandRot() * 12, handMinute.Size() / 2, .8f, 0, 0);
            DrawData drawData2 = new(handHour, drawPos - Main.screenPosition, null, new Color(241, 215, 108, 0) * .5f, timePlayer.GetHandRot(), handHour.Size() / 2, .8f, 0, 0);
            drawInfo.DrawDataCache.Add(drawData);
            drawInfo.DrawDataCache.Add(drawData2);
        }
    }
    public class TimeStopNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;
        public bool timeFrozen;
        private float handRotStart = .04f;
        private float handRot;
        public void ResetRotation()
        {
            handRotStart = .04f;
            handRot = RedeHelper.RandomRotation();
        }
        public override void ResetEffects(NPC npc)
        {
            timeFrozen = false;
        }
        public override bool PreAI(NPC npc)
        {
            if (timeFrozen)
            {
                handRotStart *= .9f;
                handRot += handRotStart;

                npc.position = npc.oldPosition;
                npc.frameCounter = 0;
                return false;
            }
            return base.PreAI(npc);
        }
        public override bool CheckDead(NPC npc)
        {
            if (timeFrozen)
            {
                npc.life = 1;
                return false;
            }
            return base.CheckDead(npc);
        }
        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot)
        {
            if (timeFrozen)
                return false;
            return base.CanHitPlayer(npc, target, ref cooldownSlot);
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (timeFrozen)
            {
                float a = 0;
                float b = 0;
                if (npc.width >= 55)
                    a = (npc.width - 55) / 28f;
                if (npc.height >= 55)
                    b = (npc.height - 55) / 28f;
                float c = MathHelper.Max(a, b);
                Vector2 scale = new(npc.scale + c, npc.scale + c);

                Texture2D handMinute = Request<Texture2D>("Redemption/Textures/magic_hand2").Value;
                Texture2D handHour = Request<Texture2D>("Redemption/Textures/magic_hand1").Value;
                spriteBatch.Draw(handMinute, npc.Center - screenPos, null, new Color(241, 215, 108, 0) * .5f, handRot * 12, handMinute.Size() / 2, scale * .5f, 0, 0);
                spriteBatch.Draw(handHour, npc.Center - screenPos, null, new Color(241, 215, 108, 0) * .5f, handRot, handHour.Size() / 2, scale * .5f, 0, 0);
            }
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
    }
    public class TimeStopProjectile : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        private int counter;
        private bool firstTick = true;
        public const int TimeFreezeMoveDuration = 10;
        public int TimeFrozen = 0;
        public bool TimeFreezeImmune;
        public bool TimeFreezeCheck;

        private float handRotStart = .04f;
        private float handRot;
        public void ResetRotation()
        {
            handRotStart = .04f;
            handRot = RedeHelper.RandomRotation();
        }
        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (source is EntitySource_Parent npc)
            {
                if (npc.Entity is NPC npc2 && npc2.boss)
                    TimeFreezeImmune = true;
            }
        }
        public override void PostAI(Projectile projectile)
        {
            if (!TimeFreezeCheck)
            {
                TimeFreezeCheck = true;
                if (projectile.whoAmI == Main.player[projectile.owner].heldProj)
                    TimeFreezeImmune = true;
            }
        }
        public override bool CanHitPlayer(Projectile projectile, Terraria.Player target)
        {
            if (TimeFrozen > 0 && counter > TimeFreezeMoveDuration * projectile.MaxUpdates)
                return false;
            return true;
        }
        public override bool? CanHitNPC(Projectile projectile, Terraria.NPC target)
        {
            if (TimeFrozen > 0 && counter > TimeFreezeMoveDuration * projectile.MaxUpdates)
                return false;
            return null;
        }
        public override bool PreAI(Projectile projectile)
        {
            bool retVal = true;
            counter++;
            if (TimeFrozen > 0 && !firstTick && !TimeFreezeImmune)
            {
                handRotStart *= .9f;
                handRot += handRotStart;

                if (counter % projectile.MaxUpdates == 0)
                    TimeFrozen--;
                if (counter > TimeFreezeMoveDuration * projectile.MaxUpdates)
                {
                    projectile.position = projectile.oldPosition;
                    if (projectile.frameCounter > 0)
                        projectile.frameCounter--;
                    projectile.timeLeft++;
                    retVal = false;
                }
            }
            if (firstTick)
            {
                ResetRotation();
                firstTick = false;
            }
            return retVal;
        }
        public override bool PreDraw(Projectile projectile, ref Color lightColor)
        {
            if (TimeFrozen > 0 && !firstTick && !TimeFreezeImmune)
            {
                float a = 0;
                float b = 0;
                if (projectile.width >= 55)
                    a = (projectile.width - 55) / 28f;
                if (projectile.height >= 55)
                    b = (projectile.height - 55) / 28f;
                float c = MathHelper.Max(a, b);
                Vector2 scale = new(projectile.scale + c, projectile.scale + c);

                Texture2D handMinute = Request<Texture2D>("Redemption/Textures/magic_hand2").Value;
                Texture2D handHour = Request<Texture2D>("Redemption/Textures/magic_hand1").Value;
                Main.EntitySpriteDraw(handMinute, projectile.Center - Main.screenPosition, null, new Color(241, 215, 108, 0) * .5f, handRot * 12, handMinute.Size() / 2, scale * .8f, 0, 0);
                Main.EntitySpriteDraw(handHour, projectile.Center - Main.screenPosition, null, new Color(241, 215, 108, 0) * .5f, handRot, handHour.Size() / 2, scale * .8f, 0, 0);
            }
            return base.PreDraw(projectile, ref lightColor);
        }
    }
}