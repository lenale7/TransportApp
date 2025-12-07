using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace TransportApp
{
    public static class Vehicles
    {
        public static List<Transport> AllVehicles = new List<Transport>();
        private const string FileName = "vehicles.txt";

        public static void Add(Transport vehicle)
        {
            AllVehicles.Add(vehicle);
            SaveToFile();
        }

        public static void SaveToFile()
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(FileName))
                {
                    foreach (var vehicle in AllVehicles)
                    {
                        writer.WriteLine($"{vehicle.GetType().Name}|{vehicle.ToFileString()}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при сохранении в файл: {ex.Message}");
            }
        }

        public static void LoadFromFile()
        {
            AllVehicles.Clear();

            if (!File.Exists(FileName)) return;

            try
            {
                var lines = File.ReadAllLines(FileName);
                Console.WriteLine($"Найдено {lines.Length} записей в файле");

                foreach (var line in lines)
                {
                    var parts = line.Split('|');
                    if (parts.Length < 2) continue;

                    var typeName = parts[0];
                    var data = parts.Skip(1).ToArray();

                    Console.WriteLine($"Загрузка: {typeName} с {data.Length} параметрами");

                    Transport vehicle = CreateVehicleFromString(typeName, data);
                    if (vehicle != null)
                    {
                        Console.WriteLine($"Успешно загружен {typeName}");
                        AllVehicles.Add(vehicle);
                    }
                    else
                    {
                        Console.WriteLine($"Ошибка загрузки {typeName}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке из файла: {ex.Message}");
            }
        }
        private static int SafeParseInt(string value, int defaultValue = 0)
        {
            return int.TryParse(value, out int result) ? result : defaultValue;
        }

        private static float SafeParseFloat(string value, float defaultValue = 0f)
        {
            return float.TryParse(value, out float result) ? result : defaultValue;
        }

        private static double SafeParseDouble(string value, double defaultValue = 0.0)
        {
            return double.TryParse(value, out double result) ? result : defaultValue;
        }
        private static string GetSafeString(string value, string defaultValue = "")
        {
            return string.IsNullOrWhiteSpace(value) ? defaultValue : value;
        }
        private static Transport CreateVehicleFromString(string typeName, string[] data)
        {
            try
            {
                switch (typeName)
                {
                    case "Bus":
                        if (data.Length < 5) return null;
                        return new Bus(
                            routeNumber: int.Parse(data[4]),
                            productionYear: int.Parse(data[0]),
                            passengerCapacity: int.Parse(data[1]),
                            wheelCount: int.Parse(data[2]),
                            terrainType: data[3]);
                    case "Airplane":
                        if (data.Length < 7) return null;
                        return new Airplane(
                            airline: GetSafeString(data[6], "Unknown"),
                            productionYear: SafeParseInt(data[0]),
                            passengerCapacity: SafeParseInt(data[1]),
                            engineType: GetSafeString(data[2]),
                            propulsionType: GetSafeString(data[3]),
                            maxAltitude: SafeParseDouble(data[4]),
                            wingspan: SafeParseDouble(data[5]));
                    case "CityBus":
                        if (data.Length < 5) return null;
                        return new CityBus(
                            routeNumber: int.Parse(data[4]),
                            productionYear: int.Parse(data[0]),
                            passengerCapacity: int.Parse(data[1]),
                            wheelCount: int.Parse(data[2]),
                            terrainType: data[3]);

                    case "TourBus":
                        if (data.Length < 5) return null;
                        return new TourBus(
                            tourNumber: int.Parse(data[4]),
                            productionYear: int.Parse(data[0]),
                            passengerCapacity: int.Parse(data[1]),
                            wheelCount: int.Parse(data[2]),
                            terrainType: data[3]);
                    case "FireTruck":
                        if (data.Length < 6) return null;
                        return new FireTruck(
                            hoseCount: int.Parse(data[5]),
                            productionYear: int.Parse(data[0]),
                            passengerCapacity: int.Parse(data[1]),
                            wheelCount: int.Parse(data[2]),
                            terrainType: data[3],
                            cargoCapacity: double.Parse(data[4]));

                    case "Ambulance":
                        if (data.Length < 6) return null;
                        return new Ambulance(
                            equipmentCount: int.Parse(data[5]),
                            productionYear: int.Parse(data[0]),
                            passengerCapacity: int.Parse(data[1]),
                            wheelCount: int.Parse(data[2]),
                            terrainType: data[3],
                            cargoCapacity: double.Parse(data[4]));
                    case "Helicopter":
                        return Helicopter.CreateFromString(data);
                    case "Glider":
                        return Glider.CreateFromString(data);
                    case "Airship":
                        return Airship.CreateFromString(data);
                    case "HotAirBalloon":
                        return HotAirBalloon.CreateFromString(data);
                    case "Ferry":
                        return Ferry.CreateFromString(data);
                    case "CruiseShip":
                        return CruiseShip.CreateFromString(data);
                    case "Submarine":
                        return Submarine.CreateFromString(data);
                    case "Train":
                        if (data.Length < 5) return null;
                        return new Train(
                            carCount: int.Parse(data[4]),
                            productionYear: int.Parse(data[0]),
                            passengerCapacity: int.Parse(data[1]),
                            wheelCount: int.Parse(data[2]),
                            terrainType: data[3]);

                    case "Tram":
                        if (data.Length < 5) return null;
                        return new Tram(
                            trackNumber: int.Parse(data[4]),
                            productionYear: int.Parse(data[0]),
                            passengerCapacity: int.Parse(data[1]),
                            wheelCount: int.Parse(data[2]),
                            terrainType: data[3]);

                    case "Truck":
                        if (data.Length < 6) return null;
                        return new Truck(
                            axleCount: int.Parse(data[5]),
                            productionYear: int.Parse(data[0]),
                            passengerCapacity: int.Parse(data[1]),
                            wheelCount: int.Parse(data[2]),
                            terrainType: data[3],
                            cargoCapacity: double.Parse(data[4]));
                    case "ContainerShip":
                        if (data.Length < 6) return null;
                        return new ContainerShip(
                            containerCapacity: int.Parse(data[5]),
                            productionYear: int.Parse(data[0]),
                            passengerCapacity: int.Parse(data[1]),
                            wheelCount: int.Parse(data[2]),
                            terrainType: data[3],
                            cargoCapacity: double.Parse(data[4]));
                    case "Bicycle":
                        if (data.Length < 6) return null;
                        return new Bicycle(
                            gears: SafeParseInt(data[4]),
                            productionYear: SafeParseInt(data[0]),
                            passengerCapacity: SafeParseInt(data[1]),
                            wheelCount: SafeParseInt(data[2]),
                            terrainType: data[3],
                            weight: SafeParseFloat(data[5]));

                    case "Scooter":
                        if (data.Length < 6) return null;
                        return new Scooter(
                            batteryCapacity: SafeParseInt(data[4]),
                            productionYear: SafeParseInt(data[0]),
                            passengerCapacity: SafeParseInt(data[1]),
                            wheelCount: SafeParseInt(data[2]),
                            terrainType: data[3],
                            weight: SafeParseFloat(data[5]));

                    case "Segway":
                        if (data.Length < 6) return null;
                        return new Segway(
                            balanceMode: SafeParseInt(data[4]),
                            productionYear: SafeParseInt(data[0]),
                            passengerCapacity: SafeParseInt(data[1]),
                            wheelCount: SafeParseInt(data[2]),
                            terrainType: data[3],
                            weight: SafeParseFloat(data[5]));

                    case "Bathyscaphe":
                        return Bathyscaphe.CreateFromString(data);
                    default:
                        return null;
                }
            }
            catch
            {
                return null;
            }
        }
    }
}