using Redemption.Buffs;
using Redemption.Items.Usable;
using Terraria;
using Terraria.Audio;
using Terraria.ModLoader;

namespace Redemption.Globals.Players
{
    public class EnergyPlayer : ModPlayer
    {
        public bool hasEnergy;
        public int energyMax;
        public int statEnergy = 300;
        public int statEnergyUncapped;
        public int energyTimer;
        public int energyRegen;
        public bool stopEnergyRegen;

        public const int ENERGY_CAP = 300;

        public override void ResetEffects()
        {
            hasEnergy = false;
            energyMax = 0;
            energyRegen = 0;
            stopEnergyRegen = false;
        }
        public override void UpdateDead()
        {
            //statEnergy = energyMax;
        }
        public override void PostUpdate()
        {
            if (!hasEnergy || energyMax <= 0)
                return;
            if (statEnergy <= 15)
            {
                int cell = Player.FindItem(ItemType<EnergyCell>());
                if (cell >= 0)
                {
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(CustomSounds.Spark1 with { Pitch = 0.5f }, Player.position);

                    IncreaseEnergy(Player, 100);

                    Player.inventory[cell].stack--;
                    if (Player.inventory[cell].stack <= 0)
                        Player.inventory[cell] = new Item();
                }
            }
            energyRegen = (int)MathHelper.Min(59, energyRegen);
            if (!stopEnergyRegen && energyTimer++ % (60 - energyRegen) == 0)
            {
                if (Player.HasBuff<EnergyStationBuff>())
                {
                    IncreaseEnergy(Player, 5);
                }
                else
                {
                    IncreaseEnergy(Player, 1);
                }
            }

            energyMax = (int)MathHelper.Clamp(energyMax, 0, 300);
            statEnergyUncapped = (int)MathHelper.Clamp(statEnergyUncapped, statEnergy, 300);
            if (statEnergyUncapped <= energyMax)
                statEnergy = (int)MathHelper.Clamp(statEnergy, statEnergyUncapped, energyMax);
            else
                statEnergy = (int)MathHelper.Clamp(statEnergy, 0, energyMax);
        }
        public static void IncreaseEnergy(Player player, int amt = 1)
        {
            EnergyPlayer energyPlayer = player.GetModPlayer<EnergyPlayer>();
            energyPlayer.statEnergy += amt;
            energyPlayer.statEnergy = (int)MathHelper.Min(energyPlayer.statEnergy, energyPlayer.energyMax);
        }
        public static void ConsumeEnergy(Player player, int amt = 1)
        {
            EnergyPlayer energyPlayer = player.GetModPlayer<EnergyPlayer>();
            energyPlayer.statEnergyUncapped -= amt;
            energyPlayer.statEnergyUncapped = (int)MathHelper.Max(energyPlayer.statEnergyUncapped, 0);

            energyPlayer.statEnergy -= amt;
            energyPlayer.statEnergy = (int)MathHelper.Max(energyPlayer.statEnergy, 0);
        }
        public static bool HasEnergy(Player player, int amt)
        {
            EnergyPlayer energyPlayer = player.GetModPlayer<EnergyPlayer>();
            if (energyPlayer.hasEnergy && energyPlayer.statEnergy >= amt)
                return true;
            return false;
        }
    }
}