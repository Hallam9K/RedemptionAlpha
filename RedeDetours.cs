using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Biomes;
using Redemption.Effects.PrimitiveTrails;
using Redemption.Globals;
using Redemption.Globals.Tiles;
using Redemption.Helpers;
using Redemption.Items.Placeable.Plants;
using Redemption.Tiles.Trees;
using Redemption.Walls;
using Redemption.WorldGeneration.Soulless;
using Redemption.WorldGeneration.Space;
using SubworldLibrary;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Skies;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using static Redemption.Globals.RedeNet;

namespace Redemption
{
    public static class RedeDetours
    {
        public static void Initialize()
        {
            On_Main.DrawProjectiles += Main_DrawProjectiles;
            On_Main.DrawCachedProjs += Main_DrawCachedProjs;
            On_Projectile.NewProjectile_IEntitySource_float_float_float_float_int_int_float_int_float_float_float += TrailCheck;
            On_Main.DrawDust += AdditiveCalls;
            On_AmbientSky.Draw += SubworldAmbientSkies;
            On_Main.DrawSunAndMoon += DrawSun;
            On_Player.CanDoWireStuffHere += CanDoWireStuff;
            On_Player.DropTombstone += StopTombDrop;
            On_SmartCursorHelper.Step_Acorns += CustomAcorns;
        }
        public static void Uninitialize()
        {
            On_Main.DrawProjectiles -= Main_DrawProjectiles;
            On_Main.DrawCachedProjs -= Main_DrawCachedProjs;
            On_Projectile.NewProjectile_IEntitySource_float_float_float_float_int_int_float_int_float_float_float -= TrailCheck;
            On_Main.DrawDust -= AdditiveCalls;
            On_AmbientSky.Draw -= SubworldAmbientSkies;
            On_Main.DrawSunAndMoon -= DrawSun;
            On_Player.CanDoWireStuffHere -= CanDoWireStuff;
            On_Player.DropTombstone -= StopTombDrop;
            On_SmartCursorHelper.Step_Acorns -= CustomAcorns;
        }

        private static bool AcornCheck(SmartCursorHelper.SmartCursorUsageInfo info, Tile tile)
        {
            if (info.item.type == ItemType<SilverwoodAcorn>())
                return GetInstance<SilverwoodTree>().GrowsOnTileId.Contains(tile.type);
            else if (info.item.type == ItemType<ShadowAcorn>())
                return GetInstance<ShadowTree>().GrowsOnTileId.Contains(tile.type);

            return false;
        }
        private static void CustomAcorns(On_SmartCursorHelper.orig_Step_Acorns orig, object providedInfo, ref int focusedX, ref int focusedY)
        {
            SmartCursorHelper.SmartCursorUsageInfo info = (SmartCursorHelper.SmartCursorUsageInfo)providedInfo;

            // Modified Step_Acorns code for custom acorns
            if (ItemLists.CustomAcorn.Contains(info.item.type))
            {
                if (focusedX != -1 || focusedY != -1 || info.reachableStartY <= 20)
                    return;

                SmartCursorHelper._targets.Clear();
                for (int i = info.reachableStartX; i <= info.reachableEndX; i++)
                {
                    for (int j = info.reachableStartY; j <= info.reachableEndY; j++)
                    {
                        Tile tile = Main.tile[i, j];
                        Tile tile3 = Main.tile[i, j - 1];
                        Tile tile4 = Main.tile[i, j + 1];
                        Tile tile5 = Main.tile[i - 1, j];
                        Tile tile6 = Main.tile[i + 1, j];
                        Tile tile7 = Main.tile[i - 2, j];
                        Tile tile8 = Main.tile[i + 2, j];
                        Tile tile9 = Main.tile[i - 3, j];
                        Tile tile10 = Main.tile[i + 3, j];
                        if ((tile.active() && !Main.tileCut[tile.type] && !TileID.Sets.BreakableWhenPlacing[tile.type]) || (tile3.active() && !Main.tileCut[tile3.type] && !TileID.Sets.BreakableWhenPlacing[tile3.type]) || (tile5.active() && TileID.Sets.CommonSapling[tile5.type]) || (tile6.active() && TileID.Sets.CommonSapling[tile6.type]) || (tile7.active() && TileID.Sets.CommonSapling[tile7.type]) || (tile8.active() && TileID.Sets.CommonSapling[tile8.type]) || (tile9.active() && TileID.Sets.CommonSapling[tile9.type]) || (tile10.active() && TileID.Sets.CommonSapling[tile10.type]) || !tile4.active() || !WorldGen.SolidTile2(tile4))
                        {
                            continue;
                        }
                        bool tileTypeValid = AcornCheck(info, tile4);

                        if (tileTypeValid && tile5.liquid == 0 && tile.liquid == 0 && tile6.liquid == 0 && WorldGen.EmptyTileCheck(i - 2, i + 2, j - 20, j, 20))
                        {
                            SmartCursorHelper._targets.Add(new Tuple<int, int>(i, j));
                        }
                    }
                }
                SmartCursorHelper._toRemove.Clear();
                for (int k = 0; k < SmartCursorHelper._targets.Count; k++)
                {
                    bool flag = false;
                    for (int l = -1; l < 2; l += 2)
                    {
                        Tile tile2 = Main.tile[SmartCursorHelper._targets[k].Item1 + l, SmartCursorHelper._targets[k].Item2 + 1];
                        if (!tile2.active())
                        {
                            continue;
                        }
                        if (AcornCheck(info, tile2))
                        {
                            flag = true;
                            continue;
                        }
                    }
                    if (!flag)
                        SmartCursorHelper._toRemove.Add(SmartCursorHelper._targets[k]);
                }
                for (int m = 0; m < SmartCursorHelper._toRemove.Count; m++)
                    SmartCursorHelper._targets.Remove(SmartCursorHelper._toRemove[m]);

                SmartCursorHelper._toRemove.Clear();
                if (SmartCursorHelper._targets.Count > 0)
                {
                    float num = -1f;
                    Tuple<int, int> tuple = SmartCursorHelper._targets[0];
                    for (int n = 0; n < SmartCursorHelper._targets.Count; n++)
                    {
                        float num2 = Vector2.Distance(new Vector2((float)SmartCursorHelper._targets[n].Item1, (float)SmartCursorHelper._targets[n].Item2) * 16f + Vector2.One * 8f, info.mouse);
                        if (num == -1f || num2 < num)
                        {
                            num = num2;
                            tuple = SmartCursorHelper._targets[n];
                        }
                    }
                    if (Collision.InTileBounds(tuple.Item1, tuple.Item2, info.reachableStartX, info.reachableStartY, info.reachableEndX, info.reachableEndY))
                    {
                        focusedX = tuple.Item1;
                        focusedY = tuple.Item2;
                    }
                }
                SmartCursorHelper._targets.Clear();
                return;
            }

            orig(providedInfo, ref focusedX, ref focusedY);
        }

        private static void StopTombDrop(On_Player.orig_DropTombstone orig, Player self, long coinsOwned, NetworkText deathText, int hitDirection)
        {
            if (SubworldSystem.AnyActive<Redemption>())
                return;
            if (self.InModBiome<BlazingBastionBiome>())
                return;
            orig(self, coinsOwned, deathText, hitDirection);
        }
        private static void DrawSun(On_Main.orig_DrawSunAndMoon orig, Main self, Main.SceneArea sceneArea, Color moonColor, Color sunColor, float tempMushroomInfluence)
        {
            if (Main.dayTime && SubworldSystem.IsActive<SpaceSub>())
                return;
            orig(self, sceneArea, moonColor, sunColor, tempMushroomInfluence);
        }
        private static void SubworldAmbientSkies(On_AmbientSky.orig_Draw orig, AmbientSky self, SpriteBatch spriteBatch, float minDepth, float maxDepth)
        {
            if (SubworldSystem.AnyActive<Redemption>())
                return;
            orig(self, spriteBatch, minDepth, maxDepth);
        }
        private static void AdditiveCalls(On_Main.orig_DrawDust orig, Main self)
        {
            AdditiveCallManager.DrawAdditiveCalls(Main.spriteBatch);
            orig(self);
        }
        private static bool CanDoWireStuff(On_Player.orig_CanDoWireStuffHere orig, Player self, int i, int j)
        {
            if (SubworldSystem.IsActive<SoullessSub>())
                return false;
            return orig(self, i, j);
        }
        private static void Main_DrawCachedProjs(On_Main.orig_DrawCachedProjs orig, Main self, List<int> projCache, bool startSpriteBatch)
        {
            if (!Main.dedServ && projCache == Main.instance.DrawCacheProjsBehindNPCs)
                Redemption.TrailManager.DrawTrails(Main.spriteBatch, TrailLayer.UnderCachedProjsBehindNPC);

            orig(self, projCache, startSpriteBatch);
        }
        private static void Main_DrawProjectiles(On_Main.orig_DrawProjectiles orig, Main self)
        {
            if (!Main.dedServ)
                Redemption.TrailManager.DrawTrails(Main.spriteBatch, TrailLayer.UnderProjectile);

            orig(self);

            if (!Main.dedServ)
                Redemption.TrailManager.DrawTrails(Main.spriteBatch, TrailLayer.AboveProjectile);
        }
        private static int TrailCheck(On_Projectile.orig_NewProjectile_IEntitySource_float_float_float_float_int_int_float_int_float_float_float orig, IEntitySource spawnSource, float X, float Y, float SpeedX, float SpeedY, int Type, int Damage, float KnockBack, int Owner, float ai0, float ai1, float ai2)
        {
            int index = orig(spawnSource, X, Y, SpeedX, SpeedY, Type, Damage, KnockBack, Owner, ai0, ai1, ai2);
            Projectile projectile = Main.projectile[index];

            if (projectile.ModProjectile is ITrailProjectile)
            {
                if (Main.netMode == NetmodeID.SinglePlayer)
                    (projectile.ModProjectile as ITrailProjectile).DoTrailCreation(Redemption.TrailManager);

                else
                    Redemption.WriteToPacket(Redemption.Instance.GetPacket(), (byte)ModMessageType.SpawnTrail, index).Send();
            }
            return index;
        }
    }
}