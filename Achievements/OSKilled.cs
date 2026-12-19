using Terraria.GameContent.Achievements;
using Terraria.ModLoader;

namespace Redemption.Achievements;

public class OSKilled : ModAchievement
{
    public override string TextureName => "Redemption/Achievements/Achievements";
    public override int Index => 3;

    public CustomFlagCondition SlicedMountainCondition { get; private set; }
    public override void SetStaticDefaults()
    {
        SlicedMountainCondition = AddCondition();
    }
    public override bool Hidden => true;
}