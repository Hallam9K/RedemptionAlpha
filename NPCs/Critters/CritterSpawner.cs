using Redemption.Globals;
using Redemption.NPCs.Kingdom;
using Redemption.NPCs.Soulless;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Map;
using Terraria.ModLoader;
using Terraria.ModLoader.Utilities;
using Terraria.Utilities;
using static Redemption.NPCs.Critters.BaseChicken;

namespace Redemption.NPCs.Critters
{
    public class ChickenSpawner : ModNPC
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.width = 26;
            NPC.height = 22;
            NPC.lifeMax = 1;
            NPC.aiStyle = -1;
        }
        public enum SpawnType
        {
            Single, Small, Big
        }
        public override bool PreAI()
        {
            WeightedRandom<SpawnType> SpawnChoice = new(Main.rand);
            SpawnChoice.Add(SpawnType.Single, 10); // 62.5%
            SpawnChoice.Add(SpawnType.Small, 5); // 31%
            SpawnChoice.Add(SpawnType.Big, 1); // 6.2%

            Vector2 pos = Vector2.Zero;
            switch ((SpawnType)SpawnChoice)
            {
                case SpawnType.Single:
                    NPC.SetDefaults(NPCType<Chicken>());
                    if (Main.rand.NextBool(2000))
                        NPC.SetDefaults(NPCType<LongChicken>());
                    else
                        (Main.npc[NPC.whoAmI].ModNPC as Chicken).ChickType = (ChickenType)Main.rand.Next(4);

                    NPC.ai[2] = Main.rand.Next(80, 180);
                    NPC.alpha = 0;
                    break;
                case SpawnType.Small:
                    for (int i = 0; i < 2; i++)
                    {
                        pos = NPCHelper.FindGround(NPC, 6);
                        RedeHelper.SpawnNPC(new EntitySource_SpawnNPC(), (int)pos.X * 16, (int)pos.Y * 16, NPCType<Chicken>());
                    }
                    NPC.active = false;
                    break;
                case SpawnType.Big:
                    for (int i = 0; i < Main.rand.Next(3, 5); i++)
                    {
                        pos = NPCHelper.FindGround(NPC, 8);
                        RedeHelper.SpawnNPC(new EntitySource_SpawnNPC(), (int)pos.X * 16, (int)pos.Y * 16, NPCType<Chicken>());
                    }
                    NPC.active = false;
                    break;
            }
            return true;
        }
        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            float baseChance = SpawnCondition.OverworldDay.Chance;
            float townChance = SpawnCondition.TownGeneralCritter.Chance;
            float multiplier = Framing.GetTileSafely(spawnInfo.SpawnTileX, spawnInfo.SpawnTileY).TileType is TileID.Grass or TileID.JungleGrass ? 0.12f : 0f;

            return Math.Max(baseChance, townChance) * multiplier;
        }
    }
    public class KabucraSpawner : ModNPC
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.width = 20;
            NPC.height = 22;
            NPC.lifeMax = 1;
            NPC.aiStyle = -1;
        }
        public enum SpawnType
        {
            Single, Small, Big
        }
        public override bool PreAI()
        {
            WeightedRandom<SpawnType> SpawnChoice = new(Main.rand);
            SpawnChoice.Add(SpawnType.Single, 10);
            SpawnChoice.Add(SpawnType.Small, 5);
            SpawnChoice.Add(SpawnType.Big, 1);

            Vector2 pos = Vector2.Zero;
            switch ((SpawnType)SpawnChoice)
            {
                case SpawnType.Single:
                    NPC.SetDefaults(NPCType<Kabucra>());
                    NPC.ai[2] = Main.rand.Next(80, 180);
                    break;
                case SpawnType.Small:
                    for (int i = 0; i < 2; i++)
                    {
                        pos = NPCHelper.FindGround(NPC, 5);
                        RedeHelper.SpawnNPC(new EntitySource_SpawnNPC(), (int)pos.X * 16, (int)pos.Y * 16, NPCType<Kabucra>());
                    }
                    NPC.active = false;
                    break;
                case SpawnType.Big:
                    for (int i = 0; i < Main.rand.Next(3, 5); i++)
                    {
                        pos = NPCHelper.FindGround(NPC, 8);
                        RedeHelper.SpawnNPC(new EntitySource_SpawnNPC(), (int)pos.X * 16, (int)pos.Y * 16, NPCType<Kabucra>());
                    }
                    NPC.active = false;
                    break;
            }
            return true;
        }
        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            float baseChance = SpawnCondition.Overworld.Chance;
            float multiplier = Main.tile[spawnInfo.SpawnTileX, spawnInfo.SpawnTileY].TileType == TileID.Sand && !spawnInfo.Water && spawnInfo.Player.ZoneBeach ? 3f : 0;

            return baseChance * multiplier;
        }
    }
    public class SoullessCritterSpawner : ModNPC
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.width = 22;
            NPC.height = 20;
            NPC.lifeMax = 1;
            NPC.aiStyle = -1;
        }
        public override bool PreAI()
        {
            Vector2 pos = Vector2.Zero;
            switch (Main.rand.Next(2))
            {
                case 0: // Ghostwing
                    NPC.ai[0] = Main.rand.Next(2, 5);
                    NPC.netUpdate = true;
                    for (int i = 0; i < NPC.ai[0]; i++)
                    {
                        pos = NPCHelper.FindGround(NPC, 5);
                        RedeHelper.SpawnNPC(new EntitySource_SpawnNPC(), (int)pos.X * 16, (int)pos.Y * 16, NPCType<Ghostwing>());
                    }
                    NPC.active = false;
                    break;
                case 1: // Wisp Bug
                    NPC.ai[0] = Main.rand.Next(3, 7);
                    NPC.netUpdate = true;
                    for (int i = 0; i < NPC.ai[0]; i++)
                    {
                        pos = NPCHelper.FindGround(NPC, 5);
                        RedeHelper.SpawnNPC(new EntitySource_SpawnNPC(), (int)pos.X * 16, (int)pos.Y * 16, NPCType<WispBug>());
                    }
                    NPC.active = false;
                    break;
            }
            return true;
        }
    }
    public class RKCritterSpawner : ModNPC
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.width = 30;
            NPC.height = 22;
            NPC.lifeMax = 1;
            NPC.aiStyle = -1;
        }
        public enum SpawnType
        {
            Small, Big, BugSmall, BugBig, DociSmall, DociBig, SpringletSmall, SpringletBig, FrogSmall, FrogBig, DocetSmall, DocetBig, DociGrub
        }
        public override bool PreAI()
        {
            if (NPC.target < 0 || NPC.target >= 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active)
                NPC.TargetClosest();

            Player player = Main.player[NPC.target];
            bool inKeep = KingdomArea.PlayerInKeep(player);

            WeightedRandom<SpawnType> SpawnChoice = new(Main.rand);
            SpawnChoice.Add(SpawnType.Small, 5);
            SpawnChoice.Add(SpawnType.Big, 1);
            SpawnChoice.Add(SpawnType.BugSmall, 5);
            SpawnChoice.Add(SpawnType.BugBig, 1);
            SpawnChoice.Add(SpawnType.DociSmall, 5);
            SpawnChoice.Add(SpawnType.DociBig, 1);
            SpawnChoice.Add(SpawnType.SpringletSmall, inKeep ? 7 : .5);
            SpawnChoice.Add(SpawnType.SpringletBig, inKeep ? 2 : .1);
            SpawnChoice.Add(SpawnType.FrogSmall, .5);
            SpawnChoice.Add(SpawnType.FrogBig, .1);
            SpawnChoice.Add(SpawnType.DocetSmall, 5);
            SpawnChoice.Add(SpawnType.DocetBig, 1);

            int waterCount = 0;
            for (int x = -15; x <= 15; x++)
            {
                for (int y = -5; y <= 5; y++)
                {
                    Point tileToNPC = NPC.Center.ToTileCoordinates();
                    Tile tile = Framing.GetTileSafely(tileToNPC.X + x, tileToNPC.Y + y);
                    if (tile.LiquidType == LiquidID.Water && tile.LiquidAmount >= 255)
                        waterCount++;
                }
            }

            if (waterCount > 20 && !Collision.WetCollision(NPC.position, NPC.width, NPC.height))
                SpawnChoice.Add(SpawnType.DociGrub, 10);

            Vector2 pos = Vector2.Zero;
            switch ((SpawnType)SpawnChoice)
            {
                case SpawnType.Small:
                    for (int i = 0; i < 3; i++)
                    {
                        pos = NPCHelper.FindGround(NPC, 5);
                        RedeHelper.SpawnNPC(new EntitySource_SpawnNPC(), (int)pos.X * 16, (int)pos.Y * 16, NPCType<EvergoldCentipede>());
                    }
                    NPC.active = false;
                    break;
                case SpawnType.Big:
                    for (int i = 0; i < Main.rand.Next(4, 6); i++)
                    {
                        pos = NPCHelper.FindGround(NPC, 8);
                        RedeHelper.SpawnNPC(new EntitySource_SpawnNPC(), (int)pos.X * 16, (int)pos.Y * 16, NPCType<EvergoldCentipede>());
                    }
                    NPC.active = false;
                    break;
                case SpawnType.BugSmall:
                    for (int i = 0; i < 2; i++)
                    {
                        pos = NPCHelper.FindGround(NPC, 5);
                        RedeHelper.SpawnNPC(new EntitySource_SpawnNPC(), (int)pos.X * 16, (int)pos.Y * 16, NPCType<EvergoldBug>());
                    }
                    NPC.active = false;
                    break;
                case SpawnType.BugBig:
                    for (int i = 0; i < Main.rand.Next(3, 5); i++)
                    {
                        pos = NPCHelper.FindGround(NPC, 8);
                        RedeHelper.SpawnNPC(new EntitySource_SpawnNPC(), (int)pos.X * 16, (int)pos.Y * 16, NPCType<EvergoldBug>());
                    }
                    NPC.active = false;
                    break;
                case SpawnType.DociSmall:
                    for (int i = 0; i < Main.rand.Next(1, 3); i++)
                    {
                        pos = NPCHelper.FindGround(NPC, 8);
                        RedeHelper.SpawnNPC(new EntitySource_SpawnNPC(), (int)pos.X * 16, (int)pos.Y * 16, NPCType<BeetleBird>());
                    }
                    NPC.active = false;
                    break;
                case SpawnType.DociBig:
                    for (int i = 0; i < Main.rand.Next(3, 5); i++)
                    {
                        pos = NPCHelper.FindGround(NPC, 10);
                        RedeHelper.SpawnNPC(new EntitySource_SpawnNPC(), (int)pos.X * 16, (int)pos.Y * 16, NPCType<BeetleBird>());
                    }
                    NPC.active = false;
                    break;
                case SpawnType.SpringletSmall:
                    for (int i = 0; i < Main.rand.Next(2, 5); i++)
                    {
                        pos = NPCHelper.FindGround(NPC, 5);
                        RedeHelper.SpawnNPC(new EntitySource_SpawnNPC(), (int)pos.X * 16, (int)pos.Y * 16, NPCType<Springlet>());
                    }
                    NPC.active = false;
                    break;
                case SpawnType.SpringletBig:
                    for (int i = 0; i < Main.rand.Next(5, 9); i++)
                    {
                        pos = NPCHelper.FindGround(NPC, 8);
                        RedeHelper.SpawnNPC(new EntitySource_SpawnNPC(), (int)pos.X * 16, (int)pos.Y * 16, NPCType<Springlet>());
                    }
                    NPC.active = false;
                    break;
                case SpawnType.FrogSmall:
                    for (int i = 0; i < Main.rand.Next(1, 3); i++)
                    {
                        pos = NPCHelper.FindGround(NPC, 5);
                        RedeHelper.SpawnNPC(new EntitySource_SpawnNPC(), (int)pos.X * 16, (int)pos.Y * 16, NPCType<GoldbellyFrog>());
                    }
                    NPC.active = false;
                    break;
                case SpawnType.FrogBig:
                    for (int i = 0; i < Main.rand.Next(3, 5); i++)
                    {
                        pos = NPCHelper.FindGround(NPC, 8);
                        RedeHelper.SpawnNPC(new EntitySource_SpawnNPC(), (int)pos.X * 16, (int)pos.Y * 16, NPCType<GoldbellyFrog>());
                    }
                    NPC.active = false;
                    break;
                case SpawnType.DocetSmall:
                    for (int i = 0; i < Main.rand.Next(1, 3); i++)
                    {
                        pos = NPCHelper.FindGround(NPC, 5);
                        RedeHelper.SpawnNPC(new EntitySource_SpawnNPC(), (int)pos.X * 16, (int)pos.Y * 16, NPCType<Docet>());
                    }
                    NPC.active = false;
                    break;
                case SpawnType.DocetBig:
                    for (int i = 0; i < Main.rand.Next(3, 5); i++)
                    {
                        pos = NPCHelper.FindGround(NPC, 8);
                        RedeHelper.SpawnNPC(new EntitySource_SpawnNPC(), (int)pos.X * 16, (int)pos.Y * 16, NPCType<Docet>());
                    }
                    NPC.active = false;
                    break;
                case SpawnType.DociGrub:
                    for (int i = 0; i < Main.rand.Next(1, 3); i++)
                    {
                        pos = NPCHelper.FindGround(NPC, 4);
                        RedeHelper.SpawnNPC(new EntitySource_SpawnNPC(), (int)pos.X * 16, (int)pos.Y * 16, NPCType<DociWaterstrider>());
                    }
                    NPC.active = false;
                    break;
            }
            return true;
        }
    }
    public class RKWaterCritterSpawner : ModNPC
    {
        public override string Texture => Redemption.EMPTY_TEXTURE;
        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawModifiers value = new() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetDefaults()
        {
            NPC.width = 30;
            NPC.height = 22;
            NPC.lifeMax = 1;
            NPC.aiStyle = -1;
        }
        public enum SpawnType
        {
            CrabSmall, CrabBig, FishSmall, FishBig
        }
        public override bool PreAI()
        {
            WeightedRandom<SpawnType> SpawnChoice = new(Main.rand);
            SpawnChoice.Add(SpawnType.CrabSmall, 1);
            SpawnChoice.Add(SpawnType.CrabBig, .5f);
            SpawnChoice.Add(SpawnType.FishSmall, 10);
            SpawnChoice.Add(SpawnType.FishBig, 4);

            Vector2 pos = Vector2.Zero;
            switch ((SpawnType)SpawnChoice)
            {
                case SpawnType.CrabSmall:
                    for (int i = 0; i < 2; i++)
                    {
                        pos = NPCHelper.FindGround(NPC, 5);
                        RedeHelper.SpawnNPC(new EntitySource_SpawnNPC(), (int)pos.X * 16, (int)pos.Y * 16, NPCType<GhostCrabNPC>());
                    }
                    NPC.active = false;
                    break;
                case SpawnType.CrabBig:
                    for (int i = 0; i < Main.rand.Next(3, 6); i++)
                    {
                        pos = NPCHelper.FindGround(NPC, 8);
                        RedeHelper.SpawnNPC(new EntitySource_SpawnNPC(), (int)pos.X * 16, (int)pos.Y * 16, NPCType<GhostCrabNPC>());
                    }
                    NPC.active = false;
                    break;
                case SpawnType.FishSmall:
                    NPC.TargetClosest();
                    int fih = NPCType<Cragfish>();
                    if (NPC.target >= 0 && KingdomArea.PlayerInMines(Main.player[NPC.target]) && !NPC.Hitbox.Intersects(KingdomArea.AutomatonArena))
                    {
                        if (Main.rand.NextBool(2))
                        {
                            NPC.active = false;
                            return false;
                        }
                        fih = NPCType<EvilCragfish>();
                    }

                    for (int i = 0; i < Main.rand.Next(2, 5); i++)
                    {
                        pos = NPC.Center;
                        RedeHelper.SpawnNPC(new EntitySource_SpawnNPC(), (int)pos.X, (int)pos.Y, fih);
                    }
                    NPC.active = false;
                    break;
                case SpawnType.FishBig:
                    NPC.TargetClosest();
                    fih = NPCType<Cragfish>();
                    if (NPC.target >= 0 && KingdomArea.PlayerInMines(Main.player[NPC.target]) && !NPC.Hitbox.Intersects(KingdomArea.AutomatonArena))
                    {
                        if (Main.rand.NextBool(2))
                        {
                            NPC.active = false;
                            return false;
                        }
                        fih = NPCType<EvilCragfish>();
                    }

                    for (int i = 0; i < Main.rand.Next(5, 8); i++)
                    {
                        pos = NPC.Center;
                        RedeHelper.SpawnNPC(new EntitySource_SpawnNPC(), (int)pos.X, (int)pos.Y, fih);
                    }
                    NPC.active = false;
                    break;
            }
            return true;
        }
    }
}