using GTA;
using GTA.Math;
using GTA.Native;
using GTA.UI;

using System;
using System.IO;
using System.Drawing;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;


#region IniParser

public class IniFile
{
    private readonly string _path;

    private readonly Dictionary<string, Dictionary<string, string>> _data =
        new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);

    public IniFile(string path)
    {
        _path = path;

        if (File.Exists(_path))
            Load();
    }

    private void Load()
    {
        _data.Clear();

        string currentSection = "Global";

        foreach (string raw in File.ReadAllLines(_path))
        {
            if (string.IsNullOrWhiteSpace(raw))
                continue;

            string line = raw.Trim();

            if (line.StartsWith(";"))
                continue;

            if (line.StartsWith("#"))
                continue;

            if (line.StartsWith("[") && line.EndsWith("]"))
            {
                currentSection = line.Substring(1, line.Length - 2).Trim();

                if (!_data.ContainsKey(currentSection))
                {
                    _data.Add(
                        currentSection,
                        new Dictionary<string, string>(
                            StringComparer.OrdinalIgnoreCase));
                }

                continue;
            }

            int index = line.IndexOf('=');

            if (index < 0)
                continue;

            string key =
                line.Substring(0, index).Trim();

            string value =
                line.Substring(index + 1).Trim();

            if (!_data.ContainsKey(currentSection))
            {
                _data.Add(
                    currentSection,
                    new Dictionary<string, string>(
                        StringComparer.OrdinalIgnoreCase));
            }

            _data[currentSection][key] = value;
        }
    }

    public bool HasSection(string section)
    {
        return _data.ContainsKey(section);
    }

    public bool HasKey(string section, string key)
    {
        if (!_data.ContainsKey(section))
            return false;

        return _data[section].ContainsKey(key);
    }

    public string GetString(
        string section,
        string key,
        string defaultValue = "")
    {
        if (!_data.ContainsKey(section))
            return defaultValue;

        if (!_data[section].ContainsKey(key))
            return defaultValue;

        return _data[section][key];
    }

    public int GetInt(
        string section,
        string key,
        int defaultValue = 0)
    {
        string value =
            GetString(section, key);

        int result;

        if (!int.TryParse(
            value,
            NumberStyles.Any,
            CultureInfo.InvariantCulture,
            out result))
        {
            return defaultValue;
        }

        return result;
    }

    public long GetLong(
        string section,
        string key,
        long defaultValue = 0)
    {
        string value =
            GetString(section, key);

        long result;

        if (!long.TryParse(
            value,
            NumberStyles.Any,
            CultureInfo.InvariantCulture,
            out result))
        {
            return defaultValue;
        }

        return result;
    }

    public float GetFloat(
        string section,
        string key,
        float defaultValue = 0f)
    {
        string value =
            GetString(section, key);

        float result;

        if (!float.TryParse(
            value,
            NumberStyles.Any,
            CultureInfo.InvariantCulture,
            out result))
        {
            return defaultValue;
        }

        return result;
    }

    public double GetDouble(
        string section,
        string key,
        double defaultValue = 0.0)
    {
        string value =
            GetString(section, key);

        double result;

        if (!double.TryParse(
            value,
            NumberStyles.Any,
            CultureInfo.InvariantCulture,
            out result))
        {
            return defaultValue;
        }

        return result;
    }

    public bool GetBool(
        string section,
        string key,
        bool defaultValue = false)
    {
        string value =
            GetString(section, key);

        if (string.IsNullOrWhiteSpace(value))
            return defaultValue;

        value = value.Trim().ToLowerInvariant();

        if (value == "true")
            return true;

        if (value == "false")
            return false;

        if (value == "1")
            return true;

        if (value == "0")
            return false;

        return defaultValue;
    }

    private void EnsureSection(string section)
    {
        if (_data.ContainsKey(section))
            return;

        _data.Add(
            section,
            new Dictionary<string, string>(
                StringComparer.OrdinalIgnoreCase));
    }

    public void SetString(
        string section,
        string key,
        string value)
    {
        EnsureSection(section);

        _data[section][key] = value;
    }

    public void SetInt(
        string section,
        string key,
        int value)
    {
        SetString(
            section,
            key,
            value.ToString(
                CultureInfo.InvariantCulture));
    }

    public void SetLong(
        string section,
        string key,
        long value)
    {
        SetString(
            section,
            key,
            value.ToString(
                CultureInfo.InvariantCulture));
    }

    public void SetFloat(
        string section,
        string key,
        float value)
    {
        SetString(
            section,
            key,
            value.ToString(
                CultureInfo.InvariantCulture));
    }

    public void SetDouble(
        string section,
        string key,
        double value)
    {
        SetString(
            section,
            key,
            value.ToString(
                CultureInfo.InvariantCulture));
    }

    public void SetBool(
        string section,
        string key,
        bool value)
    {
        SetString(
            section,
            key,
            value ? "true" : "false");
    }

    public void RemoveKey(
        string section,
        string key)
    {
        if (!_data.ContainsKey(section))
            return;

        if (_data[section].ContainsKey(key))
            _data[section].Remove(key);
    }

    public void RemoveSection(
        string section)
    {
        if (_data.ContainsKey(section))
            _data.Remove(section);
    }

    public void Save()
    {
        List<string> output =
            new List<string>();

        foreach (var section in _data)
        {
            output.Add(
                "[" + section.Key + "]");

            foreach (var pair in section.Value)
            {
                output.Add(
                    pair.Key + "=" + pair.Value);
            }

            output.Add("");
        }

        string folder =
            Path.GetDirectoryName(_path);

        if (!Directory.Exists(folder))
        {
            Directory.CreateDirectory(folder);
        }

        File.WriteAllLines(
            _path,
            output.ToArray());
    }
}
#endregion


namespace LifeSimulator
{
    public static class LSPaths
    {
        public static readonly string Root =
            Path.Combine("scripts", "LifeSimulator");

        public static readonly string Player =
            Path.Combine(Root, "player.ini");

        public static readonly string Economy =
            Path.Combine(Root, "economy.ini");

        public static readonly string Vehicles =
            Path.Combine(Root, "vehicles.ini");

        public static readonly string Dealer =
            Path.Combine(Root, "dealer.ini");

        public static readonly string Businesses =
            Path.Combine(Root, "business.ini");

        public static readonly string Properties =
            Path.Combine(Root, "properties.ini");

        public static readonly string Settings =
            Path.Combine(Root, "settings.ini");

        public static void CreateFolders()
        {
            if (!Directory.Exists(Root))
            {
                Directory.CreateDirectory(Root);
            }
        }
    }
    public class PlayerData
    {
        // Money

        public double Cash = 5000;

        public double Bank = 10000;

        public double Debt = 0;

        // Needs

        public float Hunger = 100f;

        public float Thirst = 100f;

        public float Energy = 100f;

        public float Stress = 0f;

        // Reputation

        public int Reputation = 0;

        public int PoliceReputation = 0;

        public int MafiaReputation = 0;

        public int DealerReputation = 0;

        // Job

        public string CurrentJob = "";

        // Phone

        public string PhoneNumber = "";

        // Licenses

        public bool DriverLicense = false;

        public bool TruckLicense = false;

        public bool BikeLicense = false;

        public bool BoatLicense = false;

        public bool PilotLicense = false;

        // Properties

        public string CurrentHouse = "";

        public string CurrentBusiness = "";

        // Vehicle

        public string CurrentVehicle = "";

        // Statistics

        public double TotalMoneyEarned = 0;

        public double TotalMoneySpent = 0;

        public int DaysPlayed = 0;

        public int JobsCompleted = 0;

    }

    public class LifeSimulator : Script
        {
            private static GameManager _game;

            public LifeSimulator()
            {
                _game = new GameManager();

                _game.Initialize();

                Tick += OnTick;

                Aborted += OnAbort;

                Interval = 10;
            }

            private void OnTick(object sender, EventArgs e)
            {
                _game.Update();
            }

            private void OnAbort(object sender, EventArgs e)
            {
                _game.Shutdown();
            }
        }
    }

    //game manager
    namespace LifeSimulator
    {
        public class GameManager
        {
            public static GameManager Instance;

            public TickManager Tick;

            public TimeManager Time;

            public SaveManager Save;

            public PlayerData Player;

            public VehicleManager Vehicle;

            public GameManager()
            {
                Instance = this;
            }

            public void Initialize()
            {
                LSPaths.CreateFolders();

                Player = new PlayerData();

                Tick = new TickManager();

                Time = new TimeManager();

                Save = new SaveManager();

                Vehicle = new VehicleManager();

                Save.Load();
            }

            public void Update()
            {
                Tick.Update();

                Time.Update();

                Save.AutoSave();

                Vehicle.Update();
            }

            public void Shutdown()
            {
                Save.Save();
            }
        }
    }


    namespace LifeSimulator
    {
        public class TickManager
        {
            private int _next100;

            private int _next1000;

            private int _next60000;

            public bool EveryFrame;

            public bool Every100ms;

            public bool EverySecond;

            public bool EveryMinute;

            public void Update()
            {
                EveryFrame = true;

                Every100ms = false;

                EverySecond = false;

                EveryMinute = false;

                int time = Game.GameTime;

                if (time >= _next100)
                {
                    Every100ms = true;

                    _next100 = time + 100;
                }

                if (time >= _next1000)
                {
                    EverySecond = true;

                    _next1000 = time + 1000;
                }

                if (time >= _next60000)
                {
                    EveryMinute = true;

                    _next60000 = time + 60000;
                }
            }
        }
    }


    namespace LifeSimulator
    {
        public class TimeManager
        {
            public int Hour;

            public int Minute;

            public int Day;

            public int Month;

            public int Year;

            public void Update()
            {
                Hour =
                    Function.Call<int>(Hash.GET_CLOCK_HOURS);

                Minute =
                    Function.Call<int>(Hash.GET_CLOCK_MINUTES);

                Day =
                    Function.Call<int>(Hash.GET_CLOCK_DAY_OF_MONTH);

                Month =
                    Function.Call<int>(Hash.GET_CLOCK_MONTH);

                Year =
                    Function.Call<int>(Hash.GET_CLOCK_YEAR);
            }
        }
    }


    namespace LifeSimulator
    {
        public class SaveManager
        {
            private IniFile _playerIni;

            public void Load()
            {
                _playerIni = new IniFile(LSPaths.Player);

                GameManager.Instance.Player.Cash =
                    _playerIni.GetDouble("Player", "Cash", 5000);

                GameManager.Instance.Player.Bank =
                    _playerIni.GetDouble("Player", "Bank", 10000);

                GameManager.Instance.Player.Debt =
                    _playerIni.GetDouble("Player", "Debt", 0);

                GameManager.Instance.Player.Hunger =
                    _playerIni.GetFloat("Needs", "Hunger", 100);

                GameManager.Instance.Player.Thirst =
                    _playerIni.GetFloat("Needs", "Thirst", 100);

                GameManager.Instance.Player.Energy =
                    _playerIni.GetFloat("Needs", "Energy", 100);

                GameManager.Instance.Player.Stress =
                    _playerIni.GetFloat("Needs", "Stress", 0);

                GameManager.Instance.Player.CurrentJob =
                    _playerIni.GetString("Player", "Job", "");

                GameManager.Instance.Player.PhoneNumber =
                    _playerIni.GetString("Player", "Phone", "");

                GameManager.Instance.Player.DriverLicense =
                    _playerIni.GetBool("Licenses", "Driver", false);

                GameManager.Instance.Player.TruckLicense =
                    _playerIni.GetBool("Licenses", "Truck", false);

                GameManager.Instance.Player.BikeLicense =
                    _playerIni.GetBool("Licenses", "Bike", false);

                GameManager.Instance.Player.BoatLicense =
                    _playerIni.GetBool("Licenses", "Boat", false);

                GameManager.Instance.Player.PilotLicense =
                    _playerIni.GetBool("Licenses", "Pilot", false);

                GameManager.Instance.Player.Reputation =
                    _playerIni.GetInt("Reputation", "General", 0);

                GameManager.Instance.Player.PoliceReputation =
                    _playerIni.GetInt("Reputation", "Police", 0);

                GameManager.Instance.Player.MafiaReputation =
                    _playerIni.GetInt("Reputation", "Mafia", 0);

                GameManager.Instance.Player.DealerReputation =
                    _playerIni.GetInt("Reputation", "Dealer", 0);

                GameManager.Instance.Player.TotalMoneyEarned =
                    _playerIni.GetDouble("Stats", "Earned", 0);

                GameManager.Instance.Player.TotalMoneySpent =
                    _playerIni.GetDouble("Stats", "Spent", 0);

                GameManager.Instance.Player.DaysPlayed =
                    _playerIni.GetInt("Stats", "Days", 0);

                GameManager.Instance.Player.JobsCompleted =
                    _playerIni.GetInt("Stats", "Jobs", 0);
            }

            public void Save()
            {
                if (_playerIni == null)
                {
                    _playerIni = new IniFile(LSPaths.Player);
                }

                _playerIni.SetDouble(
                    "Player",
                    "Cash",
                    GameManager.Instance.Player.Cash);

                _playerIni.SetDouble(
                    "Player",
                    "Bank",
                    GameManager.Instance.Player.Bank);

                _playerIni.SetDouble(
                    "Player",
                    "Debt",
                    GameManager.Instance.Player.Debt);

                _playerIni.SetFloat(
                    "Needs",
                    "Hunger",
                    GameManager.Instance.Player.Hunger);

                _playerIni.SetFloat(
                    "Needs",
                    "Thirst",
                    GameManager.Instance.Player.Thirst);

                _playerIni.SetFloat(
                    "Needs",
                    "Energy",
                    GameManager.Instance.Player.Energy);

                _playerIni.SetFloat(
                    "Needs",
                    "Stress",
                    GameManager.Instance.Player.Stress);

                _playerIni.SetString(
                    "Player",
                    "Job",
                    GameManager.Instance.Player.CurrentJob);

                _playerIni.SetString(
                    "Player",
                    "Phone",
                    GameManager.Instance.Player.PhoneNumber);

                _playerIni.SetBool(
                    "Licenses",
                    "Driver",
                    GameManager.Instance.Player.DriverLicense);

                _playerIni.SetBool(
                    "Licenses",
                    "Truck",
                    GameManager.Instance.Player.TruckLicense);

                _playerIni.SetBool(
                    "Licenses",
                    "Bike",
                    GameManager.Instance.Player.BikeLicense);

                _playerIni.SetBool(
                    "Licenses",
                    "Boat",
                    GameManager.Instance.Player.BoatLicense);

                _playerIni.SetBool(
                    "Licenses",
                    "Pilot",
                    GameManager.Instance.Player.PilotLicense);

                _playerIni.SetInt(
                    "Reputation",
                    "General",
                    GameManager.Instance.Player.Reputation);

                _playerIni.SetInt(
                    "Reputation",
                    "Police",
                    GameManager.Instance.Player.PoliceReputation);

                _playerIni.SetInt(
                    "Reputation",
                    "Mafia",
                    GameManager.Instance.Player.MafiaReputation);

                _playerIni.SetInt(
                    "Reputation",
                    "Dealer",
                    GameManager.Instance.Player.DealerReputation);

                _playerIni.SetDouble(
                    "Stats",
                    "Earned",
                    GameManager.Instance.Player.TotalMoneyEarned);

                _playerIni.SetDouble(
                    "Stats",
                    "Spent",
                    GameManager.Instance.Player.TotalMoneySpent);

                _playerIni.SetInt(
                    "Stats",
                    "Days",
                    GameManager.Instance.Player.DaysPlayed);

                _playerIni.SetInt(
                    "Stats",
                    "Jobs",
                    GameManager.Instance.Player.JobsCompleted);

                _playerIni.Save();
            }

            public void AutoSave()
            {
                if (GameManager.Instance.Tick.EveryMinute)
                {
                    Save();
                }
            }
        }
    }

    namespace LifeSimulator
    {
        public class OwnedVehicle
        {
            // Identificare

            public string Id = "";

            public string Owner = "";

            public string Model = "";

            public string Plate = "";

            // Combustibil

            public float Fuel = 100.0f;

            // Kilometraj

            public float Mileage = 0.0f;

            // Uzură motor (0 = nou, 100 = distrus)

            public float EngineWear = 0.0f;

            // Asigurare

            public bool Insurance = false;

            // Ultimul service (ziua din joc)

            public int LastService = 0;

            // Interval service (km)

            public int ServiceInterval = 10000;

            // Garajul unde este depozitat

            public string Garage = "";

            // Calcule utile

            public bool NeedsService
            {
                get
                {
                    return Mileage >= LastService + ServiceInterval;
                }
            }

            public float EngineHealth
            {
                get
                {
                    return 100.0f - EngineWear;
                }
            }
        }
    }


    namespace LifeSimulator
    {
        public class VehicleManager
        {
            private readonly List<OwnedVehicle> _vehicles =
                new List<OwnedVehicle>();

            public IReadOnlyList<OwnedVehicle> Vehicles => _vehicles;

            public OwnedVehicle CreateVehicle(
                string owner,
                string model,
                string plate)
            {
                OwnedVehicle vehicle = new OwnedVehicle();

                vehicle.Id = Guid.NewGuid().ToString();

                vehicle.Owner = owner;

                vehicle.Model = model;

                vehicle.Plate = plate;

                vehicle.Fuel = 100f;

                vehicle.Mileage = 0f;

                vehicle.EngineWear = 0f;

                vehicle.Insurance = false;

                vehicle.LastService = 0;

                vehicle.ServiceInterval = 10000;

                vehicle.Garage = "";

                _vehicles.Add(vehicle);

                return vehicle;
            }

            public void AddVehicle(OwnedVehicle vehicle)
            {
                if (vehicle == null)
                    return;

                _vehicles.Add(vehicle);
            }

            public void RemoveVehicle(string id)
            {
                _vehicles.RemoveAll(v => v.Id == id);
            }

            public OwnedVehicle GetVehicle(string id)
            {
                return _vehicles.Find(v => v.Id == id);
            }

            public OwnedVehicle GetCurrentVehicle()
            {
                if (string.IsNullOrEmpty(GameManager.Instance.Player.CurrentVehicle))
                    return null;

                return GetVehicle(GameManager.Instance.Player.CurrentVehicle);
            }

            public void Refuel(string id, float liters)
            {
                OwnedVehicle vehicle = GetVehicle(id);

                if (vehicle == null)
                    return;

                vehicle.Fuel += liters;

                if (vehicle.Fuel > 100f)
                    vehicle.Fuel = 100f;
            }

            public void ConsumeFuel(string id, float amount)
            {
                OwnedVehicle vehicle = GetVehicle(id);

                if (vehicle == null)
                    return;

                vehicle.Fuel -= amount;

                if (vehicle.Fuel < 0f)
                    vehicle.Fuel = 0f;
            }

            public void AddMileage(string id, float km)
            {
                OwnedVehicle vehicle = GetVehicle(id);

                if (vehicle == null)
                    return;

                vehicle.Mileage += km;
            }

            public void DamageEngine(string id, float amount)
            {
                OwnedVehicle vehicle = GetVehicle(id);

                if (vehicle == null)
                    return;

                vehicle.EngineWear += amount;

                if (vehicle.EngineWear > 100f)
                    vehicle.EngineWear = 100f;
            }

            public void RepairEngine(string id)
            {
                OwnedVehicle vehicle = GetVehicle(id);

                if (vehicle == null)
                    return;

                vehicle.EngineWear = 0f;

                vehicle.LastService = (int)vehicle.Mileage;
            }

            public void SetGarage(string id, string garage)
            {
                OwnedVehicle vehicle = GetVehicle(id);

                if (vehicle == null)
                    return;

                vehicle.Garage = garage;
            }

            public void Update()
            {
                // momentan gol
                // aici vom calcula consumul,
                // uzura si kilometrajul in timp real
            }
        }
    }