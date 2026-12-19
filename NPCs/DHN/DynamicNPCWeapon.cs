using Microsoft.Xna.Framework.Graphics;
using Redemption.BaseExtension;
using Redemption.Globals;
using Redemption.Globals.Netcode;
using ReLogic.Content;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using static Redemption.Globals.RedeNet;

namespace Redemption.NPCs.DHN
{
    public abstract class DynamicNPCWeapon : ModType
    {
        public DynamicNPCWeapon()
        {
            SetDefaults();
        }
        #region Netcode and Creating

        public void Reset()
        {
            SetDefaults();
        }
        public int Type => type == -1 ? (type = NPCWeaponManager.Types.IndexOf(this.GetType())) : type;
        private int type = -1;

        public sealed override void Register()
        {
        }
        public sealed override void SetupContent()
        {
            NPCWeaponManager.Types.Add(GetType());
            SetStaticDefaults();
        }

        public void NetSync(int toClient = -1, int ignoreClient = -1)
        {
            if (Main.netMode == NetmodeID.SinglePlayer)
                return;

            ModPacket packet = Redemption.Instance.GetPacket();

            packet.Write((byte)ModMessageType.SyncDynamicWeapon);
            packet.Write((ushort)Type);

            if (this.NetWriteFields(packet)) // Check if the writer was able to write all the fields.
                packet.Send(toClient, ignoreClient);

            packet.Dispose();
        }


        public static void ReceiveSyncWeapon(BinaryReader reader, int sender)
        {
            int weaponType = reader.ReadUInt16();

            DynamicNPCWeapon weapon;
            weapon = NPCWeaponManager.CreateWeapon(NPCWeaponManager.Types[weaponType]);

            weapon.NetReadFields(reader);

            if (Main.netMode == NetmodeID.Server)
                weapon.NetSync(ignoreClient: sender);
        }
        #endregion

        public virtual void SetDefaults() { }

        public virtual Asset<Texture2D> Texture => null;
        public static Asset<Texture2D> GetVanillaTexture(int itemID)
        {
            Main.instance.LoadItem(itemID);
            return TextureAssets.Item[itemID];
        }

        public NPC Owner = null;
        public DynamicNPC DOwner => Owner.ModNPC as DynamicNPC;

        /// <summary>
        /// Set in DrawXWeapon() in DynamicNPC.cs
        /// Is the center of the weapon's hitbox
        /// </summary>
        [NetSync] public Vector2 Position;

        /// <summary>
        /// Distance in pixels a target needs to be for the NPC to attack. 0 is infinite.
        /// </summary>
        public float AttackDistance;

        /// <summary>
        /// If the weapon shoots
        /// </summary>
        public bool Ranged;

        [NetSync] public Point Hitbox;

        /// <summary>
        /// Offset of the Position, used if a weapon's hitbox origin shouldn't be at its center (Spear, etc)
        /// </summary>
        [NetSync] public Vector2 HitboxOrigin;

        /// <summary>
        /// Offset for the anchor to the arm from the texture's center, for a sword this'd be at the handle for example.
        /// Up/Left is negative
        /// </summary>
        [NetSync] public Vector2 HeldOriginOffset;

        /// <summary>
        /// Offset of the weapon's holding position, for things like thrusts of spears etc.
        /// </summary>
        [NetSync] public float HeldDistanceOffset;
        [NetSync] public float Rotation;
        public float DefaultHeldRotation;
        public float DefaultHeldArmRotation;
        public sbyte DefaultHeldArmFrame;

        [NetSync] public int FrameY;
        [NetSync] public int FrameX;
        public Rectangle? Frame = null;
        public bool Flipped;
        [NetSync] public bool FrontHand;

        public SoundStyle? UseSound;
        public int[] HitCD = new int[Main.maxNPCs];

        public int Width => Hitbox.X;
        public int Height => Hitbox.Y;
        public float Top() => Position.Y - (Height / 2);
        public float Bottom() => Position.Y + (Height / 2);
        public float Left() => Position.X - (Width / 2);
        public float Right() => Position.X + (Width / 2);
        public Vector2 TopLeft() => Position - (Hitbox.ToVector2() / 2);
        public Rectangle WeaponHitbox() => new((int)Left(), (int)Top(), Width, Height);
        public float GetRotation(int handID = 0) => Owner.rotation + DOwner.ArmsRotation[handID] + Rotation + DOwner.HeldRotationOffset[handID];

        public virtual void ModifyHitNPC(NPC npc, NPC target, ref NPC.HitModifiers stats) { }
        public virtual void OnHitNPC(NPC npc, NPC target, in NPC.HitInfo hit) { }
        public virtual void ModifyHitPlayer(NPC npc, Player target, ref Player.HurtModifiers modifiers) { }
        public virtual void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo) { }

        public bool[] ElementalDamage = new bool[16];
        public DamageClass DamageType = DamageClass.Default;

        /// <summary>
        /// An array of attacks the weapon can perform
        /// </summary>
        public DynamicNPCMoveset[] Moveset;
        public DynamicNPCMoveset CurrentMove;

        public virtual void Update() { }

        public void MovesetUpdate(Entity target)
        {
            int i = FrontHand ? 1 : 0;

            for (int cd = 0; cd < HitCD.Length - 1; cd++)
            {
                if (HitCD[cd] > 0)
                    HitCD[cd]--;
            }
            if (DOwner == null)
                return;
            if (!DOwner.MovesetActive[i] || CurrentMove == null)
            {
                DOwner.MovesetTimer[i] = 0;
                DOwner.MovesetActive[i] = false;
                return;
            }
            DOwner.MovesetTimer[i]++;
            if (!DOwner.PreUpdateMovesetEffects(this, ref DOwner.MovesetTimer[i]))
                return;

            CurrentMove?.Update(ref DOwner.MovesetTimer[i], target);

            DOwner.PostUpdateMovesetEffects(this, ref DOwner.MovesetTimer[i]);
        }

        public Vector2 GetPosition(Vector2 defaultPos, int handID = 0)
        {
            float rotation = GetRotation(handID);

            Vector2 weaponPosFront = RedeHelper.OffsetWithRotation(Owner.rotation + DOwner.BodyRotation + DOwner.ArmsRotation[handID], (DOwner.HeldPosition[handID].X + DOwner.HeldOffset[handID].X) * Owner.spriteDirection, DOwner.HeldPosition[handID].Y + DOwner.HeldOffset[handID].Y);
            Vector2 weaponPosRot = RedeHelper.OffsetWithRotation(rotation, (HeldOriginOffset.X + HitboxOrigin.X) * Owner.spriteDirection, HeldOriginOffset.Y + HitboxOrigin.Y);

            Position = defaultPos + DOwner.ArmsPos[handID] + weaponPosFront - weaponPosRot;
            return Position;
        }
        public Vector2 GetDrawPosition(int handID = 0)
        {
            float rotation = GetRotation(handID);

            Vector2 weaponPos = RedeHelper.OffsetWithRotation(Owner.rotation + DOwner.BodyRotation + DOwner.ArmsRotation[handID], (DOwner.HeldPosition[handID].X + DOwner.HeldOffset[handID].X) * Owner.spriteDirection, DOwner.HeldPosition[handID].Y + DOwner.HeldOffset[handID].Y) + RedeHelper.PolarVector(HeldDistanceOffset, (rotation + MathHelper.PiOver4 * Owner.spriteDirection) + MathHelper.PiOver2);
            return weaponPos;
        }

        public void DrawWeapon(SpriteBatch spriteBatch, Vector2 position, Vector2 screenPos, Color drawColor, int handID = 0)
        {
            DOwner.WeaponHeldPosition[handID] = UpdateHeldOrigin();

            SpriteEffects effects = Owner.spriteDirection == (Flipped ? 1 : -1) ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            float rotation = GetRotation(handID);

            Vector2 weaponPos = RedeHelper.OffsetWithRotation(Owner.rotation + DOwner.BodyRotation + DOwner.ArmsRotation[handID], (DOwner.HeldPosition[handID].X + DOwner.HeldOffset[handID].X) * Owner.spriteDirection, DOwner.HeldPosition[handID].Y + DOwner.HeldOffset[handID].Y) + RedeHelper.PolarVector(HeldDistanceOffset, (rotation + MathHelper.PiOver4 * Owner.spriteDirection) + MathHelper.PiOver2);
            Vector2 weaponPosRot = RedeHelper.OffsetWithRotation(rotation, (HeldOriginOffset.X + HitboxOrigin.X) * Owner.spriteDirection, HeldOriginOffset.Y + HitboxOrigin.Y);

            Position = position + weaponPos - weaponPosRot + screenPos;

            if (DOwner.Weapon[handID].CurrentMove != null)
            {
                if (!DOwner.Weapon[handID].CurrentMove.PreDrawWeapon(spriteBatch, DOwner.MovesetTimer[handID], position, rotation, screenPos, drawColor))
                    return;
            }

            spriteBatch.Draw(Texture.Value, position + weaponPos, Frame, drawColor, rotation, DOwner.WeaponHeldPosition[handID], Owner.scale, effects, 0);

            DOwner.Weapon[handID].CurrentMove?.PostDrawWeapon(spriteBatch, DOwner.MovesetTimer[handID], position, rotation, screenPos, drawColor);
        }
        Vector2 UpdateHeldOrigin()
        {
            if (Frame == null)
                return Texture.Size() / 2 + new Vector2(HeldOriginOffset.X * Owner.spriteDirection, HeldOriginOffset.Y);
            return (Vector2)(Frame?.Size() / 2) + new Vector2(HeldOriginOffset.X * Owner.spriteDirection, HeldOriginOffset.Y);
        }

        public static void DamageNPC(NPC npc, int dmgAmt, float knockback, int hitDirection, NPC damager, DynamicNPCWeapon weapon, DamageClass damageClass, bool dmgVariation = true, bool hitThroughDefense = false, bool crit = false, params int[] elements)
        {
            if (npc.dontTakeDamage || (npc.immortal && npc.type != NPCID.TargetDummy))
                return;

            bool moveActive = weapon.CurrentMove != null;

            NPC.HitModifiers stat = npc.GetIncomingStrikeModifiers(damageClass, hitDirection);
            NPC.HitInfo strike;
            if (hitThroughDefense)
                stat.ScalingArmorPenetration += 1f;

            for (int i = ElementID.Arcane; i <= ElementID.Explosive; i++)
            {
                if (weapon.ElementalDamage[i])
                    damager.GetGlobalNPC<ElementalNPC>().OverrideElement[i] = ElementID.AddElement;
            }
            if (elements.Length > 0)
            {
                for (int i = 0; i < elements.Length; i++)
                    damager.GetGlobalNPC<ElementalNPC>().OverrideElement[elements[i]] = ElementID.AddElement;
            }

            weapon.ModifyHitNPC(damager, npc, ref stat);
            if (moveActive)
                weapon.CurrentMove.ModifyHitNPC(damager, npc, ref stat);

            NPCLoader.ModifyHitNPC(damager, npc, ref stat);
            if (npc.SupportsNPCTargets && !npc.Redemption().ignoreNewTargeting)
                npc.target = damager.WhoAmIToTargettingIndex;

            strike = stat.ToHitInfo(dmgAmt, crit, knockback, dmgVariation);
            npc.StrikeNPC(strike, false, true);
            if (Main.netMode != NetmodeID.SinglePlayer)
                NetMessage.SendStrikeNPC(npc, in strike);

            weapon.OnHitNPC(damager, npc, in strike);
            if (moveActive)
                weapon.CurrentMove.OnHitNPC(damager, npc, in strike);

            NPCLoader.OnHitNPC(damager, npc, in strike);

            for (int i = ElementID.Arcane; i <= ElementID.Explosive; i++)
            {
                if (weapon.ElementalDamage[i])
                    damager.GetGlobalNPC<ElementalNPC>().OverrideElement[i] = 0;
            }
            if (elements.Length > 0)
            {
                for (int i = 0; i < elements.Length; i++)
                    damager.GetGlobalNPC<ElementalNPC>().OverrideElement[elements[i]] = 0;
            }
        }
        public static void DamageNPC(NPC npc, int dmgAmt, float knockback, int hitDirection, NPC damager, DynamicNPCWeapon weapon, bool dmgVariation = true, bool hitThroughDefense = false, bool crit = false, params int[] elements)
        {
            DamageNPC(npc, dmgAmt, knockback, hitDirection, damager, weapon, weapon.DamageType, dmgVariation, hitThroughDefense, crit, elements);
        }
        public static void DamagePlayer(Player player, int dmgAmt, float knockback, int hitDirection, NPC damager, DynamicNPCWeapon weapon, bool dmgVariation = true, bool hitThroughDefense = false, params int[] elements)
        {
            for (int i = 0; i < player.hurtCooldowns.Length; i++)
            {
                if (player.hurtCooldowns[i] > 0)
                    return;
            }
            if (player.immune)
                return;

            bool moveActive = weapon.CurrentMove != null;
            int parsedDamage = dmgAmt;
            if (dmgVariation)
                parsedDamage = Main.DamageVar(dmgAmt);

            Player.HurtModifiers stat = new();
            if (hitThroughDefense)
                stat.ScalingArmorPenetration += 1f;

            Player.HurtInfo hurtInfo = stat.ToHurtInfo(parsedDamage, player.statDefense, player.DefenseEffectiveness.Value, knockback, player.noKnockback);

            PlayerDeathReason death = PlayerDeathReason.ByNPC(damager.whoAmI);
            if (!PlayerLoader.ImmuneTo(player, death, -1, true))
            {
                for (int i = ElementID.Arcane; i <= ElementID.Explosive; i++)
                {
                    if (weapon.ElementalDamage[i])
                        damager.GetGlobalNPC<ElementalNPC>().OverrideElement[i] = ElementID.AddElement;
                }
                if (elements.Length > 0)
                {
                    for (int i = 0; i < elements.Length; i++)
                        damager.GetGlobalNPC<ElementalNPC>().OverrideElement[elements[i]] = ElementID.AddElement;
                }

                weapon.ModifyHitPlayer(damager, player, ref stat);
                if (moveActive)
                    weapon.CurrentMove.ModifyHitPlayer(damager, player, ref stat);

                CombinedHooks.ModifyHitByNPC(player, damager, ref stat);
                player.Hurt(death, parsedDamage, hitDirection, knockback: knockback);

                weapon.OnHitPlayer(damager, player, hurtInfo);
                if (moveActive)
                    weapon.CurrentMove.OnHitPlayer(damager, player, hurtInfo);

                CombinedHooks.OnHitByNPC(player, damager, hurtInfo);

                for (int i = ElementID.Arcane; i <= ElementID.Explosive; i++)
                {
                    if (weapon.ElementalDamage[i])
                        damager.GetGlobalNPC<ElementalNPC>().OverrideElement[i] = 0;
                }
                if (elements.Length > 0)
                {
                    for (int i = 0; i < elements.Length; i++)
                        damager.GetGlobalNPC<ElementalNPC>().OverrideElement[elements[i]] = 0;
                }
            }
        }
    }
}