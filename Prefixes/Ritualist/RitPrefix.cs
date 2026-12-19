using Redemption.BaseExtension;
using System.Collections.Generic;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Redemption.Prefixes
{
    public abstract class ModPrefixRit : ModPrefix
    {
        public override PrefixCategory Category => PrefixCategory.Custom;
        public override IEnumerable<TooltipLine> GetTooltipLines(Item item)
        {
            if (item.Redemption().SpiritScalePrefix != 1)
            {
                yield return new TooltipLine(Mod, "PrefixSpirit", SpiritExtractTooltip.Format((int)(item.Redemption().SpiritScalePrefix * 100f) - 100))
                {
                    IsModifier = true,
                    IsModifierBad = item.Redemption().SpiritScalePrefix < 1
                };
            }
        }
        public static LocalizedText SpiritExtractTooltip { get; private set; }
        public override void SetStaticDefaults()
        {
            SpiritExtractTooltip = Language.GetOrRegister(Mod.GetLocalizationKey($"{LocalizationCategory}.{nameof(SpiritExtractTooltip)}"));
        }
    }
}