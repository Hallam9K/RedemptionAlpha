using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.NPCs.Bosses.Warden;
using Redemption.Projectiles.Misc;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.NPCs.Soulless
{
    public class GustMask : ModNPC
    {
        public override void SetStaticDefaults()
        {
            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.width = 138;
            NPC.height = 182;
            NPC.lifeMax = 1000;
            NPC.immortal = true;
            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.knockBackResist = 0;
            NPC.noTileCollide = true;
            NPC.aiStyle = -1;
            NPC.behindTiles = true;
            NPC.ShowNameOnHover = false;
        }
        private readonly Rectangle activeZone = new((SoullessArea.Offset.X + 1335) * 16, (SoullessArea.Offset.Y + 1260) * 16, 62 * 16, 37 * 16);
        public override bool CheckActive() => false;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot) => false;
        public override void AI()
        {
            Player player = Main.LocalPlayer;
            if (player.DistanceSQ(player.Center) < 3000 * 3000)
            {
                if (!SoullessArea.soullessBools[6] && !NPC.AnyNPCs(NPCType<Button_GustRoom>()))
                {
                    Point Pos = new((SoullessArea.Offset.X + 1345) * 16, (SoullessArea.Offset.Y + 1266) * 16 + 7);
                    NPC.NewNPC(new EntitySource_SpawnNPC(), Pos.X, Pos.Y, NPCType<Button_GustRoom>());
                    Pos = new((SoullessArea.Offset.X + 1350) * 16, (SoullessArea.Offset.Y + 1278) * 16 + 7);
                    NPC.NewNPC(new EntitySource_SpawnNPC(), Pos.X, Pos.Y, NPCType<Button_GustRoom>());
                    Pos = new((SoullessArea.Offset.X + 1345) * 16, (SoullessArea.Offset.Y + 1290) * 16 + 7);
                    NPC.NewNPC(new EntitySource_SpawnNPC(), Pos.X, Pos.Y, NPCType<Button_GustRoom>());
                    Pos = new((SoullessArea.Offset.X + 1365) * 16, (SoullessArea.Offset.Y + 1268) * 16 + 7);
                    NPC.NewNPC(new EntitySource_SpawnNPC(), Pos.X, Pos.Y, NPCType<Button_GustRoom>());
                    Pos = new((SoullessArea.Offset.X + 1365) * 16, (SoullessArea.Offset.Y + 1288) * 16 + 7);
                    NPC.NewNPC(new EntitySource_SpawnNPC(), Pos.X, Pos.Y, NPCType<Button_GustRoom>());
                    Pos = new((SoullessArea.Offset.X + 1385) * 16, (SoullessArea.Offset.Y + 1266) * 16 + 7);
                    NPC.NewNPC(new EntitySource_SpawnNPC(), Pos.X, Pos.Y, NPCType<Button_GustRoom>());
                    Pos = new((SoullessArea.Offset.X + 1380) * 16, (SoullessArea.Offset.Y + 1278) * 16 + 7);
                    NPC.NewNPC(new EntitySource_SpawnNPC(), Pos.X, Pos.Y, NPCType<Button_GustRoom>());
                    Pos = new((SoullessArea.Offset.X + 1385) * 16, (SoullessArea.Offset.Y + 1290) * 16 + 7);
                    NPC.NewNPC(new EntitySource_SpawnNPC(), Pos.X, Pos.Y, NPCType<Button_GustRoom>());
                }
            }
            switch (NPC.ai[0])
            {
                case 0:
                    if (!SoullessArea.soullessBools[6] && player.Hitbox.Intersects(activeZone) && !player.dead && player.active)
                    {
                        NPC.ai[0] = 1;
                        NPC.netUpdate = true;
                    }
                    break;
                case 1:
                    if (SoullessArea.soullessBools[6] || !player.Hitbox.Intersects(activeZone) || player.dead || !player.active)
                    {
                        for (int p = 0; p < Main.maxNPCs; p++)
                        {
                            NPC npc = Main.npc[p];
                            if (!npc.active || npc.type != NPCType<Button_GustRoom>())
                                continue;

                            if (npc.ModNPC is Button_GustRoom button)
                            {
                                button.buttonPressed = false;
                                npc.netUpdate = true;
                            }
                        }
                        NPC.ai[0] = 0;
                        NPC.ai[1] = 0;
                        NPC.netUpdate = true;
                        break;
                    }
                    if (NPC.ai[1]++ == 0)
                    {
                        SoundEngine.PlaySound(SoundID.DD2_WitherBeastAuraPulse);
                        for (int p = 0; p < Main.maxPlayers; p++)
                        {
                            if (!Main.player[p].active || Main.player[p].dead)
                                continue;
                            if (Main.netMode != NetmodeID.MultiplayerClient)
                                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ProjectileType<ShadeGust_Tele>(), 0, 0, Main.myPlayer, NPC.whoAmI, Main.player[p].whoAmI);
                        }
                    }
                    if (NPC.ai[1] == 160 && !Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.WindLong with { Volume = 2 });
                    if (NPC.ai[1] > 160)
                    {
                        Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity = MathHelper.Max(Main.LocalPlayer.RedemptionScreen().ScreenShakeIntensity, 6);
                        if (NPC.ai[1] % 30 == 0)
                        {
                            if (Main.netMode != NetmodeID.MultiplayerClient)
                            {
                                int succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + new Vector2(0, 65), Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 30f, 2000f);

                                Scream succModProj = (Scream)Main.projectile[succ].ModProjectile;
                                succModProj.effectColor = Color.GhostWhite;
                            }
                            if (!Main.dedServ)
                                SoundEngine.PlaySound(CustomSounds.PortalWub with { Pitch = -.4f });
                            for (int p = 0; p < Main.maxPlayers; p++)
                            {
                                Player player2 = Main.player[p];
                                if (!player2.active || player2.dead || !Collision.CanHitLine(NPC.Center - new Vector2(10, -55), 20, 20, player2.Center - new Vector2(10, 80), 20, 20))
                                    continue;
                                if (Main.netMode != NetmodeID.MultiplayerClient)
                                    Projectile.NewProjectile(NPC.GetSource_FromAI(), player2.Center, Vector2.Zero, ProjectileType<Warden_CandleHitbox>(), 0, 0, player2.whoAmI);
                            }
                        }
                    }
                    if (NPC.ai[1] > 300)
                    {
                        NPC.ai[1] = 0;
                        NPC.netUpdate = true;
                    }
                    break;
            }
        }
    }
}