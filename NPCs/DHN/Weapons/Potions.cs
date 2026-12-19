using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;

namespace Redemption.NPCs.DHN
{
    public class TeleportationPotion_DNW : DynamicNPCWeapon
    {
        public override Asset<Texture2D> Texture => GetVanillaTexture(ItemID.TeleportationPotion);
        public override void SetDefaults()
        {
            DefaultHeldRotation = MathHelper.PiOver2;
            UseSound = SoundID.Item3;
            Hitbox = new(20, 30);
            HeldOriginOffset = new(0, -11);
        }
    }
    public class WormholePotion_DNW : DynamicNPCWeapon
    {
        public override Asset<Texture2D> Texture => GetVanillaTexture(ItemID.WormholePotion);
        public override void SetDefaults()
        {
            DefaultHeldRotation = MathHelper.PiOver2;
            UseSound = SoundID.Item3;
            Hitbox = new(20, 30);
            HeldOriginOffset = new(0, -11);
        }
    }
    public class RecallPotion_DNW : DynamicNPCWeapon
    {
        public override Asset<Texture2D> Texture => GetVanillaTexture(ItemID.RecallPotion);
        public override void SetDefaults()
        {
            DefaultHeldRotation = MathHelper.PiOver2;
            UseSound = SoundID.Item3;
            Hitbox = new(20, 30);
            HeldOriginOffset = new(0, -11);
        }
    }
    public class HealingPotion_DNW : DynamicNPCWeapon
    {
        public override Asset<Texture2D> Texture => GetVanillaTexture(ItemID.HealingPotion);
        public override void SetDefaults()
        {
            DefaultHeldRotation = MathHelper.PiOver2;
            UseSound = SoundID.Item3;
            Hitbox = new(20, 30);
            HeldOriginOffset = new(0, -5);
        }
    }
    public class RestorationPotion_DNW : DynamicNPCWeapon
    {
        public override Asset<Texture2D> Texture => GetVanillaTexture(ItemID.RestorationPotion);
        public override void SetDefaults()
        {
            DefaultHeldRotation = MathHelper.PiOver2;
            UseSound = SoundID.Item3;
            Hitbox = new(20, 30);
            HeldOriginOffset = new(0, -5);
        }
    }
    public class ObsidianSkinPotion_DNW : DynamicNPCWeapon
    {
        public override Asset<Texture2D> Texture => GetVanillaTexture(ItemID.ObsidianSkinPotion);
        public override void SetDefaults()
        {
            DefaultHeldRotation = MathHelper.PiOver2;
            UseSound = SoundID.Item3;
            Hitbox = new(20, 30);
            HeldOriginOffset = new(0, -5);
        }
    }
}