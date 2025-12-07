using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace TransportApp
{
    public partial class Form1 : Form
    {
        private ComboBox cmbTransportType;
        private TextBox txtEngine, txtYear, txtWheels, txtTerrain, txtCapacity, txtRoute, txtGears, txtWeight, txtAltitude,
            txtPropulsion, txtWingspan, txtAirline, txtHullType, txtDisplacement, txtMaxDepth, txtGasVolume,
            txtBurnerPower, txtRotorCount, txtWingAngle, txtCabinCount, txtCrewCount, txtAxleCount,
            txtContainerCapacity, txtBatteryCapacity, txtBalanceMode, txtVehicleCapacity, txtGasType,
            txtClassCount, txtWeaponCount, txtHoseCount, txtEquipmentCount, txtTourNumber, txtCarCount,
            txtTrackNumber;
        private Button btnAdd, btnSpecialAction;
        private ListView lstVehicles;
        private Panel inputPanel;
        private ToolTip toolTip1;
        private Panel infoPanel;
        private Button btnEdit, btnDelete;
        private int selectedIndex = -1;

        public Form1()
        {
            InitializeComponent();
            InitializeCustomComponents();
            Vehicles.LoadFromFile(); // Загружаем данные при запуске
            UpdateVehicleList();      // Обновляем список
        }

        private void InitializeCustomComponents()
        {
            // Увеличиваем размер формы
            this.Size = new Size(1200, 800);
            this.Text = "Транспортное приложение";
            this.Font = new Font("Arial", 10);

            // Инициализация ToolTip
            toolTip1 = new ToolTip();
            toolTip1.AutoPopDelay = 5000;
            toolTip1.InitialDelay = 500;
            toolTip1.ReshowDelay = 500;
            toolTip1.ShowAlways = true;

            // Создаем панель для ввода данных с полосой прокрутки
            inputPanel = new Panel
            {
                Location = new Point(20, 50),
                Size = new Size(250, 600),
                AutoScroll = true,
                BorderStyle = BorderStyle.FixedSingle
            };
            Controls.Add(inputPanel);

            // ComboBox выбора типа транспорта
            cmbTransportType = new ComboBox()
            {
                Location = new Point(20, 20),
                Width = 250,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Arial", 10)
            };
            cmbTransportType.Items.AddRange(new string[] {
                "Автобус", "Велосипед", "Самолет", "Городской автобус", "Туристический автобус",
                "Пожарная машина", "Скорая помощь", "Вертолет", "Планер", "Дирижабль",
                "Воздушный шар", "Паром", "Круизный лайнер", "Подводная лодка", "Поезд",
                "Трамвай", "Грузовик", "Контейнеровоз", "Скутер", "Сегвей", "Батискаф"
            });
            cmbTransportType.SelectedIndexChanged += CmbTransportType_SelectedIndexChanged;
            Controls.Add(cmbTransportType);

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

            // Кнопка добавления транспорта
            btnAdd = new Button()
            {
                Location = new Point(20, 660),
                Text = "Добавить транспорт",
                Width = 250,
                Height = 40,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            btnAdd.Click += BtnAdd_Click;
            Controls.Add(btnAdd);

            // Кнопка специальных действий
            btnSpecialAction = new Button()
            {
                Location = new Point(20, 710),
                Text = "Спец. действие",
                Width = 250,
                Height = 40,
                Font = new Font("Arial", 10, FontStyle.Bold),
                Enabled = false
            };
            btnSpecialAction.Click += BtnSpecialAction_Click;
            Controls.Add(btnSpecialAction);

            // Создаем панель информации справа
            infoPanel = new Panel
            {
                Location = new Point(300, 20),
                Size = new Size(300, 730),
                BorderStyle = BorderStyle.FixedSingle,
                AutoScroll = true
            };
            Controls.Add(infoPanel);

            // Изменяем расположение списка транспорта
            lstVehicles = new ListView()
            {
                Location = new Point(620, 20),
                Size = new Size(530, 730),
                View = View.Details,
                GridLines = true,
                FullRowSelect = true,
                MultiSelect = false,
                Scrollable = true,
                Font = new Font("Arial", 10),
                OwnerDraw = true
            };

            // Настраиваем колонки
            lstVehicles.Columns.Add("Тип транспорта", 200);
            lstVehicles.Columns.Add("Все характеристики", 1200);

            // Подписываемся на события отрисовки
            lstVehicles.DrawItem += LstVehicles_DrawItem;
            lstVehicles.DrawSubItem += LstVehicles_DrawSubItem;
            lstVehicles.DrawColumnHeader += LstVehicles_DrawColumnHeader;
            lstVehicles.MouseMove += LstVehicles_MouseMove;
            Controls.Add(lstVehicles);

            // Изначально скрываем все поля кроме базовых
            HideAllInputFields();
            cmbTransportType.SelectedIndex = 0;
            // Добавляем кнопки редактирования и удаления
            btnEdit = new Button()
            {
                Location = new Point(300, 760),
                Text = "Редактировать",
                Width = 140,
                Height = 40,
                Font = new Font("Arial", 10, FontStyle.Bold),
                Enabled = false
            };
            btnEdit.Click += BtnEdit_Click;
            Controls.Add(btnEdit);

            btnDelete = new Button()
            {
                Location = new Point(460, 760),
                Text = "Удалить",
                Width = 140,
                Height = 40,
                Font = new Font("Arial", 10, FontStyle.Bold),
                Enabled = false
            };
            btnDelete.Click += BtnDelete_Click;
            Controls.Add(btnDelete);

            // Подписываемся на событие выбора элемента в списке
            lstVehicles.SelectedIndexChanged += LstVehicles_SelectedIndexChanged;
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
                Multiline = true,
                Height = 25,
                Font = new Font("Arial", 10),
                Tag = label
            };
            panel.Controls.Add(tb);

            return tb;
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

        private void CmbTransportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedType = cmbTransportType.SelectedItem.ToString();

            switch (selectedType)
            {
                case "Автобус":
                    ShowFields(txtYear, txtWheels, txtTerrain, txtCapacity, txtRoute);
                    btnSpecialAction.Enabled = false;
                    break;
                case "Велосипед":
                    ShowFields(txtYear, txtWheels, txtTerrain, txtWeight, txtGears, txtCapacity);
                    btnSpecialAction.Enabled = true;
                    btnSpecialAction.Text = "Сложить велосипед";
                    break;
                case "Самолет":
                    ShowFields(txtEngine, txtYear, txtAltitude, txtPropulsion, txtWingspan, txtAirline, txtCapacity);
                    btnSpecialAction.Enabled = true;
                    btnSpecialAction.Text = "Взлететь";
                    break;
                case "Городской автобус":
                    ShowFields(txtYear, txtWheels, txtTerrain, txtCapacity, txtRoute);
                    btnSpecialAction.Enabled = false;
                    break;
                case "Туристический автобус":
                    ShowFields(txtYear, txtWheels, txtTerrain, txtCapacity, txtTourNumber);
                    btnSpecialAction.Enabled = true;
                    btnSpecialAction.Text = "Включить аудиогид";
                    break;
                case "Пожарная машина":
                    ShowFields(txtYear, txtWheels, txtTerrain, txtCapacity, txtHoseCount);
                    btnSpecialAction.Enabled = true;
                    btnSpecialAction.Text = "Развернуть рукава";
                    break;
                case "Скорая помощь":
                    ShowFields(txtYear, txtWheels, txtTerrain, txtCapacity, txtEquipmentCount);
                    btnSpecialAction.Enabled = true;
                    btnSpecialAction.Text = "Включить сирену";
                    break;
                case "Вертолет":
                    ShowFields(txtEngine, txtYear, txtAltitude, txtPropulsion, txtRotorCount, txtWingspan, txtCapacity);
                    btnSpecialAction.Enabled = true;
                    btnSpecialAction.Text = "Зависнуть";
                    break;
                case "Планер":
                    ShowFields(txtEngine, txtYear, txtAltitude, txtPropulsion, txtWingAngle, txtWingspan, txtCapacity);
                    btnSpecialAction.Enabled = true;
                    btnSpecialAction.Text = "Отрегулировать закрылки";
                    break;
                case "Дирижабль":
                    ShowFields(txtEngine, txtYear, txtAltitude, txtPropulsion, txtGasVolume, txtGasType, txtCapacity);
                    btnSpecialAction.Enabled = true;
                    btnSpecialAction.Text = "Отрегулировать высоту";
                    break;
                case "Воздушный шар":
                    ShowFields(txtEngine, txtYear, txtAltitude, txtPropulsion, txtGasVolume, txtBurnerPower, txtCapacity);
                    btnSpecialAction.Enabled = true;
                    btnSpecialAction.Text = "Зажечь горелку";
                    break;
                case "Паром":
                    ShowFields(txtEngine, txtYear, txtHullType, txtDisplacement, txtVehicleCapacity, txtCapacity);
                    btnSpecialAction.Enabled = true;
                    btnSpecialAction.Text = "Загрузить транспорт";
                    break;
                case "Круизный лайнер":
                    ShowFields(txtEngine, txtYear, txtHullType, txtDisplacement, txtCabinCount, txtCapacity);
                    btnSpecialAction.Enabled = true;
                    btnSpecialAction.Text = "Организовать экскурсию";
                    break;
                case "Подводная лодка":
                    ShowFields(txtEngine, txtYear, txtHullType, txtDisplacement, txtMaxDepth, txtCrewCount, txtCapacity);
                    btnSpecialAction.Enabled = true;
                    btnSpecialAction.Text = "Погрузиться";
                    break;
                case "Поезд":
                    ShowFields(txtYear, txtWheels, txtTerrain, txtCapacity, txtCarCount);
                    btnSpecialAction.Enabled = true;
                    btnSpecialAction.Text = "Сцепить вагоны";
                    break;
                case "Трамвай":
                    ShowFields(txtYear, txtWheels, txtTerrain, txtCapacity, txtTrackNumber);
                    btnSpecialAction.Enabled = true;
                    btnSpecialAction.Text = "Переключить путь";
                    break;
                case "Грузовик":
                    ShowFields(txtYear, txtWheels, txtTerrain, txtCapacity, txtAxleCount);
                    btnSpecialAction.Enabled = true;
                    btnSpecialAction.Text = "Закрепить груз";
                    break;
                case "Контейнеровоз":
                    ShowFields(txtYear, txtWheels, txtTerrain, txtCapacity, txtContainerCapacity);
                    btnSpecialAction.Enabled = true;
                    btnSpecialAction.Text = "Загрузить контейнеры";
                    break;
                case "Скутер":
                    ShowFields(txtYear, txtWheels, txtTerrain, txtWeight, txtBatteryCapacity, txtCapacity);
                    btnSpecialAction.Enabled = true;
                    btnSpecialAction.Text = "Зарядить батарею";
                    break;
                case "Сегвей":
                    ShowFields(txtYear, txtWheels, txtTerrain, txtWeight, txtBalanceMode, txtCapacity);
                    btnSpecialAction.Enabled = true;
                    btnSpecialAction.Text = "Отрегулировать баланс";
                    break;
                case "Батискаф":
                    ShowFields(txtEngine, txtYear, txtHullType, txtDisplacement, txtMaxDepth, txtCrewCount, txtCapacity);
                    btnSpecialAction.Enabled = true;
                    btnSpecialAction.Text = "Собрать образцы";
                    break;
                default:
                    ShowFields(txtEngine, txtYear);
                    btnSpecialAction.Enabled = false;
                    break;
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                Transport newVehicle = null;
                string type = cmbTransportType.SelectedItem.ToString();

                switch (type)
                {
                    case "Автобус":
                        newVehicle = new Bus(
                            productionYear: int.Parse(txtYear.Text),
                            wheelCount: int.Parse(txtWheels.Text),
                            terrainType: txtTerrain.Text,
                            passengerCapacity: int.Parse(txtCapacity.Text),
                            routeNumber: int.Parse(txtRoute.Text));
                        break;



                    case "Самолет":
                        newVehicle = new Airplane(
                            airline: GetSafeString(txtAirline.Text, "Unknown"),
                            productionYear: SafeParseInt(txtYear.Text, DateTime.Now.Year),
                            passengerCapacity: SafeParseInt(txtCapacity.Text, 100),
                            engineType: GetSafeString(txtEngine.Text, "Jet"),
                            propulsionType: GetSafeString(txtPropulsion.Text, "Turbofan"),
                            maxAltitude: SafeParseDouble(txtAltitude.Text, 10000),
                            wingspan: SafeParseDouble(txtWingspan.Text, 30));
                        break;

                    case "Городской автобус":
                        newVehicle = new CityBus(
                            productionYear: int.Parse(txtYear.Text),
                            wheelCount: int.Parse(txtWheels.Text),
                            terrainType: txtTerrain.Text,
                            passengerCapacity: int.Parse(txtCapacity.Text),
                            routeNumber: int.Parse(txtRoute.Text));
                        break;

                    case "Туристический автобус":
                        newVehicle = new TourBus(
                            productionYear: int.Parse(txtYear.Text),
                            wheelCount: int.Parse(txtWheels.Text),
                            terrainType: txtTerrain.Text,
                            passengerCapacity: int.Parse(txtCapacity.Text),
                            tourNumber: int.Parse(txtTourNumber.Text));
                        break;

                    case "Пожарная машина":
                        newVehicle = new FireTruck(
                            productionYear: int.Parse(txtYear.Text),
                            wheelCount: int.Parse(txtWheels.Text),
                            terrainType: txtTerrain.Text,
                            hoseCount: int.Parse(txtHoseCount.Text),
                            passengerCapacity: int.Parse(txtCapacity.Text),
                            cargoCapacity: double.Parse(txtCapacity.Text));
                        break;

                    case "Скорая помощь":
                        newVehicle = new Ambulance(
                            productionYear: int.Parse(txtYear.Text),
                            wheelCount: int.Parse(txtWheels.Text),
                            terrainType: txtTerrain.Text,
                            equipmentCount: int.Parse(txtEquipmentCount.Text),
                            passengerCapacity: int.Parse(txtCapacity.Text),
                            cargoCapacity: double.Parse(txtCapacity.Text));
                        break;

                    case "Вертолет":
                        newVehicle = new Helicopter(
                            engineType: txtEngine.Text,
                            productionYear: int.Parse(txtYear.Text),
                            propulsionType: txtPropulsion.Text,
                            rotorCount: int.Parse(txtRotorCount.Text),
                            wingspan: double.Parse(txtWingspan.Text),
                            passengerCapacity: int.Parse(txtCapacity.Text),
                            maxAltitude: double.Parse(txtAltitude.Text));
                        break;

                    case "Планер":
                        newVehicle = new Glider(
                            engineType: txtEngine.Text,
                            productionYear: int.Parse(txtYear.Text),
                            propulsionType: txtPropulsion.Text,
                            wingAngle: int.Parse(txtWingAngle.Text),
                            wingspan: double.Parse(txtWingspan.Text),
                            passengerCapacity: int.Parse(txtCapacity.Text),
                            maxAltitude: double.Parse(txtAltitude.Text));
                        break;

                    case "Дирижабль":
                        newVehicle = new Airship(
                            engineType: txtEngine.Text,
                            productionYear: int.Parse(txtYear.Text),
                            propulsionType: txtPropulsion.Text,
                            gasType: txtGasType.Text,
                            gasVolume: double.Parse(txtGasVolume.Text),
                            passengerCapacity: int.Parse(txtCapacity.Text),
                            maxAltitude: double.Parse(txtAltitude.Text));
                        break;

                    case "Воздушный шар":
                        newVehicle = new HotAirBalloon(
                            engineType: txtEngine.Text,
                            productionYear: int.Parse(txtYear.Text),
                            propulsionType: txtPropulsion.Text,
                            burnerPower: int.Parse(txtBurnerPower.Text),
                            gasVolume: double.Parse(txtGasVolume.Text),
                            passengerCapacity: int.Parse(txtCapacity.Text),
                            maxAltitude: double.Parse(txtAltitude.Text));
                        break;

                    case "Паром":
                        newVehicle = new Ferry(
                            engineType: txtEngine.Text,
                            productionYear: int.Parse(txtYear.Text),
                            hullType: txtHullType.Text,
                            vehicleCapacity: int.Parse(txtVehicleCapacity.Text),
                            passengerCapacity: int.Parse(txtCapacity.Text),
                            displacement: double.Parse(txtDisplacement.Text));
                        break;

                    case "Круизный лайнер":
                        newVehicle = new CruiseShip(
                            engineType: txtEngine.Text,
                            productionYear: int.Parse(txtYear.Text),
                            hullType: txtHullType.Text,
                            cabinCount: int.Parse(txtCabinCount.Text),
                            passengerCapacity: int.Parse(txtCapacity.Text),
                            displacement: double.Parse(txtDisplacement.Text));
                        break;

                    case "Подводная лодка":
                        newVehicle = new Submarine(
                            engineType: txtEngine.Text,
                            productionYear: int.Parse(txtYear.Text),
                            hullType: txtHullType.Text,
                            crewCount: int.Parse(txtCrewCount.Text),
                            displacement: double.Parse(txtDisplacement.Text),
                            passengerCapacity: int.Parse(txtCapacity.Text),
                            maxDepth: double.Parse(txtMaxDepth.Text));
                        break;

                    case "Поезд":
                        newVehicle = new Train(
                            productionYear: int.Parse(txtYear.Text),
                            wheelCount: int.Parse(txtWheels.Text),
                            terrainType: txtTerrain.Text,
                            passengerCapacity: int.Parse(txtCapacity.Text),
                            carCount: int.Parse(txtCarCount.Text));
                        break;

                    case "Трамвай":
                        newVehicle = new Tram(
                            productionYear: int.Parse(txtYear.Text),
                            wheelCount: int.Parse(txtWheels.Text),
                            terrainType: txtTerrain.Text,
                            passengerCapacity: int.Parse(txtCapacity.Text),
                            trackNumber: int.Parse(txtTrackNumber.Text));
                        break;

                    case "Грузовик":
                        newVehicle = new Truck(
                            productionYear: int.Parse(txtYear.Text),
                            wheelCount: int.Parse(txtWheels.Text),
                            terrainType: txtTerrain.Text,
                            axleCount: int.Parse(txtAxleCount.Text),
                            passengerCapacity: int.Parse(txtCapacity.Text),
                            cargoCapacity: double.Parse(txtCapacity.Text));
                        break;

                    case "Контейнеровоз":
                        newVehicle = new ContainerShip(
                            productionYear: int.Parse(txtYear.Text),
                            wheelCount: int.Parse(txtWheels.Text),
                            terrainType: txtTerrain.Text,
                            containerCapacity: int.Parse(txtContainerCapacity.Text),
                            passengerCapacity: int.Parse(txtCapacity.Text),
                            cargoCapacity: double.Parse(txtCapacity.Text));
                        break;

                    case "Велосипед":
                        newVehicle = new Bicycle(
                            gears: SafeParseInt(txtGears.Text),
                            productionYear: SafeParseInt(txtYear.Text),
                            passengerCapacity: SafeParseInt(txtCapacity.Text),
                            wheelCount: SafeParseInt(txtWheels.Text),
                            terrainType: txtTerrain.Text,
                            weight: SafeParseFloat(txtWeight.Text));
                        break;

                    case "Скутер":
                        newVehicle = new Scooter(
                            batteryCapacity: SafeParseInt(txtBatteryCapacity.Text),
                            productionYear: SafeParseInt(txtYear.Text),
                            passengerCapacity: SafeParseInt(txtCapacity.Text),
                            wheelCount: SafeParseInt(txtWheels.Text),
                            terrainType: txtTerrain.Text,
                            weight: SafeParseFloat(txtWeight.Text));
                        break;

                    case "Сегвей":
                        newVehicle = new Segway(
                            balanceMode: SafeParseInt(txtBalanceMode.Text),
                            productionYear: SafeParseInt(txtYear.Text),
                            passengerCapacity: SafeParseInt(txtCapacity.Text),
                            wheelCount: SafeParseInt(txtWheels.Text),
                            terrainType: txtTerrain.Text,
                            weight: SafeParseFloat(txtWeight.Text));
                        break;

                    case "Батискаф":
                        newVehicle = new Bathyscaphe(
                            engineType: txtEngine.Text,
                            productionYear: int.Parse(txtYear.Text),
                            hullType: txtHullType.Text,
                            crewCount: int.Parse(txtCrewCount.Text),
                            displacement: double.Parse(txtDisplacement.Text),
                            passengerCapacity: int.Parse(txtCapacity.Text),
                            maxDepth: double.Parse(txtMaxDepth.Text));
                        break;
                }

                if (newVehicle != null)
                {
                    Vehicles.Add(newVehicle);
                    UpdateVehicleList();
                    MessageBox.Show("Транспорт успешно добавлен!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении транспорта: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private int SafeParseInt(string value, int defaultValue = 0)
        {
            if (string.IsNullOrWhiteSpace(value)) return defaultValue;
            return int.TryParse(value, out int result) ? result : defaultValue;
        }

        private float SafeParseFloat(string value, float defaultValue = 0f)
        {
            if (string.IsNullOrWhiteSpace(value)) return defaultValue;
            return float.TryParse(value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out float result)
                ? result : defaultValue;
        }

        private double SafeParseDouble(string value, double defaultValue = 0.0)
        {
            if (string.IsNullOrWhiteSpace(value)) return defaultValue;
            return double.TryParse(value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double result)
                ? result : defaultValue;
        }

        private string GetSafeString(string value, string defaultValue = "")
        {
            return string.IsNullOrWhiteSpace(value) ? defaultValue : value;
        }

        private void ClearInputFields()
        {
            // Очистка всех полей ввода
            foreach (Control control in inputPanel.Controls)
            {
                if (control is TextBox textBox)
                {
                    textBox.Text = string.Empty;
                }
            }
        }
        private void UpdateVehicleList()
        {
            lstVehicles.BeginUpdate();
            lstVehicles.Items.Clear();

            foreach (var v in Vehicles.AllVehicles)
            {
                // Получаем русское название типа транспорта
                string russianTypeName = GetRussianTypeName(v);

                // Получаем информацию о транспорте без типа (так как он уже есть в первой колонке)
                string fullInfo = v.DisplayInfo().Replace("\n", " | ");
                var item = new ListViewItem(russianTypeName);
                item.SubItems.Add(fullInfo);

                // Цветовая маркировка
                if (v is AirTransport)
                    item.BackColor = Color.LightBlue;
                else if (v is WaterTransport)
                    item.BackColor = Color.LightCyan;
                else if (v is GroundTransport)
                    item.BackColor = Color.LightYellow;

                lstVehicles.Items.Add(item);
            }

            lstVehicles.EndUpdate();
        }


        private static readonly Dictionary<Type, string> RussianTypeNames = new Dictionary<Type, string>
{
    { typeof(Bus), "Автобус" },
    { typeof(Bicycle), "Велосипед" },
    { typeof(Airplane), "Самолет" },
    { typeof(CityBus), "Городской автобус" },
    { typeof(TourBus), "Туристический автобус" },
    { typeof(FireTruck), "Пожарная машина" },
    { typeof(Ambulance), "Скорая помощь" },
    { typeof(Helicopter), "Вертолет" },
    { typeof(Glider), "Планер" },
    { typeof(Airship), "Дирижабль" },
    { typeof(HotAirBalloon), "Воздушный шар" },
    { typeof(Ferry), "Паром" },
    { typeof(CruiseShip), "Круизный лайнер" },
    { typeof(Submarine), "Подводная лодка" },
    { typeof(Train), "Поезд" },
    { typeof(Tram), "Трамвай" },
    { typeof(Truck), "Грузовик" },
    { typeof(ContainerShip), "Контейнеровоз" },
    { typeof(Scooter), "Скутер" },
    { typeof(Segway), "Сегвей" },
    { typeof(Bathyscaphe), "Батискаф" }
};

        private string GetRussianTypeName(Transport transport)
        {
            var type = transport.GetType();
            return RussianTypeNames.TryGetValue(type, out var name) ? name : type.Name;
        }

        private void LstVehicles_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.WordBreak |
                                  TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter;

            // Рисуем фон
            if (e.Item.Selected)
            {
                e.Graphics.FillRectangle(SystemBrushes.Highlight, e.Bounds);
            }
            else
            {
                e.Graphics.FillRectangle(new SolidBrush(e.Item.BackColor), e.Bounds);
            }

            // Рисуем текст с переносами
            Rectangle bounds = e.Bounds;
            bounds.Inflate(-4, -4);
            TextRenderer.DrawText(e.Graphics, e.SubItem.Text, e.Item.Font,
                                bounds, e.Item.Selected ? SystemColors.HighlightText : SystemColors.ControlText, flags);
        }

        private void LstVehicles_DrawItem(object sender, DrawListViewItemEventArgs e)
        {
            e.DrawDefault = true;
        }



        private void LstVehicles_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            e.DrawDefault = true;
        }

        private void LstVehicles_MouseMove(object sender, MouseEventArgs e)
        {
            ListViewHitTestInfo hit = lstVehicles.HitTest(e.Location);
            if (hit.Item != null && hit.SubItem != null)
            {
                toolTip1.SetToolTip(lstVehicles, hit.SubItem.Text.Replace(" | ", "\n"));
            }
        }

        

        private void BtnSpecialAction_Click(object sender, EventArgs e)
        {
            if (lstVehicles.SelectedIndices.Count == 0) return;

            int index = lstVehicles.SelectedIndices[0];
            if (index < 0 || index >= Vehicles.AllVehicles.Count) return;

            var selected = Vehicles.AllVehicles[index];
            string message = "";

            switch (selected)
            {
                case Bicycle bike:
                    bike.Fold();
                    message = "Велосипед сложен";
                    break;
                case Airplane plane:
                    plane.Takeoff();
                    message = "Самолет взлетел";
                    break;
                case TourBus tourBus:
                    tourBus.PlayGuideAudio();
                    message = "Аудиогид включен";
                    break;
                case FireTruck fireTruck:
                    fireTruck.DeployHoses();
                    message = "Пожарные рукава развернуты";
                    break;
                case Ambulance ambulance:
                    ambulance.ActivateSirens();
                    message = "Сигналы сирены активированы";
                    break;
                case Helicopter helicopter:
                    helicopter.Hover();
                    message = "Вертолет завис в воздухе";
                    break;
                case Glider glider:
                    glider.AdjustFlaps();
                    message = "Закрылки отрегулированы";
                    break;
                case Airship airship:
                    airship.AdjustAltitude();
                    message = "Высота дирижабля отрегулирована";
                    break;
                case HotAirBalloon balloon:
                    balloon.IgniteBurner();
                    message = "Горелка зажжена";
                    break;
                case Ferry ferry:
                    ferry.LoadVehicles();
                    message = "Транспортные средства загружены на паром";
                    break;
                case CruiseShip cruiseShip:
                    cruiseShip.OrganizeExcursion();
                    message = "Экскурсия организована";
                    break;
                case Submarine submarine:
                    submarine.Dive(100);
                    message = "Подлодка погружается на глубину 100 метров";
                    break;
                case Train train:
                    train.CoupleCars();
                    message = "Вагоны сцеплены";
                    break;
                case Tram tram:
                    tram.SwitchTrack();
                    message = "Переключение пути";
                    break;
                case Truck truck:
                    truck.SecureLoad();
                    message = "Груз закреплен";
                    break;
                case ContainerShip containerShip:
                    containerShip.LoadContainers();
                    message = "Контейнеры загружены";
                    break;
                case Scooter scooter:
                    scooter.ChargeBattery();
                    message = "Батарея заряжается";
                    break;
                case Segway segway:
                    segway.AdjustBalance();
                    message = "Баланс отрегулирован";
                    break;
                case Bathyscaphe bathyscaphe:
                    bathyscaphe.CollectSamples();
                    message = "Образцы собраны";
                    break;
                default:
                    message = "Для выбранного транспорта нет специальных действий";
                    break;
            }

            MessageBox.Show(message, "Специальное действие",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            UpdateVehicleList();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (lstVehicles != null)
            {
                lstVehicles.Size = new Size(
                    this.ClientSize.Width - 320,
                    this.ClientSize.Height - 50);
            }
        }
        private void LstVehicles_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstVehicles.SelectedIndices.Count > 0)
            {
                selectedIndex = lstVehicles.SelectedIndices[0];
                btnSpecialAction.Enabled = true;
                btnEdit.Enabled = true;
                btnDelete.Enabled = true;
                ShowVehicleInfo(selectedIndex);
            }
            else
            {
                selectedIndex = -1;
                btnSpecialAction.Enabled = false;
                btnEdit.Enabled = false;
                btnDelete.Enabled = false;
                ClearInfoPanel();
            }
        }

        private void ShowVehicleInfo(int index)
        {
            infoPanel.Controls.Clear();

            if (index < 0 || index >= Vehicles.AllVehicles.Count) return;

            var vehicle = Vehicles.AllVehicles[index];
            int yPos = 10;

            // Добавляем заголовок с типом транспорта
            var lblType = new Label()
            {
                Text = GetRussianTypeName(vehicle),
                Font = new Font("Arial", 12, FontStyle.Bold),
                Location = new Point(10, yPos),
                AutoSize = true
            };
            infoPanel.Controls.Add(lblType);
            yPos += 30;

            // Добавляем информацию о транспорте
            var infoLines = vehicle.DisplayInfo().Split('\n');
            foreach (var line in infoLines)
            {
                var lblInfo = new Label()
                {
                    Text = line,
                    Font = new Font("Arial", 10),
                    Location = new Point(10, yPos),
                    AutoSize = true
                };
                infoPanel.Controls.Add(lblInfo);
                yPos += 20;
            }

            yPos += 10;

            // Добавляем кнопки для вызова методов транспорта
            switch (vehicle)
            {
                case Bicycle bicycle:
                    AddMethodButton("Сложить велосипед", () => { bicycle.Fold(); ShowActionMessage("Велосипед сложен"); }, ref yPos);
                    AddMethodButton("Разложить велосипед", () => { bicycle.Unfold(); ShowActionMessage("Велосипед разложен"); }, ref yPos);
                    break;

                case Scooter scooter:
                    AddMethodButton("Зарядить батарею", () => { scooter.ChargeBattery(); ShowActionMessage("Батарея заряжается"); }, ref yPos);
                    AddMethodButton("Сложить скутер", () => { scooter.Fold(); ShowActionMessage("Скутер сложен"); }, ref yPos);
                    AddMethodButton("Разложить скутер", () => { scooter.Unfold(); ShowActionMessage("Скутер разложен"); }, ref yPos);
                    break;

                case Segway segway:
                    AddMethodButton("Отрегулировать баланс", () => { segway.AdjustBalance(); ShowActionMessage("Баланс отрегулирован"); }, ref yPos);
                    AddMethodButton("Сложить сегвей", () => { segway.Fold(); ShowActionMessage("Сегвей сложен"); }, ref yPos);
                    AddMethodButton("Разложить сегвей", () => { segway.Unfold(); ShowActionMessage("Сегвей разложен"); }, ref yPos);
                    break;

                case Airplane airplane:
                    AddMethodButton("Запустить двигатель", () => { airplane.StartEngine(); ShowActionMessage("Двигатель самолета запущен"); }, ref yPos);
                    AddMethodButton("Остановить двигатель", () => { airplane.StopEngine(); ShowActionMessage("Двигатель самолета остановлен"); }, ref yPos);
                    break;

                case Helicopter helicopter:
                    AddMethodButton("Запустить двигатель", () => { helicopter.StartEngine(); ShowActionMessage("Двигатель вертолета запущен"); }, ref yPos);
                    AddMethodButton("Остановить двигатель", () => { helicopter.StopEngine(); ShowActionMessage("Двигатель вертолета остановлен"); }, ref yPos);
                    AddMethodButton("Зависнуть", () => { helicopter.Hover(); ShowActionMessage("Вертолет завис в воздухе"); }, ref yPos);
                    break;

                case Glider glider:
                    
                    AddMethodButton("Отрегулировать закрылки", () => { glider.AdjustFlaps(); ShowActionMessage("Закрылки отрегулированы"); }, ref yPos);
                    break;

                case Airship airship:
                    
                    AddMethodButton("Отрегулировать высоту", () => { airship.AdjustAltitude(); ShowActionMessage("Высота дирижабля отрегулирована"); }, ref yPos);
                    AddMethodButton("Выпустить газ", () => { airship.ReleaseGas(100); ShowActionMessage("Выпущено 100 м³ газа"); }, ref yPos);
                    break;

                case HotAirBalloon balloon:
                    
                    AddMethodButton("Зажечь горелку", () => { balloon.IgniteBurner(); ShowActionMessage("Горелка зажжена"); }, ref yPos);
                    AddMethodButton("Выпустить газ", () => { balloon.ReleaseGas(50); ShowActionMessage("Выпущено 50 м³ газа"); }, ref yPos);
                    break;

                case Ferry ferry:
                    
                    AddMethodButton("Загрузить транспорт", () => { ferry.LoadVehicles(); ShowActionMessage("Транспортные средства загружены"); }, ref yPos);
                    AddMethodButton("Плыть", () => { ferry.Sail(); ShowActionMessage("Паром плывет"); }, ref yPos);
                    break;

                case CruiseShip cruiseShip:
                    
                    AddMethodButton("Организовать экскурсию", () => { cruiseShip.OrganizeExcursion(); ShowActionMessage("Экскурсия организована"); }, ref yPos);
                    AddMethodButton("Плыть", () => { cruiseShip.Sail(); ShowActionMessage("Круизный лайнер плывет"); }, ref yPos);
                    break;

                case Submarine submarine:
                    AddMethodButton("Погрузиться", () => { submarine.Dive(100); ShowActionMessage("Подлодка погружается на 100 метров"); }, ref yPos);
                    AddMethodButton("Всплыть", () => { submarine.Surface(); ShowActionMessage("Подлодка всплывает"); }, ref yPos);
                    break;

                case Bathyscaphe bathyscaphe:
                    AddMethodButton("Погрузиться", () => { bathyscaphe.Dive(500); ShowActionMessage("Батискаф погружается на 500 метров"); }, ref yPos);
                    AddMethodButton("Всплыть", () => { bathyscaphe.Surface(); ShowActionMessage("Батискаф всплывает"); }, ref yPos);
                    AddMethodButton("Собрать образцы", () => { bathyscaphe.CollectSamples(); ShowActionMessage("Образцы собраны"); }, ref yPos);
                    break;

                case Train train:
                    AddMethodButton("Сцепить вагоны", () => { train.CoupleCars(); ShowActionMessage("Вагоны сцеплены"); }, ref yPos);
                    break;

                case Tram tram:
                    AddMethodButton("Переключить путь", () => { tram.SwitchTrack(); ShowActionMessage("Путь переключен"); }, ref yPos);
                    break;

                case Truck truck:
                    AddMethodButton("Закрепить груз", () => { truck.SecureLoad(); ShowActionMessage("Груз закреплен"); }, ref yPos);
                    
                    break;

                /*case FireTruck fireTruck:
                    AddMethodButton("Развернуть рукава", () => { fireTruck.DeployHoses(); ShowActionMessage("Пожарные рукава развернуты"); }, ref yPos);
                    AddMethodButton("Закрепить груз", () => { fireTruck.SecureLoad(); ShowActionMessage("Груз закреплен"); }, ref yPos);
                    break;

                case Ambulance ambulance:
                    AddMethodButton("Включить сирену", () => { ambulance.ActivateSirens(); ShowActionMessage("Сигналы сирены активированы"); }, ref yPos);
                    AddMethodButton("Закрепить груз", () => { ambulance.SecureLoad(); ShowActionMessage("Груз закреплен"); }, ref yPos);
                    break;*/

                case ContainerShip containerShip:
                    
                    AddMethodButton("Загрузить контейнеры", () => { containerShip.LoadContainers(); ShowActionMessage("Контейнеры загружены"); }, ref yPos);
                    
                    break;

                case TourBus tourBus:
                    AddMethodButton("Включить аудиогид", () => { tourBus.PlayGuideAudio(); ShowActionMessage("Аудиогид включен"); }, ref yPos);
                    break;

                case Bus bus:
                    // Обычный автобус не имеет специальных действий
                    break;
            }

            // Для водного транспорта добавляем якорные операции
            if (vehicle is WaterTransport waterTransport)
            {
                AddMethodButton("Опустить якорь", () => { waterTransport.DropAnchor(); ShowActionMessage("Якорь опущен"); }, ref yPos);
                AddMethodButton("Поднять якорь", () => { waterTransport.LiftAnchor(); ShowActionMessage("Якорь поднят"); }, ref yPos);
            }

            // Для воздушного транспорта добавляем взлет/посадку
            if (vehicle is AirTransport airTransport)
            {
                AddMethodButton("Взлететь", () => { airTransport.Takeoff(); ShowActionMessage("Взлет выполнен"); }, ref yPos);
                AddMethodButton("Приземлиться", () => { airTransport.Land(); ShowActionMessage("Посадка выполнена"); }, ref yPos);
            }

            // Для грузового транспорта добавляем операции с грузом
            if (vehicle is CargoTransport cargoTransport)
            {
                AddMethodButton("Загрузить груз", () => { cargoTransport.LoadCargo(1000); ShowActionMessage("Загружено 1000 кг груза"); }, ref yPos);
                AddMethodButton("Выгрузить груз", () => { cargoTransport.UnloadCargo(500); ShowActionMessage("Выгружено 500 кг груза"); }, ref yPos);
            }
        }

        private void AddMethodButton(string text, Action action, ref int yPos)
        {
            var btn = new Button()
            {
                Text = text,
                Location = new Point(10, yPos),
                Width = 250,
                Height = 30,
                Font = new Font("Arial", 9),
                Tag = action
            };
            btn.Click += (s, e) => { ((Action)btn.Tag)(); UpdateVehicleList(); };
            infoPanel.Controls.Add(btn);
            yPos += 35;
        }

        private void ShowActionMessage(string message)
        {
            MessageBox.Show(message, "Действие выполнено", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ClearInfoPanel()
        {
            infoPanel.Controls.Clear();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (selectedIndex < 0 || selectedIndex >= Vehicles.AllVehicles.Count) return;

            var vehicle = Vehicles.AllVehicles[selectedIndex];
            var editForm = new EditTransportForm(vehicle);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                Vehicles.AllVehicles[selectedIndex] = editForm.EditedTransport;
                Vehicles.SaveToFile();
                UpdateVehicleList();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedIndex < 0 || selectedIndex >= Vehicles.AllVehicles.Count) return;

            if (MessageBox.Show("Вы уверены, что хотите удалить этот транспорт?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Vehicles.AllVehicles.RemoveAt(selectedIndex);
                Vehicles.SaveToFile();
                UpdateVehicleList();
                ClearInfoPanel();
            }
        }
    }
}
