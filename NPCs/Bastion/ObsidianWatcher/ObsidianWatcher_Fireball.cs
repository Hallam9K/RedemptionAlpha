using Redemption.Projectiles.Hostile;

namespace Redemption.NPCs.Bastion.ObsidianWatcher;

public class ObsidianWatcher_Fireball : WarImpFireball_Proj
{
	public override string Texture => "Redemption/Projectiles/Hostile/WarImpFireball_Proj";

	public override void SetDefaults()
	{
		base.SetDefaults();
		Projectile.hostile = true;
		Projectile.friendly = false;
	}
}