using System;
using System.Collections.Generic;
using Terraria.ModLoader;

namespace Redemption.NPCs.DHN
{
    public class NPCWeaponManager : ModSystem
    {
        public static List<Type> Types { get; private set; }

        public override void Load()
        {
            Types = new List<Type>();
        }

        public override void Unload()
        {
            Types = null;
        }

        public static int WeaponType<T>() where T : DynamicNPCWeapon => GetInstance<T>()?.Type ?? 0;

        public static T Create<T>(bool shouldSync = false) where T : DynamicNPCWeapon
            => CreateWeapon<T>(shouldSync);

        public static DynamicNPCWeapon CreateWeapon(Type weaponType, bool shouldSync = false)
        {
            DynamicNPCWeapon weapon;
            weapon = (DynamicNPCWeapon)Activator.CreateInstance(weaponType);
            if (shouldSync && !Redemption.Instance.IsModLoading)
                weapon.NetSync();

            weapon.Reset();

            return weapon;
        }
        public static DynamicNPCWeapon CreateWeapon(int weaponType, bool shouldSync = false)
        {
            if (Types == null || weaponType < 0)
                return null;

            DynamicNPCWeapon weapon;
            weapon = (DynamicNPCWeapon)Activator.CreateInstance(Types[weaponType]);
            if (shouldSync && !Redemption.Instance.IsModLoading)
                weapon.NetSync();

            weapon.Reset();

            return weapon;
        }
        public static T CreateWeapon<T>(bool shouldSync = false) where T : DynamicNPCWeapon
        {
            T weapon;
            weapon = (T)Activator.CreateInstance(typeof(T));

            weapon.Reset();

            if (shouldSync && !Redemption.Instance.IsModLoading)
                weapon.NetSync();

            return weapon;
        }
    }
}