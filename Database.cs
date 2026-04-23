using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using TShockAPI;
using PvPController.StorageTypes;

namespace PvPController
{
    public class Database
    {
        // Пути к файлам в папке tshock
        private readonly string _weaponsPath = Path.Combine(TShock.SavePath, "pvp_weapons.json");
        private readonly string _projectilesPath = Path.Combine(TShock.SavePath, "pvp_projectiles.json");
        private readonly string _buffsPath = Path.Combine(TShock.SavePath, "pvp_weaponbuffs.json");

        // ИСПРАВЛЕНО: Конструктор больше не требует Config
        public Database()
        {
            EnsureFilesCreated();
        }

        private void EnsureFilesCreated()
        {
            if (!File.Exists(_weaponsPath)) File.WriteAllText(_weaponsPath, "[]");
            if (!File.Exists(_projectilesPath)) File.WriteAllText(_projectilesPath, "[]");
            if (!File.Exists(_buffsPath)) File.WriteAllText(_buffsPath, "[]");
        }

        public List<Weapon> GetWeapons()
        {
            var weaponList = new List<Weapon>();
            try
            {
                var json = File.ReadAllText(_weaponsPath);
                var data = JsonConvert.DeserializeObject<List<WeaponRawData>>(json) ?? new List<WeaponRawData>();

                foreach (var item in data)
                {
                    float damageRatio = item.BaseDamage > 0 ? (float)item.CurrentDamage / item.BaseDamage : 1f;
                    float velocityRatio = item.BaseVelocity > 0 ? (float)item.CurrentVelocity / item.BaseVelocity : 1f;

                    var weapon = new Weapon(
                        item.NetID,
                        damageRatio,
                        velocityRatio,
                        item.Banned,
                        item.MinDamage,
                        item.MaxDamage
                    );
                    weaponList.Add(weapon);
                }
            }
            catch (Exception ex)
            {
                TShock.Log.Error($"[PvP Database] Ошибка загрузки оружия: {ex.Message}");
            }

            return weaponList;
        }

        public List<Projectile> GetProjectiles()
        {
            var projectileList = new List<Projectile>();
            try
            {
                var json = File.ReadAllText(_projectilesPath);
                var data = JsonConvert.DeserializeObject<List<ProjectileRawData>>(json) ?? new List<ProjectileRawData>();

                foreach (var item in data)
                {
                    var projectile = new Projectile(
                        item.NetID,
                        item.DamageRatio,
                        item.VelocityRatio,
                        item.Banned
                    );
                    projectileList.Add(projectile);
                }
            }
            catch (Exception ex)
            {
                TShock.Log.Error($"[PvP Database] Ошибка загрузки снарядов: {ex.Message}");
            }

            return projectileList;
        }

        public void addWeaponBuffs(List<Weapon> weapons)
        {
            try
            {
                var json = File.ReadAllText(_buffsPath);
                var data = JsonConvert.DeserializeObject<List<BuffRawData>>(json) ?? new List<BuffRawData>();

                foreach (var item in data)
                {
                    var buff = new BuffInfo 
                    { 
                        type = item.NetID, 
                        milliseconds = item.Milliseconds 
                    };

                    var weapon = weapons.FirstOrDefault(p => p.netID == item.WeaponNetID);
                    if (weapon != null)
                    {
                        weapon.buffs.Add(buff);
                    }
                }
            }
            catch (Exception ex)
            {
                TShock.Log.Error($"[PvP Database] Ошибка загрузки баффов: {ex.Message}");
            }
        }

        // Вспомогательные классы для чтения JSON
        public class WeaponRawData {
            public int NetID { get; set; }
            public int CurrentDamage { get; set; } = 1;
            public int BaseDamage { get; set; } = 1;
            public int CurrentVelocity { get; set; } = 1;
            public int BaseVelocity { get; set; } = 1;
            public bool Banned { get; set; } = false;
            public int MinDamage { get; set; } = 0;
            public int MaxDamage { get; set; } = 999;
        }

        public class ProjectileRawData {
            public int NetID { get; set; }
            public float DamageRatio { get; set; } = 1f;
            public float VelocityRatio { get; set; } = 1f;
            public bool Banned { get; set; } = false;
        }

        public class BuffRawData {
            public int NetID { get; set; }
            public int Milliseconds { get; set; }
            public int WeaponNetID { get; set; }
        }
    }
}