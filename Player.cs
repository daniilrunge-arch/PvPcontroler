using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using TShockAPI;
using Microsoft.Xna.Framework;
using Terraria.ID;

namespace PvPController
{
    public class Player
    {
        protected PvPController Controller;
        public int Index;
        
        public TSPlayer TshockPlayer => TShock.Players[Index];
        public Terraria.Player TPlayer => Main.player[Index];

        public bool IsDead = false;
        public bool Spectating = false;
        public DateTime LastHeal = DateTime.Now;

        public bool UseTimePreventActive = false;
        public int UseTimePrevent = 0;
        public Item LastActiveBow = new Item();
        
        public Item[] ProjectileWeapon = new Item[ProjectileID.Count];

        public Player(PvPController controller, int index)
        {
            this.Controller = controller;
            this.Index = index;
            
            for (int i = 0; i < ProjectileWeapon.Length; i++)
                ProjectileWeapon[i] = new Item();
        }

        public void RemoveProjectileAndTellIsIneffective(int index)
        {
            RemoveProjectile(index);
            TellWeaponIsIneffective();
        }

        public void RemoveProjectile(int index)
        {
            if (index < 0 || index >= Main.maxProjectiles) return;
            Main.projectile[index].active = false;
            NetMessage.SendData((int)PacketTypes.ProjectileDestroy, -1, -1, null, index);
        }

        public void TellWeaponIsIneffective()
        {
            TshockPlayer.SendErrorMessage("Это оружие или снаряд запрещены в PvP!");
        }

        public bool HasAccessoryEquipped(int itemID)
        {
            for (int i = 3; i < 10; i++)
            {
                if (TPlayer.armor[i].type == itemID) return true;
            }
            return false;
        }

        public void Heal(int amount)
        {
            int healAmt = Math.Min(amount, TPlayer.statLifeMax2 - TPlayer.statLife);
            if (healAmt <= 0) return;

            TPlayer.statLife += healAmt;
            NetMessage.SendData((int)PacketTypes.PlayerHp, -1, -1, null, Index);
        }

        public void SetActiveHealth(int health)
        {
            Controller.DataSender.SendClientHealth(this, health);
        }

        /// <summary>
        /// Метод нанесения урона с передачей данных для системы Streaks
        /// </summary>
        public void ApplyPlayerDamage(TSPlayer attacker, Item weapon, int dir, int damage, int realDamage)
        {
            // 1. Событие урона
            Controller.RaisePlayerDamageEvent(attacker, this.TshockPlayer, weapon, damage);

            // 2. Вычитаем HP на сервере
            TPlayer.statLife -= realDamage;

            // 3. Пакет анимации урона (цифры)
            NetMessage.SendData((int)PacketTypes.PlayerHurtV2, -1, -1, null, Index, 0, realDamage, dir, 1);

            if (TPlayer.statLife <= 0)
            {
                TPlayer.statLife = 0;
                IsDead = true;

                // 4. Убиваем на стороне сервера
                var reason = Terraria.DataStructures.PlayerDeathReason.ByPlayer(attacker.Index);
                TPlayer.KillMe(reason, realDamage, dir, true);
                
                // 5. Пакет смерти для клиента
                NetMessage.SendData((int)PacketTypes.PlayerDeathV2, -1, -1, null, Index, 0, dir);

                // 6. Синхронизируем HP в ноль
                NetMessage.SendData((int)PacketTypes.PlayerHp, -1, -1, null, Index);

                // 7. Оповещаем Streaks об убийстве (передаем realDamage)
                Controller.RaisePlayerKillEvent(attacker, this.TshockPlayer, weapon, realDamage);
            }
            else
            {
                NetMessage.SendData((int)PacketTypes.PlayerHp, -1, -1, null, Index);
            }
        }

        public bool ModifyProjectile(ProjectileArgs args)
        {
            return false; 
        }
    }

    public class ProjectileArgs
    {
        public int Identity;
        public byte Owner;
        public int Type;
        public int Damage;
        public Vector2 Velocity;
        public Vector2 Position;
        public float Ai0;
        public float Ai1;

        public ProjectileArgs(int id, byte owner, int type, int dmg, Vector2 vel, Vector2 pos, float ai0, float ai1)
        {
            Identity = id;
            Owner = owner;
            Type = type;
            Damage = dmg;
            Velocity = vel;
            Position = pos;
            Ai0 = ai0;
            Ai1 = ai1;
        }
    }
}