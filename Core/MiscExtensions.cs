using System.Reflection;
using Microsoft.Xna.Framework.Audio;
using ReLogic.Utilities;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Redemption.Core;

#nullable enable
public static class MiscExtensions
{
    extension(Main)
    {
        public static bool IsMpClient => Main.netMode == NetmodeID.MultiplayerClient;
    }

    extension(SoundEngine)
    {
	    public static SlotId PlayReverberatedSound(in SoundStyle? style, float gain, Vector2? position = null, SoundUpdateCallback? callback = null)
	    {
		    var s = SoundEngine.PlaySound(style, position, callback);
		    if (Main.dedServ)
			    return s;

		    if (SoundEngine.TryGetActiveSound(s, out var sound))
			    Redemption.SoundEffectInstance_INTERNAL_applyReverb?.Invoke(sound.Sound!, [gain]);

		    return s;
	    }
    }
}