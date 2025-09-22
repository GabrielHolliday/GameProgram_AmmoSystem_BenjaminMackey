using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace GameProgram_AmmoSystem_BenjaminMackey
{
    internal class Program
    {

        enum weaponType
        {
            Pistol,
            AssaultRifle,
            Sniper,
            RocketLauncher,
            ThrowingKnives
        }
        //vars

        static Random rand = new Random();
        static weaponType equippedWeapon = weaponType.Pistol;
        static int[] weaponDamage = { 10, 20, 100, 200, 75};
        static int[] bulletInventory = new int[5];
        static int[] maxAmmo = { 12, 30, 5, 1, int.MaxValue};
        static int[] ammoInGun = new int[5];
        static int testDummyHealth = 1000;

        //

        //methods---------------------
        static int clamp(int value, int minVal, int maxVal)//does c# not have a built in clamp method? :(
        {
            if(value > maxVal) value = maxVal;
            else if(value < minVal) value = minVal;
            return value;
        }
        static weaponType findAmmo()
        {
            int ammoFound = rand.Next(0, 100);
            int ammoType = rand.Next(0,5);
            bulletInventory[ammoType] += ammoFound;
            Console.WriteLine($"You Found {ammoFound} {(weaponType)ammoType} ammo! nice");
            return (weaponType)ammoType;
        }
        static void fire(weaponType weapon)
        {
            int damageDealt; 
            if (bulletInventory[((int)weapon)] > 0)
            {
                damageDealt = weaponDamage[((int)weapon)] * rand.Next(1, 3);
                switch (weapon)
                {
                    case weaponType.Pistol:
                        Console.WriteLine($"Blam! You dealt {damageDealt}");
                        break;

                    case weaponType.AssaultRifle:
                        damageDealt *= 3;
                        Console.WriteLine($"Bang Bang Bang! You dealt {damageDealt}");
                        break;

                    case weaponType.Sniper:
                        Console.WriteLine($"Boof!! You dealt {damageDealt}");
                        break;

                    case weaponType.RocketLauncher:
                        Console.WriteLine($"Cablooey! You dealt {damageDealt}");
                        break;

                    case weaponType.ThrowingKnives:
                        Console.WriteLine($"Fwish... You dealt {damageDealt}");
                        break;
                    default:
                        break;

                }       
            }
            else
            {
                Console.WriteLine("*Click *Click... Oops, youre out of ammo");
                damageDealt = 0;


            }
            testDummyHealth -= damageDealt;
        }

        static void changeWeapon(weaponType weapon)
        {
            equippedWeapon = weapon;
            Console.WriteLine($"You equipped your {weapon}");
        }
        static void reload(weaponType weapon)
        {
            if(weapon == weaponType.ThrowingKnives)
            {
                Console.WriteLine("You dont need to reload those...");
                return;
            }
            int ammoTaken = clamp(bulletInventory[((int)weapon)], 0, maxAmmo[((int)weapon)]);
            bulletInventory[((int)weapon)] -= ammoTaken;
            ammoInGun[((int)weapon)] = ammoTaken;

            Console.WriteLine($"You reloaded {ammoTaken} into your {weapon.ToString()}");
        }

        static void showHud()
        {
            Console.Clear();
            Console.WriteLine($"The training dummy is at {testDummyHealth} health!");
            Console.WriteLine($"You have your {equippedWeapon} equipped!");
            Console.WriteLine($"You have:\n{bulletInventory[0]} Pistol ammo\n{bulletInventory[1]} Assault rifle ammo\n{bulletInventory[2]} Sniper ammo\n{bulletInventory[3]} Rocket launcher ammo\n{bulletInventory[4]} Rocket launcher ammo");
        }
        //-----------------------------
        static void Main(string[] args)
        {

            while(testDummyHealth > 0)
            {
                showHud();
                Console.ReadKey(true);
                weaponType weaponOfIntrest = findAmmo();
                Console.ReadKey(true);
                changeWeapon(weaponOfIntrest);
                Console.ReadKey(true);
                reload(equippedWeapon);
                Console.ReadKey(true);
                fire(equippedWeapon);
                Console.ReadKey(true);


            }
            Console.Clear();
            bool flipFlop = false;
            while (true)
            {
                Console.SetCursorPosition(Console.WindowWidth / 2 - 15, Console.WindowHeight / 2);
                if (flipFlop) Console.ForegroundColor = ConsoleColor.Yellow;
                else Console.ForegroundColor = ConsoleColor.Cyan;
                flipFlop = !flipFlop;
                Console.WriteLine("You did it, cool! you win");
                Thread.Sleep(1000);
                Console.Clear();
            }
            
        }
    }
}
