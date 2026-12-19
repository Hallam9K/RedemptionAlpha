using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Items.Placeable.Banners;
using Redemption.Items.Usable;
using Redemption.Items.Usable.Potions;
using Redemption.Particles;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace Redemption.NPCs.Soulless
{
    public class SoullessMarionette_Doll : ModNPC
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Soulless Marionette");
            Main.npcFrameCount[NPC.type] = 4;
            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.Inorganic);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffType<BlackenedHeartDebuff>()] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Velocity = 1f };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
            ElementID.NPCShadow[Type] = true;
        }
        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = 2475;
            NPC.damage = 80;
            NPC.defense = 12;
            NPC.knockBackResist = 0f;
            NPC.width = 36;
            NPC.height = 92;
            NPC.value = Item.buyPrice(0, 1, 0, 0);
            NPC.lavaImmune = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.netAlways = true;
            NPC.HitSound = SoundID.NPCHit48;
            NPC.DeathSound = SoundID.NPCDeath50;
            SpawnModBiomes = new int[1] { GetInstance<SoullessBiome>().Type };
            Banner = NPC.type;
            BannerItem = ItemType<SoullessMarionetteBanner>();
            NPC.Redemption().visionRange = 600;
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 6; i++)
                    RedeParticleManager.CreateSpiritParticle(NPC.Center, RedeHelper.Spread(4), 1, RedeParticleManager.soulColors, Main.rand.Next(90, 121));

                for (int i = 0; i < 30; i++)
                {
                    int dustIndex2 = Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<VoidFlame>(), Scale: 2);
                    Main.dust[dustIndex2].velocity *= 2.6f;
                }
            }
        }
        public override bool? CanBeHitByItem(Player player, Item item) => !NPC.AnyNPCs(NPCType<SoullessMarionette_Cross>());
        public override bool? CanBeHitByProjectile(Projectile projectile) => !NPC.AnyNPCs(NPCType<SoullessMarionette_Cross>());
        public override void AI()
        {
            Player player = Main.player[NPC.target];
            if (NPC.target < 0 || NPC.target >= 255 || player.dead || !player.active)
                NPC.TargetClosest(true);
            if (SoullessArea.soullessInts[1] is 6 && player.Hitbox.Intersects(SoullessArea.stalkerZone2))
                NPC.ai[0] = 10;
            if (NPC.ai[0] is 10)
            {
                NPC.alpha += 5;
                if (NPC.alpha >= 255)
                    NPC.active = false;
                return;
            }

            if (RedeBossDowned.downedVV)
            {
                NPC.LookByVelocity();
                NPC.position.Y += (float)Math.Sin(NPC.localAI[0]++ / 60);
                if (NPC.localAI[1] == 0)
                    NPC.localAI[1] = Main.rand.NextBool() ? -2 : 2;
                NPC.velocity.X = NPC.localAI[1];
                return;
            }

            NPC.LookAtEntity(player);
            float speed = 14;
            if (NPC.AnyNPCs(NPCType<SoullessMarionette_Cross>()))
                speed = 2;

            if (NPC.ai[1] == 0)
            {
                RedeHelper.SpawnNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y - 32, NPCType<SoullessMarionette_Cross>(), NPC.whoAmI);
                NPC.ai[1] = 1;
            }
            else if (NPC.ai[1] == 1)
            {
                if (NPC.Sight(player, NPC.GetVisionRange(player), false, true))
                    NPC.ai[1] = 2;
            }
            else
                NPC.Move(player.Center, speed, 40);
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot)
        {
            return !RedeBossDowned.downedVV;
        }
        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter >= 7)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y > 3 * frameHeight)
                    NPC.frame.Y = 0;
            }
        }

        Asset<Texture2D> freeTex;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (RedeBossDowned.downedVV)
            {
                freeTex ??= Request<Texture2D>("Redemption/NPCs/Soulless/SoullessMarionette_Free");
                var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
                Rectangle rect = freeTex.Frame(1, 4, 0, NPC.frame.Y / NPC.frame.Height);
                Vector2 origin = rect.Size() / 2;

                spriteBatch.Draw(freeTex.Value, NPC.Center - screenPos, rect, NPC.ColorTintedAndOpacity(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);

                return false;
            }
            return true;
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.ByCondition(new PrisonKeyCondition(), ItemType<PrisonGateKey>(), 2));
            npcLoot.Add(ItemDropRule.Food(ItemType<Shadeshake>(), 150));
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.UIInfoProvider = new CustomCollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[Type], false, 10);

            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.SoullessMarionette")),
                new DynamicFlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.SoullessMarionette2"))
            });
        }
    }
    public class DynamicFlavorTextBestiaryInfoElement : FlavorTextBestiaryInfoElement, IBestiaryInfoElement
    {
        public DynamicFlavorTextBestiaryInfoElement(string languageKey) : base(languageKey)
        {
        }

        public new UIElement ProvideUIElement(BestiaryUICollectionInfo info)
        {
            if (RedeBossDowned.downedVV)
                return base.ProvideUIElement(info);
            return null;
        }
    }
}