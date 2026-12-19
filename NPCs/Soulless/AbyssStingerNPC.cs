using Microsoft.Xna.Framework.Graphics;
using Redemption.Biomes;
using Redemption.Buffs.Debuffs;
using Redemption.Dusts.Tiles;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.NPCs.Soulless
{
    public class AbyssStingerNPC : ModNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 8;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Velocity = 1 };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);

            BuffNPC.NPCTypeImmunity(Type, BuffNPC.NPCDebuffImmuneType.NoBlood);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffType<BlackenedHeartDebuff>()] = true;
            ElementID.NPCShadow[Type] = true;
            ElementID.NPCThunder[Type] = true;
        }

        public override void SetDefaults()
        {
            NPC.width = 32;
            NPC.height = 28;
            NPC.defense = 50;
            NPC.damage = 90;
            NPC.lifeMax = 990;
            NPC.HitSound = SoundID.NPCHit25;
            NPC.DeathSound = SoundID.NPCDeath28;
            NPC.value = 0;
            NPC.knockBackResist = 0.5f;
            NPC.npcSlots = 0.5f;
            NPC.aiStyle = NPCAIStyleID.Jellyfish;
            AIType = NPCID.BlueJellyfish;
            NPC.noGravity = true;
            SpawnModBiomes = new int[1] { GetInstance<SoullessBiome>().Type };

            NPC.GetGlobalNPC<ElementalNPC>().OverrideMultiplier[ElementID.Psychic] *= 0f;
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Redemption.Bestiary.AbyssStinger"))
            });
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(BuffID.Electrified, 120);
        }

        public override void PostAI()
        {
            Lighting.AddLight(NPC.Center, .6f * NPC.Opacity, .2f * NPC.Opacity, 1f * NPC.Opacity);
            NPC.LookByVelocity();
            float overlapVelocity2 = 0.2f;
            foreach (NPC other in Main.ActiveNPCs)
            {
                if (other.whoAmI != NPC.whoAmI && other.type == NPC.type && Math.Abs(NPC.position.X - other.position.X) + Math.Abs(NPC.position.Y - other.position.Y) < NPC.width)
                {
                    if (NPC.position.X < other.position.X)
                        NPC.velocity.X -= overlapVelocity2;
                    else
                        NPC.velocity.X += overlapVelocity2;
                }
            }
        }
        public override void FindFrame(int frameHeight)
        {
            if (NPC.ai[1] == 1)
            {
                if (NPC.frame.Y < 1 * frameHeight)
                    NPC.frame.Y = 1 * frameHeight;

                if (++NPC.frameCounter >= 5)
                {
                    NPC.frameCounter = 0;
                    NPC.frame.Y += frameHeight;
                    if (NPC.frame.Y > 3 * frameHeight)
                        NPC.frame.Y = 1 * frameHeight;
                }
                return;
            }
            if (NPC.frame.Y < 4 * frameHeight)
                NPC.frame.Y = 4 * frameHeight;

            if (++NPC.frameCounter >= 8)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y > 7 * frameHeight)
                    NPC.frame.Y = 4 * frameHeight;
            }
        }
        public override void ModifyHitByItem(Player player, Item item, ref NPC.HitModifiers modifiers)
        {
            if (!RedeConfigServer.Instance.ElementDisable)
            {
                if (item.HasElement(ElementID.Psychic))
                {
                    modifiers.SetMaxDamage(1);
                    modifiers.DisableCrit();
                    modifiers.HideCombatText();
                    NPC.life++;
                }
            }
        }
        public override void ModifyHitByProjectile(Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            if (!RedeConfigServer.Instance.ElementDisable)
            {
                if (projectile.HasElement(ElementID.Psychic))
                {
                    modifiers.SetMaxDamage(1);
                    modifiers.DisableCrit();
                    modifiers.HideCombatText();
                    NPC.life++;
                }
            }
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 25; i++)
                {
                    Dust.NewDust(NPC.position + NPC.velocity, NPC.width, NPC.height, DustType<ShadowMatterDust>());
                }
            }
        }
        Asset<Texture2D> glow;
        public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            glow ??= Request<Texture2D>(Texture + "_Glow");
            var effects = NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            spriteBatch.Draw(glow.Value, NPC.Center - screenPos, NPC.frame, NPC.ColorTintedAndOpacity(Color.White), NPC.rotation, NPC.frame.Size() / 2, NPC.scale, effects, 0);
        }
    }
}