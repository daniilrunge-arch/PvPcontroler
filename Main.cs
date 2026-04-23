using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using TerrariaApi.Server;
using TShockAPI;
using Microsoft.Xna.Framework;

namespace PvPController
{
    [ApiVersion(2, 1)]
    public class PvPController : TerrariaPlugin
    {
        public override string Name => "PvP Controller";
        public override string Author => "Caxarok";
        public override string Description => "Advanced PvP balance for .NET 9";
        public override Version Version => new Version(1, 0, 0);

        public static event EventHandler<PlayerKillEventArgs>? OnPlayerKill;
        public static event EventHandler<PlayerDamageEventArgs>? OnPlayerDamage;

        public Config Config = new Config();
        internal Database Database = null!;
        internal DataSender DataSender = null!;
        internal GetDataHandlers DataHandlers = null!;

        public Player[] Players = new Player[256];
        public List<Weapon> Weapons = new List<Weapon>();
        public List<Projectile> Projectiles = new List<Projectile>();

        public PvPController(Main game) : base(game) { }

        public override void Initialize()
        {
            string path = Path.Combine(TShock.SavePath, "PvPController.json");
            Config = Config.Read(path);

            // ИСПРАВЛЕНО: Теперь конструктор вызывается без аргументов
            Database = new Database(); 
            
            DataSender = new DataSender(this);
            DataHandlers = new GetDataHandlers(this);

            ReloadData();

            ServerApi.Hooks.NetGetData.Register(this, OnGetData);
            ServerApi.Hooks.ServerJoin.Register(this, OnJoin);
            ServerApi.Hooks.ServerLeave.Register(this, OnLeave);
            
            Commands.ChatCommands.Add(new Command("pvp.admin", ReloadCommand, "pvpreload"));
        }

        // ИСПРАВЛЕНО: Теперь метод принимает 4 аргумента (включая int damage)
        public void RaisePlayerKillEvent(TSPlayer killer, TSPlayer victim, Item weapon, int damage)
        {
            OnPlayerKill?.Invoke(this, new PlayerKillEventArgs(killer, victim, weapon, damage));
        }

        public void RaisePlayerDamageEvent(TSPlayer killer, TSPlayer victim, Item weapon, int damage)
        {
            OnPlayerDamage?.Invoke(this, new PlayerDamageEventArgs(killer, victim, weapon, damage));
        }

        public void ReloadData()
        {
            try
            {
                Weapons = Database.GetWeapons();
                Projectiles = Database.GetProjectiles();
                Database.addWeaponBuffs(Weapons);
                TShock.Log.ConsoleInfo($"[PvPController] Loaded {Weapons.Count} weapons.");
            }
            catch (Exception ex) { TShock.Log.ConsoleError(ex.ToString()); }
        }

        private void OnJoin(JoinEventArgs args) => Players[args.Who] = new Player(this, args.Who);
        private void OnLeave(LeaveEventArgs args) => Players[args.Who] = null!;

        private void OnGetData(GetDataEventArgs args)
        {
            if (args.Handled) return;
            var player = Players[args.Msg.whoAmI];
            if (player == null) return;

            using (var data = new MemoryStream(args.Msg.readBuffer, args.Index, args.Length))
            {
                args.Handled = DataHandlers.HandlerGetData(args.MsgID, player, data);
            }
        }

        private void ReloadCommand(CommandArgs args)
        {
            ReloadData();
            args.Player.SendSuccessMessage("PvPController reloaded!");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ServerApi.Hooks.NetGetData.Deregister(this, OnGetData);
                ServerApi.Hooks.ServerJoin.Deregister(this, OnJoin);
                ServerApi.Hooks.ServerLeave.Deregister(this, OnLeave);
            }
            base.Dispose(disposing);
        }
    }

    // Классы Weapon, Projectile, BuffInfo без изменений...
    public class Weapon { public int netID; public int type => netID; public float damageRatio; public float velocityRatio; public bool banned; public int minDamage; public int maxDamage; public List<BuffInfo> buffs = new List<BuffInfo>(); public Weapon(int id, float dr, float vr, bool b, int min, int max) { netID = id; damageRatio = dr; velocityRatio = vr; banned = b; minDamage = min; maxDamage = max; } }
    public class Projectile { public int type; public float damageRatio; public float velocityRatio; public bool banned; public Projectile(int t, float dr, float vr, bool b) { type = t; damageRatio = dr; velocityRatio = vr; banned = b; } }
    public class BuffInfo { public int type; public int milliseconds; }
}