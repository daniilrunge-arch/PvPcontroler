using System;
using System.Linq;
using Newtonsoft.Json.Linq;
using StackExchange.Redis;

namespace PvPController
{
    internal class Synchroniser
    {
        private PvPController Controller;
        private ConnectionMultiplexer Redis = null!;

        internal Synchroniser(PvPController controller)
        {
            Controller = controller;
            this.SetupRedis();
        }

        private void SetupRedis()
        {
            try
            {
                Redis = ConnectionMultiplexer.Connect(Controller.Config.RedisHost);
                ISubscriber sub = Redis.GetSubscriber();

                // ИСПРАВЛЕНО: Используем RedisChannel.Literal, чтобы убрать Warning CS0618
                sub.SubscribeAsync(RedisChannel.Literal("pvpcontroller-updates"), (channel, message) =>
                {
                    if (!message.IsNullOrEmpty)
                    {
                        Console.WriteLine($"[PvPController Redis] Update received: {message}");
                        ParseUpdate(message!);
                    }
                });
            }
            catch (Exception ex)
            {
                TShockAPI.TShock.Log.ConsoleError($"[PvPController] Redis Connection Error: {ex.Message}");
            }
        }

        void ParseUpdate(string message)
        {
            try
            {
                dynamic update = JObject.Parse(message);
                if (update.objectType == null) return;

                string objectType = (string)update.objectType;

                switch (objectType.ToLower())
                {
                    case "weapon":
                        HandleWeaponUpdate(update);
                        break;
                    case "projectile":
                        HandleProjectileUpdate(update);
                        break;
                }
            }
            catch (Exception ex)
            {
                TShockAPI.TShock.Log.ConsoleError($"[PvPController] Failed to parse Redis JSON: {ex.Message}");
            }
        }

        void HandleWeaponUpdate(dynamic update)
        {
            string changeType = (string)update.changeType;
            int type = (int)update.type; 
            
            var weapon = Controller.Weapons.FirstOrDefault(p => p.type == type);

            if (weapon == null) return;

            switch (changeType)
            {
                case "damageRatio":
                    weapon.damageRatio = Convert.ToSingle(update.value);
                    break;
                case "velocityRatio":
                    weapon.velocityRatio = Convert.ToSingle(update.value);
                    break;
                case "maxDamage":
                    weapon.maxDamage = Convert.ToInt32(update.value);
                    break;
                case "minDamage":
                    weapon.minDamage = Convert.ToInt32(update.value);
                    break;
                case "banned":
                    weapon.banned = Convert.ToBoolean(update.value);
                    break;
            }
        }

        void HandleProjectileUpdate(dynamic update)
        {
            string changeType = (string)update.changeType;
            int type = (int)update.type; 
            
            var projectile = Controller.Projectiles.FirstOrDefault(p => p.type == type);

            if (projectile == null) return;

            switch (changeType)
            {
                case "damageRatio":
                    projectile.damageRatio = Convert.ToSingle(update.value);
                    break;
                case "velocityRatio":
                    projectile.velocityRatio = Convert.ToSingle(update.value);
                    break;
                case "banned":
                    projectile.banned = Convert.ToBoolean(update.value);
                    break;
            }
        }
    }
}