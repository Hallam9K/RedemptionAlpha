using System.Collections.Generic;
using Terraria.ModLoader;
using Terraria.UI;

namespace Redemption.Globals.UI;

public abstract class AutoUIState : UIState
{
    public UserInterface UserInterface { get; set; }
    public virtual int Layer(List<GameInterfaceLayer> layers) => layers.FindIndex(layer => layer.Name.Equals("Vanilla: Mouse Text"));
	public virtual void Unload(Mod mod) { }
}
