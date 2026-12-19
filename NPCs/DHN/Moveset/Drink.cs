using Redemption.Base;
using Redemption.Buffs.NPCBuffs;
using Redemption.Globals;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Redemption.NPCs.DHN
{
    public class Drink_DNM : DynamicNPCMoveset
    {
        public Drink_DNM(DynamicNPCWeapon weapon, int drinkEffect, Player player = null, int cd = -1, float windUpMulti = 1, float windDownMulti = 1) : base(weapon, cd, windUpMulti, windDownMulti)
        {
            DrinkEffect = drinkEffect;
            Player = player;
        }

        private readonly int DrinkEffect;
        private readonly Player Player;

        public override void Start(Entity target)
        {
            if (!Main.dedServ && Weapon.UseSound != null)
                SoundEngine.PlaySound(Weapon.UseSound, Owner.position);
        }
        public override void Update(ref int timer, Entity target)
        {
            Weapon.Rotation = Weapon.DefaultHeldRotation * Owner.spriteDirection;
            DOwner.ArmsFrame[I] = 0;
            DOwner.ArmsRotation[I] = MathHelper.Lerp(-.4f * Owner.spriteDirection, -2f * Owner.spriteDirection, timer / 16f);
            Weapon.Rotation = MathHelper.Lerp(Weapon.DefaultHeldRotation * Owner.spriteDirection, (Weapon.DefaultHeldRotation - .8f) * Owner.spriteDirection, timer / 16f);

            if (timer >= 16)
                MoveFinish(target);
        }
        public override void End(Entity target)
        {
            switch (DrinkEffect)
            {
                case ItemID.TeleportationPotion:
                    SoundEngine.PlaySound(SoundID.Item6, Owner.position);
                    for (int i = 0; i < 30; i++)
                        Dust.NewDust(Owner.position, Owner.width, Owner.height, DustID.TeleportationPotion);

                    if (target != null && Owner.target >= 0)
                    {
                        Vector2 landingPos = target.position;
                        bool found = false;
                        Vector2 pos = new(target.Center.X, BaseWorldGen.GetFirstTileFloor((int)target.Center.X / 16, (int)target.Center.Y / 16) * 16);
                        int attempts = 0;
                        while (!found && attempts < 400)
                        {
                            attempts++;
                            landingPos = NPCHelper.FindGroundVector(Owner, pos, 15) - new Vector2(0, Owner.height);
                            if (landingPos.DistanceSQ(target.Center) < target.width * target.width)
                                continue;
                            if (!Collision.CanHitLine(landingPos - Vector2.One, 2, 2, target.Center - Vector2.One, 2, 2))
                                continue;

                            found = true;
                        }
                        Owner.position = found ? landingPos : target.position;
                        Owner.velocity *= 0.1f;

                        for (int i = 0; i < 30; i++)
                            Dust.NewDust(Owner.position, Owner.width, Owner.height, DustID.TeleportationPotion);
                    }
                    break;
                case ItemID.WormholePotion:
                    Main.TeleportEffect(Owner.Hitbox, 3, side: TeleportationSide.Entry);
                    if (Player != null && Player.active)
                    {
                        Owner.position = Player.position;
                        Owner.netUpdate = true;
                    }
                    Main.TeleportEffect(Owner.Hitbox, 3, side: TeleportationSide.Exit);
                    break;
                case ItemID.RecallPotion:
                    for (int i = 0; i < 30; i++)
                        Dust.NewDust(Owner.position, Owner.width, Owner.height, DustID.MagicMirror);
                    break;
                case ItemID.HealingPotion:
                    Owner.HealEffect(100);
                    Owner.life += 100;
                    if (Owner.life > Owner.lifeMax)
                        Owner.life = Owner.lifeMax;
                    break;
                case ItemID.RestorationPotion:
                    Owner.HealEffect(90);
                    Owner.life += 90;
                    if (Owner.life > Owner.lifeMax)
                        Owner.life = Owner.lifeMax;
                    break;
                case ItemID.ObsidianSkinPotion:
                    Owner.AddBuff(BuffType<ObsidianSkinBuff>(), 21600);
                    break;
            }
        }
    }
}