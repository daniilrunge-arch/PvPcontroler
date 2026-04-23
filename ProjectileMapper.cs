using Terraria;
using Terraria.ID; // Добавлено для доступа к ProjectileID
using System.Collections.Generic;

namespace PvPController
{
    public static class ProjectileMapper
    {
        public static Item DetermineWeaponUsed(int type, Player player)
        {
            Item weaponUsed = new Item();
            
            // Заменено Main.maxProjectileTypes на ProjectileID.Count для Terraria 1.4.5
            if (type < 0 || type >= ProjectileID.Count) return weaponUsed;

            switch (type)
            {
                // Крюки-кошки
                case 3: case 32: case 73: case 74: case 165: case 230: 
                case 231: case 232: case 233: case 234: case 235: 
                case 256: case 315: case 322: case 331: case 332: 
                case 372: case 396: case 403: case 446:
                    HandleHook(ref weaponUsed, type, player);
                    break;

                case 7: case 8: // Vilethorn
                    HandleVilethorn(ref weaponUsed, type, player);
                    break;

                case 150: case 151: case 152: // Nettle Burst
                    HandleNettleBurst(ref weaponUsed, type, player);
                    break;

                case 238: case 239: // Nimbus Rain
                    HandleNimbus(ref weaponUsed, type, player);
                    break;

                case 244: case 245: // Crimson Rain
                    HandleCrimsonRain(ref weaponUsed, type, player);
                    break;
                    
                case 246: // Stynger
                    HandleStynger(ref weaponUsed, type, player);
                    break;

                case 250: case 251: // Rainbow Gun
                    HandleRainbowGun(ref weaponUsed, type, player);
                    break;
                    
                case 296: // Inferno Blast 
                    HandleInfernoBlast(ref weaponUsed, type, player);
                    break;
                    
                case 307: // Tiny Eater 
                    HandleTinyEater(ref weaponUsed, type, player);
                    break;
                
                case 344: // North Pole
                    HandleNorthPole(ref weaponUsed, type, player);
                    break;
                    
                case 400: case 401: case 402: // Molotov Fire
                    HandleMolotovFire(ref weaponUsed, type, player);
                    break;
                    
                case 411: case 412: case 413: // Toxic Cloud
                    HandleToxicCloud(ref weaponUsed, type, player);
                    break;

                case 493: case 494: // Crystal Vile Shard
                    HandleCrystalVileShard(ref weaponUsed, type, player);
                    break;
                    
                case 522: // Crystal Charge 
                    HandleCrystalCharge(ref weaponUsed, type, player);
                    break;
                
                case 640: // Luminite Arrow (вторая фаза)
                    player.ProjectileWeapon[type] = player.LastActiveBow;
                    weaponUsed = player.LastActiveBow;
                    break;

                case 567: case 568: case 569: case 570: case 571: // Spore Sac
                    HandleSporeSac(ref weaponUsed, type, player);
                    break;

                case 656: // Ancient Storm
                    HandleAncientStorm(ref weaponUsed, type, player);
                    break;

                default:
                    Item selected = player.TshockPlayer.SelectedItem;
                    if (selected != null)
                    {
                        if (Utils.IsBow(selected))
                        {
                            player.LastActiveBow = selected;
                        }

                        player.ProjectileWeapon[type] = selected;
                        weaponUsed = selected;
                    }
                    break;
            }

            return weaponUsed;
        }

        private static void HandleHook(ref Item weaponUsed, int type, Player player) { weaponUsed.SetDefaults(0); player.ProjectileWeapon[type] = weaponUsed; }
        private static void HandleVilethorn(ref Item weaponUsed, int type, Player player) { weaponUsed.SetDefaults(64); player.ProjectileWeapon[type] = weaponUsed; }
        private static void HandleNettleBurst(ref Item weaponUsed, int type, Player player) { weaponUsed.SetDefaults(788); player.ProjectileWeapon[type] = weaponUsed; }
        private static void HandleNimbus(ref Item weaponUsed, int type, Player player) { weaponUsed.SetDefaults(1244); player.ProjectileWeapon[type] = weaponUsed; }
        private static void HandleCrimsonRain(ref Item weaponUsed, int type, Player player) { weaponUsed.SetDefaults(1256); player.ProjectileWeapon[type] = weaponUsed; }
        private static void HandleStynger(ref Item weaponUsed, int type, Player player) { weaponUsed.SetDefaults(1258); player.ProjectileWeapon[type] = weaponUsed; }
        private static void HandleRainbowGun(ref Item weaponUsed, int type, Player player) { weaponUsed.SetDefaults(1260); player.ProjectileWeapon[type] = weaponUsed; }
        private static void HandleInfernoBlast(ref Item weaponUsed, int type, Player player) { weaponUsed.SetDefaults(1445); player.ProjectileWeapon[type] = weaponUsed; }
        private static void HandleTinyEater(ref Item weaponUsed, int type, Player player) { weaponUsed.SetDefaults(1571); player.ProjectileWeapon[type] = weaponUsed; }
        private static void HandleNorthPole(ref Item weaponUsed, int type, Player player) { weaponUsed.SetDefaults(1947); player.ProjectileWeapon[type] = weaponUsed; }
        private static void HandleMolotovFire(ref Item weaponUsed, int type, Player player) { weaponUsed.SetDefaults(2590); player.ProjectileWeapon[type] = weaponUsed; }
        private static void HandleToxicCloud(ref Item weaponUsed, int type, Player player) { weaponUsed.SetDefaults(3105); player.ProjectileWeapon[type] = weaponUsed; }
        private static void HandleCrystalVileShard(ref Item weaponUsed, int type, Player player) { weaponUsed.SetDefaults(3051); player.ProjectileWeapon[type] = weaponUsed; }
        private static void HandleCrystalCharge(ref Item weaponUsed, int type, Player player) { weaponUsed.SetDefaults(3209); player.ProjectileWeapon[type] = weaponUsed; }
        private static void HandleSporeSac(ref Item weaponUsed, int type, Player player) { weaponUsed.SetDefaults(3336); player.ProjectileWeapon[type] = weaponUsed; }
        private static void HandleAncientStorm(ref Item weaponUsed, int type, Player player) { weaponUsed.SetDefaults(0); player.ProjectileWeapon[type] = weaponUsed; }
    }
}