using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using ReLogic.Content;
using ReLogic.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.UI.BigProgressBar;
using Terraria.ModLoader;

namespace Redemption.NPCs.Bastion.ObsidianWatcher;

public class ObsidianWatcherHealthbar : ModBossBar
{
	private int bossHeadIndex = -1;

	public override Asset<Texture2D> GetIconTexture(ref Rectangle? iconFrame)
	{
		if (bossHeadIndex != -1) return TextureAssets.NpcHeadBoss[bossHeadIndex];
		return null;
	}

	public override bool? ModifyInfo(ref BigProgressBarInfo info, ref float life, ref float lifeMax, ref float shield, ref float shieldMax)
	{
		var npc = Main.npc[info.npcIndexToAimAt];
		if (!npc.active || npc.ModNPC is not ObsidianWatcher)
			return false;

		bossHeadIndex = npc.GetBossHeadTextureIndex();
		lifeMax = npc.lifeMax;
		life = Utils.Clamp(npc.life, 0, lifeMax);
		if (npc.ModNPC is ObsidianWatcher ow && ow.Blocking && !npc.RedemptionGuard().GuardBroken)
		{
			shieldMax = ow.GuardPointMax;
			shield = Utils.Clamp(npc.RedemptionGuard().GuardPoints, 0, shieldMax);
		}
		else
		{
			shieldMax = 0;
			shield = 0;
		}

		return true;
	}

	public override void PostDraw(SpriteBatch spriteBatch, NPC npc, BossBarDrawParams drawParams)
	{
		if (npc.ModNPC as ModRedeNPC is { HideBossBar: true })
			return;
		
		Point p = new(456, 22);
		var rectangle = Utils.CenteredRectangle(Main.ScreenSize.ToVector2() * new Vector2(0.5f, 1f) + new Vector2(0f, -50f), p.ToVector2());
		if (BigProgressBarSystem.ShowText)
		{
			BigProgressBarHelper.DrawHealthText(spriteBatch, rectangle, life, lifeMax);

			if (shield <= 0)
				return;
			var value = FontAssets.ItemStack.Value;
			var vector = rectangle.Center.ToVector2() + new Vector2(0, 15);
			vector.Y += 1f;
			var text = "/";
			Color color = new(245, 203, 223);
			var vector2 = value.MeasureString(text);
			Utils.DrawBorderStringFourWay(spriteBatch, value, text, vector.X, vector.Y, color, Color.Black, vector2 * 0.5f, .9f);
			text = ((int)shield).ToString();
			vector2 = value.MeasureString(text);
			Utils.DrawBorderStringFourWay(spriteBatch, value, text, vector.X - 5f, vector.Y, color, Color.Black, vector2 * new Vector2(1f, 0.5f), .9f);
			text = ((int)shieldMax).ToString();
			vector2 = value.MeasureString(text);
			Utils.DrawBorderStringFourWay(spriteBatch, value, text, vector.X + 5f, vector.Y, color, Color.Black, vector2 * new Vector2(0f, 0.5f), .9f);
		}
	}
}