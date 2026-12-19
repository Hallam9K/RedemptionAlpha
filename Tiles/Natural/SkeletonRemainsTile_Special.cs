using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Items.Materials.PreHM;
using Redemption.Items.Usable;
using Redemption.NPCs.Bosses.OmegaSlayer;
using Redemption.NPCs.Friendly;
using Redemption.NPCs.HM;
using Redemption.NPCs.Soulless;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using static Redemption.Globals.RedeNet;

namespace Redemption.Tiles.Natural
{
    public class SkeletonRemainsTile1_Special : SkeletonRemainsTile1
    {
        public override string Texture => "Redemption/Tiles/Natural/SkeletonRemainsTile1";
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;
            TileID.Sets.HasOutlines[Type] = true;
            Main.tileLighted[Type] = true;
            DustType = DustID.DungeonSpirit;
            MinPick = 5000;
            MineResist = 50;
            LocalizedText name = CreateMapEntryName();
            // name.SetDefault("Skeletal Remains");
            AddMapEntry(new Color(229, 229, 195), name);
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.3f;
            g = 0.3f;
            b = 0.6f;
        }
        public override void NearbyEffects(int i, int j, bool closer)
        {
            if (Main.tile[i, j].TileFrameX == 0 && Main.tile[i, j].TileFrameY == 0)
            {
                if (Main.rand.NextBool(20))
                {
                    int d = Dust.NewDust(new Vector2(i * 16 + 12, j * 16 + 16), 54, 14, DustID.DungeonSpirit);
                    Main.dust[d].velocity.Y -= 3f;
                    Main.dust[d].noGravity = true;
                }
            }
        }
        public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
        {
            RedeTileHelper.SimpleGlowmask(i, j, Color.White, Texture);
        }
        public override bool CanExplode(int i, int j) => false;
        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ItemType<DeadRinger>();
        }
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => RedeTileHelper.CanDeadRing(Main.LocalPlayer);
        public override bool RightClick(int i, int j)
        {
            Player player = Main.LocalPlayer;
            if (RedeTileHelper.CanDeadRing(player))
            {
                static int GetNPCIndex() => NPCType<SpiritwalkerSoul>();

                if (!player.RedemptionAbility().Spiritwalker)
                {
                    if (!NPC.AnyNPCs(GetNPCIndex()))
                    {
                        Vector2 pos = new Vector2(i, j + 1).ToWorldCoordinates();

                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Bell, pos);

                        if (Main.netMode == NetmodeID.SinglePlayer)
                            NPC.NewNPC(new EntitySource_TileUpdate(i, j), (int)pos.X, (int)pos.Y, GetNPCIndex());
                        else
                            SpawnNPCFromClient(GetNPCIndex(), pos);

                        SoundEngine.PlaySound(SoundID.Item74, pos);
                    }
                }
                else
                {
                    static int GetNPCIndex2() => NPCType<SpiritWalkerMan>();

                    if (!NPC.AnyNPCs(GetNPCIndex()) && !NPC.AnyNPCs(GetNPCIndex2()))
                    {
                        Vector2 pos = new Vector2(i, j + 1).ToWorldCoordinates();

                        if (!Main.dedServ)
                            SoundEngine.PlaySound(CustomSounds.Bell, pos);

                        if (Main.netMode == NetmodeID.SinglePlayer)
                            NPC.NewNPC(new EntitySource_TileUpdate(i, j), (int)pos.X, (int)pos.Y, GetNPCIndex2());
                        else
                            SpawnNPCFromClient(GetNPCIndex2(), pos);

                        SoundEngine.PlaySound(SoundID.Item74, pos);
                    }
                }
            }
            return true;
        }
        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            RedeTileHelper.DrawSpiritFlare(spriteBatch, i, j, 0, 2.45f, 1.7f);
            return true;
        }
        public override void KillMultiTile(int i, int j, int frameX, int frameY)
        {
            if (!WorldGen.gen && Main.netMode != NetmodeID.MultiplayerClient && !Main.LocalPlayer.RedemptionAbility().Spiritwalker)
                NPC.NewNPC(new EntitySource_TileBreak(i, j), i * 16 + 32, j * 16, NPCType<SpiritwalkerSoul>());

            Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 64, 32, ItemType<GraveSteelShards>(), Main.rand.Next(5, 9));
        }
        public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
    }
    public class SkeletonRemains1_Special : PlaceholderTile
    {
        public override string Texture => "Redemption/Tiles/Placeholder/SkeletonRemains";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.createTile = TileType<SkeletonRemainsTile1_Special>();
        }
    }
}