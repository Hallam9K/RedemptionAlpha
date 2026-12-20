using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Players;
using Redemption.Particles;
using Terraria;
using Terraria.ModLoader;
namespace Redemption.Biomes
{
    public class SpiritRealmBiome : ModBiome
    {
        public override string BestiaryIcon => "Redemption/Textures/Bestiary/SpiritRealmIcon";
        public override void SetStaticDefaults()
        {
        }
        public override void SpecialVisuals(Player player, bool isActive)
        {
            if (Main.dedServ)
                return;

            AbilityPlayer spiritPlayer = player.RedemptionAbility();
            if (isActive)
            {
                if (Main.rand.NextBool(20))
                    RedeParticleManager.CreateSpiritParticle(player.position + RedeHelper.Spread(1100), RedeHelper.SpreadUp(2), 3, Main.rand.Next(90, 121), 0, Main.rand.NextFloat(.5f, 1.5f));
                if (spiritPlayer.Truesight)
                {
                    Terraria.Graphics.Effects.Filters.Scene["MoR:FogOverlay"]?.GetShader().UseOpacity(GetInstance<RedeConfigClient>().LessHarshSpiritWalkerOverlay ? 0.1f : 0.5f).UseIntensity(spiritPlayer.SpiritwalkerWeak ? .5f : 1f)
                        .UseColor(RedeColor.TruesightColour).UseImage(Request<Texture2D>("Redemption/Effects/SwirlyPerly").Value);
                    player.ManageSpecialBiomeVisuals("MoR:FogOverlay", isActive);
                    if (!spiritPlayer.SpiritwalkerWeak)
                        player.ManageSpecialBiomeVisuals("MoR:TruesightSky", isActive, player.Center);
                }
                else
                {
                    Terraria.Graphics.Effects.Filters.Scene["MoR:FogOverlay"]?.GetShader().UseOpacity(GetInstance<RedeConfigClient>().LessHarshSpiritWalkerOverlay ? 0.1f : 0.5f).UseIntensity(spiritPlayer.SpiritwalkerWeak ? .5f : 1f)
                        .UseColor(new Color(180, 255, 255)).UseImage(Request<Texture2D>("Redemption/Effects/SwirlyPerly").Value);
                    player.ManageSpecialBiomeVisuals("MoR:FogOverlay", isActive);
                    if (!spiritPlayer.SpiritwalkerWeak)
                        player.ManageSpecialBiomeVisuals("MoR:SpiritSky", isActive, player.Center);
                }
            }
        }
        public override bool IsBiomeActive(Player player) => player.RedemptionAbility().SpiritwalkerActive;
    }
}