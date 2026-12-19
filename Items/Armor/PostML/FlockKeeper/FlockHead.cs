using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Rarities;
using Terraria;
using Terraria.Audio;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Items.Armor.PostML.FlockKeeper
{
    [AutoloadEquip(EquipType.Head)]
    public class FlockHead : ModItem
    {
        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawFullHair[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head)] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 18;
            Item.value = Item.sellPrice(gold: 5);
            Item.rare = RarityType<TurquoiseRarity>();
            Item.defense = 20;
        }
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ItemType<FlockBody>() && legs.type == ItemType<FlockLegs>();
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Summon) += .20f;
            player.GetAttackSpeed(DamageClass.SummonMeleeSpeed) += 0.3f;
            player.whipRangeMultiplier *= 1.3f;
        }
        public override void UpdateArmorSet(Player player)
        {
            if (!Main.dedServ)
            {
                string keybind = "[" + Language.GetTextValue("Mods.Redemption.Keybinds.SpecialAbilityKey.DisplayName") + "]";
                foreach (string key in Redemption.RedeSpecialAbility.GetAssignedKeys())
                    keybind = key;

                player.setBonus = Language.GetTextValue("Mods.Redemption.GenericTooltips.ArmorSetBonus.FlockKeeper", keybind, ElementID.NatureS, ElementID.EarthS);
            }

            player.GetModPlayer<FlockKeeper_Player>().Active = true;
            player.RedemptionPlayerBuff().ElementalDamage[ElementID.Nature] += 0.10f;
            player.RedemptionPlayerBuff().ElementalResistance[ElementID.Earth] += 0.15f;
        }
    }
    public class FlockKeeper_Player : ModPlayer
    {
        public bool Active;

        int timer;

        public override void ResetEffects()
        {
            Active = false;
        }
        public override void UpdateDead()
        {
            Active = false;
            timer = 0;
        }
        public override void PostUpdateMiscEffects()
        {
            if (!Active)
                return;

            if (Main.myPlayer == Player.whoAmI && timer++ % 600 == 0 && NPC.CountNPCS(NPCType<SpiritSheep>()) < 10)
            {
                RedeHelper.SpawnNPC(Player.GetSource_FromThis(), (int)Player.Center.X, (int)Player.Center.Y, NPCType<SpiritSheep>(), ai3: Player.whoAmI);
            }
        }
        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if (Active && Redemption.RedeSpecialAbility.JustPressed && Player.active && !Player.dead)
            {
                bool hasIdle = false;
                foreach (NPC npc in Main.ActiveNPCs)
                {
                    if (npc.type != NPCType<SpiritSheep>() || npc.ai[3] != Player.whoAmI)
                        continue;

                    if (npc.ai[0] != (float)SpiritSheep.ActionState.Retreat)
                    {
                        hasIdle = true;
                        break;
                    }
                }
                foreach (NPC npc in Main.ActiveNPCs)
                {
                    if (npc.type != NPCType<SpiritSheep>() || npc.ai[3] != Player.whoAmI)
                        continue;

                    if (!hasIdle)
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(SoundID.Item44, npc.position);

                        npc.noGravity = false;
                        npc.noTileCollide = false;

                        npc.ai[0] = (float)SpiritSheep.ActionState.Idle;
                        npc.ai[1] = 0;
                        npc.netUpdate = true;
                    }
                    else
                    {
                        if (!Main.dedServ)
                            SoundEngine.PlaySound(SoundID.Item44.WithPitchOffset(0.2f), npc.position);

                        npc.ai[0] = (float)SpiritSheep.ActionState.Retreat;
                        npc.ai[1] = 0;
                        npc.netUpdate = true;
                    }
                }
            }
        }
    }
}