using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Players;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Redemption.NPCs.Soulless
{
    public class ShadowBlob_Handyman_Hand : Handyman_Hand
    {
        public override string Texture => "Redemption/NPCs/Soulless/Handyman_Hand";
        public override bool PreAI()
        {
            if (Projectile.frameCounter++ >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame > 3)
                    Projectile.frame = 0;
            }
            NPC npc = Main.npc[(int)Projectile.ai[2]];
            if (!npc.active || npc.type != NPCType<ShadowBlob_Handyman>())
            {
                seg.Clear();
                segRot.Clear();
                Projectile.Kill();
                return false;
            }
            Player player = Main.player[npc.target];

            Projectile.timeLeft = 10;
            if (player.whoAmI == Projectile.owner && (player.Hitbox.Intersects(Projectile.Hitbox) || npc.Hitbox.Intersects(player.Hitbox)))
            {
                grabbed = true;
                player.RedemptionSubworld().handymanGrab = true;
            }
            if (grabbed && player.whoAmI == Projectile.owner)
            {
                if (consumed)
                {
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        SoullessArea.soullessInts[2] = 3;
                        if (Main.netMode == NetmodeID.Server)
                            NetMessage.SendData(MessageID.WorldData);
                    }

                    seg.Clear();
                    segRot.Clear();
                    Projectile.Kill();
                    return false;
                }

                int time = 50;
                if (seg.Count <= 8)
                {
                    player.RedemptionScreen().ScreenShakeIntensity += .1f;
                    time = 70;
                }
                if (seg.Count <= 4)
                {
                    player.RedemptionScreen().ScreenShakeIntensity += .1f;
                    time = 120;
                }

                if (Projectile.localAI[0]++ >= time)
                {
                    if (seg.Count <= 2)
                    {
                        for (int i = 0; i < Main.maxProjectiles; i++)
                        {
                            Projectile other = Main.projectile[i];
                            if (!other.active || other.whoAmI == Projectile.whoAmI || other.type != Type)
                                continue;
                            other.Kill();
                        }
                        consumed = true;
                    }
                    else
                    {
                        for (int i = 0; i < 2; i++)
                        {
                            seg.RemoveAt(seg.Count - 1);
                            segRot.RemoveAt(segRot.Count - 1);
                            Projectile.Center = seg[^1];
                            Projectile.rotation = segRot[^1];
                        }
                    }
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.StalkerHandSnap, Projectile.Center);
                    Projectile.localAI[0] = 0;
                }
                GrabPlayer grabPlayer = player.GetModPlayer<GrabPlayer>();
                grabPlayer.BeingGrabbed(npc.whoAmI, SoundID.Item1 with { Pitch = .5f }, false);

                player.Center = Projectile.Center;
                player.velocity *= 0;
                return false;
            }

            for (int i = 0; i < 2; i++)
            {
                origPoint = Projectile.Center;
                Vector2 offset = RedeHelper.PolarVector(22, (player.Center - origPoint).ToRotation());
                bool set = false;
                if (player.DistanceSQ(origPoint) < 500 * 500 && Collision.SolidCollision(new Vector2((origPoint + offset).X - 4, (origPoint + offset).Y - 4), 32, 32))
                {
                    float rot = 0;
                    int attempts = 0;
                    while (attempts++ < 152 && !set)
                    {
                        rot += .01f;
                        Vector2 shift1 = RedeHelper.PolarVector(22, (player.Center - origPoint).ToRotation() + rot);
                        Vector2 shift2 = RedeHelper.PolarVector(22, (player.Center - origPoint).ToRotation() - rot);
                        if (!Collision.SolidCollision(new Vector2((origPoint + shift1).X - 4, (origPoint + shift1).Y - 4), 32, 32))
                        {
                            Projectile.rotation = (origPoint - (origPoint + shift1)).ToRotation();
                            Projectile.Center = origPoint + shift1;
                            seg.Add(Projectile.Center);
                            segRot.Add(Projectile.rotation);
                            set = true;
                            break;
                        }
                        if (!Collision.SolidCollision(new Vector2((origPoint + shift2).X - 4, (origPoint + shift2).Y - 4), 32, 32))
                        {
                            Projectile.rotation = (origPoint - (origPoint + shift2)).ToRotation();
                            Projectile.Center = origPoint + shift2;
                            seg.Add(Projectile.Center);
                            segRot.Add(Projectile.rotation);
                            set = true;
                            break;
                        }
                    }
                }
                if (!set)
                {
                    if (player.DistanceSQ(Projectile.Center) > 60 * 60)
                        offset = RedeHelper.PolarVector(22, (player.Center - origPoint).ToRotation() + Main.rand.NextFloat(-.2f, .2f));
                    Projectile.rotation = (origPoint - (origPoint + offset)).ToRotation();
                    Projectile.Center = origPoint + offset;
                    seg.Add(Projectile.Center);
                    segRot.Add(Projectile.rotation);
                }
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.StalkerHandSnap, Projectile.Center);
                Projectile.localAI[0] = 0;
            }
            return false;
        }
    }
    public class ShadowBlob_Handyman_Hand2 : Handyman_Hand
    {
        public override string Texture => "Redemption/NPCs/Soulless/Handyman_Hand";
        public override bool PreAI()
        {
            if (Projectile.frameCounter++ >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame > 3)
                    Projectile.frame = 0;
            }
            NPC npc = Main.npc[(int)Projectile.ai[2]];
            if (!npc.active || npc.type != NPCType<ShadowBlob_Player>())
            {
                seg.Clear();
                segRot.Clear();
                Projectile.Kill();
                return false;
            }
            NPC lostLight = Main.npc[(int)Projectile.ai[1]];

            Projectile.timeLeft = 10;
            if (lostLight.DistanceSQ(Projectile.Center) < 20 * 20)
            {
                lostLight.ai[3] = -1;
                lostLight.netUpdate = true;
                grabbed = true;
            }
            if (grabbed)
            {
                if (consumed)
                {
                    SoundEngine.PlaySound(SoundID.AbigailAttack with { Pitch = .5f }, Projectile.position);
                    lostLight.active = false;
                    seg.Clear();
                    segRot.Clear();
                    Projectile.Kill();
                    return false;
                }

                if (Projectile.ai[0]++ < 90)
                    return false;

                if (seg.Count <= 2)
                    consumed = true;
                else
                {
                    for (int i = 0; i < 2; i++)
                    {
                        seg.RemoveAt(seg.Count - 1);
                        segRot.RemoveAt(segRot.Count - 1);
                        Projectile.Center = seg[^1];
                        Projectile.rotation = segRot[^1];
                    }
                }
                if (!Main.dedServ)
                    SoundEngine.PlaySound(CustomSounds.StalkerHandSnap, Projectile.Center);

                lostLight.Center = Projectile.Center;
                lostLight.velocity *= 0;
                return false;
            }

            origPoint = Projectile.Center;
            Vector2 offset = RedeHelper.PolarVector(22, (lostLight.Center - origPoint).ToRotation());
            bool set = false;
            if (lostLight.DistanceSQ(origPoint) < 500 * 500 && Collision.SolidCollision(new Vector2((origPoint + offset).X - 4, (origPoint + offset).Y - 4), 32, 32))
            {
                float rot = 0;
                int attempts = 0;
                while (attempts++ < 152 && !set)
                {
                    rot += .01f;
                    Vector2 shift1 = RedeHelper.PolarVector(22, (lostLight.Center - origPoint).ToRotation() + rot);
                    Vector2 shift2 = RedeHelper.PolarVector(22, (lostLight.Center - origPoint).ToRotation() - rot);
                    if (!Collision.SolidCollision(new Vector2((origPoint + shift1).X - 4, (origPoint + shift1).Y - 4), 32, 32))
                    {
                        Projectile.rotation = (origPoint - (origPoint + shift1)).ToRotation();
                        Projectile.Center = origPoint + shift1;
                        seg.Add(Projectile.Center);
                        segRot.Add(Projectile.rotation);
                        set = true;
                        break;
                    }
                    if (!Collision.SolidCollision(new Vector2((origPoint + shift2).X - 4, (origPoint + shift2).Y - 4), 32, 32))
                    {
                        Projectile.rotation = (origPoint - (origPoint + shift2)).ToRotation();
                        Projectile.Center = origPoint + shift2;
                        seg.Add(Projectile.Center);
                        segRot.Add(Projectile.rotation);
                        set = true;
                        break;
                    }
                }
            }
            if (!set)
            {
                if (lostLight.DistanceSQ(Projectile.Center) > 60 * 60)
                    offset = RedeHelper.PolarVector(22, (lostLight.Center - origPoint).ToRotation() + Main.rand.NextFloat(-.2f, .2f));
                Projectile.rotation = (origPoint - (origPoint + offset)).ToRotation();
                Projectile.Center = origPoint + offset;
                seg.Add(Projectile.Center);
                segRot.Add(Projectile.rotation);
            }
            if (!Main.dedServ)
                SoundEngine.PlaySound(CustomSounds.StalkerHandSnap, Projectile.Center);
            Projectile.localAI[0] = 0;
            return false;
        }
    }
}