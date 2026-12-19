using System;
using System.Reflection;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader;
using Terraria.ModLoader.UI;
using Terraria.UI;

namespace Redemption.Globals;

[Autoload(Side = ModSide.Client)]
public sealed class BetaTextSystem : ModSystem
{
    public override void Load()
    {
        MonoModHooks.Add(typeof(UIModItem).GetMethod(nameof(UIModItem.OnInitialize), BindingFlags.Public | BindingFlags.Instance), UIModItem_OnInitialize_Hook);
    }

    private static void UIModItem_OnInitialize_Hook(Action<UIModItem> orig, UIModItem self)
    {
        orig(self);

        AppendText(self);
    }

    private static void AppendText(UIModItem element)
    {
        if (element.ModName != Redemption.Instance.Name)
        {
            return;
        }

        const float padding = 8f;
        const float scale = 0.75f;

        var value = Redemption.Instance.GetLocalization("UI.Beta");

        var text = new UIText(value, scale)
        {
            Left = StyleDimension.FromPixelsAndPercent(padding, 1f),
            Top = StyleDimension.FromPercent(0f),
            TextColor = Color.Yellow
        };

        element._modName.Append(text);
    }
}