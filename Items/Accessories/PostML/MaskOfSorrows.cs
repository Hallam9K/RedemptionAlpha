using ParticleLibrary.Core;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.NPCs;
using Redemption.Particles;
using Redemption.Projectiles.Misc;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Items.Accessories.PostML
{
    [AutoloadEquip(EquipType.Face)]
    public class MaskOfSorrows : ModItem
    {
        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(10, 5));
            ItemID.Sets.AnimatesAsSoul[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 26;
            Item.value = Item.sellPrice(0, 8, 50, 0);
            Item.rare = ItemRarityID.Expert;
            Item.expert = true;
            Item.accessory = true;
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.RedemptionPlayerBuff().Visibility *= .8f;
            player.aggro -= 10;
            player.GetModPlayer<MaskOfSorrows_Player>().equipped = true;
        }
    }
    public class MaskOfSorrows_Player : ModPlayer
    {
        public bool equipped;
        public int duration = 0;
        public override void ResetEffects()
        {
            equipped = false;
        }
        public override void PostUpdateMiscEffects()
        {
            if (!equipped)
            {
                duration = 0;
                return;
            }

            if (Player.Redemption().InCombat && duration++ >= 600 && !NPC.AnyNPCs(NPCType<MaskOfSorrows_Scapegoat>()))
            {
                duration = 0;
                bool foundGround = false;
                int attempts = 0;
                Vector2 pos = Vector2.Zero;
                while (!foundGround && attempts < 1000)
                {
                    attempts++;
                    pos = NPCHelper.FindGroundVector(Player.Center, 50);
                    if (pos.DistanceSQ(Player.Center) < 600 * 600)
                        continue;

                    foundGround = true;
                }
                if (pos == Vector2.Zero)
                    return;
                RedeHelper.SpawnNPC(Player.GetSource_Accessory(new Item(ItemType<MaskOfSorrows>())), (int)pos.X, (int)pos.Y, NPCType<MaskOfSorrows_Scapegoat>(), Player.whoAmI);
            }
        }
    }
    public class MaskOfSorrows_Scapegoat : ModRedeNPC
    {
        public override void SetStaticDefaults()
        {
            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 1;
            NPC.damage = 0;
            NPC.defense = 0;
            NPC.knockBackResist = 0f;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.width = 24;
            NPC.height = 50;
            NPC.lavaImmune = true;
            NPC.chaseable = false;
            NPC.friendly = true;
            NPC.ShowNameOnHover = false;
        }
        public override bool CanBeHitByNPC(NPC attacker)
        {
            return !attacker.friendly && NPC.ai[2] > 80;
        }
        public override bool? CanBeHitByProjectile(Projectile projectile)
        {
            return projectile.hostile && NPC.ai[2] > 80 ? null : false;
        }
        public override void AI()
        {
            NPC.ai[2]++;
            for (int i = 0; i < 2; i++)
                RedeParticleManager.CreateSoullessParticle(RedeHelper.RandAreaInEntity(NPC), RedeHelper.Spread(2), 1.5f, 0, Layer.BeforeNPCs);

            Player player = Main.player[(int)NPC.ai[0]];
            if (!player.active || player.dead || !player.GetModPlayer<MaskOfSorrows_Player>().equipped)
                NPC.active = false;

            player.GetModPlayer<MaskOfSorrows_Player>().duration = 0;
            NPC.LookAtEntity(player);
            if (NPC.ai[1]++ == 0)
            {
                for (int i = 0; i < 20; i++)
                    RedeParticleManager.CreateSoullessParticle(RedeHelper.RandAreaInEntity(NPC), RedeHelper.Spread(8), 1.5f, 0, Layer.BeforeProjectiles);

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    int succ = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ProjectileType<Scream>(), 0, 0f, Main.myPlayer, 60f, 1000f);

                    Scream succModProj = (Scream)Main.projectile[succ].ModProjectile;
                    succModProj.effectColor = Color.DarkSlateBlue;
                }
                SoundEngine.PlaySound(SoundID.NPCDeath18 with { Pitch = -1f }, NPC.position);
            }
            if (NPC.ai[1] <= 120)
            {
                foreach (NPC npc in Main.ActiveNPCs)
                {
                    if (npc.friendly || npc.whoAmI == NPC.whoAmI || npc.ModNPC == null || npc.DistanceSQ(NPC.Center) > 1800 * 1800)
                        continue;

                    if (npc.SupportsNPCTargets && !npc.Redemption().ignoreNewTargeting)
                        npc.target = NPC.WhoAmIToTargettingIndex;
                    player.aggro -= 4000;

                    npc.HitEffect(dmg: 1);
                }
            }
            if (NPC.ai[1] >= 300)
                NPC.ai[1] = 0;
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 20; i++)
                    RedeParticleManager.CreateSoullessParticle(RedeHelper.RandAreaInEntity(NPC), RedeHelper.Spread(8), 1.5f, 0, Layer.BeforeProjectiles);
            }
        }
        public override void OnKill()
        {
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (npc.friendly || !npc.CanBeChasedBy() || npc.DistanceSQ(NPC.Center) > 600 * 600)
                    continue;

                npc.AddBuff(BuffID.Confused, 300);
            }
        }
    }
}