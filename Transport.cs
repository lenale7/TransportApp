using System;
using System.Collections.Generic;

namespace TransportApp
{
    public abstract class Transport
    {
        protected int productionYear;
        protected int passengerCapacity;
        public int ProductionYear
        {
            get => productionYear;
            protected set => productionYear = value;
        }
        public int PassengerCapacity
        {
            get => passengerCapacity;
            protected set => passengerCapacity = value;
        }
        public Transport(int productionYear, int passengerCapacity)
        {
            this.productionYear = productionYear;
            this.passengerCapacity = passengerCapacity;
        }
        public virtual string DisplayInfo()
        {
            return $"Год выпуска: {productionYear}\nВместимость: {passengerCapacity} пассажиров";
        }
        public virtual string ToFileString()
        {
            return $"{productionYear}|{passengerCapacity}";
        }
        public abstract void StartEngine();
        public abstract void StopEngine();
    }

    public abstract class GroundTransport : Transport
    {
        protected int wheelCount;
        protected string terrainType;
        public GroundTransport(int productionYear, int passengerCapacity, int wheelCount, string terrainType)
            : base(productionYear, passengerCapacity)
        {
            this.wheelCount = wheelCount;
            this.terrainType = terrainType;
        }
        public int WheelCount
        {
            get => wheelCount;
            protected set => wheelCount = value;
        }
        public string TerrainType
        {
            get => terrainType;
            protected set => terrainType = value;
        }
        public override string ToFileString()
        {
            return base.ToFileString() + $"|{wheelCount}|{terrainType}";
        }
        public override string DisplayInfo()
        {
            return base.DisplayInfo() + $"\nКолеса: {wheelCount}\nТип поверхности: {terrainType}";
        }
    }
    public abstract class WaterTransport : Transport
    {
        protected string engineType;
        protected string hullType;
        protected double displacement;
        public string EngineType
        {
            get => engineType;
            protected set => engineType = value;
        }
        public string HullType
        {
            get => hullType;
            protected set => hullType = value;
        }
        public double Displacement
        {
            get => displacement;
            protected set => displacement = value;
        }
        public WaterTransport(int productionYear, int passengerCapacity, string engineType, string hullType, double displacement)
            : base(productionYear, passengerCapacity)
        {
            this.engineType = engineType;
            this.hullType = hullType;
            this.displacement = displacement;
        }
        public override string ToFileString()
        {
            return base.ToFileString() + $"|{engineType}|{hullType}|{displacement}";
        }
        public override string DisplayInfo()
        {
            return base.DisplayInfo() + $"\nДвигатель: {engineType}\nТип корпуса: {hullType}\nВодоизмещение: {displacement} т";
        }
        public void DropAnchor()
        {
            Console.WriteLine("Якорь опущен");
        }
        public void LiftAnchor()
        {
            Console.WriteLine("Якорь поднят");
        }
    }
    public abstract class AirTransport : Transport
    {
        protected string engineType;
        protected string propulsionType;
        protected double maxAltitude;
        public string EngineType
        {
            get => engineType;
            protected set => engineType = value;
        }
        public string PropulsionType
        {
            get => propulsionType;
            protected set => propulsionType = value;
        }
        public double MaxAltitude
        {
            get => maxAltitude;
            protected set => maxAltitude = value;
        }
        public AirTransport(int productionYear, int passengerCapacity, string engineType, string propulsionType, double maxAltitude)
            : base(productionYear, passengerCapacity)
        {
            this.engineType = engineType;
            this.propulsionType = propulsionType;
            this.maxAltitude = maxAltitude;
        }
        public override string ToFileString()
        {
            return base.ToFileString() + $"|{engineType}|{propulsionType}|{maxAltitude}";
        }
        public override string DisplayInfo()
        {
            return base.DisplayInfo() + $"\nДвигатель: {engineType}\nТип двигателя: {propulsionType}\nМакс. высота: {maxAltitude} м";
        }
        public abstract void Takeoff();
        public abstract void Land();
    }
    public abstract class PassengerTransport : GroundTransport
    {
        public PassengerTransport(int productionYear, int passengerCapacity, int wheelCount, string terrainType)
            : base(productionYear, passengerCapacity, wheelCount, terrainType)
        {
        }
    }
    public abstract class CargoTransport : GroundTransport
    {
        protected double cargoCapacity;
        public double CargoCapacity
        {
            get => cargoCapacity;
            protected set => cargoCapacity = value;
        }
        public CargoTransport(int productionYear, int passengerCapacity, int wheelCount, string terrainType, double cargoCapacity)
            : base(productionYear, passengerCapacity, wheelCount, terrainType)
        {
            this.cargoCapacity = cargoCapacity;
        }
        public override string ToFileString()
        {
            return base.ToFileString() + $"|{cargoCapacity}";
        }
        public void LoadCargo(double amount)
        {
            Console.WriteLine($"Загружено {amount} кг груза");
        }
        public void UnloadCargo(double amount)
        {
            Console.WriteLine($"Выгружено {amount} кг груза");
        }
    }
    public abstract class SIM : GroundTransport
    {
        protected float weight;
        public float Weight
        {
            get => weight;
            protected set => weight = value;
        }
        public SIM(int productionYear, int passengerCapacity, int wheelCount, string terrainType, float weight)
            : base(productionYear, passengerCapacity, wheelCount, terrainType)
        {
            this.weight = weight;
        }
        public override string ToFileString()
        {
            return base.ToFileString() + $"|{weight}";
        }
        public virtual void Fold() { }
        public virtual void Unfold() { }
    }
    public abstract class SurfaceWater : WaterTransport
    {
        public SurfaceWater(int productionYear, int passengerCapacity, string engineType, string hullType, double displacement)
            : base(productionYear, passengerCapacity, engineType, hullType, displacement)
        {
        }
        public void Sail()
        {
            Console.WriteLine("Корабль плывет по поверхности");
        }
    }
    public abstract class Underwater : WaterTransport
    {
        protected double maxDepth;
        public double MaxDepth
        {
            get => maxDepth;
            protected set => maxDepth = value;
        }
        public Underwater(int productionYear, int passengerCapacity, string engineType, string hullType, double displacement, double maxDepth)
            : base(productionYear, passengerCapacity, engineType, hullType, displacement)
        {
            this.maxDepth = maxDepth;
        }
        public override string ToFileString()
        {
            return base.ToFileString() + $"|{maxDepth}";
        }
        public abstract void Dive(double depth);
        public abstract void Surface();
    }
    public abstract class LighterThanAir : AirTransport
    {
        protected double gasVolume;
        public double GasVolume
        {
            get => gasVolume;
            protected set => gasVolume = value;
        }
        public LighterThanAir(int productionYear, int passengerCapacity, string engineType, string propulsionType, double maxAltitude, double gasVolume)
            : base(productionYear, passengerCapacity, engineType, propulsionType, maxAltitude)
        {
            this.gasVolume = gasVolume;
        }
        public override string ToFileString()
        {
            return base.ToFileString() + $"|{gasVolume}";
        }
        public void ReleaseGas(double amount)
        {
            Console.WriteLine($"Выпущено {amount} м³ газа");
        }
    }
    public abstract class HeavierThanAir : AirTransport
    {
        protected double wingspan;
        public double Wingspan
        {
            get => wingspan;
            protected set => wingspan = value;
        }
        public HeavierThanAir(int productionYear, int passengerCapacity, string engineType, string propulsionType, double maxAltitude, double wingspan)
            : base(productionYear, passengerCapacity, engineType, propulsionType, maxAltitude)
        {
            this.wingspan = wingspan;
        }
        public override string ToFileString()
        {
            return base.ToFileString() + $"|{wingspan}";
        }
        public void FlapWings()
        {
            Console.WriteLine("Крылья взмахнули");
        }
    }
    public class Bus : PassengerTransport
    {
        private int routeNumber;
        public Bus(int routeNumber, int productionYear, int passengerCapacity, int wheelCount, string terrainType)
            : base(productionYear, passengerCapacity, wheelCount, terrainType)
        {
            this.routeNumber = routeNumber;
        }
        public int RouteNumber
        {
            get => routeNumber;
            set => routeNumber = value;
        }
        public override string ToFileString()
        {
            return base.ToFileString() + $"|{routeNumber}";
        }
        public static Bus CreateFromString(string[] parts)
        {
            return new Bus(
                int.Parse(parts[5]),
                int.Parse(parts[0]),
                int.Parse(parts[1]),
                int.Parse(parts[3]),
                parts[4]);
        }
        public override string DisplayInfo()
        {
            return $"Маршрут: {routeNumber}, Вместимость: {passengerCapacity} пасс." +
                   $"\nГод выпуска: {productionYear}" +
                   $"\nКолеса: {wheelCount}, Тип поверхности: {terrainType}";
        }
        public override void StartEngine()
        {
            Console.WriteLine("Двигатель автобуса запущен");
        }
        public override void StopEngine()
        {
            Console.WriteLine("Двигатель автобуса остановлен");
        }
    }
    public class Train : PassengerTransport
    {
        private int carCount;
        public int CarCount
        {
            get => carCount;
            protected set => carCount = value;
        }
        public Train(int carCount, int productionYear, int passengerCapacity, int wheelCount, string terrainType)
            : base(productionYear, passengerCapacity, wheelCount, terrainType)
        {
            this.carCount = carCount;
        }
        public override string ToFileString()
        {
            return base.ToFileString() + $"|{carCount}";
        }
        public static Train CreateFromString(string[] parts)
        {
            return new Train(
                int.Parse(parts[5]),
                int.Parse(parts[0]),
                int.Parse(parts[1]),
                int.Parse(parts[3]),
                parts[4]);
        }
        public override string DisplayInfo()
        {
            return base.DisplayInfo() +
                $"\nТип: Поезд\nКоличество вагонов: {carCount}\nВместимость: {passengerCapacity} пассажиров";
        }
        public override void StartEngine()
        {
            Console.WriteLine("Двигатель поезда запущен");
        }
        public override void StopEngine()
        {
            Console.WriteLine("Двигатель поезда остановлен");
        }
        public void CoupleCars()
        {
            Console.WriteLine("Вагоны сцеплены");
        }
    }
    public class Tram : PassengerTransport
    {
        private int trackNumber;
        public int TrackNumber
        {
            get => trackNumber;
            protected set => trackNumber = value;
        }
        public Tram(int trackNumber, int productionYear, int passengerCapacity, int wheelCount, string terrainType)
            : base(productionYear, passengerCapacity, wheelCount, terrainType)
        {
            this.trackNumber = trackNumber;
        }
        public override string ToFileString()
        {
            return base.ToFileString() + $"|{trackNumber}";
        }
        public static Tram CreateFromString(string[] parts)
        {
            return new Tram(
                int.Parse(parts[5]),
                int.Parse(parts[0]),
                int.Parse(parts[1]),
                int.Parse(parts[3]),
                parts[4]);
        }
        public override string DisplayInfo()
        {
            return base.DisplayInfo() +
                $"\nТип: Трамвай\nНомер пути: {trackNumber}\nВместимость: {passengerCapacity} пассажиров";
        }
        public override void StartEngine()
        {
            Console.WriteLine("Двигатель трамвая запущен");
        }
        public override void StopEngine()
        {
            Console.WriteLine("Двигатель трамвая остановлен");
        }
        public void SwitchTrack()
        {
            Console.WriteLine("Переключение пути");
        }
    }
    public class Truck : CargoTransport
    {
        private int axleCount;
        public int AxleCount
        {
            get => axleCount;
            protected set => axleCount = value;
        }
        public Truck(int axleCount, int productionYear, int passengerCapacity, int wheelCount, string terrainType, double cargoCapacity)
            : base(productionYear, passengerCapacity, wheelCount, terrainType, cargoCapacity)
        {
            this.axleCount = axleCount;
        }
        public override string ToFileString()
        {
            return base.ToFileString() + $"|{axleCount}";
        }
        public static Truck CreateFromString(string[] parts)
        {
            return new Truck(
                int.Parse(parts[6]),
                int.Parse(parts[0]),
                int.Parse(parts[1]),
                int.Parse(parts[3]),
                parts[4],
                double.Parse(parts[5]));
        }
        public override string DisplayInfo()
        {
            return base.DisplayInfo() +
                $"\nТип: Грузовик\nКоличество осей: {axleCount}\nГрузоподъемность: {cargoCapacity} кг";
        }
        public override void StartEngine()
        {
            Console.WriteLine("Двигатель грузовика запущен");
        }
        public override void StopEngine()
        {
            Console.WriteLine("Двигатель грузовика остановлен");
        }
        internal void SecureLoad()
        {
            Console.WriteLine("Груз закреплен");
        }
    }
    public class ContainerShip : CargoTransport
    {
        private int containerCapacity;
        public int ContainerCapacity
        {
            get => containerCapacity;
            protected set => containerCapacity = value;
        }
        public ContainerShip(int containerCapacity, int productionYear, int passengerCapacity, int wheelCount, string terrainType, double cargoCapacity)
            : base(productionYear, passengerCapacity, wheelCount, terrainType, cargoCapacity)
        {
            this.containerCapacity = containerCapacity;
        }
        public override string ToFileString()
        {
            return base.ToFileString() + $"|{containerCapacity}";
        }
        public static ContainerShip CreateFromString(string[] parts)
        {
            return new ContainerShip(
                int.Parse(parts[6]),
                int.Parse(parts[0]),
                int.Parse(parts[1]),
                int.Parse(parts[3]),
                parts[4],
                double.Parse(parts[5]));
        }
        public override string DisplayInfo()
        {
            return base.DisplayInfo() +
                $"\nТип: Контейнеровоз\nВместимость: {containerCapacity} контейнеров\nГрузоподъемность: {cargoCapacity} кг";
        }
        public override void StartEngine()
        {
            Console.WriteLine("Двигатель контейнеровоза запущен");
        }
        public override void StopEngine()
        {
            Console.WriteLine("Двигатель контейнеровоза остановлен");
        }
        public void LoadContainers()
        {
            Console.WriteLine("Контейнеры загружены");
        }
    }
    public class Bicycle : SIM
    {
        private int gears;
        public int Gears
        {
            get => gears;
            protected set => gears = value;
        }
        public Bicycle(int gears, int productionYear, int passengerCapacity, int wheelCount, string terrainType, float weight)
            : base(productionYear, passengerCapacity, wheelCount, terrainType, weight)
        {
            this.gears = gears;
        }
        public override string ToFileString()
        {
            return base.ToFileString() + $"|{gears}";
        }
        public static Bicycle CreateFromString(string[] parts)
        {
            return new Bicycle(
                int.Parse(parts[6]),
                int.Parse(parts[0]),
                int.Parse(parts[1]),
                int.Parse(parts[3]),
                parts[4],
                float.Parse(parts[5]));
        }
        public override string DisplayInfo()
        {
            return base.DisplayInfo() + $"\nТип: Велосипед\nПередач: {gears}\nВес: {weight} кг";
        }
        public override void StartEngine()
        {
            Console.WriteLine("Велосипед не имеет двигателя");
        }
        public override void StopEngine()
        {
            Console.WriteLine("Велосипед не имеет двигателя");
        }
        public override void Fold()
        {
            Console.WriteLine("Велосипед сложен");
        }
        public override void Unfold()
        {
            Console.WriteLine("Велосипед разложен");
        }
    }
    public class Scooter : SIM
    {
        private int batteryCapacity;
        public int BatteryCapacity
        {
            get => batteryCapacity;
            protected set => batteryCapacity = value;
        }
        public Scooter(int batteryCapacity, int productionYear, int passengerCapacity, int wheelCount, string terrainType, float weight)
            : base(productionYear, passengerCapacity, wheelCount, terrainType, weight)
        {
            this.batteryCapacity = batteryCapacity;
        }
        public override string ToFileString()
        {
            return base.ToFileString() + $"|{batteryCapacity}";
        }
        public static Scooter CreateFromString(string[] parts)
        {
            return new Scooter(
                int.Parse(parts[6]),
                int.Parse(parts[0]),
                int.Parse(parts[1]),
                int.Parse(parts[3]),
                parts[4],
                float.Parse(parts[5]));
        }
        public override string DisplayInfo()
        {
            return base.DisplayInfo() + $"\nТип: Скутер\nЕмкость батареи: {batteryCapacity} mAh\nВес: {weight} кг";
        }
        public override void StartEngine()
        {
            Console.WriteLine("Двигатель скутера запущен");
        }
        public override void StopEngine()
        {
            Console.WriteLine("Двигатель скутера остановлен");
        }
        public override void Fold()
        {
            Console.WriteLine("Скутер сложен");
        }
        public override void Unfold()
        {
            Console.WriteLine("Скутер разложен");
        }
        public void ChargeBattery()
        {
            Console.WriteLine("Зарядить батарею");
        }
    }
    public class Segway : SIM
    {
        private int balanceMode;
        public int BalanceMode
        {
            get => balanceMode;
            protected set => balanceMode = value;
        }
        public Segway(int balanceMode, int productionYear, int passengerCapacity, int wheelCount, string terrainType, float weight)
            : base(productionYear, passengerCapacity, wheelCount, terrainType, weight)
        {
            this.balanceMode = balanceMode;
        }
        public override string ToFileString()
        {
            return base.ToFileString() + $"|{balanceMode}";
        }
        public static Segway CreateFromString(string[] parts)
        {
            return new Segway(
                int.Parse(parts[6]),
                int.Parse(parts[0]),
                int.Parse(parts[1]),
                int.Parse(parts[3]),
                parts[4],
                float.Parse(parts[5]));
        }
        public override string DisplayInfo()
        {
            return base.DisplayInfo() + $"\nТип: Сегвей\nРежим баланса: {balanceMode}\nВес: {weight} кг";
        }
        public override void StartEngine()
        {
            Console.WriteLine("Двигатель сегвея запущен");
        }
        public override void StopEngine()
        {
            Console.WriteLine("Двигатель сегвея остановлен");
        }
        public override void Fold()
        {
            Console.WriteLine("Сегвей сложен");
        }
        public override void Unfold()
        {
            Console.WriteLine("Сегвей разложен");
        }
        public void AdjustBalance()
        {
            Console.WriteLine("Отрегулировать баланс");
        }
    }
    public class Ferry : SurfaceWater
    {
        private int vehicleCapacity;
        public int VehicleCapacity
        {
            get => vehicleCapacity;
            protected set => vehicleCapacity = value;
        }
        public Ferry(int vehicleCapacity, int productionYear, int passengerCapacity, string engineType, string hullType, double displacement)
            : base(productionYear, passengerCapacity, engineType, hullType, displacement)
        {
            this.vehicleCapacity = vehicleCapacity;
        }
        public override string ToFileString()
        {
            return base.ToFileString() + $"|{vehicleCapacity}";
        }
        public static Ferry CreateFromString(string[] parts)
        {
            return new Ferry(
                int.Parse(parts[5]),
                int.Parse(parts[0]),
                int.Parse(parts[1]),
                parts[2],
                parts[3],
                double.Parse(parts[4]));
        }
        public override string DisplayInfo()
        {
            return base.DisplayInfo() + $"\nТип: Паром\nВместимость: {vehicleCapacity} автомобилей";
        }
        public override void StartEngine()
        {
            Console.WriteLine("Двигатель парома запущен");
        }
        public override void StopEngine()
        {
            Console.WriteLine("Двигатель парома остановлен");
        }
        public void LoadVehicles()
        {
            Console.WriteLine("Транспортные средства загружены");
        }
    }

    public class CruiseShip : SurfaceWater
    {
        private int cabinCount;
        public int CabinCount
        {
            get => cabinCount;
            protected set => cabinCount = value;
        }
        public CruiseShip(int cabinCount, int productionYear, int passengerCapacity, string engineType, string hullType, double displacement)
            : base(productionYear, passengerCapacity, engineType, hullType, displacement)
        {
            this.cabinCount = cabinCount;
        }
        public override string ToFileString()
        {
            return base.ToFileString() + $"|{cabinCount}";
        }
        public static CruiseShip CreateFromString(string[] parts)
        {
            return new CruiseShip(
                int.Parse(parts[5]),
                int.Parse(parts[0]),
                int.Parse(parts[1]),
                parts[2],
                parts[3],
                double.Parse(parts[4]));
        }
        public override string DisplayInfo()
        {
            return base.DisplayInfo() + $"\nТип: Круизный лайнер\nКоличество кают: {cabinCount}";
        }
        public override void StartEngine()
        {
            Console.WriteLine("Двигатель круизного лайнера запущен");
        }
        public override void StopEngine()
        {
            Console.WriteLine("Двигатель круизного лайнера остановлен");
        }
        public void OrganizeExcursion()
        {
            Console.WriteLine("Экскурсия организована");
        }
    }
    public class Submarine : Underwater
    {
        private int crewCount;
        public int CrewCount
        {
            get => crewCount;
            protected set => crewCount = value;
        }
        public Submarine(int crewCount, int productionYear, int passengerCapacity, string engineType, string hullType, double displacement, double maxDepth)
            : base(productionYear, passengerCapacity, engineType, hullType, displacement, maxDepth)
        {
            this.crewCount = crewCount;
        }
        public override string ToFileString()
        {
            return base.ToFileString() + $"|{crewCount}";
        }
        public static Submarine CreateFromString(string[] parts)
        {
            return new Submarine(
                int.Parse(parts[6]),
                int.Parse(parts[0]),
                int.Parse(parts[1]),
                parts[2],
                parts[3],
                double.Parse(parts[4]),
                double.Parse(parts[5]));
        }
        public override string DisplayInfo()
        {
            return base.DisplayInfo() + $"\nТип: Подводная лодка\nЭкипаж: {crewCount} человек\nМакс. глубина: {maxDepth} м";
        }
        public override void StartEngine()
        {
            Console.WriteLine("Двигатель подлодки запущен");
        }
        public override void StopEngine()
        {
            Console.WriteLine("Двигатель подлодки остановлен");
        }
        public override void Dive(double depth)
        {
            Console.WriteLine($"Подлодка погружается на глубину {depth} метров");
        }
        public override void Surface()
        {
            Console.WriteLine("Подлодка всплывает");
        }
    }
    public class Bathyscaphe : Underwater
    {
        private int crewCount;
        public int CrewCount
        {
            get => crewCount;
            protected set => crewCount = value;
        }
        public Bathyscaphe(int crewCount, int productionYear, int passengerCapacity, string engineType, string hullType, double displacement, double maxDepth)
            : base(productionYear, passengerCapacity, engineType, hullType, displacement, maxDepth)
        {
            this.crewCount = crewCount;
        }
        public override string ToFileString()
        {
            return base.ToFileString() + $"|{crewCount}";
        }
        public static Bathyscaphe CreateFromString(string[] parts)
        {
            return new Bathyscaphe(
                int.Parse(parts[6]),
                int.Parse(parts[0]),
                int.Parse(parts[1]),
                parts[2],
                parts[3],
                double.Parse(parts[4]),
                double.Parse(parts[5]));
        }
        public override string DisplayInfo()
        {
            return base.DisplayInfo() + $"\nТип: Батискаф\nЭкипаж: {crewCount} человек\nМакс. глубина: {maxDepth} м";
        }
        public override void StartEngine()
        {
            Console.WriteLine("Двигатель батискафа запущен");
        }
        public override void StopEngine()
        {
            Console.WriteLine("Двигатель батискафа остановлен");
        }
        public override void Dive(double depth)
        {
            Console.WriteLine($"Батискаф погружается на глубину {depth} метров");
        }
        public override void Surface()
        {
            Console.WriteLine("Батискаф всплывает");
        }
        internal void CollectSamples()
        {
            Console.WriteLine("Образцы собраны");
        }
    }
    public class Airship : LighterThanAir
    {
        private string gasType;
        public string GasType
        {
            get => gasType;
            protected set => gasType = value;
        }
        public Airship(string gasType, int productionYear, int passengerCapacity, string engineType, string propulsionType, double maxAltitude, double gasVolume)
            : base(productionYear, passengerCapacity, engineType, propulsionType, maxAltitude, gasVolume)
        {
            this.gasType = gasType;
        }
        public override string ToFileString()
        {
            return base.ToFileString() + $"|{gasType}";
        }
        public static Airship CreateFromString(string[] parts)
        {
            return new Airship(
                parts[6],
                int.Parse(parts[0]),
                int.Parse(parts[1]),
                parts[2],
                parts[3],
                double.Parse(parts[4]),
                double.Parse(parts[5]));
        }
        public override string DisplayInfo()
        {
            return base.DisplayInfo() + $"\nТип: Дирижабль\nТип газа: {gasType}\nОбъем газа: {gasVolume} м³";
        }
        public override void StartEngine()
        {
            Console.WriteLine("Двигатель дирижабля запущен");
        }
        public override void StopEngine()
        {
            Console.WriteLine("Двигатель дирижабля остановлен");
        }
        public override void Takeoff()
        {
            Console.WriteLine("Дирижабль взлетает");
        }
        public override void Land()
        {
            Console.WriteLine("Дирижабль приземляется");
        }
        internal void AdjustAltitude()
        {
            Console.WriteLine("Высота дирижабля отрегулирована");
        }
    }
    public class HotAirBalloon : LighterThanAir
    {
        private int burnerPower;
        public int BurnerPower
        {
            get => burnerPower;
            protected set => burnerPower = value;
        }
        public HotAirBalloon(int burnerPower, int productionYear, int passengerCapacity, string engineType, string propulsionType, double maxAltitude, double gasVolume)
            : base(productionYear, passengerCapacity, engineType, propulsionType, maxAltitude, gasVolume)
        {
            this.burnerPower = burnerPower;
        }
        public override string ToFileString()
        {
            return base.ToFileString() + $"|{burnerPower}";
        }
        public static HotAirBalloon CreateFromString(string[] parts)
        {
            return new HotAirBalloon(
                int.Parse(parts[6]),
                int.Parse(parts[0]),
                int.Parse(parts[1]),
                parts[2],
                parts[3],
                double.Parse(parts[4]),
                double.Parse(parts[5]));
        }
        public override string DisplayInfo()
        {
            return base.DisplayInfo() + $"\nТип: Воздушный шар\nМощность горелки: {burnerPower}\nОбъем газа: {gasVolume} м³";
        }
        public override void StartEngine()
        {
            Console.WriteLine("Воздушный шар не имеет двигателя");
        }
        public override void StopEngine()
        {
            Console.WriteLine("Воздушный шар не имеет двигателя");
        }
        public override void Takeoff()
        {
            Console.WriteLine("Воздушный шар взлетает");
        }
        public override void Land()
        {
            Console.WriteLine("Воздушный шар приземляется");
        }
        public void IgniteBurner()
        {
            Console.WriteLine("Горелка зажжена");
        }
    }
    public class Airplane : HeavierThanAir
    {
        private string airline;
        public string Airline
        {
            get => airline;
            protected set => airline = value;
        }
        public Airplane(string airline, int productionYear, int passengerCapacity, string engineType, string propulsionType, double maxAltitude, double wingspan)
            : base(productionYear, passengerCapacity, engineType, propulsionType, maxAltitude, wingspan)
        {
            this.airline = airline;
        }
        public override string ToFileString()
        {
            return base.ToFileString() + $"|{airline}";
        }
        public static Airplane CreateFromString(string[] parts)
        {
            return new Airplane(
                parts[6],
                int.Parse(parts[0]),
                int.Parse(parts[1]),
                parts[2],
                parts[3],
                double.Parse(parts[4]),
                double.Parse(parts[5]));
        }
        public override string DisplayInfo()
        {
            return base.DisplayInfo() +
                $"\nТип: Самолет\nАвиакомпания: {airline}\nРазмах крыльев: {wingspan} м\nМакс. высота: {maxAltitude} м";
        }
        public override void StartEngine()
        {
            Console.WriteLine("Двигатель самолета запущен");
        }
        public override void StopEngine()
        {
            Console.WriteLine("Двигатель самолета остановлен");
        }
        public override void Takeoff()
        {
            Console.WriteLine("Самолет взлетает");
        }
        public override void Land()
        {
            Console.WriteLine("Самолет приземляется");
        }
    }
    public class Helicopter : HeavierThanAir
    {
        private int rotorCount;
        public int RotorCount
        {
            get => rotorCount;
            protected set => rotorCount = value;
        }
        public Helicopter(int rotorCount, int productionYear, int passengerCapacity, string engineType, string propulsionType, double maxAltitude, double wingspan)
            : base(productionYear, passengerCapacity, engineType, propulsionType, maxAltitude, wingspan)
        {
            this.rotorCount = rotorCount;
        }
        public override string ToFileString()
        {
            return base.ToFileString() + $"|{rotorCount}";
        }
        public static Helicopter CreateFromString(string[] parts)
        {
            return new Helicopter(
                int.Parse(parts[6]),
                int.Parse(parts[0]),
                int.Parse(parts[1]),
                parts[2],
                parts[3],
                double.Parse(parts[4]),
                double.Parse(parts[5]));
        }
        public override string DisplayInfo()
        {
            return base.DisplayInfo() +
                $"\nТип: Вертолет\nКоличество роторов: {rotorCount}\nРазмах лопастей: {wingspan} м\nМакс. высота: {maxAltitude} м";
        }
        public override void StartEngine()
        {
            Console.WriteLine("Двигатель вертолета запущен");
        }
        public override void StopEngine()
        {
            Console.WriteLine("Двигатель вертолета остановлен");
        }
        public override void Takeoff()
        {
            Console.WriteLine("Вертолет взлетает");
        }
        public override void Land()
        {
            Console.WriteLine("Вертолет приземляется");
        }
        public void Hover()
        {
            Console.WriteLine("Вертолет завис в воздухе");
        }
    }
    public class Glider : HeavierThanAir
    {
        private int wingAngle;
        public int WingAngle
        {
            get => wingAngle;
            protected set => wingAngle = value;
        }
        public Glider(int wingAngle, int productionYear, int passengerCapacity, string engineType, string propulsionType, double maxAltitude, double wingspan)
            : base(productionYear, passengerCapacity, engineType, propulsionType, maxAltitude, wingspan)
        {
            this.wingAngle = wingAngle;
        }
        public override string ToFileString()
        {
            return base.ToFileString() + $"|{wingAngle}";
        }
        public static Glider CreateFromString(string[] parts)
        {
            return new Glider(
                int.Parse(parts[6]),
                int.Parse(parts[0]),
                int.Parse(parts[1]),
                parts[2],
                parts[3],
                double.Parse(parts[4]),
                double.Parse(parts[5]));
        }
        public override string DisplayInfo()
        {
            return base.DisplayInfo() +
                $"\nТип: Планер\nУгол крыла: {wingAngle}°\nРазмах крыльев: {wingspan} м\nМакс. высота: {maxAltitude} м";
        }
        public override void StartEngine()
        {
            Console.WriteLine("Планер не имеет двигателя");
        }
        public override void StopEngine()
        {
            Console.WriteLine("Планер не имеет двигателя");
        }
        public override void Takeoff()
        {
            Console.WriteLine("Планер взлетает");
        }
        public override void Land()
        {
            Console.WriteLine("Планер приземляется");
        }
        public void AdjustFlaps()
        {
            Console.WriteLine("Закрылки отрегулированы");
        }
    }
    public class CityBus : Bus
    {
        public CityBus(int routeNumber, int productionYear, int passengerCapacity, int wheelCount, string terrainType)
            : base(routeNumber, productionYear, passengerCapacity, wheelCount, terrainType)
        {
        }
        public override string DisplayInfo()
        {
            return base.DisplayInfo() + "\nПодтип: Городской автобус";
        }
    }
    public class TourBus : Bus
    {
        public TourBus(int tourNumber, int productionYear, int passengerCapacity, int wheelCount, string terrainType)
            : base(tourNumber, productionYear, passengerCapacity, wheelCount, terrainType)
        {
        }
        public override string DisplayInfo()
        {
            return base.DisplayInfo() + "\nПодтип: Туристический автобус";
        }
        public void PlayGuideAudio()
        {
            Console.WriteLine("Аудиогид включен");
        }
    }
    public class FireTruck : Truck
    {
        public int HoseCount
        {
            get => AxleCount; 
            protected set => AxleCount = value;
        }
        public FireTruck(int hoseCount, int productionYear, int passengerCapacity, int wheelCount, string terrainType, double cargoCapacity)
            : base(hoseCount, productionYear, passengerCapacity, wheelCount, terrainType, cargoCapacity)
        {
        }
        public override string DisplayInfo()
        {
            return base.DisplayInfo() + "\nПодтип: Пожарная машина";
        }
        public void DeployHoses()
        {
            Console.WriteLine("Пожарные рукава развернуты");
        }
    }
    public class Ambulance : Truck
    {
        public int EquipmentCount
        {
            get => AxleCount; 
            protected set => AxleCount = value;
        }
        public Ambulance(int equipmentCount, int productionYear, int passengerCapacity, int wheelCount, string terrainType, double cargoCapacity)
            : base(equipmentCount, productionYear, passengerCapacity, wheelCount, terrainType, cargoCapacity)
        {
        }
        public override string DisplayInfo()
        {
            return base.DisplayInfo() + "\nПодтип: Скорая помощь";
        }
        public void ActivateSirens()
        {
            Console.WriteLine("Сигналы сирены активированы");
        }
    }
}