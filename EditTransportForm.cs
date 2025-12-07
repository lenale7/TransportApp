using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace TransportApp
{
    public partial class EditTransportForm : Form
    {
        public Transport EditedTransport { get; private set; }
        private Transport originalTransport;

        private ComboBox cmbTransportType;
        private TextBox txtEngine, txtYear, txtWheels, txtTerrain, txtCapacity, txtRoute, txtGears, txtWeight, txtAltitude,
            txtPropulsion, txtWingspan, txtAirline, txtHullType, txtDisplacement, txtMaxDepth, txtGasVolume,
            txtBurnerPower, txtRotorCount, txtWingAngle, txtCabinCount, txtCrewCount, txtAxleCount,
            txtContainerCapacity, txtBatteryCapacity, txtBalanceMode, txtVehicleCapacity, txtGasType,
            txtClassCount, txtWeaponCount, txtHoseCount, txtEquipmentCount, txtTourNumber, txtCarCount,
            txtTrackNumber;
        private Panel inputPanel;

        public EditTransportForm(Transport transport)
        {
            InitializeCustomComponents();
            originalTransport = transport;
            EditedTransport = transport;
            LoadTransportData(transport);
        }

        private void InitializeCustomComponents()
        {
            this.Text = "Редактирование транспорта";
            this.Size = new Size(600, 700);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            inputPanel = new Panel
            {
                Location = new Point(20, 20),
                Size = new Size(550, 550),
                AutoScroll = true,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(inputPanel);

            // Создаем текстовые поля
            int yPos = 10;
            txtEngine = CreateTextBox(inputPanel, 10, yPos, "Двигатель (текст)"); yPos += 35;
            txtYear = CreateTextBox(inputPanel, 10, yPos, "Год выпуска (число)"); yPos += 35;
            txtWheels = CreateTextBox(inputPanel, 10, yPos, "Кол-во колес (число)"); yPos += 35;
            txtTerrain = CreateTextBox(inputPanel, 10, yPos, "Тип поверхности (текст)"); yPos += 35;
            txtCapacity = CreateTextBox(inputPanel, 10, yPos, "Вместимость (число)"); yPos += 35;
            txtRoute = CreateTextBox(inputPanel, 10, yPos, "Номер маршрута (число)"); yPos += 35;
            txtGears = CreateTextBox(inputPanel, 10, yPos, "Кол-во передач (число)"); yPos += 35;
            txtWeight = CreateTextBox(inputPanel, 10, yPos, "Вес (кг, число)"); yPos += 35;
            txtAltitude = CreateTextBox(inputPanel, 10, yPos, "Макс. высота (м, число)"); yPos += 35;
            txtPropulsion = CreateTextBox(inputPanel, 10, yPos, "Тип двигателя (текст)"); yPos += 35;
            txtWingspan = CreateTextBox(inputPanel, 10, yPos, "Размах крыльев (м, число)"); yPos += 35;
            txtAirline = CreateTextBox(inputPanel, 10, yPos, "Авиакомпания (текст)"); yPos += 35;
            txtHullType = CreateTextBox(inputPanel, 10, yPos, "Тип корпуса (текст)"); yPos += 35;
            txtDisplacement = CreateTextBox(inputPanel, 10, yPos, "Водоизмещение (т, число)"); yPos += 35;
            txtMaxDepth = CreateTextBox(inputPanel, 10, yPos, "Макс. глубина (м, число)"); yPos += 35;
            txtGasVolume = CreateTextBox(inputPanel, 10, yPos, "Объем газа (м³, число)"); yPos += 35;
            txtBurnerPower = CreateTextBox(inputPanel, 10, yPos, "Мощность горелки (число)"); yPos += 35;
            txtRotorCount = CreateTextBox(inputPanel, 10, yPos, "Кол-во роторов (число)"); yPos += 35;
            txtWingAngle = CreateTextBox(inputPanel, 10, yPos, "Угол крыла (°, число)"); yPos += 35;
            txtCabinCount = CreateTextBox(inputPanel, 10, yPos, "Кол-во кают (число)"); yPos += 35;
            txtCrewCount = CreateTextBox(inputPanel, 10, yPos, "Экипаж (чел, число)"); yPos += 35;
            txtAxleCount = CreateTextBox(inputPanel, 10, yPos, "Кол-во осей (число)"); yPos += 35;
            txtContainerCapacity = CreateTextBox(inputPanel, 10, yPos, "Вместимость контейнеров (число)"); yPos += 35;
            txtBatteryCapacity = CreateTextBox(inputPanel, 10, yPos, "Емкость батареи (mAh, число)"); yPos += 35;
            txtBalanceMode = CreateTextBox(inputPanel, 10, yPos, "Режим баланса (число)"); yPos += 35;
            txtVehicleCapacity = CreateTextBox(inputPanel, 10, yPos, "Вместимость авто (число)"); yPos += 35;
            txtGasType = CreateTextBox(inputPanel, 10, yPos, "Тип газа (текст)"); yPos += 35;
            txtClassCount = CreateTextBox(inputPanel, 10, yPos, "Классы обслуживания (число)"); yPos += 35;
            txtWeaponCount = CreateTextBox(inputPanel, 10, yPos, "Кол-во оружия (число)"); yPos += 35;
            txtHoseCount = CreateTextBox(inputPanel, 10, yPos, "Кол-во рукавов (число)"); yPos += 35;
            txtEquipmentCount = CreateTextBox(inputPanel, 10, yPos, "Кол-во оборудования (число)"); yPos += 35;
            txtTourNumber = CreateTextBox(inputPanel, 10, yPos, "Номер тура (число)"); yPos += 35;
            txtCarCount = CreateTextBox(inputPanel, 10, yPos, "Кол-во вагонов (число)"); yPos += 35;
            txtTrackNumber = CreateTextBox(inputPanel, 10, yPos, "Номер пути (число)"); yPos += 35;

            var btnSave = new Button()
            {
                Text = "Сохранить",
                Location = new Point(150, 580),
                Width = 120,
                Height = 40,
                DialogResult = DialogResult.OK
            };
            this.Controls.Add(btnSave);

            var btnCancel = new Button()
            {
                Text = "Отмена",
                Location = new Point(300, 580),
                Width = 120,
                Height = 40,
                DialogResult = DialogResult.Cancel
            };
            this.Controls.Add(btnCancel);

            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
        }

        private TextBox CreateTextBox(Panel panel, int x, int y, string label)
        {
            var lbl = new Label()
            {
                Location = new Point(x, y),
                Text = label,
                AutoSize = true,
                Font = new Font("Arial", 9)
            };
            panel.Controls.Add(lbl);

            var tb = new TextBox()
            {
                Location = new Point(x, y + 20),
                Width = 230,
                Height = 25,
                Font = new Font("Arial", 10),
                Tag = label
            };
            panel.Controls.Add(tb);

            return tb;
        }

        private void LoadTransportData(Transport transport)
        {
            // Скрываем все поля сначала
            HideAllInputFields();

            // Определяем тип транспорта и показываем соответствующие поля
            switch (transport)
            {
                case Bus bus:
                    txtYear.Text = bus.ProductionYear.ToString();
                    txtWheels.Text = bus.WheelCount.ToString();
                    txtTerrain.Text = bus.TerrainType;
                    txtCapacity.Text = bus.PassengerCapacity.ToString();
                    txtRoute.Text = bus.RouteNumber.ToString();
                    ShowFields(txtYear, txtWheels, txtTerrain, txtCapacity, txtRoute);
                    break;

                

                case Train train:
                    txtYear.Text = train.ProductionYear.ToString();
                    txtWheels.Text = train.WheelCount.ToString();
                    txtTerrain.Text = train.TerrainType;
                    txtCapacity.Text = train.PassengerCapacity.ToString();
                    txtCarCount.Text = train.CarCount.ToString();
                    ShowFields(txtYear, txtWheels, txtTerrain, txtCapacity, txtCarCount);
                    break;

                case Tram tram:
                    txtYear.Text = tram.ProductionYear.ToString();
                    txtWheels.Text = tram.WheelCount.ToString();
                    txtTerrain.Text = tram.TerrainType;
                    txtCapacity.Text = tram.PassengerCapacity.ToString();
                    txtTrackNumber.Text = tram.TrackNumber.ToString();
                    ShowFields(txtYear, txtWheels, txtTerrain, txtCapacity, txtTrackNumber);
                    break;

                case Truck truck:
                    txtYear.Text = truck.ProductionYear.ToString();
                    txtWheels.Text = truck.WheelCount.ToString();
                    txtTerrain.Text = truck.TerrainType;
                    txtCapacity.Text = truck.PassengerCapacity.ToString();
                    txtAxleCount.Text = truck.AxleCount.ToString();
                    ShowFields(txtYear, txtWheels, txtTerrain, txtCapacity, txtAxleCount);
                    break;


                case ContainerShip containerShip:
                    txtYear.Text = containerShip.ProductionYear.ToString();
                    txtWheels.Text = containerShip.WheelCount.ToString();
                    txtTerrain.Text = containerShip.TerrainType;
                    txtCapacity.Text = containerShip.PassengerCapacity.ToString();
                    txtContainerCapacity.Text = containerShip.ContainerCapacity.ToString();
                    ShowFields(txtYear, txtWheels, txtTerrain, txtCapacity, txtContainerCapacity);
                    break;

                case Bicycle bicycle:
                    txtYear.Text = bicycle.ProductionYear.ToString();
                    txtWheels.Text = bicycle.WheelCount.ToString();
                    txtTerrain.Text = bicycle.TerrainType;
                    txtCapacity.Text = bicycle.PassengerCapacity.ToString();
                    txtWeight.Text = bicycle.Weight.ToString();
                    txtGears.Text = bicycle.Gears.ToString();
                    ShowFields(txtYear, txtWheels, txtTerrain, txtCapacity, txtWeight, txtGears);
                    break;

                case Scooter scooter:
                    txtYear.Text = scooter.ProductionYear.ToString();
                    txtWheels.Text = scooter.WheelCount.ToString();
                    txtTerrain.Text = scooter.TerrainType;
                    txtCapacity.Text = scooter.PassengerCapacity.ToString();
                    txtWeight.Text = scooter.Weight.ToString();
                    txtBatteryCapacity.Text = scooter.BatteryCapacity.ToString();
                    ShowFields(txtYear, txtWheels, txtTerrain, txtCapacity, txtWeight, txtBatteryCapacity);
                    break;

                case Segway segway:
                    txtYear.Text = segway.ProductionYear.ToString();
                    txtWheels.Text = segway.WheelCount.ToString();
                    txtTerrain.Text = segway.TerrainType;
                    txtCapacity.Text = segway.PassengerCapacity.ToString();
                    txtWeight.Text = segway.Weight.ToString();
                    txtBalanceMode.Text = segway.BalanceMode.ToString();
                    ShowFields(txtYear, txtWheels, txtTerrain, txtCapacity, txtWeight, txtBalanceMode);
                    break;

                case Airplane airplane:
                    txtYear.Text = airplane.ProductionYear.ToString();
                    txtCapacity.Text = airplane.PassengerCapacity.ToString();
                    txtEngine.Text = airplane.EngineType;
                    txtPropulsion.Text = airplane.PropulsionType;
                    txtAltitude.Text = airplane.MaxAltitude.ToString();
                    txtWingspan.Text = airplane.Wingspan.ToString();
                    txtAirline.Text = airplane.Airline;
                    ShowFields(txtYear, txtCapacity, txtEngine, txtPropulsion, txtAltitude, txtWingspan, txtAirline);
                    break;

                case Helicopter helicopter:
                    txtYear.Text = helicopter.ProductionYear.ToString();
                    txtCapacity.Text = helicopter.PassengerCapacity.ToString();
                    txtEngine.Text = helicopter.EngineType;
                    txtPropulsion.Text = helicopter.PropulsionType;
                    txtAltitude.Text = helicopter.MaxAltitude.ToString();
                    txtWingspan.Text = helicopter.Wingspan.ToString();
                    txtRotorCount.Text = helicopter.RotorCount.ToString();
                    ShowFields(txtYear, txtCapacity, txtEngine, txtPropulsion, txtAltitude, txtWingspan, txtRotorCount);
                    break;

                case Glider glider:
                    txtYear.Text = glider.ProductionYear.ToString();
                    txtCapacity.Text = glider.PassengerCapacity.ToString();
                    txtEngine.Text = glider.EngineType;
                    txtPropulsion.Text = glider.PropulsionType;
                    txtAltitude.Text = glider.MaxAltitude.ToString();
                    txtWingspan.Text = glider.Wingspan.ToString();
                    txtWingAngle.Text = glider.WingAngle.ToString();
                    ShowFields(txtYear, txtCapacity, txtEngine, txtPropulsion, txtAltitude, txtWingspan, txtWingAngle);
                    break;

                case Airship airship:
                    txtYear.Text = airship.ProductionYear.ToString();
                    txtCapacity.Text = airship.PassengerCapacity.ToString();
                    txtEngine.Text = airship.EngineType;
                    txtPropulsion.Text = airship.PropulsionType;
                    txtAltitude.Text = airship.MaxAltitude.ToString();
                    txtGasVolume.Text = airship.GasVolume.ToString();
                    txtGasType.Text = airship.GasType;
                    ShowFields(txtYear, txtCapacity, txtEngine, txtPropulsion, txtAltitude, txtGasVolume, txtGasType);
                    break;

                case HotAirBalloon balloon:
                    txtYear.Text = balloon.ProductionYear.ToString();
                    txtCapacity.Text = balloon.PassengerCapacity.ToString();
                    txtEngine.Text = balloon.EngineType;
                    txtPropulsion.Text = balloon.PropulsionType;
                    txtAltitude.Text = balloon.MaxAltitude.ToString();
                    txtGasVolume.Text = balloon.GasVolume.ToString();
                    txtBurnerPower.Text = balloon.BurnerPower.ToString();
                    ShowFields(txtYear, txtCapacity, txtEngine, txtPropulsion, txtAltitude, txtGasVolume, txtBurnerPower);
                    break;

                case Ferry ferry:
                    txtYear.Text = ferry.ProductionYear.ToString();
                    txtCapacity.Text = ferry.PassengerCapacity.ToString();
                    txtEngine.Text = ferry.EngineType;
                    txtHullType.Text = ferry.HullType;
                    txtDisplacement.Text = ferry.Displacement.ToString();
                    txtVehicleCapacity.Text = ferry.VehicleCapacity.ToString();
                    ShowFields(txtYear, txtCapacity, txtEngine, txtHullType, txtDisplacement, txtVehicleCapacity);
                    break;

                case CruiseShip cruiseShip:
                    txtYear.Text = cruiseShip.ProductionYear.ToString();
                    txtCapacity.Text = cruiseShip.PassengerCapacity.ToString();
                    txtEngine.Text = cruiseShip.EngineType;
                    txtHullType.Text = cruiseShip.HullType;
                    txtDisplacement.Text = cruiseShip.Displacement.ToString();
                    txtCabinCount.Text = cruiseShip.CabinCount.ToString();
                    ShowFields(txtYear, txtCapacity, txtEngine, txtHullType, txtDisplacement, txtCabinCount);
                    break;

                case Submarine submarine:
                    txtYear.Text = submarine.ProductionYear.ToString();
                    txtCapacity.Text = submarine.PassengerCapacity.ToString();
                    txtEngine.Text = submarine.EngineType;
                    txtHullType.Text = submarine.HullType;
                    txtDisplacement.Text = submarine.Displacement.ToString();
                    txtMaxDepth.Text = submarine.MaxDepth.ToString();
                    txtCrewCount.Text = submarine.CrewCount.ToString();
                    ShowFields(txtYear, txtCapacity, txtEngine, txtHullType, txtDisplacement, txtMaxDepth, txtCrewCount);
                    break;

                case Bathyscaphe bathyscaphe:
                    txtYear.Text = bathyscaphe.ProductionYear.ToString();
                    txtCapacity.Text = bathyscaphe.PassengerCapacity.ToString();
                    txtEngine.Text = bathyscaphe.EngineType;
                    txtHullType.Text = bathyscaphe.HullType;
                    txtDisplacement.Text = bathyscaphe.Displacement.ToString();
                    txtMaxDepth.Text = bathyscaphe.MaxDepth.ToString();
                    txtCrewCount.Text = bathyscaphe.CrewCount.ToString();
                    ShowFields(txtYear, txtCapacity, txtEngine, txtHullType, txtDisplacement, txtMaxDepth, txtCrewCount);
                    break;

                default:
                    // Базовые поля для любого транспорта
                    txtYear.Text = transport.ProductionYear.ToString();
                    txtCapacity.Text = transport.PassengerCapacity.ToString();
                    ShowFields(txtYear, txtCapacity);
                    break;
            }
        }

        private void HideAllInputFields()
        {
            foreach (Control control in inputPanel.Controls)
            {
                control.Visible = false;
            }
        }

        private void ShowFields(params TextBox[] fieldsToShow)
        {
            HideAllInputFields();
            int yPos = 10;

            foreach (var field in fieldsToShow)
            {
                foreach (Control control in inputPanel.Controls)
                {
                    if (control is Label lbl && lbl.Text == (string)field.Tag)
                    {
                        lbl.Location = new Point(10, yPos);
                        lbl.Visible = true;
                        yPos += 20;
                        break;
                    }
                }

                field.Location = new Point(10, yPos);
                field.Visible = true;
                yPos += 35;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (this.DialogResult == DialogResult.OK)
            {
                try
                {
                    EditedTransport = CreateTransportFromInputs();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    e.Cancel = true;
                }
            }

            base.OnFormClosing(e);
        }

        private Transport CreateTransportFromInputs()
        {
            switch (originalTransport)
            {
                case Bus _:
                    return new Bus(
                        routeNumber: int.Parse(txtRoute.Text),
                        productionYear: int.Parse(txtYear.Text),
                        passengerCapacity: int.Parse(txtCapacity.Text),
                        wheelCount: int.Parse(txtWheels.Text),
                        terrainType: txtTerrain.Text);
                case Airplane _:
                    return new Airplane(
                        airline: txtAirline.Text,
                        productionYear: int.Parse(txtYear.Text),
                        passengerCapacity: int.Parse(txtCapacity.Text),
                        engineType: txtEngine.Text,
                        propulsionType: txtPropulsion.Text,
                        maxAltitude: double.Parse(txtAltitude.Text),
                        wingspan: double.Parse(txtWingspan.Text));
                case Helicopter _:
                    return new Helicopter(
                        engineType: txtEngine.Text,
                        productionYear: int.Parse(txtYear.Text),
                        propulsionType: txtPropulsion.Text,
                        rotorCount: int.Parse(txtRotorCount.Text),
                        wingspan: double.Parse(txtWingspan.Text),
                        passengerCapacity: int.Parse(txtCapacity.Text),
                        maxAltitude: double.Parse(txtAltitude.Text));
                case Glider _:
                    return new Glider(
                        engineType: txtEngine.Text,
                        productionYear: int.Parse(txtYear.Text),
                        propulsionType: txtPropulsion.Text,
                        wingAngle: int.Parse(txtWingAngle.Text),
                        wingspan: double.Parse(txtWingspan.Text),
                        passengerCapacity: int.Parse(txtCapacity.Text),
                        maxAltitude: double.Parse(txtAltitude.Text));
                case Airship _:
                    return new Airship(
                        engineType: txtEngine.Text,
                        productionYear: int.Parse(txtYear.Text),
                        propulsionType: txtPropulsion.Text,
                        gasType: txtGasType.Text,
                        gasVolume: double.Parse(txtGasVolume.Text),
                        passengerCapacity: int.Parse(txtCapacity.Text),
                        maxAltitude: double.Parse(txtAltitude.Text));
                case HotAirBalloon _:
                    return new HotAirBalloon(
                        engineType: txtEngine.Text,
                        productionYear: int.Parse(txtYear.Text),
                        propulsionType: txtPropulsion.Text,
                        burnerPower: int.Parse(txtBurnerPower.Text),
                        gasVolume: double.Parse(txtGasVolume.Text),
                        passengerCapacity: int.Parse(txtCapacity.Text),
                        maxAltitude: double.Parse(txtAltitude.Text));
                case Ferry _:
                     return new Ferry(
                        engineType: txtEngine.Text,
                        productionYear: int.Parse(txtYear.Text),
                        hullType: txtHullType.Text,
                        vehicleCapacity: int.Parse(txtVehicleCapacity.Text),
                        passengerCapacity: int.Parse(txtCapacity.Text),
                        displacement: double.Parse(txtDisplacement.Text));
                case CruiseShip _:
                    return new CruiseShip(
                        engineType: txtEngine.Text,
                        productionYear: int.Parse(txtYear.Text),
                        hullType: txtHullType.Text,
                        cabinCount: int.Parse(txtCabinCount.Text),
                        passengerCapacity: int.Parse(txtCapacity.Text),
                        displacement: double.Parse(txtDisplacement.Text));
                case Submarine _:
                    return new Submarine(
                        engineType: txtEngine.Text,
                        productionYear: int.Parse(txtYear.Text),
                        hullType: txtHullType.Text,
                        crewCount: int.Parse(txtCrewCount.Text),
                        displacement: double.Parse(txtDisplacement.Text),
                        passengerCapacity: int.Parse(txtCapacity.Text),
                        maxDepth: double.Parse(txtMaxDepth.Text));
                case Train _:
                    return new Train(
                        productionYear: int.Parse(txtYear.Text),
                        wheelCount: int.Parse(txtWheels.Text),
                        terrainType: txtTerrain.Text,
                        passengerCapacity: int.Parse(txtCapacity.Text),
                        carCount: int.Parse(txtCarCount.Text));
                case Tram _:
                    return new Tram(
                        productionYear: int.Parse(txtYear.Text),
                        wheelCount: int.Parse(txtWheels.Text),
                        terrainType: txtTerrain.Text,
                        passengerCapacity: int.Parse(txtCapacity.Text),
                        trackNumber: int.Parse(txtTrackNumber.Text));
                case Truck _:
                    return new Truck(
                        productionYear: int.Parse(txtYear.Text),
                        wheelCount: int.Parse(txtWheels.Text),
                        terrainType: txtTerrain.Text,
                        axleCount: int.Parse(txtAxleCount.Text),
                        passengerCapacity: int.Parse(txtCapacity.Text),
                        cargoCapacity: double.Parse(txtCapacity.Text));
                case ContainerShip _:
                    return new ContainerShip(
                        productionYear: int.Parse(txtYear.Text),
                        wheelCount: int.Parse(txtWheels.Text),
                        terrainType: txtTerrain.Text,
                        containerCapacity: int.Parse(txtContainerCapacity.Text),
                        passengerCapacity: int.Parse(txtCapacity.Text),
                        cargoCapacity: double.Parse(txtCapacity.Text));
                case Bathyscaphe _:
                    return new Bathyscaphe(
                        engineType: txtEngine.Text,
                        productionYear: int.Parse(txtYear.Text),
                        hullType: txtHullType.Text,
                        crewCount: int.Parse(txtCrewCount.Text),
                        displacement: double.Parse(txtDisplacement.Text),
                        passengerCapacity: int.Parse(txtCapacity.Text),
                        maxDepth: double.Parse(txtMaxDepth.Text));

               
                default:
                    return originalTransport;
            }
            
        }
    }
}