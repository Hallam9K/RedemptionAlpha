using Microsoft.Xna.Framework.Graphics;
using Redemption.Base;
using Redemption.BaseExtension;
using Redemption.Biomes;
using Redemption.Buffs.Debuffs;
using Redemption.Buffs.NPCBuffs;
using Redemption.DamageClasses;
using Redemption.Globals;
using Redemption.Globals.NPCs;
using Redemption.Globals.World;
using Redemption.Helpers;
using Redemption.Items.Accessories.HM;
using Redemption.Items.Armor.Vanity;
using Redemption.Items.Armor.Vanity.TBot;
using Redemption.NPCs;
using Redemption.NPCs.Bosses.Keeper;
using Redemption.NPCs.Friendly;
using Redemption.NPCs.Friendly.TownNPCs;
using Redemption.NPCs.HM;
using Redemption.NPCs.PostML;
using Redemption.NPCs.Templar;
using Redemption.Particles;
using Redemption.Projectiles.Ranged;
using Redemption.Tiles.Furniture.Shade;
using ReLogic.Content;
using System;
using System.Globalization;
using System.Reflection;
using System.Threading;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace Redemption.Globals
{
    public static class RedeHelper
    {
        public static bool IsRadiationProtected(this Player player)
        {
            return player.RedemptionRad().protectionLevel > 0 || BasePlayer.HasAccessory(player, ItemType<GasMask>(), true, false);
        }
        public static bool IsFullTBot(this Player player)
        {
            return !player.RedemptionPlayerBuff().ChickenForm && ((BasePlayer.HasChestplate(player, ItemType<TBotVanityChestplate>(), true) && BasePlayer.HasLeggings(player, ItemType<TBotVanityLegs>(), true)) || (BasePlayer.HasChestplate(player, ItemType<AndroidArmour>(), true) && BasePlayer.HasLeggings(player, ItemType<AndroidPants>(), true)) || (BasePlayer.HasChestplate(player, ItemType<JanitorOutfit>(), true) && BasePlayer.HasLeggings(player, ItemType<JanitorPants>(), true))) && (BasePlayer.HasHelmet(player, ItemType<TBotEyes_Femi>(), true) || BasePlayer.HasHelmet(player, ItemType<TBotEyes_Masc>(), true) || BasePlayer.HasHelmet(player, ItemType<TBotVanityEyes>(), true) || BasePlayer.HasHelmet(player, ItemType<TBotGoggles_Femi>(), true) || BasePlayer.HasHelmet(player, ItemType<TBotGoggles_Masc>(), true) || BasePlayer.HasHelmet(player, ItemType<TBotVanityGoggles>(), true) || BasePlayer.HasHelmet(player, ItemType<AdamHead>(), true) || BasePlayer.HasHelmet(player, ItemType<OperatorHead>(), true) || BasePlayer.HasHelmet(player, ItemType<VoltHead>(), true));
        }
        public static bool IsTBotHead(this Player player)
        {
            return !player.RedemptionPlayerBuff().ChickenForm && (BasePlayer.HasHelmet(player, ItemType<TBotEyes_Femi>(), true) || BasePlayer.HasHelmet(player, ItemType<TBotEyes_Masc>(), true) || BasePlayer.HasHelmet(player, ItemType<TBotVanityEyes>(), true) || BasePlayer.HasHelmet(player, ItemType<TBotGoggles_Femi>(), true) || BasePlayer.HasHelmet(player, ItemType<TBotGoggles_Masc>(), true) || BasePlayer.HasHelmet(player, ItemType<TBotVanityGoggles>(), true) || BasePlayer.HasHelmet(player, ItemType<AdamHead>(), true) || BasePlayer.HasHelmet(player, ItemType<OperatorHead>(), true) || BasePlayer.HasHelmet(player, ItemType<VoltHead>(), true));
        }
        public static bool IsNebVanity(this Player player)
        {
            return (BasePlayer.HasHelmet(player, ItemType<NebuleusMask>(), true) && BasePlayer.HasChestplate(player, ItemType<NebuleusVanity>(), true)) || (BasePlayer.HasHelmet(player, ItemType<NebuleusMask2>(), true) && BasePlayer.HasChestplate(player, ItemType<NebuleusVanity2>(), true));
        }
        public static bool HasFireDebuff(NPC npc)
        {
            bool hasBuff = false;
            for (int i = 0; i < npc.buffType.Length; i++)
            {
                if (BuffSets.IsFireDebuff[npc.buffType[i]])
                {
                    hasBuff = true;
                    break;
                }
            }
            return hasBuff;
        }
        public static bool HasPoisonDebuff(NPC npc)
        {
            bool hasBuff = false;
            for (int i = 0; i < npc.buffType.Length; i++)
            {
                if (BuffSets.IsPoisonDebuff[npc.buffType[i]])
                {
                    hasBuff = true;
                    break;
                }
            }
            return hasBuff;
        }
        public static bool HasPoisonDebuff(Player player)
        {
            bool hasBuff = false;
            for (int i = 0; i < player.buffType.Length; i++)
            {
                if (BuffSets.IsPoisonDebuff[player.buffType[i]])
                {
                    hasBuff = true;
                    break;
                }
            }
            return hasBuff;
        }
        public static bool? CanHitSpiritCheck(Player player, Item item)
        {
            return player.RedemptionAbility().SpiritwalkerActive || player.InModBiome<SoullessBiome>() || item.HasElement(ElementID.Arcane) || RedeConfigServer.Instance.ElementDisable ? null : false;
        }
        public static bool? CanHitSpiritCheck(Projectile proj)
        {
            Player player = Main.player[proj.owner];
            return player.RedemptionAbility().SpiritwalkerActive || player.InModBiome<SoullessBiome>() || proj.DamageType == GetInstance<RitualistDaggerClass>() || proj.HasElement(ElementID.Arcane) || RedeConfigServer.Instance.ElementDisable ? null : false;
        }

        public static bool ChatOpen(NPC npc)
        {
            foreach (Player talkingPlayer in Main.ActivePlayers)
            {
                if (talkingPlayer.talkNPC == npc.whoAmI)
                    return true;
            }
            return false;
        }

        public static Tile TargetTile(this Player player) => Framing.GetTileSafely(Player.tileTargetX, Player.tileTargetY);

        public static bool WithinPlacementRange(this Player player, int x, int y) =>
            player.position.X / 16f - Terraria.Player.tileRangeX - player.inventory[player.selectedItem].tileBoost - player.blockRange <= x
            && (player.position.X + player.width) / 16f + Terraria.Player.tileRangeX + player.inventory[player.selectedItem].tileBoost - 1f + player.blockRange >= x
            && player.position.Y / 16f - Terraria.Player.tileRangeY - player.inventory[player.selectedItem].tileBoost - player.blockRange <= y
            && (player.position.Y + player.height) / 16f + Terraria.Player.tileRangeY + player.inventory[player.selectedItem].tileBoost - 2f + player.blockRange >= y;

        public static float RandomRotation() => Main.rand.NextFloat() * MathHelper.TwoPi;
        public static Vector2 TurnRight(this Vector2 vec) => new(-vec.Y, vec.X);
        public static Vector2 TurnLeft(this Vector2 vec) => new(vec.Y, -vec.X);
        public static int RightOfDir(this Entity toRight, Entity toLeft)
        {
            if (toRight.Center.X < toLeft.Center.X)
                return -1;
            return 1;
        }
        public static int RightOfDir(this Vector2 toRight, Vector2 toLeft)
        {
            if (toRight.X < toLeft.X)
                return -1;
            return 1;
        }
        public static bool RightOf(this Entity toRight, Entity toLeft) => toLeft.Center.X < toRight.Center.X;
        public static bool RightOf(this Vector2 toRight, Vector2 toLeft) => toLeft.X < toRight.X;
        public static bool Below(this Entity toBelow, Entity toAbove) => toAbove.Center.Y < toBelow.Center.Y;
        public static bool Below(this Vector2 toBelow, Vector2 toAbove) => toAbove.Y < toBelow.Y;

        public static Vector2 PolarVector(float radius, float theta) =>
            new Vector2((float)Math.Cos(theta), (float)Math.Sin(theta)) * radius;

        public static Vector2 OffsetWithRotation(float rotation, float x, float y) => PolarVector(x, rotation) + PolarVector(y, rotation + MathHelper.PiOver2);
        public static Vector2 OffsetWithRotation(NPC npc, float x, float y) => PolarVector(x * npc.spriteDirection, npc.rotation) + PolarVector(y, npc.rotation + MathHelper.PiOver2);
        public static Vector2 OffsetWithRotation(Projectile proj, float x, float y) => PolarVector(x * proj.spriteDirection, proj.rotation) + PolarVector(y, proj.rotation + MathHelper.PiOver2);

        public static void SetFieldValue(this Type type, string fieldName, object value, object obj = null, BindingFlags? flags = null)
        {
            flags ??= BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
            FieldInfo field = type.GetField(fieldName, flags.Value);
            field?.SetValue(obj, value);
        }
        public static object GetFieldValue(this Type type, string fieldName, object obj = null, BindingFlags? flags = null)
        {
            flags ??= BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
            FieldInfo field = type.GetField(fieldName, flags.Value);
            return field.GetValue(obj);
        }

        public static T GetFieldValue<T>(this Type type, string fieldName, object obj = null, BindingFlags? flags = null)
        {
            flags ??= BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
            FieldInfo field = type.GetField(fieldName, flags.Value);
            return (T)field.GetValue(obj);
        }

        public static bool AttachToNPC(NPC npc, bool active = true, bool chaseable = true, bool immortal = true, bool friendly = true, bool critter = true)
        {
            bool checkActive = !active || npc.active;
            bool checkChaseable = !chaseable || npc.chaseable;
            bool checkImmortal = !immortal || (!npc.dontTakeDamage && !npc.Redemption().invisible && !npc.immortal);
            bool checkFriendly = !friendly || !npc.friendly;
            bool checkCritter = !critter || npc.lifeMax > 5;
            if (checkActive && checkChaseable && checkImmortal && checkFriendly && checkCritter)
                return true;
            return false;
        }
        public delegate bool SpecialCondition(NPC possibleTarget);

        //used for homing projectile
        public static bool ClosestNPC(ref NPC target, float maxDistance, Vector2 position,
            bool ignoreTiles = false, int overrideTarget = -1, SpecialCondition specialCondition = null)
        {
            //very advance users can use a delegate to insert special condition into the function like only targeting enemies not currently having local iFrames, but if a special condition isn't added then just return it true
            specialCondition ??= delegate { return true; };

            bool foundTarget = false;
            //If you want to priorities a certain target this is where it's processed, mostly used by minions that have a target priority
            if (overrideTarget != -1 && (Main.npc[overrideTarget].Center - position).Length() < maxDistance)
            {
                target = Main.npc[overrideTarget];
                return true;
            }

            //this is the meat of the targetting logic, it loops through every NPC to check if it is valid the miniomum distance and target selected are updated so that the closest valid NPC is selected
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                float distance = (npc.Center - position).Length();
                if (!(distance < maxDistance) || !npc.active || (!npc.chaseable && npc.type != NPCID.CultistBoss) || npc.dontTakeDamage || npc.friendly || npc.lifeMax <= 5 || npc.Redemption().invisible || npc.immortal || !Collision.CanHitLine(position, 0, 0, npc.Center, 0, 0) && !ignoreTiles || !specialCondition(npc))
                    continue;

                target = npc;
                foundTarget = true;
                maxDistance = (target.Center - position).Length();
            }

            return foundTarget;
        }

        public static object FindClosestNPC(ref NPC target, float maxDistance, Vector2 position,
    bool ignoreTiles = false, int overrideTarget = -1, SpecialCondition specialCondition = null)
        {
            //very advance users can use a delegate to insert special condition into the function like only targeting enemies not currently having local iFrames, but if a special condition isn't added then just return it true
            specialCondition ??= delegate { return true; };
            //If you want to priorities a certain target this is where it's processed, mostly used by minions that have a target priority
            if (overrideTarget != -1 && (Main.npc[overrideTarget].Center - position).Length() < maxDistance)
            {
                target = Main.npc[overrideTarget];
                return target;
            }

            //this is the meat of the targetting logic, it loops through every NPC to check if it is valid the miniomum distance and target selected are updated so that the closest valid NPC is selected
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                float distance = (npc.Center - position).Length();
                if (!(distance < maxDistance) || !npc.active || (!npc.chaseable && npc.type != NPCID.CultistBoss) || npc.dontTakeDamage || npc.friendly || npc.lifeMax <= 5 || npc.Redemption().invisible || npc.immortal || !Collision.CanHit(position, 0, 0, npc.Center, 0, 0) && !ignoreTiles || !specialCondition(npc))
                    continue;

                target = npc;
                maxDistance = (target.Center - position).Length();
            }
            return target;
        }


        public static bool ClosestNPCToNPC(this NPC npc, ref NPC target, float maxDistance,
            Vector2 position, bool ignoreTiles = false)
        {
            bool foundTarget = false;
            //this is the meat of the targeting logic, it loops through every NPC to check if it is valid the minimum distance and target selected are updated so that the closest valid NPC is selected
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC candidate = Main.npc[i];
                float distance = (candidate.Center - position).Length();
                if (!(distance < maxDistance) || !npc.active || !candidate.active || candidate.type == npc.type ||
                    !Collision.CanHit(position, 0, 0, candidate.Center, 0, 0) && !ignoreTiles)
                    continue;

                target = candidate;
                foundTarget = true;
                maxDistance = (target.Center - position).Length();
            }

            return foundTarget;
        }
        public static bool ClosestProj(this Projectile projectile, ref Projectile target, float maxDistance, Vector2 position,
    bool ignoreTiles = false, int overrideTarget = -1, int type = -1)
        {
            bool foundTarget = false;
            if (overrideTarget != -1 && (Main.npc[overrideTarget].Center - position).Length() < maxDistance)
            {
                target = Main.projectile[overrideTarget];
                return true;
            }
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile proj = Main.projectile[i];
                float distance = (proj.Center - position).Length();
                if (!(distance < maxDistance) || !proj.active || proj.whoAmI == projectile.whoAmI || !Collision.CanHit(position, 0, 0, proj.Center, 0, 0) && !ignoreTiles)
                    continue;

                if (type != 1 && proj.type != type)
                    continue;

                target = proj;
                foundTarget = true;
                maxDistance = (target.Center - position).Length();
            }

            return foundTarget;
        }
        //used by minions to give each minion of the same type a unique identifier so they don't stack
        public static int MinionHordeIdentity(Projectile projectile)
        {
            int identity = 0;
            for (int p = 0; p < 1000; p++)
            {
                if (!Main.projectile[p].active || Main.projectile[p].type != projectile.type ||
                    Main.projectile[p].owner != projectile.owner)
                    continue;

                if (projectile.whoAmI == p)
                    break;

                identity++;
            }

            return identity;
        }

        public static Player GetClosestPlayer(Vector2 position, int width, int height) => Main.player[Player.FindClosest(position, width, height)];

        public static Player GetClosestPlayer(Point tileCoords, int width, int height) => Main.player[Player.FindClosest(tileCoords.ToWorldCoordinates(), width, height)];

        public static Player GetClosestPlayer(Point16 tileCoords, int width, int height) => Main.player[Player.FindClosest(tileCoords.ToWorldCoordinates(), width, height)];

        public static Item CurrentItem(this Player player) => Main.mouseItem.type == ItemID.None ? player.inventory[player.selectedItem] : Main.mouseItem;

        public static void WorldGen_ShakeTree(int i, int j) => typeof(WorldGen).InvokeMethod("ShakeTree", parameters: [i, j]);

        public static int WorldGen_numTreeShakes
        {
            get => typeof(WorldGen).GetFieldValue<int>("numTreeShakes");
            set => typeof(WorldGen).SetFieldValue("numTreeShakes", value);
        }

        public static int WorldGen_maxTreeShakes
        {
            get => typeof(WorldGen).GetFieldValue<int>("maxTreeShakes");
            set => typeof(WorldGen).SetFieldValue("maxTreeShakes", value);
        }

        public static (int[] treeShakeX, int[] treeShakeY) WorldGen_treeShakeXY
            => (typeof(WorldGen).GetFieldValue<int[]>("treeShakeX"), typeof(WorldGen).GetFieldValue<int[]>("treeShakeY"));

        public static string NumberSuffix(int num)
        {
            string end = "th";
            if (num == 3)
                end = "rd";
            else if (num == 2)
                end = "nd";
            else if (num == 1)
                end = "st";
            return end;
        }

        public static void SlowRotation(this ref float currentRotation, float targetAngle, float speed)
        {
            float actDirection = new Vector2((float)Math.Cos(currentRotation), (float)Math.Sin(currentRotation))
                .ToRotation();
            targetAngle = new Vector2((float)Math.Cos(targetAngle), (float)Math.Sin(targetAngle)).ToRotation();

            int f;
            //this makes f 1 or -1 to rotate the shorter distance
            if (Math.Abs(actDirection - targetAngle) > Math.PI)
            {
                f = -1;
            }
            else
            {
                f = 1;
            }

            if (actDirection <= targetAngle + speed * 2 && actDirection >= targetAngle - speed * 2)
            {
                actDirection = targetAngle;
            }
            else if (actDirection <= targetAngle)
            {
                actDirection += speed * f;
            }
            else if (actDirection >= targetAngle)
            {
                actDirection -= speed * f;
            }

            actDirection = new Vector2((float)Math.Cos(actDirection), (float)Math.Sin(actDirection)).ToRotation();
            currentRotation = actDirection;
        }

        public static float AngularDifference(float angle1, float angle2)
        {
            angle1 = PolarVector(1f, angle1).ToRotation();
            angle2 = PolarVector(1f, angle2).ToRotation();
            if (Math.Abs(angle1 - angle2) > Math.PI)
            {
                return (float)Math.PI * 2 - Math.Abs(angle1 - angle2);
            }

            return Math.Abs(angle1 - angle2);
        }

        private static float X(float t,
            float x0, float x1, float x2, float x3)
        {
            return (float)(
                x0 * Math.Pow(1 - t, 3) +
                x1 * 3 * t * Math.Pow(1 - t, 2) +
                x2 * 3 * Math.Pow(t, 2) * (1 - t) +
                x3 * Math.Pow(t, 3)
            );
        }

        private static float Y(float t,
            float y0, float y1, float y2, float y3)
        {
            return (float)(
                y0 * Math.Pow(1 - t, 3) +
                y1 * 3 * t * Math.Pow(1 - t, 2) +
                y2 * 3 * Math.Pow(t, 2) * (1 - t) +
                y3 * Math.Pow(t, 3)
            );
        }

        public static void DrawBezier(SpriteBatch spriteBatch, Texture2D texture, string glowMaskTexture,
            Color drawColor, Vector2 startingPos, Vector2 endPoints, Vector2 c1, Vector2 c2, float chainsPerUse,
            float rotDis, bool tileLighting = false)
        {
            for (float i = 0; i <= 1; i += chainsPerUse)
            {
                if (i == 0)
                    continue;

                Vector2 distBetween = new(X(i, startingPos.X, c1.X, c2.X, endPoints.X) - X(i - chainsPerUse, startingPos.X, c1.X, c2.X, endPoints.X),
                    Y(i, startingPos.Y, c1.Y, c2.Y, endPoints.Y) - Y(i - chainsPerUse, startingPos.Y, c1.Y, c2.Y, endPoints.Y));
                float projTrueRotation = distBetween.ToRotation() - (float)Math.PI / 2 + rotDis;

                Vector2 position = new(X(i, startingPos.X, c1.X, c2.X, endPoints.X), Y(i, startingPos.Y, c1.Y, c2.Y, endPoints.Y));

                if (tileLighting)
                    drawColor = Lighting.GetColor((int)position.X / 16, (int)position.Y / 16);

                spriteBatch.Draw(texture, position - Main.screenPosition, new Rectangle(0, 0, texture.Width, texture.Height), drawColor, projTrueRotation, new Vector2(texture.Width * 0.5f, texture.Height * 0.5f), 1, SpriteEffects.None, 0f);
            }
        }

        public static Vector2 GetPerfectArcVel(Vector2 startingPos, Vector2 targetPos, float gravity, float speed, bool useHigherAngle = false)
        {
            //Start by getting the desired end point relative to the starting point, and the rotation to that end point
            Vector2 distToTravel = targetPos - startingPos;
            float angle = distToTravel.ToRotation();

            while (true)
            {
                float finalX = Math.Abs(distToTravel.X);
                float finalY = distToTravel.Y;

                //The function below is written assuming a x distance to travel above 0- If it is zero, just return an angle either directly up or down based on the target point
                if (finalX == 0 || float.IsNaN(finalX))
                {
                    angle = finalY >= 0 ? MathHelper.PiOver2 : -MathHelper.PiOver2;
                    break;
                }

                float quadFormulaB = 2 * (float)Math.Pow(speed, 2) / (gravity * finalX);
                float quadFormulaC = 1 - quadFormulaB / finalX * finalY;

                //Check if the projectile can even reach the target, if not, move the target closer until it can
                if (QuadFormulaSolvable(1, quadFormulaB, quadFormulaC))
                {
                    float[] tanTheta = SolveQuadraticFormula(1, quadFormulaB, quadFormulaC);
                    float[] theta = [(float)Math.Atan(tanTheta[0]), (float)Math.Atan(tanTheta[1])];

                    //Flip the angle horizontally if the original trajectory was to the left
                    if (distToTravel.X < 0)
                        for (int i = 0; i < theta.Length; i++)
                            theta[i] = FlipAngle(theta[i]);

                    //Choose the angle that's closer to the original angle
                    if (Math.Abs(AngleDistance(angle, theta[0])) > Math.Abs(AngleDistance(angle, theta[1])))
                        angle = useHigherAngle ? theta[0] : theta[1];
                    else
                        angle = useHigherAngle ? theta[1] : theta[0];

                    break;
                }

                float distanceDecrease = 10;
                distToTravel -= distanceDecrease * Vector2.Normalize(distToTravel);
            }

            return Vector2.UnitX.RotatedBy(angle) * speed;
        }

        public static Vector2 GetArcVel(Vector2 startingPos, Vector2 targetPos, float gravity, float? minArcHeight = null, float? maxArcHeight = null, float? maxXvel = null, float? heightabovetarget = null, float downwardsYVelMult = 1f)
        {
            Vector2 DistanceToTravel = targetPos - startingPos;
            float MaxHeight = DistanceToTravel.Y - (heightabovetarget ?? 0);
            if (minArcHeight != null)
                MaxHeight = Math.Min(MaxHeight, -(float)minArcHeight);

            if (maxArcHeight != null)
                MaxHeight = Math.Max(MaxHeight, -(float)maxArcHeight);

            float TravelTime;
            float neededYvel;
            if (MaxHeight <= 0)
            {
                neededYvel = -(float)Math.Sqrt(-2 * gravity * MaxHeight);
                TravelTime = (float)Math.Sqrt(-2 * MaxHeight / gravity) + (float)Math.Sqrt(2 * Math.Max(DistanceToTravel.Y - MaxHeight, 0) / gravity); //time up, then time down
            }

            else
            {
                neededYvel = Vector2.Normalize(DistanceToTravel).Y * downwardsYVelMult;
                TravelTime = (-neededYvel + (float)Math.Sqrt(Math.Pow(neededYvel, 2) - (4 * -DistanceToTravel.Y * gravity / 2))) / (gravity); //time down
            }

            if (maxXvel != null)
                return new Vector2(MathHelper.Clamp(DistanceToTravel.X / TravelTime, -(float)maxXvel, (float)maxXvel), neededYvel);

            return new Vector2(DistanceToTravel.X / TravelTime, neededYvel);
        }

        public static Vector2 GetArcVel(this Entity ent, Vector2 targetPos, float gravity, float? minArcHeight = null, float? maxArcHeight = null, float? maxXvel = null, float? heightabovetarget = null, float downwardsYVelMult = 1f) => GetArcVel(ent.Center, targetPos, gravity, minArcHeight, maxArcHeight, maxXvel, heightabovetarget, downwardsYVelMult);

        public static Vector2 GetPerfectArcVel(this Entity ent, Vector2 targetPos, float gravity, float speed, bool useHigherAngle = false) => GetPerfectArcVel(ent.Center, targetPos, gravity, speed, useHigherAngle);

        /// <summary>
        /// Solves the quadratic formula using the inputted variables as the A, B, and C variables in the equation. Returns two floats, one being the square root being added, and the other being the square root being subtracted.
        /// </summary>
        /// <param name="quadFormulaA"></param>
        /// <param name="quadFormulaB"></param>
        /// <param name="quadFormulaC"></param>
        /// <returns></returns>
        private static float[] SolveQuadraticFormula(float quadFormulaA, float quadFormulaB, float quadFormulaC)
        {
            //To make the formula more readable
            float quadFormulaSqrt = (float)Math.Sqrt(QuadFormulaUnderSquareRoot(quadFormulaA, quadFormulaB, quadFormulaC));
            float twoA = 2 * quadFormulaA;

            float addSqrt = (-quadFormulaB + quadFormulaSqrt) / twoA;
            float subtractSqrt = (-quadFormulaB - quadFormulaSqrt) / twoA;
            return [addSqrt, subtractSqrt];
        }

        /// <summary>
        /// Checks if the quadratic formula has any real solutions by seeing if the section underneath the square root would be equal to or above zero.
        /// </summary>
        /// <param name="quadFormulaA"></param>
        /// <param name="quadFormulaB"></param>
        /// <param name="quadFormulaC"></param>
        /// <returns></returns>
        private static bool QuadFormulaSolvable(float quadFormulaA, float quadFormulaB, float quadFormulaC) => QuadFormulaUnderSquareRoot(quadFormulaA, quadFormulaB, quadFormulaC) >= 0;

        private static float QuadFormulaUnderSquareRoot(float quadFormulaA, float quadFormulaB, float quadFormulaC) => (float)Math.Pow(quadFormulaB, 2) - 4 * quadFormulaA * quadFormulaC;

        private static float AngleDistance(float angleA, float angleB) => MathHelper.WrapAngle(angleA - angleB);

        private static float FlipAngle(float curAngle)
        {
            curAngle -= AngleDistance(curAngle, MathHelper.PiOver2) * 2;
            curAngle = MathHelper.WrapAngle(curAngle);

            return curAngle;
        }

        public static bool BossActive(bool fromThisMod = false)
        {
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (!npc.active || !npc.boss)
                    continue;

                if (fromThisMod)
                    return npc.ModNPC?.Mod is Redemption;
                return true;
            }
            return false;
        }
        public static bool HeldItemCrit(this Projectile projectile)
        {
            Player player = Main.player[projectile.owner];
            float critChance = player.HeldItem.crit + player.GetTotalCritChance(projectile.DamageType);
            ItemLoader.ModifyWeaponCrit(player.HeldItem, player, ref critChance);
            PlayerLoader.ModifyWeaponCrit(player, player.HeldItem, ref critChance);
            if (critChance >= 100 || Main.rand.Next(1, 101) <= critChance)
                return true;
            return false;
        }
        public static Vector2 RandAreaInEntity(this Entity entity)
        {
            return entity.position + new Vector2(Main.rand.Next(0, entity.width), Main.rand.Next(0, entity.height));
        }

        public static float GradToRad(float grad) => grad * (float)Math.PI / 180.0f;

        public static Vector2 RandomPosition(Vector2 pos1, Vector2 pos2) =>
            new(Main.rand.Next((int)pos1.X, (int)pos2.X) + 1, Main.rand.Next((int)pos1.Y, (int)pos2.Y) + 1);

        public static int GetNearestAlivePlayer(this NPC npc)
        {
            float nearestPlayerDist = 4815162342f;
            int nearestPlayer = -1;

            foreach (Player player in Main.player)
            {
                if (!player.active || !(player.Distance(npc.Center) < nearestPlayerDist))
                    continue;

                nearestPlayerDist = player.Distance(npc.Center);
                nearestPlayer = player.whoAmI;
            }

            return nearestPlayer;
        }

        public static int GetNearestAlivePlayer(this Projectile projectile)
        {
            float nearestPlayerDist = 4815162342f;
            int nearestPlayer = -1;
            foreach (Player player in Main.player)
            {
                if (!(player.Distance(projectile.Center) < nearestPlayerDist) || !player.active)
                    continue;

                nearestPlayerDist = player.Distance(projectile.Center);
                nearestPlayer = player.whoAmI;
            }

            return nearestPlayer;
        }

        public static Vector2 GetNearestAlivePlayerVector(this NPC npc)
        {
            float nearestPlayerDist = 4815162342f;
            Vector2 nearestPlayer = Vector2.Zero;

            foreach (Player player in Main.player)
            {
                if (!(player.Distance(npc.Center) < nearestPlayerDist) || !player.active)
                    continue;

                nearestPlayerDist = player.Distance(npc.Center);
                nearestPlayer = player.Center;
            }

            return nearestPlayer;
        }

        public static Vector2 VelocityFptp(Vector2 pos1, Vector2 pos2, float speed)
        {
            Vector2 move = pos2 - pos1;
            return move * (speed / (float)Math.Sqrt(move.X * move.X + move.Y * move.Y));
        }

        public static float RadToGrad(float rad) => rad * 180.0f / (float)Math.PI;

        public static int GetNearestNPC(Vector2 point, bool friendly = false, bool noBoss = false, bool canBeChasedBy = false)
        {
            float nearestNPCDist = -1;
            int nearestNPC = -1;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (!npc.active)
                    continue;

                if (noBoss && npc.boss)
                    continue;

                if (canBeChasedBy && !npc.CanBeChasedBy())
                    continue;

                if (!friendly && (npc.friendly || npc.lifeMax <= 5))
                    continue;

                if (nearestNPCDist != -1 && !(npc.Distance(point) < nearestNPCDist))
                    continue;

                nearestNPCDist = npc.Distance(point);
                nearestNPC = npc.whoAmI;
            }

            return nearestNPC;
        }
        public static int GetNearestNPC(NPC searcher, Vector2 point, bool friendly = false, bool noBoss = false, bool canBeChasedBy = false)
        {
            float nearestNPCDist = -1;
            int nearestNPC = -1;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (!npc.active || i == searcher.whoAmI)
                    continue;

                if (noBoss && npc.boss)
                    continue;

                if (canBeChasedBy && !npc.CanBeChasedBy())
                    continue;

                if (!friendly && (npc.friendly || npc.lifeMax <= 5))
                    continue;

                if (nearestNPCDist != -1 && !(npc.Distance(point) < nearestNPCDist))
                    continue;

                nearestNPCDist = npc.Distance(point);
                nearestNPC = npc.whoAmI;
            }

            return nearestNPC;
        }

        public static int GetNearestPlayer(Vector2 point, bool alive = false)
        {
            float nearestPlayerDist = -1;
            int nearestPlayer = -1;

            foreach (Player player in Main.player)
            {
                if (alive && (!player.active || player.dead))
                    continue;

                if (nearestPlayerDist != -1 && !(player.Distance(point) < nearestPlayerDist))
                    continue;

                nearestPlayerDist = player.Distance(point);
                nearestPlayer = player.whoAmI;
            }

            return nearestPlayer;
        }
        public static int GetNearestProj(Vector2 point, bool friendly = false, int type = -1)
        {
            float nearestProjDist = -1;
            int nearestProj = -1;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile proj = Main.projectile[i];
                if (!proj.active)
                    continue;

                if (type != -1 && proj.type != type)
                    continue;

                if (!friendly && proj.friendly)
                    continue;

                if (nearestProjDist != -1 && !(proj.Distance(point) < nearestProjDist))
                    continue;

                nearestProjDist = proj.Distance(point);
                nearestProj = proj.whoAmI;
            }

            return nearestProj;
        }
        public static Vector2 VelocityToPoint(Vector2 a, Vector2 b, float speed)
        {
            Vector2 move = b - a;
            return move * (speed / (float)Math.Sqrt(move.X * move.X + move.Y * move.Y));
        }

        public static Vector2 RandomPointInArea(Vector2 a, Vector2 b) =>
            new(Main.rand.Next((int)a.X, (int)b.X) + 1, Main.rand.Next((int)a.Y, (int)b.Y) + 1);

        public static Vector2 RandomPointInArea(Rectangle area) =>
            area.TopLeft() + new Vector2(Main.rand.Next(area.Width) + 1, Main.rand.Next(area.Height) + 1);

        public static float RotateBetween2Points(Vector2 a, Vector2 b) => (float)Math.Atan2(a.Y - b.Y, a.X - b.X);

        public static Vector2 CenterPoint(Vector2 a, Vector2 b) => new((a.X + b.X) / 2.0f, (a.Y + b.Y) / 2.0f);

        public static Vector2 PolarPos(Vector2 point, float distance, float angle, int xOffset = 0, int yOffset = 0)
        {
            Vector2 returnedValue = new()
            {
                X = distance * (float)Math.Sin(RadToGrad(angle)) + point.X + xOffset,
                Y = distance * (float)Math.Cos(RadToGrad(angle)) + point.Y + yOffset
            };

            return returnedValue;
        }

        public static bool Chance(float chance) => Main.rand.NextFloat() <= chance;
        public static bool GenChance(float chance) => WorldGen.genRand.NextFloat() <= chance;

        public static Vector2 SmoothFromTo(Vector2 from, Vector2 to, float smooth = 60f) => from + (to - from) / smooth;

        public static float DistortFloat(float @float, float percent)
        {
            float distortNumber = @float * percent;
            int counter = 0;

            while (distortNumber.ToString(CultureInfo.InvariantCulture).Split(',').Length > 1)
            {
                distortNumber *= 10;
                counter++;
            }

            return @float + Main.rand.Next(0, (int)distortNumber + 1) / (float)Math.Pow(10, counter) *
                (Main.rand.NextBool(2) ? -1 : 1);
        }

        public static Vector2 FoundPosition(Vector2 tilePos)
        {
            Vector2 screen = new(Main.screenWidth / 2f, Main.screenHeight / 2f);
            Vector2 fullScreen = tilePos - Main.mapFullscreenPos;
            fullScreen *= Main.mapFullscreenScale / 16;
            fullScreen = fullScreen * 16 + screen;
            Vector2 draw = new((int)fullScreen.X, (int)fullScreen.Y);
            return draw;
        }

        public static void MoveTowards(this NPC npc, Vector2 playerTarget, float speed, float turnResistance)
        {
            Vector2 move = playerTarget - npc.Center;
            float length = move.Length();

            if (length > speed)
                move *= speed / length;

            move = (npc.velocity * turnResistance + move) / (turnResistance + 1f);
            length = move.Length();

            if (length > speed)
                move *= speed / length;

            npc.velocity = move;
        }

        public static bool NextBool(this UnifiedRandom rand, int chance, int total) => rand.Next(total) < chance;

        public static Vector2 Spread(float xy) => new(Main.rand.NextFloat(-xy, xy), Main.rand.NextFloat(-xy, xy));

        public static Vector2 Spread(float min, float max)
        {
            float x = Main.rand.NextFloat(max) * (Main.rand.NextBool() ? 1 : -1);
            float y = Main.rand.NextFloat(max) * (Main.rand.NextBool() ? 1 : -1);
            while (MathF.Abs(x) < min && MathF.Abs(y) < min)
            {
                x = Main.rand.NextFloat(max) * (Main.rand.NextBool() ? 1 : -1);
                y = Main.rand.NextFloat(max) * (Main.rand.NextBool() ? 1 : -1);
            }
            return new(x, y);
        }

        public static Vector2 SpreadUp(float xy) => new(Main.rand.NextFloat(-xy, xy), Main.rand.NextFloat(-xy, 0));

        public static void CreateDust(Player player, int dust, int count)
        {
            for (int i = 0; i < count; i++)
                Dust.NewDust(player.position, player.width, player.height / 2, dust);
        }

        public static Vector2 RotateVector(Vector2 origin, Vector2 vecToRot, float rot) =>
            new((float)(Math.Cos(rot) * (vecToRot.X - (double)origin.X) -
                         Math.Sin(rot) * (vecToRot.Y - (double)origin.Y)) +
                origin.X, (float)(Math.Sin(rot) * (vecToRot.X - (double)origin.X) +
                                   Math.Cos(rot) * (vecToRot.Y - (double)origin.Y)) + origin.Y);

        public static bool Contains(this Rectangle rect, Vector2 pos) => rect.Contains((int)pos.X, (int)pos.Y);

        public static bool AnyProjectiles(int type)
        {
            for (int i = 0; i < Main.maxProjectiles; i++)
                if (Main.projectile[i].active && Main.projectile[i].type == type)
                    return true;

            return false;
        }

        public static int CountProjectiles(int type)
        {
            int p = 0;

            foreach (Projectile proj in Main.ActiveProjectiles)
                if (proj.type == type)
                    p++;

            return p;
        }

        public static Vector2 GetOrigin(Texture2D tex, int frames = 1)
        {
            return new(tex.Width / 2f, tex.Height / frames / 2);
        }

        public static Vector2 GetOrigin(Rectangle rect, int frames = 1)
        {
            return new(rect.Width / 2f, rect.Height / frames / 2f);
        }

        public static void ProjectileExplosion(IEntitySource source, Vector2 pos, float startAngle, int streams,
            int type, int damage, float projSpeed, float ai0 = 0, float ai1 = 0)
        {
            float currentAngle = startAngle;
            SoundEngine.PlaySound(SoundID.Item27, pos);

            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            for (int i = 0; i < streams; ++i)
            {
                Vector2 direction = Vector2.Normalize(new Vector2(1, 1))
                    .RotatedBy(MathHelper.ToRadians(360 / streams * i + currentAngle));
                direction.X *= projSpeed;
                direction.Y *= projSpeed;
                int proj = Projectile.NewProjectile(source, pos.X, pos.Y, direction.X, direction.Y, type, damage,
                    0f, Main.myPlayer, ai0, ai1);
                Main.projectile[proj].Center = pos;
            }
        }

        public static bool ZephosActive()
        {
            return Terraria.NPC.AnyNPCs(NPCType<Zephos>());
        }
        public static bool DaerelActive()
        {
            return Terraria.NPC.AnyNPCs(NPCType<Daerel>());
        }
        public static bool TBotActive()
        {
            return Terraria.NPC.AnyNPCs(NPCType<TBot>());
        }
        public static bool WayfarerActive()
        {
            return ZephosActive() || DaerelActive();
        }

        public static bool CanTarget(Projectile proj, Entity codable, Vector2 startPos, int maxDistToAttack = 800)
        {
            if (codable is NPC npc)
            {
                return npc.active && npc.life > 0 && !npc.friendly && !npc.dontTakeDamage && npc.lifeMax > 5 && Vector2.Distance(startPos, npc.Center) < maxDistToAttack && Math.Abs(npc.Center.Y - startPos.Y) < (16f * (5 - 1)) && (BaseUtility.CanHit(proj.Hitbox, npc.Hitbox) || BaseUtility.CanHit(Main.player[proj.owner].Hitbox, npc.Hitbox));
            }
            return false;
        }

        public static bool PlayerDead(this NPC npc)
        {
            if (npc.HasPlayerTarget && !npc.HasValidTarget)
                return true;
            return false;
        }
        /// <summary>
        /// For spawning NPCs from NPCs without any extra stuff.
        /// </summary>
        public static int SpawnNPC(IEntitySource source, int posX, int posY, int npcType, float ai0 = 0, float ai1 = 0, float ai2 = 0,
            float ai3 = 0, int target = 255)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
                return NPC.NewNPC(source, posX, posY, npcType, 0, ai0, ai1, ai2, ai3, target);
            return -1;
        }
        public static void NPCRadiusDamage(NPC damager, int radius, Entity hitter, int damage, float knockBack, int immuneTime = 20)
        {
            foreach (NPC target in Main.ActiveNPCs)
            {
                if ((hitter is Projectile proj && target.immune[proj.owner] > 0) || hitter.Distance(target.Center) > radius)
                    continue;

                ModRedeNPC redeNPC = null;
                if (damager != null && target.WhoAmIToTargettingIndex != damager.target)
                {
                    if (!damager.IsRedeNPC(ref redeNPC) || !redeNPC.SpecialNPCTargets(target) || redeNPC.BlacklistNPCTargets(target))
                        continue;
                }

                if (hitter is Projectile proj2)
                    target.immune[proj2.owner] = immuneTime;
                int hitDirection = target.RightOfDir(hitter);
                BaseAI.DamageNPC(target, damage, knockBack, hitDirection, hitter, crit: hitter is Projectile proj3 && proj3.HeldItemCrit());
            }
        }
        public static void NPCRadiusDamage(Vector2 origin, int radius, Entity hitter, int damage, float knockBack, int critChance, int immuneTime = 10, bool useIdStaticImmunity = true)
        {
            foreach (NPC target in Main.ActiveNPCs)
            {
                if (!target.CanBeChasedBy() && target.type != NPCID.TargetDummy && target.type != NPCType<LostSoulNPC>() && target.type != NPCType<ShadesoulNPC>())
                    continue;

                if (hitter is Projectile proj && (target.immune[proj.owner] > 0 || proj.localNPCImmunity[target.whoAmI] > 0 || !MiscHelper.CheckCircularCollision(origin, radius / 2, target.Hitbox)))
                    continue;

                if (hitter is Projectile proj2)
                {
                    if (useIdStaticImmunity)
                    {
                        target.immune[proj2.owner] = immuneTime;
                    }
                    else
                    {
                        target.immune[proj2.owner] = 0;
                        proj2.localNPCImmunity[target.whoAmI] = immuneTime;
                    }
                }
                int hitDirection = target.RightOfDir(hitter);
                BaseAI.DamageNPC(target, damage, knockBack, hitDirection, hitter, crit: critChance >= Main.rand.Next(1, 101));
            }
        }
        public static void PlayerRadiusDamage(int radius, Entity hitter, int damage, float knockBack)
        {
            foreach (Player target in Main.ActivePlayers)
            {
                if (target.dead)
                    continue;

                if (hitter.Distance(target.Center) > radius)
                    continue;

                int hitDirection = target.RightOfDir(hitter);
                BaseAI.DamagePlayer(target, damage, knockBack, hitDirection, hitter);
            }
        }
        public static void PlayerRadiusDamage(int radius, Vector2 hitterPos, Entity hitter, int damage, float knockBack)
        {
            foreach (Player target in Main.ActivePlayers)
            {
                if (target.dead)
                    continue;

                if (hitterPos.Distance(target.Center) > radius)
                    continue;

                int hitDirection = target.Center.RightOfDir(hitterPos);
                BaseAI.DamagePlayer(target, damage, knockBack, hitDirection, hitter);
            }
        }
        public static void PlayerRadiusDamage(Rectangle radius, Entity hitter, int damage, float knockBack)
        {
            foreach (Player target in Main.ActivePlayers)
            {
                if (target.dead)
                    continue;

                if (!target.Hitbox.Intersects(radius))
                    continue;

                int hitDirection = target.RightOfDir(hitter);
                BaseAI.DamagePlayer(target, damage, knockBack, hitDirection, hitter);
            }
        }

        public static void InvokeOnMainThread(Action action)
        {
            if (!AssetRepository.IsMainThread)
            {
                ManualResetEvent evt = new(false);

                Main.QueueMainThreadAction(() =>
                {
                    action();
                    evt.Set();
                });

                evt.WaitOne();
            }
            else
                action();
        }

        /// <summary>
        /// <br> Displays floating text above all players. </br>
        /// <br> Can be called on clients or servers, you must make sure that only one of them calls it.</br>
        /// <br> <paramref name="dramatic"/> and <paramref name="dot"/> are NOT synced if called on server. </br>
        /// </summary>
        public static void FloatingTextAllPlayers(string text, Color textColor, bool dramatic = true, bool dot = false)
        {
            if (Main.netMode == NetmodeID.Server)
            {
                for (int i = 0; i < Main.maxPlayers; i++)
                {
                    Player player = Main.player[i];

                    if (!player.active || player.dead)
                        continue;

                    NetMessage.SendData(MessageID.CombatTextString, text: NetworkText.FromLiteral(text), number: (int)textColor.PackedValue, number2: player.position.X, number3: player.position.Y);
                }
            }
            else if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                for (int i = 0; i < Main.maxPlayers; i++)
                {
                    Player player = Main.player[i];

                    if (!player.active || player.dead)
                        continue;

                    CombatText.NewText(player.getRect(), textColor, text, dramatic, dot);
                }
            }
            else if (Main.netMode == NetmodeID.SinglePlayer)
            {
                CombatText.NewText(Main.LocalPlayer.getRect(), textColor, text, dramatic, dot);
            }
        }
        public static void TestHitbox(Rectangle rect, int time = 1)
        {
            for (int i = 0; i < 5; i++)
            {
                RedeParticleManager.CreateAdditiveGlowParticle(new(rect.X, rect.Y), Vector2.Zero, Vector2.One * 0.2f, Color.White, time);
                RedeParticleManager.CreateAdditiveGlowParticle(new(rect.X + rect.Width, rect.Y), Vector2.Zero, Vector2.One * 0.2f, Color.White, time);
                RedeParticleManager.CreateAdditiveGlowParticle(new(rect.X, rect.Y + rect.Height), Vector2.Zero, Vector2.One * 0.2f, Color.White, time);
                RedeParticleManager.CreateAdditiveGlowParticle(new(rect.X + rect.Width, rect.Y + rect.Height), Vector2.Zero, Vector2.One * 0.2f, Color.White, time);
            }
        }
    }
    public static class NPCHelper
    {
        #region NPC Methods
        public static int GetVisionRange(this NPC npc) => (int)(npc.Redemption().visionRange * npc.Redemption().statVision);
        public static int GetVisionRange(this NPC npc, Player target) => (int)(npc.GetVisionRange() * (target is null || !target.active || target.dead ? 1 : target.RedemptionPlayerBuff().Visibility));
        public static int HostileProjDamageMultiplier()
        {
            int multi = 2;
            if (Main.expertMode)
                multi *= Main.masterMode ? 3 : 2;
            return multi;
        }
        public static int HostileProjDamage(int damage)
        {
            damage /= 2;
            if (Main.expertMode)
                damage /= Main.masterMode ? 3 : 2;
            return damage;
        }
        public static int HostileProjDamageInc(int damage)
        {
            damage *= 2;
            return damage;
        }
        /// <summary>
        /// For methods that have 'this NPC npc', instead of doing RedeHelper.Shoot(), you can do NPC.Shoot() instead.
        /// </summary>
        public static void Shoot(this NPC npc, Vector2 position, int projType, int damage, Vector2 velocity, SoundStyle sound, float ai0 = 0, float ai1 = 0, float knockback = 4.5f, float ai2 = 0)
        {
            if (!Main.dedServ)
                SoundEngine.PlaySound(sound, npc.position);
            Shoot(npc, position, projType, damage, velocity, ai0, ai1, knockback, ai2);
        }
        public static int Shoot(this NPC npc, Vector2 position, int projType, int damage, Vector2 velocity, float ai0 = 0, float ai1 = 0, float knockback = 4.5f, float ai2 = 0)
        {
            if (!npc.friendly)
            {
                damage /= 2;
                if (Main.expertMode)
                    damage /= Main.masterMode ? 3 : 2;
            }
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                return Projectile.NewProjectile(npc.GetSource_FromAI(), position, velocity, projType, damage, knockback,
                     Main.myPlayer, ai0, ai1, ai2);
            }
            return -1;
        }
        public static void Shoot(this Projectile proj, Vector2 position, int projType, int damage, Vector2 velocity,
            bool playSound, SoundStyle sound, float ai0 = 0, float ai1 = 0)
        {
            if (playSound)
                SoundEngine.PlaySound(sound, proj.position);

            if (proj.owner == Main.myPlayer)
            {
                Projectile.NewProjectile(proj.GetSource_FromThis(), position, velocity, projType, damage / 4, 0,
                    Main.myPlayer, ai0, ai1);
            }
        }

        /// <summary>
        /// A simple Dash method for npcs charging at the player, use npc.Dash(20, false); for example.
        /// </summary>
        public static void Dash(this NPC npc, int speed, bool directional, SoundStyle sound,
            Vector2 target)
        {
            SoundEngine.PlaySound(sound, npc.position);
            if (target == Vector2.Zero && npc.HasPlayerTarget)
            {
                target = Main.player[npc.target].Center;
            }

            if (directional)
            {
                npc.velocity = npc.DirectionTo(target) * speed;
            }
            else
            {
                npc.velocity.X = target.X > npc.Center.X ? speed : -speed;
            }
        }

        /// <summary>
        /// Makes the npc flip to the direction of the player. npc.LookAtPlayer();
        /// </summary>
        public static void LookAtEntity(this NPC npc, Entity target, bool opposite = false)
        {
            if (target == null)
                return;

            int dir = 1;
            if (opposite)
                dir = -1;
            if (target.RightOf(npc))
            {
                npc.spriteDirection = dir;
                npc.direction = dir;
            }
            else
            {
                npc.spriteDirection = -dir;
                npc.direction = -dir;
            }
        }
        public static void LookAtVector(this NPC npc, Vector2 target, bool opposite = false)
        {
            int dir = 1;
            if (opposite)
                dir = -1;
            if (target.RightOf(npc.Center))
            {
                npc.spriteDirection = dir;
                npc.direction = dir;
            }
            else
            {
                npc.spriteDirection = -dir;
                npc.direction = -dir;
            }
        }

        public static void LookAtEntityOnlyDir(this NPC npc, Entity target, bool opposite = false)
        {
            int dir = 1;
            if (opposite)
                dir = -1;
            if (target.RightOf(npc))
                npc.direction = dir;
            else
                npc.direction = -dir;
        }
        public static void LookAtEntityOnlyDirY(this NPC npc, Entity target, bool opposite = false)
        {
            int dir = 1;
            if (opposite)
                dir = -1;
            if (target.Below(npc))
                npc.directionY = dir;
            else
                npc.directionY = -dir;
        }

        public static void LookAtEntity(this Projectile projectile, Entity target, bool opposite = false)
        {
            int dir = 1;
            if (opposite)
                dir = -1;
            if (target.RightOf(projectile))
            {
                projectile.spriteDirection = dir;
                projectile.direction = dir;
            }
            else
            {
                projectile.spriteDirection = -dir;
                projectile.direction = -dir;
            }
        }

        /// <summary>
        /// Makes the npc flip to the direction of it's X velocity. npc.LookByVelocity();
        /// </summary>
        public static void LookByVelocity(this NPC npc, bool opposite = false)
        {
            int dir = 1;
            if (opposite)
                dir = -1;
            if (npc.velocity.X > 0)
            {
                npc.spriteDirection = dir;
                npc.direction = dir;
            }
            else if (npc.velocity.X < 0)
            {
                npc.spriteDirection = -dir;
                npc.direction = -dir;
            }
        }
        public static void LookByVelocity(this Projectile projectile)
        {
            if (projectile.velocity.X > 0)
            {
                projectile.spriteDirection = 1;
                projectile.direction = 1;
            }
            else if (projectile.velocity.X < 0)
            {
                projectile.spriteDirection = -1;
                projectile.direction = -1;
            }
        }

        /// <summary>
        /// Moves the npc to a position without turn resistance. npc.MoveToVector2(new Vector2(player.Center + 100, player.Center - 30), 10);
        /// </summary>
        public static void MoveToVector2(this NPC npc, Vector2 p, float moveSpeed)
        {
            float velMultiplier = 1f;
            Vector2 dist = p - npc.Center;
            float length = dist == Vector2.Zero ? 0f : dist.Length();
            if (length < moveSpeed)
            {
                velMultiplier = MathHelper.Lerp(0f, 1f, length / moveSpeed);
            }

            if (length < 100f)
            {
                moveSpeed *= 0.5f;
            }

            if (length < 50f)
            {
                moveSpeed *= 0.5f;
            }

            npc.velocity = length == 0f ? Vector2.Zero : Vector2.Normalize(dist);
            npc.velocity *= moveSpeed;
            npc.velocity *= velMultiplier;
        }

        public static void MoveToVector2(this Projectile projectile, Vector2 p, float moveSpeed)
        {
            float velMultiplier = 1f;
            Vector2 dist = p - projectile.Center;
            float length = dist == Vector2.Zero ? 0f : dist.Length();
            if (length < moveSpeed)
            {
                velMultiplier = MathHelper.Lerp(0f, 1f, length / moveSpeed);
            }

            if (length < 100f)
            {
                moveSpeed *= 0.5f;
            }

            if (length < 50f)
            {
                moveSpeed *= 0.5f;
            }

            projectile.velocity = length == 0f ? Vector2.Zero : Vector2.Normalize(dist);
            projectile.velocity *= moveSpeed;
            projectile.velocity *= velMultiplier;
        }

        /// <summary>
        /// Moves the npc to a Vector2.
        /// The lower the turnResistance, the less time it takes to adjust direction.
        /// Example: npc.MoveToPlayer(new Vector2(100, 0), 10, 14);
        /// toPlayer makes the vector consider the player.Center for you.
        /// </summary>
        public static void Move(this NPC npc, Vector2 vector, float speed, float turnResistance = 10f,
            bool toPlayer = false, bool reverse = false)
        {
            Vector2 p = Vector2.Zero;
            if (npc.HasPlayerTarget)
                p = Main.player[npc.target].Center;
            Vector2 moveTo = toPlayer ? p + vector : vector;
            Vector2 move = moveTo - npc.Center;
            float magnitude = Magnitude(move);
            if (magnitude > speed)
            {
                move *= speed / magnitude;
            }

            move = ((reverse ? -npc.velocity : npc.velocity) * turnResistance + move) / (turnResistance + 1f);
            magnitude = Magnitude(move);
            if (magnitude > speed)
            {
                move *= speed / magnitude;
            }

            npc.velocity = reverse ? -move : move;
        }

        public static void Move(this Projectile projectile, Vector2 vector, float speed, float turnResistance = 10f,
            bool toPlayer = false, bool reverse = false, float speedMultiplier = 1)
        {
            Player player = Main.player[projectile.owner];
            Vector2 moveTo = toPlayer ? player.Center + vector : vector;
            Vector2 move = moveTo - projectile.Center;
            AdjustMagnitude(ref move, speed, speedMultiplier);

            move = ((reverse ? -projectile.velocity : projectile.velocity) * turnResistance + move) / (turnResistance + 1f);
            AdjustMagnitude(ref move, speed, speedMultiplier);

            projectile.velocity = reverse ? -move : move;
        }
        public static void AdjustedMove(this Entity entity, Vector2 targetPos, bool adjust, float speed, float turnResistance = 10f, float speedMultiplier = 1)
        {
            Vector2 moveTo = targetPos;
            Vector2 move = moveTo - entity.Center;

            if (adjust)
                AdjustMagnitude(ref entity.velocity, speed, speedMultiplier);
            AdjustMagnitude(ref move, speed, speedMultiplier);

            move = (entity.velocity * turnResistance + move) / (turnResistance + 1f);
            AdjustMagnitude(ref move, speed, speedMultiplier);

            entity.velocity = move;
        }
        /// <summary>
        /// Moves projectile to a target position while remaining constant speed.
        /// The lower the responsiveness, the less angle change speed.
        /// </summary>
        public static void UniformMotion(this Projectile proj, Vector2 targetPos, float speed, float responsiveness)
        {
            Vector2 originalDirection = proj.velocity.SafeNormalize(default);
            Vector2 directionToTarget = (targetPos - proj.Center).SafeNormalize(default);
            float angle = directionToTarget.ToRotation() - originalDirection.ToRotation();
            float rotation = MathHelper.WrapAngle(angle);
            originalDirection = originalDirection.RotatedBy(rotation * responsiveness);
            proj.velocity = originalDirection * speed;
        }
        public static void Move(this Player player, Vector2 vector, float speed, float turnResistance = 10f)
        {
            Vector2 moveTo = vector;
            Vector2 move = moveTo - player.Center;
            float magnitude = Magnitude(move);
            if (magnitude > speed)
            {
                move *= speed / magnitude;
            }

            move = (player.velocity * turnResistance + move) / (turnResistance + 1f);
            magnitude = Magnitude(move);
            if (magnitude > speed)
            {
                move *= speed / magnitude;
            }

            player.velocity = move;
        }

        public static void MoveToNPC(this NPC npc, NPC target, Vector2 vector, float speed,
            float turnResistance = 10f)
        {
            Vector2 moveTo = target.Center + vector;
            Vector2 move = moveTo - npc.Center;
            float magnitude = Magnitude(move);
            if (magnitude > speed)
            {
                move *= speed / magnitude;
            }

            move = (npc.velocity * turnResistance + move) / (turnResistance + 1f);
            magnitude = Magnitude(move);
            if (magnitude > speed)
            {
                move *= speed / magnitude;
            }

            npc.velocity = move;
        }

        public static float Magnitude(Vector2 mag) // For the Move code above
        {
            return (float)Math.Sqrt(mag.X * mag.X + mag.Y * mag.Y);
        }
        public static void AdjustMagnitude(ref Vector2 vector, float speed, float speedMultiplier)
        {
            float magnitude = (float)Math.Sqrt(vector.X * vector.X + vector.Y * vector.Y);
            if (magnitude > speed / speedMultiplier)
            {
                vector *= speed / magnitude;
            }
        }

        /// <summary>
        /// Sight method for NPCs.
        /// </summary>
        /// <param name="range">Sets how close the target would need to be before the Sight is true.</param>
        /// <param name="lineOfSight">Sets if Sight can be blocked by the target standing behind tiles.</param>
        /// <param name="facingTarget">Sets if Sight requires the NPC to face the target's direction.</param>
        /// <param name="canSeeHiding">Sets if the enemy can't see invisible players or enemies.</param>
        /// <param name="blind">Sets if the enemy can't see the target if they don't move much.</param>
        /// <param name="moveThreshold">Sets how much velocity is needed before being detectable, use if 'blind' is true.</param>
        public static bool Sight(this NPC npc, Entity codable, float range = -1, bool facingTarget = true,
            bool lineOfSight = false, bool canSeeHiding = false, bool blind = false, float moveThreshold = 2, int headOffset = 0)
        {
            if (codable == null || !codable.active || (codable is Player codablePlayer && codablePlayer.dead))
                return false;

            if (!canSeeHiding)
            {
                if (codable is NPC codableNPC && codableNPC.Redemption().invisible)
                    return false;
                if (codable is Player codablePlayer2 && codablePlayer2.invis)
                    return false;
                if (codable is Projectile codableProj && codableProj.alpha >= 200)
                    return false;
            }
            if (blind && codable.velocity.Length() <= moveThreshold)
                return false;

            if (range >= 0)
            {
                if (npc.DistanceSQ(codable.Center) > range * range)
                    return false;
            }
            if (lineOfSight)
            {
                if (!Collision.CanHit(npc.position - new Vector2(0, headOffset), npc.width, npc.height, codable.position, codable.width, codable.height))
                    return false;
            }
            if (facingTarget)
            {
                if (npc.DistanceSQ(codable.Center) <= (codable.width + 32) * (codable.width + 32))
                    return true;

                return npc.RightOf(codable) && npc.spriteDirection == -1 ||
                       codable.RightOf(npc) && npc.spriteDirection == 1;
            }

            return true;
        }

        public static void Dodge(this NPC npc, Projectile proj, float vel = 6, float jumpVel = 2, float maxJump = 8)
        {
            npc.velocity = RedeHelper.PolarVector(vel, npc.DirectionTo(proj.Center).ToRotation() + (proj.Center.X < npc.Center.X ? MathHelper.PiOver2 : -MathHelper.PiOver2));
            npc.velocity.Y -= jumpVel;
            npc.velocity.Y = MathHelper.Max(-maxJump, npc.velocity.Y);
            if (npc.position.Y > proj.Bottom.Y && (proj.velocity.X > 2 || proj.velocity.X < -2) && proj.velocity.Y <= 1)
            {
                npc.velocity.Y = 1;
                npc.velocity.X = -npc.velocity.X / 2;
            }
        }

        public static void PlatformFallCheck(this NPC npc, ref bool canJump, int yOffset = 12, float playerY = 0)
        {
            if (playerY == 0 && npc.HasPlayerTarget)
                playerY = Main.player[npc.target].Center.Y;
            if (npc.Center.Y + yOffset < playerY)
            {
                canJump = true;
                return;
            }
            canJump = false;
        }

        /// <summary>
        /// Checks for if the npc has any buffs on it.
        /// </summary>
        public static bool NPCHasAnyBuff(this NPC npc)
        {
            for (int i = 0; i < BuffLoader.BuffCount; i++)
            {
                if (npc.HasBuff(i))
                {
                    return true;
                }
            }

            return false;
        }
        public static bool NPCHasAnyDebuff(this NPC npc)
        {
            for (int i = 0; i < BuffLoader.BuffCount; i++)
            {
                if (npc.HasBuff(i) && (Main.debuff[i] || npc.HasBuff(BuffID.BetsysCurse) || npc.HasBuff(BuffID.Daybreak) || npc.HasBuff(BuffID.Frostburn2) || npc.HasBuff(BuffID.OnFire3) || npc.HasBuff(BuffID.ShadowFlame)))
                    return true;
            }
            return false;
        }

        public static Vector2 RunAwayVector(NPC npc, Entity attacker) => new(npc.Center.X + (100 * npc.RightOfDir(attacker)), npc.Center.Y);
        public static Vector2 RunAwayVector(NPC npc, Vector2 attacker) => new(npc.Center.X + (100 * npc.Center.RightOfDir(attacker)), npc.Center.Y);
        /// <summary>
        ///     Makes this NPC horizontally move towards the Player (Take Fighter AI, as an example)
        /// </summary>
        public static void HorizontallyMove(NPC npc, Vector2 vector, float moveInterval, float moveSpeed,
            int maxJumpTilesX, int maxJumpTilesY, bool jumpUpPlatforms, Entity target = null, bool jumpUpToVector = true)
        {
            //if velocity is less than -1 or greater than 1...
            if (npc.velocity.X < -moveSpeed || npc.velocity.X > moveSpeed)
            {
                //...and npc is not falling or jumping, slow down x velocity.
                if (npc.velocity.Y == 0f)
                {
                    npc.velocity *= 0.8f;
                }
                else
                {
                    if ((npc.velocity.X < 0 && RedeHelper.RightOf(vector, npc.Center)) || (npc.velocity.X > 0 && RedeHelper.RightOf(npc.Center, vector)))
                        npc.velocity.X *= 0.95f;
                }
            }
            else if (
                npc.velocity.X < moveSpeed &&
                vector.X > npc.Center.X) //handles movement to the right. Clamps at velMaxX.
            {
                if (npc.confused && !npc.boss)
                {
                    npc.velocity.X -= moveInterval;
                    if (npc.velocity.X < -moveSpeed)
                    {
                        npc.velocity.X = -moveSpeed;
                    }
                }
                else
                {
                    npc.velocity.X += moveInterval;
                    if (npc.velocity.X > moveSpeed)
                    {
                        npc.velocity.X = moveSpeed;
                    }
                }
            }
            else if (
                npc.velocity.X > -moveSpeed &&
                vector.X < npc.Center.X) //handles movement to the left. Clamps at -velMaxX.
            {
                if (npc.confused && !npc.boss)
                {
                    npc.velocity.X += moveInterval;
                    if (npc.velocity.X < moveSpeed)
                    {
                        npc.velocity.X = moveSpeed;
                    }
                }
                else
                {
                    npc.velocity.X -= moveInterval;
                    if (npc.velocity.X < -moveSpeed)
                    {
                        npc.velocity.X = -moveSpeed;
                    }
                }
            }
            BaseAI.WalkupHalfBricks(npc);

            //if there's a solid floor under us...
            if (BaseAI.HitTileOnSide(npc, 3))
            {
                //if the npc's velocity is going in the same direction as the npc's direction...
                if (npc.velocity.X < 0f && npc.direction == -1 || npc.velocity.X > 0f && npc.direction == 1)
                {
                    //...attempt to jump if needed.
                    Vector2 newVec = BaseAI.AttemptJump(npc.position, npc.velocity, npc.width, npc.height,
                        npc.direction, npc.directionY, maxJumpTilesX, maxJumpTilesY, moveSpeed, jumpUpPlatforms, target, jumpUpToVector, vector);
                    if (!npc.noTileCollide)
                    {
                        Collision.StepUp(ref npc.position, ref npc.velocity, npc.width, npc.height, ref npc.stepSpeed,
                            ref npc.gfxOffY);
                        newVec = Collision.TileCollision(npc.position, newVec, npc.width, npc.height);
                        Vector4 slopeVec = Collision.SlopeCollision(npc.position, newVec, npc.width, npc.height);
                        Vector2 slopeVel = new(slopeVec.Z, slopeVec.W);
                        npc.position = new Vector2(slopeVec.X, slopeVec.Y);
                        npc.velocity = slopeVel;
                    }
                    if (npc.velocity != newVec)
                    {
                        npc.velocity = newVec;
                        npc.netUpdate = true;
                    }
                }
            }
        }

        public static Vector2 FindGround(this NPC npc, int range, Func<int, int, bool> canTeleportTo = null)
        {
            int tileX = (int)npc.position.X / 16;
            int tileY = (int)npc.position.Y / 16;
            int teleportCheckCount = 0;
            while (teleportCheckCount < 100)
            {
                teleportCheckCount++;
                int tpTileX = Main.rand.Next(tileX - range, tileX + range);
                int tpTileY = Main.rand.Next(tileY - range, tileY + range);
                for (int tpY = tpTileY; tpY < tileY + range; tpY++)
                {
                    if ((tpY < tileY - 4 || tpY > tileY + 4 || tpTileX < tileX - 4 || tpTileX > tileX + 4) &&
                        (tpY < tileY - 1 || tpY > tileY + 1 || tpTileX < tileX - 1 || tpTileX > tileX + 1) &&
                        Main.tile[tpTileX, tpY].HasUnactuatedTile)
                    {
                        if (canTeleportTo != null && canTeleportTo(tpTileX, tpY) ||
                            Main.tile[tpTileX, tpY - 1].LiquidType != LiquidID.Honey &&
                            (Main.tileSolid[Main.tile[tpTileX, tpY].TileType] || Main.tileSolidTop[Main.tile[tpTileX, tpY].TileType]) &&
                            !Collision.SolidTiles(tpTileX - 1, tpTileX + 1, tpY - 4, tpY - 1))
                        {
                            if (WorldGen.InWorld(tpTileX, tpY))
                                return new Vector2(tpTileX, tpY);
                        }
                    }
                }
            }
            return new Vector2(npc.Center.X, npc.Center.Y) / 16;
        }

        public static Vector2 FindGroundPlayer(this NPC npc, int distFromPlayer, Func<int, int, bool> canTeleportTo = null)
        {
            Player player = Main.LocalPlayer;

            if (npc.ModNPC is ModRedeNPC redeNPC)
                player = redeNPC.GetAnyPlayerTarget();
            else
                player = npc.HasPlayerTarget ? Main.player[npc.target] : Main.LocalPlayer;

            if (player == null)
                return new Vector2(npc.Center.X, npc.Center.Y);

            int playerTileX = (int)player.position.X / 16;
            int playerTileY = (int)player.position.Y / 16;
            int tileX = (int)npc.position.X / 16;
            int tileY = (int)npc.position.Y / 16;
            int teleportCheckCount = 0;

            while (teleportCheckCount < 1000)
            {
                teleportCheckCount++;
                int tpTileX = Main.rand.Next(playerTileX - distFromPlayer, playerTileX + distFromPlayer);
                int tpTileY = Main.rand.Next(playerTileY - distFromPlayer, playerTileY + distFromPlayer);
                for (int tpY = tpTileY; tpY < playerTileY + distFromPlayer; tpY++)
                {
                    if ((tpY < playerTileY - 4 || tpY > playerTileY + 4 || tpTileX < playerTileX - 4 || tpTileX > playerTileX + 4) &&
                        (tpY < tileY - 1 || tpY > tileY + 1 || tpTileX < tileX - 1 || tpTileX > tileX + 1) &&
                        Main.tile[tpTileX, tpY].HasUnactuatedTile)
                    {
                        if (canTeleportTo != null && canTeleportTo(tpTileX, tpY) ||
                            Main.tile[tpTileX, tpY - 1].LiquidType != LiquidID.Honey &&
                            (Main.tileSolid[Main.tile[tpTileX, tpY].TileType] || Main.tileSolidTop[Main.tile[tpTileX, tpY].TileType]) &&
                            !Collision.SolidTiles(tpTileX - 1, tpTileX + 1, tpY - 4, tpY - 1))
                        {
                            return new Vector2(tpTileX, tpY) * 16;
                        }
                    }
                }
            }
            return new Vector2(npc.Center.X, npc.Center.Y);
        }

        public static Vector2 FindGroundVector(this NPC npc, Vector2 vector, int distFromVector, Func<int, int, bool> canTeleportTo = null)
        {
            int vectorX = (int)vector.X / 16;
            int vectorY = (int)vector.Y / 16;
            int tileX = (int)npc.position.X / 16;
            int tileY = (int)npc.position.Y / 16;
            int teleportCheckCount = 0;

            while (teleportCheckCount < 1000)
            {
                teleportCheckCount++;
                int tpTileX = Main.rand.Next(vectorX - distFromVector, vectorX + distFromVector);
                int tpTileY = Main.rand.Next(vectorY - distFromVector, vectorY + distFromVector);
                for (int tpY = tpTileY; tpY < vectorY + distFromVector; tpY++)
                {
                    if ((tpY < vectorY - 4 || tpY > vectorY + 4 || tpTileX < vectorX - 4 || tpTileX > vectorX + 4) &&
                        (tpY < tileY - 1 || tpY > tileY + 1 || tpTileX < tileX - 1 || tpTileX > tileX + 1) &&
                        Framing.GetTileSafely(tpTileX, tpY).HasUnactuatedTile)
                    {
                        if (canTeleportTo != null && canTeleportTo(tpTileX, tpY) ||
                            Main.tile[tpTileX, tpY - 1].LiquidType != LiquidID.Honey &&
                            (Main.tileSolid[Framing.GetTileSafely(tpTileX, tpY).TileType] || Main.tileSolidTop[Framing.GetTileSafely(tpTileX, tpY).TileType]) &&
                            !Collision.SolidTiles(tpTileX - 1, tpTileX + 1, tpY - 4, tpY - 1))
                        {
                            return new Vector2(tpTileX, tpY) * 16;
                        }
                    }
                }
            }
            return new Vector2(npc.Center.X, npc.Center.Y);
        }
        public static Vector2 FindGroundVector(Vector2 vector, int distFromVector, Func<int, int, bool> canTeleportTo = null)
        {
            int vectorX = (int)vector.X / 16;
            int vectorY = (int)vector.Y / 16;
            int teleportCheckCount = 0;

            while (teleportCheckCount < 1000)
            {
                teleportCheckCount++;
                int tpTileX = Main.rand.Next(vectorX - distFromVector, vectorX + distFromVector);
                int tpTileY = Main.rand.Next(vectorY - distFromVector, vectorY + distFromVector);
                for (int tpY = tpTileY; tpY < vectorY + distFromVector; tpY++)
                {
                    if ((tpY < vectorY - 4 || tpY > vectorY + 4 || tpTileX < vectorX - 4 || tpTileX > vectorX + 4) &&
                        Main.tile[tpTileX, tpY].HasUnactuatedTile)
                    {
                        if (canTeleportTo != null && canTeleportTo(tpTileX, tpY) ||
                            Main.tile[tpTileX, tpY - 1].LiquidType != LiquidID.Honey &&
                            (Main.tileSolid[Main.tile[tpTileX, tpY].TileType] || Main.tileSolidTop[Main.tile[tpTileX, tpY].TileType]) &&
                            !Collision.SolidTiles(tpTileX - 1, tpTileX + 1, tpY - 4, tpY - 1))
                        {
                            return new Vector2(tpTileX, tpY) * 16;
                        }
                    }
                }
            }
            return vector;
        }

        public static void DamageAttackers(this NPC npc, float dmgModify = 0, int knockback = 0)
        {
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC target = Main.npc[i];
                if (!target.active || target.whoAmI == npc.whoAmI || target.friendly)
                    continue;

                ModRedeNPC redeNPC = null;
                if (target.WhoAmIToTargettingIndex != npc.target)
                {
                    if (!npc.IsRedeNPC(ref redeNPC) || !redeNPC.SpecialNPCTargets(target) || redeNPC.BlacklistNPCTargets(target))
                        continue;
                }

                if (target.Redemption().immuneToNPC[npc.whoAmI] > 0 || !npc.Hitbox.Intersects(target.Hitbox))
                    continue;

                target.Redemption().immuneToNPC[npc.whoAmI] = 30;
                int hitDirection = npc.RightOfDir(target);
                BaseAI.DamageNPC(target, npc.damage + (int)dmgModify, knockback, hitDirection, npc);
            }
        }
        public static void DamageAnyAttackers(this NPC npc, float dmgModify = 0, int knockback = 0, bool hostileOnly = true)
        {
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC target = Main.npc[i];
                if (!target.active || target.whoAmI == npc.whoAmI)
                    continue;

                if (hostileOnly && target.friendly)
                    continue;

                if (target.Redemption().immuneToNPC[npc.whoAmI] > 0 || !npc.Hitbox.Intersects(target.Hitbox))
                    continue;

                target.Redemption().immuneToNPC[npc.whoAmI] = 30;
                int hitDirection = npc.RightOfDir(target);
                BaseAI.DamageNPC(target, npc.damage + (int)dmgModify, knockback, hitDirection, npc);
            }
        }
        public static void LockMoveRadius(this Entity npc, Player player, int radius = 1000, bool cutsceneLock = true)
        {
            LockMoveRadius(npc.Center, player, radius, cutsceneLock);
        }
        public static void LockMoveRadius(Vector2 npc, Player player, int radius = 1000, bool cutsceneLock = true)
        {
            bool cameraLock = cutsceneLock && RedeConfigClient.Instance.CameraLockDisable;
            if (!cameraLock && npc.Distance(player.Center) > radius)
            {
                if (npc.Distance(player.Center) < radius + 200)
                {
                    Vector2 movement = npc - player.Center;
                    float difference = movement.Length() - radius;
                    movement.Normalize();
                    movement *= difference < 17f ? difference : 17f;
                    player.position += movement;
                }
            }
        }
        public static bool DespawnHandler(this NPC npc, int type = 0, int vel = 2)
        {
            Player player = null;

            if (npc.ModNPC is ModRedeNPC redeNPC)
                player = redeNPC.GetAnyPlayerTarget();
            else
            {
                if (npc.HasPlayerTarget)
                    player = Main.player[npc.target];
            }

            if (player == null)
                return false;
            switch (type)
            {
                default:
                    if (!player.active || player.dead)
                    {
                        npc.TargetClosest(false);
                        player = Main.player[npc.target];
                        if (!player.active || player.dead)
                        {
                            if (type is 1)
                            {
                                npc.alpha += vel;
                                if (npc.alpha >= 255)
                                    npc.active = false;
                            }
                            else if (type is 2)
                                npc.active = false;
                            else
                            {
                                npc.velocity *= 0.96f;
                                npc.velocity.Y -= vel;
                            }
                            if (npc.timeLeft > 10)
                                npc.timeLeft = 10;
                            return true;
                        }
                    }
                    break;
                case 3:
                    if (!player.active || player.dead || !FowlMorningWorld.FowlMorningActive)
                    {
                        npc.TargetClosest(false);
                        player = Main.player[npc.target];
                        if (!player.active || player.dead || !FowlMorningWorld.FowlMorningActive)
                        {
                            npc.alpha += 2;
                            if (npc.alpha >= 255)
                                npc.active = false;
                            if (npc.timeLeft > 10)
                                npc.timeLeft = 10;
                            return true;
                        }
                    }
                    break;
            }
            return false;
        }
        public static bool TargetCheck(this NPC npc, int ID = 0, NPC customTarget = null)
        {
            NPC target;
            if (customTarget == null)
            {
                if (npc.HasPlayerTarget)
                    return npc.Redemption().spiritSummon;

                if (!npc.HasValidTarget)
                    return false;

                target = Main.npc[npc.TranslatedTargetIndex];
            }
            else
                target = customTarget;

            if (!target.active || target.whoAmI == npc.whoAmI || (!npc.Redemption().canTargetDontTakeDamage && target.dontTakeDamage) || target.type == NPCID.OldMan || target.type == NPCID.TargetDummy)
                return true;

            if (npc.ModNPC is ModRedeNPC redeNPC && redeNPC.BlacklistNPCTargets(target))
                return true;

            switch (ID)
            {
                case 1:
                    if (NPCLists.Plantlike.Contains(target.type))
                        return true;
                    break;
                case 2:
                    int gotPlayer = npc.FindClosestPlayer();
                    if (gotPlayer >= 0 && Main.player[gotPlayer].RedemptionPlayerBuff().skeletonFriendly && NPCLists.SkeletonHumanoid.Contains(target.type))
                        return true;
                    break;
                case 3:
                    if (target.type == npc.type || target.type == NPCType<PrototypeSilver>() || target.type == NPCType<SpacePaladin>())
                        return true;
                    break;
                case 4:
                    if (target.type == npc.type || target.ModNPC == npc.ModNPC)
                        return true;
                    break;
                case 5:
                    if (target.type == NPCType<KeeperSpirit>() || target.type == NPCType<Keeper>())
                        return true;
                    break;
                case 6:
                    if (target.type == npc.type || target.ModNPC == npc.ModNPC || !NPCLists.Demon.Contains(target.type))
                        return true;
                    break;
                case 7:
                    if (target.friendly && target.life < target.lifeMax)
                        return true;
                    break;
                case 8:
                    if (target.lifeMax <= 5)
                        return true;
                    break;
                case 9:
                    if (target.type == npc.type || target.ModNPC == npc.ModNPC || target.type == NPCType<HikariteGem>())
                        return true;
                    if (!npc.friendly && !NPCLists.Demon.Contains(target.type))
                        return true;
                    break;
                case 10:
                    if (target.type != NPCType<AnglonTemplar_DHN>() && target.type != NPCType<TemplarPriest>())
                        return true;
                    break;
                case 11:
                    if (!NPCLists.Undead.Contains(target.type) && !NPCLists.Skeleton.Contains(target.type) && !NPCLists.Demon.Contains(target.type))
                        return true;
                    break;
            }
            return false;
        }
        public static bool ThreatenedCheck(this NPC npc, ref int runCD, int runCDNum = 180, int ID = 0, int deaggroDist = 1400)
        {
            if (!npc.HasValidTarget)
                return true;
            if (npc.TargetCheck(ID) || npc.PlayerDead() || npc.DistanceSQ(npc.GetTargetData().Center) > deaggroDist * deaggroDist || runCD > runCDNum)
            {
                npc.target = -1;
                return true;
            }
            return false;
        }
        public static Color ColorTintedAndOpacity(this NPC npc, Color color) => npc.GetAlpha(npc.GetNPCColorTintedByBuffs(color)) * npc.Opacity;

        public static float TownNPCDamageMultiplier()
        {
            float dmgInc = 1f;
            if (NPC.combatBookWasUsed)
                dmgInc += 0.2f;
            if (NPC.combatBookVolumeTwoWasUsed)
                dmgInc += 0.2f;
            if (NPC.downedBoss1)
                dmgInc += 0.1f;
            if (NPC.downedBoss2)
                dmgInc += 0.1f;
            if (NPC.downedBoss3)
                dmgInc += 0.1f;
            if (NPC.downedQueenBee)
                dmgInc += 0.1f;
            if (Main.hardMode)
                dmgInc += 0.4f;
            if (NPC.downedQueenSlime)
                dmgInc += 0.15f;
            if (NPC.downedMechBoss1)
                dmgInc += 0.15f;
            if (NPC.downedMechBoss2)
                dmgInc += 0.15f;
            if (NPC.downedMechBoss3)
                dmgInc += 0.15f;
            if (NPC.downedPlantBoss)
                dmgInc += 0.15f;
            if (NPC.downedEmpressOfLight)
                dmgInc += 0.15f;
            if (NPC.downedGolemBoss)
                dmgInc += 0.15f;
            if (NPC.downedAncientCultist)
                dmgInc += 0.15f;
            return dmgInc;
        }
        #endregion
    }
    public class TileRunner
    {
        public Vector2 pos;
        public Vector2 speed;
        public Point16 hRange;
        public Point16 vRange;
        public double strength;
        public double str;
        public int steps;
        public int stepsLeft;
        public ushort type;
        public bool addTile;
        public bool overRide;

        public TileRunner(Vector2 pos, Vector2 speed, Point16 hRange, Point16 vRange, double strength, int steps, ushort type, bool addTile, bool overRide)
        {
            this.pos = pos;
            if (speed.X == 0 && speed.Y == 0)
            {
                this.speed = new Vector2(WorldGen.genRand.Next(hRange.X, hRange.Y + 1) * 0.1f, WorldGen.genRand.Next(vRange.X, vRange.Y + 1) * 0.1f);
            }
            else
            {
                this.speed = speed;
            }
            this.hRange = hRange;
            this.vRange = vRange;
            this.strength = strength;
            str = strength;
            this.steps = steps;
            stepsLeft = steps;
            this.type = type;
            this.addTile = addTile;
            this.overRide = overRide;
        }

        public void Start()
        {
            while (str > 0 && stepsLeft > 0)
            {
                str = strength * stepsLeft / steps;

                PreUpdate();

                int a = (int)Math.Max(pos.X - str * 0.5, 1);
                int b = (int)Math.Min(pos.X + str * 0.5, Main.maxTilesX - 1);
                int c = (int)Math.Max(pos.Y - str * 0.5, 1);
                int d = (int)Math.Min(pos.Y + str * 0.5, Main.maxTilesY - 1);

                for (int i = a; i < b; i++)
                {
                    for (int j = c; j < d; j++)
                    {
                        Tile tile = Main.tile[i, j];

                        if (!ValidTile(tile, i, j) || Math.Abs(i - pos.X) + Math.Abs(j - pos.Y) >= strength * StrengthRange())
                            continue;

                        if (type == 0)
                        {
                            tile.HasTile = false;
                            continue;
                        }
                        if (overRide || !tile.HasTile)
                        {
                            tile.TileType = type;
                        }
                        if (addTile)
                        {
                            tile.HasTile = true;
                            tile.LiquidAmount = 0;
                        }
                    }
                }

                str += 50;
                while (str > 50)
                {
                    pos += speed;
                    stepsLeft--;
                    str -= 50;
                    speed.X += WorldGen.genRand.Next(hRange.X, hRange.Y + 1) * 0.05f;
                    speed.Y += WorldGen.genRand.Next(vRange.X, vRange.Y + 1) * 0.05f;
                }

                speed = Vector2.Clamp(speed, new Vector2(-1, -1), new Vector2(1, 1));

                PostUpdate();
            }
        }

        public virtual double StrengthRange()
        {
            return 0.5 + WorldGen.genRand.Next(-10, 11) * 0.0075;
        }

        public virtual void PreUpdate() { }

        public virtual bool ValidTile(Tile tile, int x, int y)
        {
            return true;
        }

        public virtual void PostUpdate() { }
    }
}
