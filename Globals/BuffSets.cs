using Terraria.ID;
using Terraria.ModLoader;

namespace Redemption.Globals;

[ReinitializeDuringResizeArrays]
internal class BuffSets
{
    public static bool[] IsFireDebuff { get; } = BuffID.Sets.Factory.CreateNamedSet(nameof(IsFireDebuff)).Description("This buff is a fire debuff.")
        .RegisterBoolSet(defaultState: false, BuffID.OnFire, BuffID.OnFire3, BuffID.ShadowFlame, BuffID.CursedInferno, BuffID.Frostburn, BuffID.Frostburn2);

    public static bool[] IsPoisonDebuff { get; } = BuffID.Sets.Factory.CreateNamedSet(nameof(IsPoisonDebuff)).Description("This buff is a poison debuff for the Poison element.")
        .RegisterBoolSet(defaultState: false, BuffID.Poisoned, BuffID.Venom);
}
