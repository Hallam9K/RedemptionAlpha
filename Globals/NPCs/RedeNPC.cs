using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs.Cooldowns;
using Redemption.Globals.Players;
using Redemption.Globals.UI;
using Redemption.Globals.World;
using Redemption.Items;
using Redemption.Items.Accessories.HM;
using Redemption.Items.Accessories.PreHM;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Armor.Vanity.Dev;
using Redemption.Items.Armor.Vanity.Joe;
using Redemption.Items.Critters;
using Redemption.Items.Donator.BLT;
using Redemption.Items.Donator.Lordfunnyman;
using Redemption.Items.Donator.Megaswave;
using Redemption.Items.Donator.Spoopy;
using Redemption.Items.Materials.HM;
using Redemption.Items.Placeable.Furniture.Misc;
using Redemption.Items.Placeable.Furniture.Paintings;
using Redemption.Items.Placeable.Furniture.Shade;
using Redemption.Items.Placeable.Plants;
using Redemption.Items.Usable;
using Redemption.Items.Usable.Potions;
using Redemption.Items.Usable.Summons;
using Redemption.Items.Weapons.HM.Magic;
using Redemption.Items.Weapons.HM.Melee;
using Redemption.Items.Weapons.HM.Ritualist;
using Redemption.Items.Weapons.HM.Summon;
using Redemption.Items.Weapons.PostML.Ritualist;
using Redemption.Items.Weapons.PreHM.Magic;
using Redemption.Items.Weapons.PreHM.Melee;
using Redemption.Items.Weapons.PreHM.Ranged;
using Redemption.Items.Weapons.PreHM.Ritualist;
using Redemption.Items.Weapons.PreHM.Summon;
using Redemption.NPCs.Bastion.Sewers;
using Redemption.NPCs.Friendly;
using Redemption.NPCs.Friendly.TownNPCs;
using Redemption.NPCs.HM;
using Redemption.NPCs.Kingdom;
using Redemption.NPCs.Lab;
using Redemption.NPCs.Lab.Blisterface;
using Redemption.NPCs.PreHM;
using Redemption.NPCs.Soulless;
using Redemption.NPCs.Wasteland;
using Redemption.Tiles.Tiles;
using Redemption.UI.ChatUI;
using Redemption.UI.Dialect;
using Redemption.WorldGeneration;
using Redemption.WorldGeneration.Misc;
using Redemption.WorldGeneration.Soulless;
using Redemption.WorldGeneration.Space;
using SubworldLibrary;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Redemption.Globals.NPCs
{
    public class RedeNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;
        public bool decapitated;
        public bool invisible;
        public bool fallDownPlatform;
        public bool friendlyFixedProjDamage;
        public bool spiritSummon;
        public bool infernalSpiritSummon;
        public bool spiritSummonBoss;
        public int spiritSummonHitCD;
        public bool ignoreNewTargeting;
        public bool canTargetDontTakeDamage;
        public bool resetDamageDefense;
        public float EvEDamageScale = 1;
        public int[] immuneToNPC = new int[256];

        public int visionRange;
        public float moveSpeed = 1f;
        public float statVision = 1;
        public bool HideAllButtons;

        public bool isTalking;
        public bool BlockFastForwardDialogue;
        public bool mercy;
        public override void ModifyTypeName(NPC npc, ref string typeName)
        {
            base.ModifyTypeName(npc, ref typeName);
            if (!BlockFastForwardDialogue && isTalking)
                typeName += "\n" + Mod.GetLocalization("UI.Continue").Value;
        }
        public override bool PreHoverInteract(NPC npc, bool mouseIntersects)
        {
            if (UISystem.IsActive<ChatUI>() && ChatUI.Dialogue.Count > 0)
            {
                for (int i = 0; i < ChatUI.Dialogue.Count; i++)
                {
                    Dialogue dialogue = ChatUI.Dialogue[i].Get();
                    if (dialogue.entity != null && dialogue.entity is NPC)
                        Main.npc[dialogue.entity.whoAmI].Redemption().isTalking = true;
                }
            }

            if (!BlockFastForwardDialogue && isTalking)
            {
                Main.HoveringOverAnNPC = true;
                Player player = Main.LocalPlayer;
                if (!player.dead)
                {
                    PlayerInput.SetZoom_MouseInWorld();
                    player.noThrow = 2;
                    if (Main.mouseRight && Main.npcChatRelease)
                    {
                        Main.npcChatRelease = false;
                        if (PlayerInput.UsingGamepad)
                        {
                            player.releaseInventory = false;
                        }

                        SoundEngine.PlaySound(SoundID.MenuTick);
                        for (int i = 0; i < ChatUI.Dialogue.Count; i++)
                        {
                            Dialogue dialogue = ChatUI.Dialogue[i].Get();
                            if (dialogue.displayingText.Length == 0)
                                break;

                            dialogue.clicked = true;
                        }
                    }
                }
            }
            return base.PreHoverInteract(npc, mouseIntersects);
        }

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            base.SendExtraAI(npc, bitWriter, binaryWriter);
            byte packedByte = 0;
            packedByte = (byte)TileDataPacking.SetBit(decapitated, packedByte, 0);
            packedByte = (byte)TileDataPacking.SetBit(invisible, packedByte, 1);
            packedByte = (byte)TileDataPacking.SetBit(fallDownPlatform, packedByte, 2);
            packedByte = (byte)TileDataPacking.SetBit(friendlyFixedProjDamage, packedByte, 3);
            packedByte = (byte)TileDataPacking.SetBit(spiritSummon, packedByte, 4);
            packedByte = (byte)TileDataPacking.SetBit(infernalSpiritSummon, packedByte, 5);
            packedByte = (byte)TileDataPacking.SetBit(spiritSummonBoss, packedByte, 6);

            binaryWriter.Write(packedByte);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            base.ReceiveExtraAI(npc, bitReader, binaryReader);

            var packedByte = binaryReader.ReadByte();
            decapitated = TileDataPacking.GetBit(packedByte, 0);
            invisible = TileDataPacking.GetBit(packedByte, 1);
            fallDownPlatform = TileDataPacking.GetBit(packedByte, 2);
            friendlyFixedProjDamage = TileDataPacking.GetBit(packedByte, 3);
            spiritSummon = TileDataPacking.GetBit(packedByte, 4);
            infernalSpiritSummon = TileDataPacking.GetBit(packedByte, 5);
            spiritSummonBoss = TileDataPacking.GetBit(packedByte, 6);
        }

        public override void ModifyShop(NPCShop shop)
        {
            switch (shop.NpcType)
            {
                case NPCID.Demolitionist:
                    shop.Add<EggBomb>(Condition.PlayerCarriesItem(ItemType<GreneggLauncher>()));
                    break;
                case NPCID.SkeletonMerchant:
                    shop.Add<CalciteWand>(Condition.MoonPhasesOdd);
                    shop.Add<SpookyPopper>(Condition.MoonPhasesEven);
                    break;
                case NPCID.Clothier:
                    shop.Add<ThornPlush>(RedeConditions.DownedThorn);
                    shop.Add<EaglecrestGolemPlush>(RedeConditions.DownedEaglecrestGolem);
                    shop.Add<JoesHat>(RedeConditions.MetJoe);
                    shop.Add<JoesShirt>(RedeConditions.MetJoe);
                    shop.Add<JoesBoots>(RedeConditions.MetJoe);
                    shop.Add<JoesBanjo>(RedeConditions.MetJoe);
                    break;
                case NPCID.Wizard:
                    shop.Add<Taikasauva>();
                    break;
                case NPCID.Princess:
                    shop.Add<HamPatPainting>();
                    shop.Add<TiedBoiPainting>();
                    shop.Add<HallamHoodie>(Condition.InExpertMode, RedeConditions.BroughtCat);
                    shop.Add<HallamLeggings>(Condition.InExpertMode, RedeConditions.BroughtCat);
                    break;
                case NPCID.Mechanic:
                    shop.Add<SpringtrapHead>();
                    shop.Add<SpringtrapBody>();
                    shop.Add<SpringtrapLegs>();
                    break;
                case NPCID.BestiaryGirl:
                    shop.Add<HairyCloak>();
                    break;
                case NPCID.WitchDoctor:
                    shop.InsertAfter(ItemID.OasisFountain, ItemType<WastelandFountain>());
                    shop.InsertAfter(ItemID.OasisFountain, ItemType<SoullessCavernsFountain>());
                    shop.Add<ErleasFlower>();
                    shop.Add<JungleTotem>();
                    break;
                case NPCID.Dryad:
                    shop.InsertAfter(ItemID.FlowerPacketTallGrass, ItemType<TallAncientGrassSeeds>());
                    shop.InsertAfter(ItemID.FlowerPacketTallGrass, ItemType<AncientFlowerSeeds>());
                    shop.InsertAfter(ItemID.FlowerPacketTallGrass, ItemType<PoppySeeds>(), RedeConditions.NukeDropped);
                    break;
            }
        }
        public override void SetupTravelShop(int[] shop, ref int nextSlot)
        {
            if (Main.rand.NextBool(4))
                shop[nextSlot++] = ItemType<SewingMachine>();
            if (Main.rand.NextBool(10))
                shop[nextSlot++] = ItemType<GiantGoldenChandelier>();
            if (Main.LocalPlayer.HasItemInAnyInventory(ItemType<JohnSnailItem>()))
                shop[nextSlot++] = ItemType<DAVEPainting>();
            if (Main.LocalPlayer.HasItemInAnyInventory(ItemType<WeirdBloom>()) || Main.LocalPlayer.miscEquips[0].type == ItemType<WeirdBloom>())
                shop[nextSlot++] = ItemType<WeirdBloomPainting>();
        }
        private static bool TalkedDryad;
        public override void GetChat(NPC npc, ref string chat)
        {
            if (npc.type == NPCID.Dryad && !TalkedDryad && RedeBossDowned.downedKeeper && RedeWorld.GetAlignment() >= 0)
            {
                RedeQuest.adviceUnlocked[(int)RedeQuest.Advice.ForestNymph] = true;
                if (RedeQuest.forestNymphVar > 0)
                    RedeQuest.adviceSeen[(int)RedeQuest.Advice.ForestNymph] = true;
                RedeQuest.SyncData();

                TalkedDryad = true;
            }
            RedeGlobalButton.talkActive = false;
            RedeGlobalButton.talkID = 0;
        }
        public override void ResetEffects(NPC npc)
        {
            isTalking = false;
            ignoreNewTargeting = false;
            invisible = false;
            statVision = 1;
            moveSpeed = 1f;
            parryHitbox = Rectangle.Empty;

            if (resetDamageDefense || spiritSummon)
            {
                npc.damage = npc.defDamage;
                npc.defense = npc.defDefense;
            }
        }
        public Rectangle parryHitbox;
        public void CreateParryWindow(Rectangle hitbox, ref bool active)
        {
            if (active)
            {
                parryHitbox = hitbox;
                return;
            }
            parryHitbox = Rectangle.Empty;
        }
        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            if (spiritSummon)
            {
                if (!spiritSummonBoss)
                    modifiers.FinalDamage *= .75f;
                if (Main.expertMode)
                    modifiers.FinalDamage /= Main.masterMode ? 3 : 2;

                int CD = spiritSummonBoss ? 20 : 40;
                spiritSummonHitCD = CD;
            }
        }
        public override void PostAI(Terraria.NPC npc)
        {
            if (spiritSummon && spiritSummonHitCD > 0)
                spiritSummonHitCD--;

            for (int j = 0; j < 256; j++)
            {
                if (immuneToNPC[j] > 0)
                    immuneToNPC[j]--;
            }
        }
        public override bool CanBeHitByNPC(NPC npc, NPC attacker)
        {
            if (spiritSummon)
                return spiritSummonHitCD <= 0;
            return base.CanBeHitByNPC(npc, attacker);
        }
        public override bool? CanBeHitByProjectile(NPC npc, Projectile projectile)
        {
            if (spiritSummon)
                return spiritSummonHitCD <= 0 ? null : false;
            return base.CanBeHitByProjectile(npc, projectile);
        }
        public override bool PreKill(NPC npc)
        {
            int FallenID = NPC.FindFirstNPC(NPCType<Fallen>());
            if (npc.type is NPCID.EaterofWorldsHead or NPCID.BrainofCthulhu && !NPC.downedBoss2)
            {
                RedeQuest.adviceUnlocked[(int)RedeQuest.Advice.EaglecrestGolem] = true;
                if (RedeBossDowned.downedEaglecrestGolem)
                    RedeQuest.adviceSeen[(int)RedeQuest.Advice.EaglecrestGolem] = true;
                RedeQuest.SyncData();
            }
            else if (npc.type is NPCID.WallofFlesh && !Main.hardMode)
            {
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Buck1, true);
                RedeQuest.adviceUnlocked[(int)RedeQuest.Advice.Androids] = true;
                RedeQuest.adviceUnlocked[(int)RedeQuest.Advice.DemonFort] = true;
                if (RedeBossDowned.downedSlayer)
                    RedeQuest.adviceSeen[(int)RedeQuest.Advice.Androids] = true;
                if (RedeQuest.demonSpiritVar > 0)
                    RedeQuest.adviceSeen[(int)RedeQuest.Advice.DemonFort] = true;
                RedeQuest.SyncData();
            }
            else if (npc.type is NPCID.Plantera && !NPC.downedPlantBoss)
            {
                // Might not do anything in mp
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Buck1, true);
            }
            else if (npc.type is NPCID.MoonLordCore && !NPC.downedMoonlord)
            {
                DialoguePlayer.SetTalkStateLocal(DialoguePlayer.TalkType.Buck1, true);
                RedeQuest.adviceUnlocked[(int)RedeQuest.Advice.UkkoEye] = true;
                if (FallenID >= 0 && !RedeBossDowned.downedADD)
                    Main.npc[FallenID].GetGlobalNPC<ExclaimMarkNPCMisc>().exclaimationMark[4] = true;
                if (RedeBossDowned.downedADD)
                    RedeQuest.adviceSeen[(int)RedeQuest.Advice.UkkoEye] = true;
                RedeQuest.SyncData();
            }
            return base.PreKill(npc);
        }
        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot)
        {
            if (target.RedemptionPlayerBuff().skeletonFriendly)
            {
                if (NPCLists.SkeletonHumanoid.Contains(npc.type))
                    return false;
            }
            if (npc.type is NPCID.Bee or NPCID.BeeSmall)
                return !target.RedemptionPlayerBuff().erleasFlower;

            return true;
        }

        public override void ModifyHitByItem(NPC npc, Player player, Item item, ref NPC.HitModifiers modifiers)
        {
            // Decapitation
            bool humanoid = NPCLists.SkeletonHumanoid.Contains(npc.type) || NPCLists.Humanoid.Contains(npc.type);
            if (npc.life < npc.lifeMax && npc.life < item.damage * 100 && item.CountsAsClass(DamageClass.Melee) && !item.noUseGraphic && item.damage > 0 && item.useStyle == ItemUseStyleID.Swing && humanoid)
            {
                if (Main.rand.NextBool(200) && !ItemLists.BluntSwing.Contains(item.type) && item.pick == 0 && item.hammer == 0)
                    ProjHelper.DecapitationEffect(npc, ref modifiers);
                else if (Main.rand.NextBool(80) && (item.axe > 0 || item.Redemption().TechnicallyAxe))
                    ProjHelper.DecapitationEffect(npc, ref modifiers);
            }
        }
        public override void ModifyHitByProjectile(Terraria.NPC npc, Projectile projectile, ref Terraria.NPC.HitModifiers modifiers)
        {
            if ((spiritSummon || friendlyFixedProjDamage) && projectile.hostile && !projectile.Redemption().friendlyHostile)
            {
                modifiers.SourceDamage *= NPCHelper.HostileProjDamageMultiplier();
            }
        }
        public override void OnHitNPC(Terraria.NPC npc, Terraria.NPC target, Terraria.NPC.HitInfo hit)
        {
            if (target.SupportsNPCTargets && !target.Redemption().ignoreNewTargeting)
                target.target = npc.WhoAmIToTargettingIndex;
        }
        public override void OnHitByItem(Terraria.NPC npc, Terraria.Player player, Item item, Terraria.NPC.HitInfo hit, int damageDone)
        {
            if (npc.SupportsNPCTargets && !npc.Redemption().ignoreNewTargeting)
                npc.target = player.whoAmI;
        }
        public override void OnHitByProjectile(Terraria.NPC npc, Projectile projectile, Terraria.NPC.HitInfo hit, int damageDone)
        {
            if (!npc.Redemption().ignoreNewTargeting && ProjHelper.projOwners.TryGetValue(projectile.whoAmI, out (Entity entity, IEntitySource source) value))
            {
                bool g = false;
                if (value.entity is NPC valueNPC && valueNPC.whoAmI == npc.whoAmI)
                    g = true;

                if (!g)
                {
                    if (value.entity is Player attackerplayer)
                        npc.target = attackerplayer.whoAmI;
                    else if (value.entity is NPC attackerNPC && npc.SupportsNPCTargets)
                        npc.target = attackerNPC.WhoAmIToTargettingIndex;
                }
            }
        }
        public override void OnKill(NPC npc)
        {
            if (spiritSummon)
            {
                bool apply = true;
                for (int n = 0; n < Main.maxNPCs; n++)
                {
                    NPC other = Main.npc[n];
                    if (!other.active || other.life <= 0 || !other.Redemption().spiritSummon)
                        continue;

                    apply = false;
                }
                if (apply && npc.ai[3] >= 0)
                {
                    int cooldown = Main.player[(int)npc.ai[3]].Redemption().cruxSpiritCD;
                    Main.player[(int)npc.ai[3]].AddBuff(BuffType<CruxCardCooldown>(), cooldown);
                    Main.player[(int)npc.ai[3]].Redemption().cruxSpiritCD = 0;
                }
            }

            if (npc.type is NPCID.LunarTowerVortex or NPCID.LunarTowerStardust or NPCID.LunarTowerNebula or NPCID.LunarTowerSolar)
            {
                for (int i = 0; i < (Main.expertMode ? Main.rand.Next(4, 6) : 3); i++)
                    Item.NewItem(npc.GetSource_Loot(), RedeHelper.RandAreaInEntity(npc), ItemType<BlackholeFragment>(), Main.rand.Next(2, 9));
            }
            if (NPCID.Sets.Skeletons[npc.type] && Main.rand.NextBool(3) && !npc.SpawnedFromStatue)
                RedeHelper.SpawnNPC(npc.GetSource_FromAI(), (int)npc.Center.X, (int)npc.Center.Y, NPCType<LostSoulNPC>(), Main.rand.NextFloat(0, 0.4f));
        }
        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            if (NPCLists.SkeletonHumanoid.Contains(npc.type) || NPCLists.Humanoid.Contains(npc.type))
            {
                DecapitationCondition decapitationDropCondition = new();
                IItemDropRule conditionalRule = new LeadingConditionRule(decapitationDropCondition);
                int itemType = ItemID.None;
                if (NPCLists.SkeletonHumanoid.Contains(npc.type))
                    itemType = ItemID.Skull;
                if (npc.type == NPCType<CorpseWalkerPriest>())
                    itemType = ItemType<CorpseWalkerSkullVanity>();
                else if (npc.type == NPCType<EpidotrianSkeleton>() || npc.type == NPCType<SkeletonAssassin>() ||
                    npc.type == NPCType<SkeletonDuelist>() || npc.type == NPCType<SkeletonFlagbearer>() ||
                    npc.type == NPCType<SkeletonNoble>() || npc.type == NPCType<SkeletonWanderer>() ||
                    npc.type == NPCType<SkeletonWarden>() || npc.type == NPCType<RaveyardSkeleton>() || npc.type == NPCType<MoonflareSkeleton>())
                    itemType = ItemType<EpidotrianSkull>();
                else if (npc.type == NPCType<BloodSkeleton>() || npc.type == NPCType<BloodskullGhost>())
                    itemType = ItemType<BloodSkull>();
                else if (npc.type is NPCID.RockGolem)
                    itemType = ItemID.RockGolemHead;
                else if (npc.type is NPCID.Medusa)
                    itemType = ItemID.MedusaHead;
                else if (npc.type is NPCID.DesertLamiaLight or NPCID.DesertLamiaDark)
                    itemType = ItemID.LamiaHat;
                else if (npc.type is NPCID.Mummy or NPCID.BloodMummy or NPCID.DarkMummy or NPCID.LightMummy)
                    itemType = ItemID.MummyMask;

                if (itemType is not ItemID.None)
                {
                    IItemDropRule rule = ItemDropRule.Common(itemType);
                    conditionalRule.OnSuccess(rule);
                    npcLoot.Add(conditionalRule);
                }
            }
            if (npc.type is NPCID.BoneSerpentHead)
                npcLoot.Add(ItemDropRule.Common(ItemType<SmolderedScale>(), 20));
            if (npc.type is NPCID.Ghost or NPCID.Wraith)
                npcLoot.Add(ItemDropRule.Food(ItemType<Soulshake>(), 150));
            if (npc.type is NPCID.AngryBones or NPCID.AngryBonesBig or NPCID.AngryBonesBigHelmet or NPCID.AngryBonesBigMuscle or NPCID.CursedSkull or NPCID.DarkCaster)
                npcLoot.Add(ItemDropRule.Common(ItemType<Incisor>(), 100));
            if (npc.type is NPCID.GraniteFlyer or NPCID.GraniteGolem)
            {
                npcLoot.Add(ItemDropRule.Common(ItemType<GaucheStaff>(), 30));
                npcLoot.Add(ItemDropRule.Common(ItemType<LegoBrick>(), 200));
            }
            if (npc.type is NPCID.Dandelion)
                npcLoot.Add(ItemDropRule.Common(ItemType<GiantDandelion>(), 5));
            if (npc.type is NPCID.Golem)
            {
                npcLoot.Add(ItemDropRule.ByCondition(new Conditions.NotExpert(), ItemType<GolemStaff>(), 7));
                npcLoot.Add(ItemDropRule.ByCondition(new Conditions.NotExpert(), ItemType<LihzahrdSpade>(), 7));
            }
            if (npc.type is NPCID.IceGolem or NPCID.RockGolem)
                npcLoot.Add(ItemDropRule.Common(ItemType<LegoBrick>(), 50));
            if (npc.type is NPCID.Pumpking or NPCID.HoppinJack or NPCID.HeadlessHorseman)
                npcLoot.Add(ItemDropRule.Common(ItemType<DuskyBall>(), 50));
            if (NPCLists.Dark.Contains(npc.type) && !npc.boss)
                npcLoot.Add(ItemDropRule.Common(ItemType<EldritchRoot>(), 400));
            if (npc.type is NPCID.DemonEye or NPCID.DemonEye2 or NPCID.DemonEyeOwl or NPCID.DemonEyeSpaceship or NPCID.CataractEye or NPCID.CataractEye2 or NPCID.DialatedEye or NPCID.DialatedEye2 or NPCID.GreenEye or NPCID.GreenEye2 or NPCID.PurpleEye or NPCID.PurpleEye2 or NPCID.SleepyEye or NPCID.SleepyEye2)
                npcLoot.Add(ItemDropRule.Common(ItemType<SpiritMonocle>(), 50));
            if (npc.type is NPCID.WallofFlesh)
            {
                npcLoot.Add(ItemDropRule.ByCondition(new Conditions.NotExpert(), ItemType<RitualistEmblem>(), 4));
                npcLoot.Add(ItemDropRule.ByCondition(new Conditions.NotExpert(), ItemType<SageSlasher>(), 4));
            }
            if (npc.type is NPCID.PirateCaptain)
                npcLoot.Add(ItemDropRule.Common(ItemType<PirateHook>(), 10));
            if (npc.type is NPCID.IceQueen)
                npcLoot.Add(ItemDropRule.ByCondition(new Conditions.FrostMoonDropGatingChance(), ItemType<AntlerAthame>(), 3));
            if (npc.type is NPCID.Pumpking)
                npcLoot.Add(ItemDropRule.ByCondition(new Conditions.PumpkinMoonDropGatingChance(), ItemType<TrickOTreater>(), 6));
            if (npc.type is NPCID.MourningWood)
                npcLoot.Add(ItemDropRule.ByCondition(new Conditions.PumpkinMoonDropGatingChance(), ItemType<CursedStake>(), 5));
            if (npc.type is NPCID.MartianWalker)
                npcLoot.Add(ItemDropRule.Common(ItemType<OverclockOperandi>(), 20));
            if (npc.type is NPCID.EyeofCthulhu)
            {
                npcLoot.Add(ItemDropRule.ByCondition(new Conditions.NotExpert(), ItemType<EvilEye>(), 2));
                npcLoot.Add(ItemDropRule.ByCondition(new Conditions.NotExpert(), ItemType<BeastFang>(), 4));
            }
            if (npc.type is NPCID.MoonLordCore)
            {
                npcLoot.Add(ItemDropRule.ByCondition(new Conditions.NotExpert(), ItemType<PandorasPot>(), 4));
            }
            if (npc.type is NPCID.HallowBoss)
                npcLoot.Add(ItemDropRule.ByCondition(new Conditions.NotExpert(), ItemType<GlassPrism>(), 4));
            if (npc.type is NPCID.DukeFishron)
                npcLoot.Add(ItemDropRule.ByCondition(new Conditions.NotExpert(), ItemType<Snaggletooth>(), 4));
            if (npc.type is NPCID.ZombieMerman)
                npcLoot.Add(ItemDropRule.Common(ItemType<SanguineShell>(), 4));
            if (npc.type is NPCID.EyeballFlyingFish)
                npcLoot.Add(ItemDropRule.Common(ItemType<BloodBag>(), 4));
            if (npc.type is NPCID.SkeletronHead)
                npcLoot.Add(ItemDropRule.ByCondition(new Conditions.NotExpert(), ItemType<Kapala>()));
            if (npc.type is NPCID.GoblinSummoner)
                npcLoot.Add(ItemDropRule.NormalvsExpert(ItemType<ShadowflameTalisman>(), 7, 3));
            if (npc.type is NPCID.WallCreeper or NPCID.WallCreeperWall or NPCID.BlackRecluse or NPCID.BlackRecluseWall)
                npcLoot.Add(ItemDropRule.Common(ItemType<SpiderSerum>(), 40));
            if (npc.type is NPCID.Deerclops)
                npcLoot.Add(ItemDropRule.ByCondition(new Conditions.NotExpert(), ItemType<GlassCutter>(), 2));
            if (npc.type is NPCID.KingSlime)
                npcLoot.Add(ItemDropRule.ByCondition(new Conditions.NotExpert(), ItemType<Tanto>(), 2));
            if (npc.type is NPCID.ThePossessed)
                npcLoot.Add(ItemDropRule.Common(ItemType<OuijaBoard>(), 30));
        }
        public override void ModifyGlobalLoot(GlobalLoot globalLoot)
        {
            globalLoot.Add(ItemDropRule.ByCondition(new YoyosTidalWake(), ItemType<TidalWake>(), 200));
            globalLoot.Add(ItemDropRule.ByCondition(new CavernKeyCondition(), ItemType<CavernBiomeKey>(), 2500));

            IItemDropRule conditionalRule = new LeadingConditionRule(new Conditions.SoulOfLight());
            IItemDropRule conditionalRule2 = new LeadingConditionRule(new Conditions.SoulOfNight());
            conditionalRule.OnSuccess(ItemDropRule.ByCondition(new SoulCandleCondition(), ItemID.SoulofLight, 4));
            conditionalRule2.OnSuccess(ItemDropRule.ByCondition(new SoulCandleCondition(), ItemID.SoulofNight, 4));
            globalLoot.Add(conditionalRule);
            globalLoot.Add(conditionalRule2);
        }
        public override void EditSpawnRate(Terraria.Player player, ref int spawnRate, ref int maxSpawns)
        {
            if (maxSpawns <= 0)
                return;

            if (FowlMorningWorld.FowlMorningActive)
            {
                maxSpawns = 8;
                spawnRate = 40;
            }
            if (RedeWorld.blobbleSwarm)
            {
                spawnRate = 10;
                maxSpawns = 20;
                return;
            }
            if (RedeWorld.SkeletonInvasion && player.ZoneOverworldHeight && !player.ZoneTowerNebula && !player.ZoneTowerSolar && !player.ZoneTowerStardust && !player.ZoneTowerVortex)
            {
                spawnRate = 19;
                maxSpawns = 12;
            }
            if (player.InModBiome<LabBiome>())
            {
                spawnRate /= 20;
                maxSpawns = (int)(maxSpawns * 1.5f);
            }
            if (SubworldSystem.IsActive<SoullessSub>())
            {
                if (player.InModBiome<RuinedKingdomBiome>())
                {
                    if (KingdomArea.PlayerInMines(player))
                    {
                        if (player.Hitbox.Intersects(KingdomArea.minesForgeArea))
                        {
                            spawnRate = 400;
                            maxSpawns = 4;
                        }
                        else
                        {
                            spawnRate = 90;
                            maxSpawns = 12;
                        }
                    }
                    else if (!SubworldSystem.IsActive<SoullessSub_AutomatonQuest>())
                    {
                        spawnRate = (int)(spawnRate * 0.7f);
                        maxSpawns /= 2;
                    }
                }
                else if (player.RedemptionSubworld().inShadowForest)
                {
                    spawnRate = (int)(spawnRate * 4f);
                    maxSpawns /= 3;
                }
            }
            if (player.InModBiome<WastelandPurityBiome>())
            {
                spawnRate /= 15;
                maxSpawns = (int)(maxSpawns * 1.3f);
            }
            if (player.InModBiome<TemplarCampBiome>())
            {
                spawnRate *= 3;
            }
            if (SubworldSystem.IsActive<SpaceSub>() && player.InModBiome<SpaceBiome>())
            {
                spawnRate = 180;
                maxSpawns = 6;
            }
            if (SubworldSystem.IsActive<InnerSewerSubworld>() && player.InModBiome<InnerSewerBiome>())
            {
                spawnRate = 3600;
                maxSpawns = 2;
            }
            if (player.RedemptionPlayerBuff().skirmish)
            {
                spawnRate = (int)(spawnRate * .25f);
                maxSpawns = (int)(maxSpawns * 3f);
            }
        }
        public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo)
        {
            if ((spawnInfo.Player.RedemptionScreen().cutscene && !RedeConfigClient.Instance.CameraLockDisable) || SubworldSystem.IsActive<CSub>())
            {
                pool.Clear();
                return;
            }
            if (spawnInfo.Player.Redemption().noEnemySpawns)
            {
                pool.Clear();
                return;
            }
            if (spawnInfo.Player.talkNPC >= 0 && NPCLists.DisablesSpawnsWhenChatting.Contains(Main.npc[spawnInfo.Player.talkNPC].type))
            {
                pool.Clear();
                return;
            }
            if (spawnInfo.Player.ZoneUnderworldHeight && RedeQuest.BastionDefendEvent)
            {
                pool.Clear();
                return;
            }

            foreach (NPC safe in Main.ActiveNPCs)
            {
                if (!safe.active || !NPCLists.DisablesSpawnsWhenNear.Contains(safe.type))
                    continue;
                Vector2 spawnPos = BaseUtility.TileToPos(new Vector2(spawnInfo.SpawnTileX, spawnInfo.SpawnTileY));
                if (safe.DistanceSQ(spawnPos) < 1600 * 1600)
                {
                    pool.Clear();
                    return;
                }
            }

            if (RedeWorld.blobbleSwarm)
            {
                pool.Clear();
                pool.Add(NPCType<Blobble>(), 10);
                return;
            }
            if (spawnInfo.Player.ZoneRockLayerHeight && NPC.downedMoonlord)
            {
                pool.Add(NPCType<SoullessWanderer>(), .03f);
                pool.Add(NPCType<SoullessDuelist>(), .02f);
                pool.Add(NPCType<SoullessAssassin>(), .03f);
            }
            if (RedeWorld.SkeletonInvasion && spawnInfo.Player.ZoneOverworldHeight && !spawnInfo.Player.ZoneTowerNebula && !spawnInfo.Player.ZoneTowerSolar && !spawnInfo.Player.ZoneTowerStardust && !spawnInfo.Player.ZoneTowerVortex)
            {
                pool.Clear();
                pool.Add(NPCType<RaveyardSkeletonSpawner>(), 2);
                pool.Add(NPCType<EpidotrianSkeleton>(), 5);
                pool.Add(NPCType<CavernSkeletonSpawner>(), 5);
                pool.Add(NPCType<SurfaceSkeletonSpawner>(), 2);
                pool.Add(NPCType<CorpseWalkerPriest>(), 0.5f);
                pool.Add(NPCType<MoonflareSkeleton>(), 0.5f);
                pool.Add(NPCType<JollyMadman>(), 0.025f);
            }
            if (FowlMorningWorld.FowlMorningActive && spawnInfo.Player.ZoneOverworldHeight && !spawnInfo.Player.ZoneTowerNebula && !spawnInfo.Player.ZoneTowerSolar && !spawnInfo.Player.ZoneTowerStardust && !spawnInfo.Player.ZoneTowerVortex)
            {
                pool.Clear();
                if (Framing.GetTileSafely(spawnInfo.SpawnTileX, spawnInfo.SpawnTileY - 1).WallType is not WallID.DirtUnsafe)
                {
                    IDictionary<int, float> spawnpool = FowlMorningNPC.SpawnPool.ElementAt(FowlMorningWorld.ChickWave);
                    foreach (KeyValuePair<int, float> key in spawnpool)
                    {
                        pool.Add(key.Key, key.Value);
                    }
                }
                return;
            }
            if (spawnInfo.Player.InModBiome<LabBiome>() && RedeWorld.labSafe)
            {
                int[] LabTileArray = { TileType<LabPlatingTileUnsafe>(), TileType<LabPlatingTileUnsafe2>(), TileType<DangerTapeTile>(), TileType<HardenedSludgeTile>(), TileType<BlackHardenedSludgeTile>() };
                bool tileCheck = LabTileArray.Contains(Main.tile[spawnInfo.SpawnTileX, spawnInfo.SpawnTileY].TileType);

                pool.Clear();
                pool.Add(NPCType<BlisteredScientist>(), tileCheck ? 1 : 0);
                pool.Add(NPCType<OozingScientist>(), tileCheck ? 0.7f : 0);
                pool.Add(NPCType<BloatedScientist>(), tileCheck ? 0.2f : 0);
                if (spawnInfo.Water)
                    pool.Add(NPCType<BlisteredFish>(), 0.4f);
            }
            if (spawnInfo.Player.InModBiome<WastelandPurityBiome>() && !spawnInfo.Player.ZoneDungeon && !spawnInfo.Player.ZoneTowerNebula && !spawnInfo.Player.ZoneTowerSolar && !spawnInfo.Player.ZoneTowerStardust && !spawnInfo.Player.ZoneTowerVortex)
            {
                int[] GrassTileArray = { TileType<IrradiatedCorruptGrassTile>(), TileType<IrradiatedCrimsonGrassTile>(), TileType<IrradiatedGrassTile>() };
                bool tileCheck = GrassTileArray.Contains(Main.tile[spawnInfo.SpawnTileX, spawnInfo.SpawnTileY].TileType);

                pool.Clear();
                pool.Add(NPCID.ToxicSludge, !NPC.downedMechBossAny ? 0.8f : 0.3f);
                pool.Add(NPCID.GreenJellyfish, spawnInfo.Water && !NPC.downedMechBossAny ? 0.6f : 0);
                pool.Add(NPCType<BloatedGoldfish>(), spawnInfo.Water ? 2f : 0);
                pool.Add(NPCType<RadioactiveJelly>(), spawnInfo.Water && NPC.downedMechBossAny ? 1f : 0);
                pool.Add(NPCType<HazmatZombie>(), 1f);
                pool.Add(NPCType<BobTheBlob>(), 0.05f);
                pool.Add(NPCType<RadioactiveSlime>(), 0.9f);
                pool.Add(NPCType<NuclearSlime>(), 0.07f);
                pool.Add(NPCType<HazmatBunny>(), Main.dayTime ? 0.1f : 0);
                pool.Add(NPCType<SickenedBunny>(), Main.dayTime ? 0.6f : 0);
                pool.Add(NPCType<SickenedDemonEye>(), !Main.dayTime ? 0.6f : 0);
                pool.Add(NPCType<NuclearShadow>(), 0.2f);
                if (!spawnInfo.PlayerSafe && (!RedeGen.lidenAtHomeWorld || spawnInfo.Player.ZoneRockLayerHeight))
                    pool.Add(NPCType<BloatedDiggerHead>(), 0.14f);

                pool.Add(NPCType<MutatedLivingBloom>(), tileCheck ? (Main.raining ? 0.4f : 0.2f) : 0f);
                if (spawnInfo.Player.InModBiome<WastelandSnowBiome>())
                {
                    pool.Add(NPCType<SneezyFlinx>(), 0.8f);
                    pool.Add(NPCType<SicklyWolf>(), 0.7f);
                    pool.Add(NPCType<SicklyPenguin>(), 0.6f);
                }
                if (spawnInfo.Player.InModBiome<WastelandDesertBiome>())
                {
                    pool.Add(NPCType<BloatedGhoul>(), 1f);
                    pool.Add(NPCType<BloatedSwarmer>(), 0.3f);
                }
                if (spawnInfo.Player.InModBiome<WastelandCorruptionBiome>())
                    pool.Add(NPCType<BloatedClinger>(), .4f);
                if (spawnInfo.Player.InModBiome<WastelandCrimsonBiome>())
                    pool.Add(NPCType<BloatedFaceMonster>(), 1f);
            }
            if (spawnInfo.Player.InModBiome<BlazingBastionBiome>())
            {
                pool.Clear();
                if (!RedeBossDowned.GoldenGateway)
                {
                    if (!spawnInfo.PlayerSafe)
                        pool.Add(NPCID.FireImp, 0.3f);

                    pool.Add(NPCID.Demon, 1f);
                    pool.Add(NPCID.VoodooDemon, 0.3f);
                    if (NPC.downedMechBossAny)
                        pool.Add(NPCID.RedDevil, 0.2f);
                    pool.Add(NPCID.HellButterfly, 0.1f);
                    pool.Add(NPCID.Lavafly, 0.1f);
                    pool.Add(NPCID.MagmaSnail, 0.1f);
                    if (NPC.downedPlantBoss)
                    {
                        pool.Add(NPCID.HellArmoredBones, 0.2f);
                        pool.Add(NPCID.HellArmoredBonesMace, 0.2f);
                        pool.Add(NPCID.HellArmoredBonesSpikeShield, 0.2f);
                        pool.Add(NPCID.HellArmoredBonesSword, 0.2f);
                    }
                }
            }
            if (spawnInfo.Player.ZoneDungeon && NPC.downedPlantBoss && spawnInfo.Player.RedemptionAbility().SpiritwalkerActive)
            {
                pool.Add(NPCID.DungeonSpirit, 1f);
            }

            if (SoullessSub.IsAnySoullessSubActive())
            {
                pool.Clear();
                SoullessArea.NPCSpawnPool(ref pool, ref spawnInfo);
                KingdomArea.NPCSpawnPool(ref pool, ref spawnInfo);
            }
            if (SubworldSystem.IsActive<SpaceSub>() && spawnInfo.Player.InModBiome<SpaceBiome>())
            {
                pool.Clear();
                bool tileCheck = spawnInfo.SpawnTileType == TileType<SlayerShipPanelTile>();
                bool tileWall = Framing.GetTileSafely(spawnInfo.SpawnTileX, spawnInfo.SpawnTileY - 2).WallType != WallID.None;
                pool.Add(NPCType<Android>(), tileCheck && tileWall ? .01f : 0);
            }
            if (SubworldSystem.IsActive<InnerSewerSubworld>() && spawnInfo.Player.InModBiome<InnerSewerBiome>())
            {
                pool.Clear();
                if (spawnInfo.Player.Center.X < (296 + 100) * 16 && spawnInfo.Player.Center.Y < (215 + 80) * 16)
                    pool.Add(NPCType<DemonSnail>(), .1f);
            }
        }
    }
}
