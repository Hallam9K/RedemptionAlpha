using Redemption.BaseExtension;
using Redemption.NPCs.Bosses.Fool.P2;
using Redemption.NPCs.Kingdom;
using Redemption.NPCs.Soulless;
using Redemption.NPCs.Soulless.VV;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Redemption.Globals.Players
{
    public class GrabPlayer : ModPlayer
    {
        public bool Grabbed;
        public int NPCIndex;
        public bool ActiveRequirement;
        public bool HidePlayer;
        public float StruggleCounter;
        public SoundStyle StruggleSound;
        public void BeingGrabbed(int npcIndex, SoundStyle struggleSound, bool hidePlayer = true)
        {
            Grabbed = true;
            NPCIndex = npcIndex;
            HidePlayer = hidePlayer;
            StruggleSound = struggleSound;
        }

        public override void UpdateDead()
        {
            Grabbed = false;
            NPCIndex = -1;
            ActiveRequirement = false;
            HidePlayer = false;
            StruggleCounter = 0;
        }
        public override void PostUpdateBuffs()
        {
            if (!Grabbed || NPCIndex < 0)
            {
                Grabbed = false;
                NPCIndex = -1;
                ActiveRequirement = false;
                HidePlayer = false;
                StruggleCounter = 0;
                return;
            }

            ActiveRequirement = false;
            switch (Main.npc[NPCIndex].ModNPC)
            {
                case CoffinSkeleton:
                    if (Main.npc[NPCIndex].ai[0] == 3)
                        ActiveRequirement = true;
                    break;
                case VoidVentriloquist_Hand:
                    if (Main.npc[NPCIndex].ai[0] == 14)
                        ActiveRequirement = true;
                    break;
                case ShadowBlob_Restrained:
                    if (Main.npc[NPCIndex].ai[2] is 3 or 4)
                        ActiveRequirement = true;
                    break;
                case ShadowBlob_Handyman:
                    if (Main.npc[NPCIndex].ai[2] < 3)
                        ActiveRequirement = true;
                    break;
                case FoolBoss_P2:
                    ActiveRequirement = true;
                    break;
            }

            if (!Main.npc[NPCIndex].active || !ActiveRequirement)
            {
                Grabbed = false;
                NPCIndex = -1;
                ActiveRequirement = false;
                HidePlayer = false;
                StruggleCounter = 0;
                return;
            }
            Player.frozen = true;
            Player.channel = false;
            if (HidePlayer)
                Player.invis = true;
        }

        private bool rightTrigger;
        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if (!Grabbed || NPCIndex < 0)
                return;

            if (triggersSet.Left && !triggersSet.Right && !rightTrigger)
            {
                if (!Main.dedServ)
                    SoundEngine.PlaySound(StruggleSound, Player.position);

                StruggleCounter++;
                Player.RedemptionScreen().ScreenShakeIntensity += 1;
                rightTrigger = true;

                StruggleInputEvent();
            }
            else if (triggersSet.Right && !triggersSet.Left && rightTrigger)
            {
                if (!Main.dedServ)
                    SoundEngine.PlaySound(StruggleSound, Player.position);

                StruggleCounter++;
                Player.RedemptionScreen().ScreenShakeIntensity += 1;
                rightTrigger = false;

                StruggleInputEvent();
            }
        }
        private void StruggleInputEvent()
        {
            switch (Main.npc[NPCIndex].ModNPC)
            {
                case FoolBoss_P2:
                    if (StruggleCounter is 20 or 50 or 70 || (StruggleCounter >= 80 && StruggleCounter % 10 == 0))
                    {
                        foreach (Projectile proj in Main.ActiveProjectiles)
                        {
                            if (proj.type != ProjectileType<FoolBoss_P2_FinalTimeBubble>())
                                continue;

                            proj.localAI[0] = 1;
                            proj.localAI[1] = StruggleCounter / 100f;
                            proj.localAI[2]++;

                            float pitch = MathHelper.Lerp(-1f, 1f, (StruggleCounter - 20) / 150f);
                            SoundEngine.PlaySound(CustomSounds.CrystalSmash.WithPitchOffset(pitch));
                            SoundEngine.PlaySound(CustomSounds.ClockBreak.WithPitchOffset(pitch));
                            Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity += 50;
                            break;
                        }
                    }
                    break;
            }
        }
        public override bool CanUseItem(Item item)
        {
            if (Grabbed || NPCIndex != -1)
                return false;
            return true;
        }
        public override bool CanShoot(Item item)
        {
            if (Grabbed || NPCIndex != -1)
                return false;
            return true;
        }
        public override bool ImmuneTo(PlayerDeathReason damageSource, int cooldownCounter, bool dodgeable)
        {
            if (!Grabbed || NPCIndex < 0)
                return base.ImmuneTo(damageSource, cooldownCounter, dodgeable);

            if (Main.npc[NPCIndex].ModNPC is VoidVentriloquist_Hand)
                return false;
            if (Main.npc[NPCIndex].ModNPC is FoolBoss_P2)
                return false;
            if (damageSource.SourceNPCIndex == NPCIndex)
                return false;
            return true;
        }
        public override void PreUpdateMovement()
        {
            if (Grabbed || NPCIndex != -1)
                Player.velocity = new Vector2(0, 0.0001f);
        }
        public override void HideDrawLayers(PlayerDrawSet drawInfo)
        {
            if ((Grabbed || NPCIndex != -1) && !Main.gameMenu)
            {
                PlayerDrawLayers.WebbedDebuffBack.Hide();
                PlayerDrawLayers.FrozenOrWebbedDebuff.Hide();
                if (HidePlayer)
                    foreach (PlayerDrawLayer drawLayer in PlayerDrawLayerLoader.Layers)
                        drawLayer.Hide();
            }
        }
        public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genGore, ref PlayerDeathReason damageSource)
        {
            if (!Grabbed || NPCIndex < 0)
                return base.PreKill(damage, hitDirection, pvp, ref playSound, ref genGore, ref damageSource);

            if (damageSource.SourceNPCIndex >= 0 && Main.npc[damageSource.SourceNPCIndex].type == NPCType<CoffinSkeleton>())
            {
                genGore = false;
                damageSource = PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.Redemption.StatusMessage.Death.CoffinSkeleton" + Main.rand.Next(5), Player.name));
            }

            return true;
        }
    }
}