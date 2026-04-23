using TShockAPI;
using System.Linq;
using Terraria;

namespace PvPController
{
    public class WeaponUseTimeMapper
    {
        public static int DetermineUseTime(Item weapon, Player player)
        {
            // По умолчанию возвращаем стандартное время использования оружия
            int useTime = weapon.useTime;

            switch (weapon.type)
            {
                case 788: // Nettle Burst
                    useTime = HandleNettleBurst(weapon, player);
                    break;
                case 1308: // Poison Staff
                case 2623: // Staff of Earth (как пример, можно добавить и другие)
                    useTime = HandlePoisonStaff(weapon, player);
                    break;
            }

            return useTime;
        }

        private static int HandleNettleBurst(Item nettleBurst, Player player)
        {
            // Если задержка еще не активна — активируем её и возвращаем 0 (или запрещаем атаку)
            if (!player.UseTimePreventActive)
            {
                player.UseTimePreventActive = true;
                player.UseTimePrevent = 12; // Задержка в 12 тиков
                return 0; 
            }
            else
            {
                // Уменьшаем счетчик тиков
                if (--player.UseTimePrevent <= 0)
                {
                    player.UseTimePreventActive = false;
                    return nettleBurst.useTime;
                }
                return 0;
            }
        }

        private static int HandlePoisonStaff(Item poisonStaff, Player player)
        {
            if (!player.UseTimePreventActive)
            {
                player.UseTimePreventActive = true;
                player.UseTimePrevent = 2; // Минимальная задержка между порциями снарядов
                return 0;
            }
            else
            {
                if (--player.UseTimePrevent <= 0)
                {
                    player.UseTimePreventActive = false;
                    return poisonStaff.useTime;
                }
                return 0;
            }
        }
    }
}