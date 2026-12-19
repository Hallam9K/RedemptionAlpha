using Terraria;
using Terraria.ModLoader;

namespace Redemption.Globals.Players
{
    public class PlatformPlayer : ModPlayer
    {
        public int fallSpeedIncrease;
        public float gravityMultiplier = 1;
        public override void UpdateEquips()
        {
            Player.maxFallSpeed += fallSpeedIncrease;
            Player.gravity *= gravityMultiplier;
        }
        public override void PostUpdate()
        {
            fallSpeedIncrease = 0;
            gravityMultiplier = 1;
        }
    }
    public class Platform_System : ModSystem
    {
        public override void Load()
        {
            On_Player.DryCollision += On_Player_DryCollision;
        }
        public override void Unload()
        {
            On_Player.DryCollision -= On_Player_DryCollision;
        }
        private void On_Player_DryCollision(On_Player.orig_DryCollision orig, Player self, bool fallThrough, bool ignorePlats)
        {
            AbilityPlayer abilityPlayer = self.GetModPlayer<AbilityPlayer>();
            bool stardash = abilityPlayer.Stardash && abilityPlayer.DashTimer > 0;

            PlatformPlayer platformPlayer = self.GetModPlayer<PlatformPlayer>();
            bool lunge = platformPlayer.fallSpeedIncrease > 0;

            if (stardash)
            {
                orig.Invoke(self, fallThrough, true);
                return;
            }
            if (lunge)
            {
                orig.Invoke(self, true, true);
                return;
            }
            orig.Invoke(self, fallThrough, ignorePlats);
        }
    }
}