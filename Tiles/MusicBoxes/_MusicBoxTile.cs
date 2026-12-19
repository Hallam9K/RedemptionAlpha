using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Items.Placeable.MusicBoxes;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.ObjectInteractions;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Redemption.Tiles.MusicBoxes
{
    public abstract class BaseMusicBoxTile : ModTile
    {
        protected abstract int Item { get; }
        public virtual void SetSafeStaticDefaults() { }
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileObsidianKill[Type] = true;
            TileID.Sets.HasOutlines[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
            TileObjectData.newTile.Origin = new Point16(0, 1);
            TileObjectData.newTile.LavaDeath = false;
            TileObjectData.newTile.DrawYOffset = 2;
            TileObjectData.newTile.StyleLineSkip = 2;
            TileObjectData.addTile(Type);

            AddMapEntry(new Color(200, 200, 200), Language.GetText("ItemName.MusicBox"));
        }
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => true;
        public override bool CreateDust(int i, int j, ref int type) => false;
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = Item;
        }
        public override void EmitParticles(int i, int j, Tile tileCache, short tileFrameX, short tileFrameY, Color tileLight, bool visible)
        {
            Tile tile = Main.tile[i, j];

            if (!visible || tile.TileFrameX != 36 || tile.TileFrameY % 36 != 0 || (int)Main.timeForVisualEffects % 7 != 0 || !Main.rand.NextBool(3))
                return;

            int MusicNote = Main.rand.Next(570, 573);
            Vector2 SpawnPosition = new(i * 16 + 8, j * 16 - 8);
            Vector2 NoteMovement = new(Main.WindForVisuals * 2f, -0.5f);
            NoteMovement.X *= Main.rand.NextFloat(0.5f, 1.5f);
            NoteMovement.Y *= Main.rand.NextFloat(0.5f, 1.5f);
            switch (MusicNote)
            {
                case 572:
                    SpawnPosition.X -= 8f;
                    break;
                case 571:
                    SpawnPosition.X -= 4f;
                    break;
            }

            Gore.NewGore(new EntitySource_TileUpdate(i, j), SpawnPosition, NoteMovement, MusicNote, 0.8f);
        }
    }
    public class DeepSpaceBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<DeepSpaceBox>(); }
    public class ErhanBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<ErhanBox>(); }
    public class ForestBossBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<ForestBossBox>(); }
    public class ForestBossBoxTile2 : BaseMusicBoxTile { protected override int Item => ItemType<ForestBossBox2>(); }
    public class FowlMorningBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<FowlMorningBox>(); }
    public class HallOfHeroesBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<HallOfHeroesBox>(); }
    public class KeeperBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<KeeperBox>(); }
    public class KSBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<KSBox>(); }
    public class LabBossMusicBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<LabBossMusicBox>(); }
    public class LabMusicBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<LabMusicBox>(); }
    public class NebBox2Tile : BaseMusicBoxTile
    {
        protected override int Item => ItemType<NebBox2>();
        public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Framing.GetTileSafely(i, j);
            if (!TileDrawing.IsVisible(tile))
                return;
            Vector2 zero = new(Main.offScreenRange, Main.offScreenRange);
            if (Main.drawToScreen)
                zero = Vector2.Zero;

            int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.HallowBossDye);
            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null);
            GameShaders.Armor.ApplySecondary(shader, Main.LocalPlayer, null);

            int height = tile.TileFrameY == 36 ? 18 : 16;
            Main.spriteBatch.Draw(Request<Texture2D>(Texture + "_Glow").Value, new Vector2((i * 16) - (int)Main.screenPosition.X, (j * 16) - (int)Main.screenPosition.Y) + zero, new Rectangle(tile.TileFrameX, tile.TileFrameY, 16, height), Color.White, 0f, Vector2.Zero, 1f, 0, 0f);

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null);
        }
    }
    public class NebBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<NebBox>(); }
    public class OmegaBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<OmegaBox>(); }
    public class OmegaBoxTile2 : BaseMusicBoxTile
    {
        protected override int Item => ItemType<OmegaBox2>();
        public override string Texture => "Redemption/Tiles/MusicBoxes/OmegaBoxTile";
        public override string HighlightTexture => "Redemption/Tiles/MusicBoxes/OmegaBoxTile_Highlight";
    }
    public class PZMusicBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<PZMusicBox>(); }
    public class RaveyardBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<RaveyardBox>(); }
    public class RKBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<RKBox>(); }
    public class RKKeepBoxTile : BaseMusicBoxTile
    {
        protected override int Item => ItemType<RKKeepBox>();
        public override string HighlightTexture => "Redemption/Tiles/MusicBoxes/RKBoxTile_Highlight";
    }
    public class RKMinesBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<RKMinesBox>(); }
    public class RKMinibossBoxTile : BaseMusicBoxTile
    {
        protected override int Item => ItemType<RKMinibossBox>();
        public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
        {
            RedeTileHelper.SimpleGlowmask(i, j, Color.White, Texture);
        }
    }
    public class SkullDiggerBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<SkullDiggerBox>(); }
    public class SlayerShipBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<SlayerShipBox>(); }
    public class SoIBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<SoIBox>(); }
    public class SoullessCavernsBox2Tile : BaseMusicBoxTile { protected override int Item => ItemType<SoullessCavernsBox2>(); }
    public class SoullessCavernsBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<SoullessCavernsBox>(); }
    public class WastelandBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<WastelandBox>(); }
    public class WardenBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<WardenBox>(); }
    public class WardenBox2Tile : BaseMusicBoxTile { protected override int Item => ItemType<WardenBox2>(); }
    public class SpiritRealmBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<SpiritRealmBox>(); }
    public class FowlEmperorBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<FowlEmperorBox>(); }
    public class ThornBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<ThornBox>(); }
    public class VVBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<VVBox>(); }
    public class TemplarCampBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<TemplarCampBox>(); }
    public class BastionCasinoBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<BastionCasinoBox>(); }
    public class DylithBoxTile1 : BaseMusicBoxTile { protected override int Item => ItemType<DylithBox1>(); }
    public class DylithBoxTile2 : BaseMusicBoxTile { protected override int Item => ItemType<DylithBox2>(); }
    public class EymenBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<EymenBox>(); }
    public class NozaBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<NozaBox>(); }
    public class BeyondSteelBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<BeyondSteelBox>(); }
    public class DemonMuralBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<DemonMuralBox>(); }
    public class HandymanBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<HandymanBox>(); }
    public class ShadowForestBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<ShadowForestBox>(); }
    public class ShadowForestChaseBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<ShadowForestChaseBox>(); }
    public class TemplarAmbushBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<TemplarAmbushBox>(); }
    public class EpidotraMusicBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<EpidotraMusicBox>(); }
    public class LostLoversBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<LostLoversBox>(); }
    public class LoversShrineBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<LoversShrineBox>(); }
    public class SoullessAqueductsBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<SoullessAqueductsBox>(); }
    public class SoullessKeeperBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<SoullessKeeperBox>(); }
    public class OSBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<OSBox>(); }
    public class OSBox2Tile : BaseMusicBoxTile { protected override int Item => ItemType<OSBox2>(); }
    public class OSBox3Tile : BaseMusicBoxTile { protected override int Item => ItemType<OSBox3>(); }
    public class RagnosMusicBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<RagnosMusicBox>(); }
    public class KnightfallBoxTile : BaseMusicBoxTile { protected override int Item => ItemType<KnightfallBox>(); }
}