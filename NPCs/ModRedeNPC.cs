using BetterDialogue.UI;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Buffs;
using Redemption.Buffs.NPCBuffs;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Items.Usable;
using Redemption.Items.Weapons.PostML.Summon;
using Redemption.Items.Weapons.PostML.Summon.ShadestoneShackle;
using Redemption.Projectiles.Minions;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;
using static BetterDialogue.UI.DialogueStyle;

namespace Redemption.NPCs
{
    public abstract class ModRedeNPC : ModNPC
    {
	    public bool HideBossBar;
        public Vector2 moveTo;
        public float BaseSpeedMultiplier = 1f;
        public float GetMoveSpeed() => BaseSpeedMultiplier * NPC.Redemption().moveSpeed;

        #region Attacker Methods
        public int PlayerTarget = -2;
        public Entity Attacker()
        {
            if (!NPC.HasValidTarget)
                return Main.player[Main.maxPlayers - 1];
            if (NPC.HasNPCTarget)
                return Main.npc[NPC.TranslatedTargetIndex];
            else
                return Main.player[NPC.target];
        }
        public void TargetPlayerByDefault(bool faceTarget = true)
        {
            if (NPC.HasValidTarget)
                return;
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest(faceTarget);
        }
        public void SetPlayerTarget()
        {
            int closestPlayer = NPC.FindClosestPlayer();
            if (PlayerTarget < 0 || PlayerTarget >= 255 || Main.player[PlayerTarget].dead || !Main.player[PlayerTarget].active)
            {
                PlayerTarget = closestPlayer;
                NPC.netUpdate = true;
            }
        }
        public Player GetPlayerTarget()
        {
            if (PlayerTarget >= 0)
                return Main.player[PlayerTarget];
            return Main.LocalPlayer;
        }
        public Player GetAnyPlayerTarget()
        {
            if (!NPC.HasValidTarget || NPC.HasNPCTarget)
            {
                if (PlayerTarget >= 0)
                    return Main.player[PlayerTarget];
                else
                {
                    SetPlayerTarget();
                    return GetPlayerTarget();
                }
            }
            return Main.player[NPC.target];
        }
        public void TargetPlayer(bool faceTarget = true)
        {
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest(faceTarget);
        }
        public Player PlayerAsTarget()
        {
            if (NPC.HasPlayerTarget)
                return Main.player[NPC.target];
            return Main.LocalPlayer;
        }
        public NPC NPCAsTarget()
        {
            if (NPC.HasPlayerTarget)
                return Main.npc[NPC.TranslatedTargetIndex];
            return null;
        }
        public static bool CheckAttackerIsSpirit(Entity attacker) => attacker != null && attacker.active && attacker is NPC npc && npc.Redemption().spiritSummon;
        public bool CheckAttackerIsFriendly(Entity attacker) => attacker != null && (NPC.HasPlayerTarget || CheckAttackerIsSpirit(attacker));

        public virtual bool SpecialNPCTargets(NPC target) => false;
        public virtual bool BlacklistNPCTargets(NPC target) => false;

        public virtual void SafeModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) { }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            SafeModifyHitNPC(target, ref modifiers);

            if (!target.townNPC)
                modifiers.ScalingBonusDamage += NPC.Redemption().EvEDamageScale;
        }
        #endregion

        #region Dialect Methods
        public string savedLine;
        public int savedLineTimer;
        public static void SaveLine(NPC npc, string line, int duration = 300)
        {
            if (npc.ModNPC is not ModRedeNPC)
                return;
            (npc.ModNPC as ModRedeNPC).savedLineTimer = duration;
            (npc.ModNPC as ModRedeNPC).savedLine = line;
        }
        public override void ResetEffects()
        {
            if (Main.LocalPlayer.talkNPC != NPC.whoAmI)
                savedLineTimer--;
        }

        public virtual bool HasTalkButton() => false;
        public virtual bool HasReviveButton() => false;
        public virtual bool HasCruxButton(Player player) => false;
        public virtual string CruxButtonText(Player player) => Mod.GetLocalization("DialogueBox.Crux").Value;
        public virtual void CruxButton(Player player) { }

        public const short EPIDOTRA = 1, KINGDOM = 2, CAVERN = 3, LIDEN = 4, OMEGA = 5, SLAYER = 6, NEBULEUS = 7, BLACK = 8, DEMON = 9;
        public struct HangingButtonParams(int count = 1, bool glow = false, float positionY = 0)
        {
            public float PositionY = positionY;
            public bool Glow = glow;
            public int Count = count;
        }
        public struct AttuneButtonParams(bool active, List<int[]> items, List<string> attuneLine = default, List<string> unattuneLine = default, float positionY = 0)
        {
            public bool Active = active;
            public float PositionY = positionY;
            public List<string> AttuneLine = attuneLine;
            public List<string> UnattuneLine = unattuneLine;
            public List<int[]> Items = items;
        }

        public virtual AttuneButtonParams Attunements(Player player) => new(false, []);

        public short DialogueBoxStyle;
        public virtual HangingButtonParams LeftHangingButton(Player player) => new(1);
        public virtual HangingButtonParams RightHangingButton(Player player) => new(1);
        public virtual bool HasLeftHangingButton(Player player) => false;
        public virtual bool HasRightHangingButton(Player player) => false;
        public virtual string HasPortrait(Player player) => "";
        public virtual bool CustomPortraitDraw(Player player, Vector2 drawPos) => false;
        public virtual bool CustomChatBoxDraw(Player player, List<ChatButton> activeChatButtons, TextDisplayCachePlus cache) => false;
        #endregion

        public void BasicGroundedFrames(int frameHeight, int idleFrameMax, int walkFrameMin, int walkFrameMax, int jumpFrame, int frameCounter = 10, int walkFrameCounter = 3)
        {
            if (NPC.velocity.Y == 0)
            {
                NPC.rotation = 0;
                if (NPC.velocity.X == 0)
                {
                    if (++NPC.frameCounter >= frameCounter)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > idleFrameMax * frameHeight)
                            NPC.frame.Y = 0;
                    }
                }
                else
                {
                    if (NPC.frame.Y < walkFrameMin * frameHeight)
                        NPC.frame.Y = walkFrameMin * frameHeight;

                    NPC.frameCounter += NPC.velocity.X * 0.5f;
                    if (NPC.frameCounter >= walkFrameCounter || NPC.frameCounter <= -walkFrameCounter)
                    {
                        NPC.frameCounter = 0;
                        NPC.frame.Y += frameHeight;
                        if (NPC.frame.Y > walkFrameMax * frameHeight)
                            NPC.frame.Y = walkFrameMin * frameHeight;
                    }
                }
            }
            else
            {
                NPC.rotation = NPC.velocity.X * 0.05f;
                NPC.frame.Y = jumpFrame * frameHeight;
            }
        }

        public void DamageInHitbox(Rectangle rect, int damage, float knockback = 4.5f, bool parried = false, int CD = 30, bool hitAnyPlayer = true)
        {
            NPC.GetGlobalNPC<HitboxNPC>().CreateExtendedHitbox(rect);
            if (!parried)
            {
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    NPC target = Main.npc[i];
                    if (!target.active || target.whoAmI == NPC.whoAmI)
                        continue;

                    if (!(NPC.HasNPCTarget && NPC.TranslatedTargetIndex == target.whoAmI))
                    {
                        if (!SpecialNPCTargets(target) && !target.friendly && !NPCID.Sets.TakesDamageFromHostilesWithoutBeingFriendly[target.type])
                            continue;
                    }

                    if (BlacklistNPCTargets(target))
                        continue;

                    if (target.Redemption().immuneToNPC[NPC.whoAmI] > 0 || !target.Hitbox.Intersects(rect))
                        continue;

                    target.Redemption().immuneToNPC[NPC.whoAmI] = CD;
                    int hitDirection = target.RightOfDir(NPC);

                    if (Main.netMode != NetmodeID.MultiplayerClient)
                        BaseAI.DamageNPC(target, damage, knockback, hitDirection, NPC);
                }
                if (!hitAnyPlayer)
                {
                    if (!NPC.HasPlayerTarget)
                        return;
                }
                HitboxNPC.HitPlayerInHitbox(NPC, rect, damage, knockback);
            }
        }

        public int Shoot(Vector2 position, int projType, int damage, Vector2 velocity, SoundStyle sound, float ai0 = 0, float ai1 = 0, float knockback = 4.5f)
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(sound, NPC.position);
            return NPCHelper.Shoot(NPC, position, projType, damage, velocity, ai0, ai1, knockback, NPC.whoAmI);
        }
        public int Shoot(Vector2 position, int projType, int damage, Vector2 velocity, float ai0 = 0, float ai1 = 0, float knockback = 4.5f)
        {
            return NPCHelper.Shoot(NPC, position, projType, damage, velocity, ai0, ai1, knockback, NPC.whoAmI);
        }

        public static void ApplyWhipEffect(NPC attacker, NPC npc, ref NPC.HitModifiers modifiers)
        {
            Player player = Main.player[(int)attacker.ai[3]];

            if (npc.RedemptionNPCBuff().slumberEelDebuff)
            {
                modifiers.FlatBonusDamage += 25;
                if (Main.rand.NextBool(4))
                    modifiers.SetCrit();
            }
            if (npc.RedemptionNPCBuff().shackleWhipDebuff)
            {
            }
            if (npc.RedemptionNPCBuff().nozaWhipDebuff)
            {
            }
            if (npc.RedemptionNPCBuff().cosmosChainsDebuff)
            {
            }

            if (player.HasBuff<SunAuraBuff>())
            {
                npc.AddBuff(BuffID.OnFire3, 120);
            }
            if (player.HasBuff<RowanAuraBuff>())
            {
                if (player.RedemptionPlayerBuff().rowanCooldown <= 0 && npc.CanBeChasedBy())
                {
                    player.RedemptionPlayerBuff().rowanCooldown = 30;
                    Item.NewItem(npc.GetSource_Loot(), npc.getRect(), ItemType<RowanTreeSummon_Berries>(), noGrabDelay: true);
                }
            }

            bool flag19 = false;
            bool flag2 = false;
            bool flag3 = false;
            bool flag4 = false;
            bool flag5 = false;
            bool flag6 = false;
            bool flag7 = false;
            bool flag8 = false;
            for (int j = 0; j < 5; j++)
            {
                if (npc.buffTime[j] >= 1)
                {
                    switch (npc.buffType[j])
                    {
                        case 307:
                            flag19 = true;
                            break;
                        case 309:
                            flag2 = true;
                            break;
                        case 313:
                            flag3 = true;
                            break;
                        case 310:
                            flag4 = true;
                            break;
                        case 315:
                            flag5 = true;
                            break;
                        case 326:
                            flag6 = true;
                            break;
                        case 319:
                            flag7 = true;
                            break;
                        case 316:
                            flag8 = true;
                            break;
                    }
                }
            }
            if (flag19)
            {
                modifiers.FlatBonusDamage += 4;
            }
            if (flag5)
            {
                modifiers.FlatBonusDamage += 6;
            }
            if (flag6)
            {
                modifiers.FlatBonusDamage += 7;
            }
            if (flag2)
            {
                modifiers.FlatBonusDamage += 9;
            }
            if (flag7)
            {
                modifiers.FlatBonusDamage += 5;
                if (Main.rand.NextBool(20))
                {
                    modifiers.SetCrit();
                }
            }
            if (flag4)
            {
                int num7 = 10;
                int num8 = Projectile.NewProjectile(attacker.GetSource_FromAI(), npc.Center, Vector2.Zero, ProjectileID.ScytheWhipProj, num7, 0f, player.whoAmI);
                Main.projectile[num8].localNPCImmunity[player.whoAmI] = -1;
                Projectile.EmitBlackLightningParticles(npc);
            }
            if (flag8)
            {
                modifiers.FlatBonusDamage += 20;
                if (Main.rand.NextBool(10))
                {
                    modifiers.SetCrit();
                }
                ParticleOrchestraSettings particleOrchestraSettings = default;
                particleOrchestraSettings.PositionInWorld = attacker.Center;
                ParticleOrchestraSettings settings = particleOrchestraSettings;
                ParticleOrchestrator.RequestParticleSpawn(clientOnly: false, ParticleOrchestraType.RainbowRodHit, settings);
            }
            if (flag3)
            {
                npc.RequestBuffRemoval(313);
                float dmg = modifiers.GetDamage(attacker.damage, false);
                int num10 = (int)((float)dmg * 1.75f);
                int num12 = Projectile.NewProjectile(attacker.GetSource_FromAI(), npc.Center, Vector2.Zero, ProjectileID.FireWhipProj, num10, 0f, player.whoAmI);
                Main.projectile[num12].localNPCImmunity[player.whoAmI] = -1;
                modifiers.FlatBonusDamage += num10;
            }
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(NPC.dontTakeDamage);
            writer.Write((short)PlayerTarget);

            writer.WriteVector2(moveTo);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            NPC.dontTakeDamage = reader.ReadBoolean();
            PlayerTarget = reader.ReadInt16();

            moveTo = reader.ReadVector2();
        }
    }
}