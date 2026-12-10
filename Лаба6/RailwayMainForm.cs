using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using BusinessObjects;
using ServiceLayer;

namespace RailwayUI
{
    public class RailwayMainForm : Form
    {
        private readonly IRailwayService _railwayService = new RailwayService();

        private ListBox _trainsBox;
        private ListBox _compositionBox;
        private TextBox _routeTitleInput;
        private ComboBox _unitTypeCombo;
        private TextBox _regNumberInput;
        private TextBox _weightInput;
        private TextBox _param1Input;
        private TextBox _param2Input;
        private CheckBox _extraFlagCheck;
        private Label _param1Label;
        private Label _param2Label;
        private Label _totalsLabel;
        private TextBox _minPassInput;
        private TextBox _maxPassInput;
        private bool _isFilteredView;

        public RailwayMainForm()
        {
            Text = "Информационная система «Железнодорожный транспорт»";
            Size = new Size(1060, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(232, 240, 254);
            Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            BuildLayout();
            ReloadTrains();
        }

        private void BuildLayout()
        {
            Panel topBanner = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(1060, 46),
                BackColor = Color.FromArgb(25, 118, 210)
            };

            Label bannerTitle = new Label
            {
                Text = "ЖЕЛЕЗНОДОРОЖНЫЙ ТРАНСПОРТ • ФОРМИРОВАНИЕ ПАССАЖИРСКОГО ПОЕЗДА",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                Location = new Point(16, 11),
                AutoSize = true
            };
            topBanner.Controls.Add(bannerTitle);
            Controls.Add(topBanner);

            GroupBox trainGroup = new GroupBox
            {
                Text = "1. Пассажирские поезда",
                Location = new Point(12, 56),
                Size = new Size(295, 290),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(13, 71, 161),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            trainGroup.Controls.Add(CreateFieldLabel("Маршрут нового поезда:", 10, 25));
            _routeTitleInput = CreateStyledTextBox(10, 45, 270);

            Button createTrainButton = CreateAccentButton("Создать поезд", 10, 75, 270, 32, Color.FromArgb(0, 184, 148));
            createTrainButton.Click += OnCreateTrainClick;

            trainGroup.Controls.Add(CreateFieldLabel("Доступные поезда:", 10, 114));
            _trainsBox = new ListBox
            {
                Location = new Point(10, 134),
                Size = new Size(270, 108),
                BackColor = Color.FromArgb(240, 253, 250),
                ForeColor = Color.FromArgb(17, 24, 39),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                BorderStyle = BorderStyle.FixedSingle
            };
            _trainsBox.SelectedIndexChanged += OnTrainSelectionChanged;

            Button deleteTrainButton = CreateAccentButton("Удалить выбранный поезд", 10, 248, 270, 32, Color.FromArgb(214, 48, 49));
            deleteTrainButton.Click += OnDeleteTrainClick;

            trainGroup.Controls.AddRange(new Control[] { _routeTitleInput, createTrainButton, _trainsBox, deleteTrainButton });

            GroupBox searchGroup = new GroupBox
            {
                Text = "2. Поиск и сортировка вагонов",
                Location = new Point(12, 355),
                Size = new Size(295, 245),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(0, 105, 92),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            Button sortAscButton = CreateAccentButton("Сортировать комфорт (1 → 3)", 10, 28, 270, 34, Color.FromArgb(9, 132, 227));
            sortAscButton.Click += OnSortAscClick;

            Button sortDescButton = CreateAccentButton("Сортировать комфорт (3 → 1)", 10, 68, 270, 34, Color.FromArgb(108, 92, 231));
            sortDescButton.Click += OnSortDescClick;

            searchGroup.Controls.Add(CreateFieldLabel("Пассажиров от:", 10, 114));
            _minPassInput = CreateStyledTextBox(10, 134, 125);

            searchGroup.Controls.Add(CreateFieldLabel("Пассажиров до:", 155, 114));
            _maxPassInput = CreateStyledTextBox(155, 134, 125);

            Button filterButton = CreateAccentButton("Найти вагоны по диапазону", 10, 168, 270, 34, Color.FromArgb(255, 118, 117));
            filterButton.Click += OnFilterRangeClick;

            Button resetFilterButton = CreateAccentButton("Показать весь состав", 10, 206, 270, 28, Color.FromArgb(99, 110, 114));
            resetFilterButton.Click += OnResetFilterClick;

            searchGroup.Controls.AddRange(new Control[] { sortAscButton, sortDescButton, _minPassInput, _maxPassInput, filterButton, resetFilterButton });

            GroupBox compositionGroup = new GroupBox
            {
                Text = "3. Состав выбранного поезда",
                Location = new Point(320, 56),
                Size = new Size(410, 544),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(106, 27, 154),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            _totalsLabel = new Label
            {
                Text = "Выберите поезд для просмотра статистики...",
                Location = new Point(10, 26),
                Size = new Size(390, 72),
                BackColor = Color.FromArgb(243, 232, 255),
                ForeColor = Color.FromArgb(74, 20, 140),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Padding = new Padding(8)
            };

            compositionGroup.Controls.Add(CreateFieldLabel("Подвижной состав поезда:", 10, 108));
            _compositionBox = new ListBox
            {
                Location = new Point(10, 130),
                Size = new Size(390, 352),
                BackColor = Color.FromArgb(250, 245, 255),
                ForeColor = Color.FromArgb(31, 41, 55),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                BorderStyle = BorderStyle.FixedSingle
            };

            Button detachButton = CreateAccentButton("Отцепить выбранную единицу", 10, 490, 390, 38, Color.FromArgb(214, 48, 49));
            detachButton.Click += OnDetachUnitClick;

            compositionGroup.Controls.AddRange(new Control[] { _totalsLabel, _compositionBox, detachButton });

            GroupBox attachGroup = new GroupBox
            {
                Text = "4. Прицепка подвижного состава",
                Location = new Point(742, 56),
                Size = new Size(290, 365),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(230, 81, 0),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            attachGroup.Controls.Add(CreateFieldLabel("Тип единицы состава:", 10, 25));
            _unitTypeCombo = CreateStyledComboBox(10, 45, 265);
            _unitTypeCombo.Items.AddRange(new object[] { "Локомотив", "Плацкартный вагон", "Купейный вагон", "Вагон СВ", "Багажный вагон" });
            _unitTypeCombo.SelectedIndexChanged += OnUnitTypeChanged;

            attachGroup.Controls.Add(CreateFieldLabel("Регистрационный номер:", 10, 80));
            _regNumberInput = CreateStyledTextBox(10, 100, 265);

            attachGroup.Controls.Add(CreateFieldLabel("Масса тары (тонн):", 10, 135));
            _weightInput = CreateStyledTextBox(10, 155, 265);

            _param1Label = CreateFieldLabel("Параметр 1:", 10, 190);
            _param1Input = CreateStyledTextBox(10, 210, 265);

            _param2Label = CreateFieldLabel("Параметр 2:", 10, 245);
            _param2Input = CreateStyledTextBox(10, 265, 265);

            _extraFlagCheck = new CheckBox
            {
                Text = "Дополнительная опция",
                Location = new Point(10, 292),
                AutoSize = true,
                ForeColor = Color.FromArgb(55, 65, 81),
                Font = new Font("Segoe UI", 9f, FontStyle.Regular)
            };

            Button attachButton = CreateAccentButton("Прицепить к поезду", 10, 318, 265, 36, Color.FromArgb(255, 159, 67));
            attachButton.Click += OnAttachUnitClick;

            attachGroup.Controls.AddRange(new Control[] { _unitTypeCombo, _regNumberInput, _weightInput, _param1Label, _param1Input, _param2Label, _param2Input, _extraFlagCheck, attachButton });

            Controls.AddRange(new Control[] { trainGroup, searchGroup, compositionGroup, attachGroup });
            _unitTypeCombo.SelectedIndex = 1;
        }

        private Label CreateFieldLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                ForeColor = Color.FromArgb(55, 65, 81),
                Font = new Font("Segoe UI", 9f, FontStyle.Regular)
            };
        }

        private TextBox CreateStyledTextBox(int x, int y, int width)
        {
            return new TextBox
            {
                Location = new Point(x, y),
                Width = width,
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = Color.FromArgb(17, 24, 39),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        private ComboBox CreateStyledComboBox(int x, int y, int width)
        {
            return new ComboBox
            {
                Location = new Point(x, y),
                Width = width,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = Color.FromArgb(17, 24, 39),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular)
            };
        }

        private Button CreateAccentButton(string text, int x, int y, int width, int height, Color backColor)
        {
            Button btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void ReloadTrains()
        {
            string selectedId = (_trainsBox.SelectedItem as PassengerTrain)?.TrainId;
            List<PassengerTrain> trains = _railwayService.GetAllTrains();

            _trainsBox.DataSource = null;
            _trainsBox.DataSource = trains;

            if (trains.Count == 0)
            {
                _totalsLabel.Text = "Список поездов пуст. Создайте новый поезд...";
                _compositionBox.Items.Clear();
                return;
            }

            if (selectedId != null)
            {
                for (int i = 0; i < trains.Count; i++)
                {
                    if (trains[i].TrainId == selectedId)
                    {
                        _trainsBox.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private void RefreshComposition(PassengerTrain train)
        {
            _isFilteredView = false;
            TrainTotalsReport report = _railwayService.CalculateTotals(train.TrainId);
            _totalsLabel.Text = $"Маршрут: {report.RouteTitle}\n" +
                                $"Общая численность пассажиров: {report.TotalPassengers} чел.\n" +
                                $"Общее количество багажа: {report.TotalBaggage} ед. (Единиц в составе: {report.CarriagesCount})";

            _compositionBox.Items.Clear();
            for (int i = 0; i < train.Composition.Count; i++)
            {
                _compositionBox.Items.Add(train.Composition[i].GetUnitInfo());
            }
        }

        private void OnTrainSelectionChanged(object sender, EventArgs e)
        {
            PassengerTrain selected = _trainsBox.SelectedItem as PassengerTrain;
            if (selected != null)
            {
                RefreshComposition(selected);
            }
        }

        private void OnUnitTypeChanged(object sender, EventArgs e)
        {
            string type = _unitTypeCombo.SelectedItem.ToString();

            _param1Label.Visible = _param1Input.Visible = true;
            _param2Label.Visible = _param2Input.Visible = (type == "Плацкартный вагон" || type == "Купейный вагон" || type == "Вагон СВ");
            _extraFlagCheck.Visible = (type == "Купейный вагон" || type == "Вагон СВ");

            if (type == "Локомотив")
            {
                _param1Label.Text = "Мощность (кВт):";
            }
            else if (type == "Багажный вагон")
            {
                _param1Label.Text = "Количество мест багажа:";
            }
            else
            {
                _param1Label.Text = "Количество пассажиров:";
                _param2Label.Text = "Количество мест багажа:";
                _extraFlagCheck.Text = type == "Купейный вагон" ? "Наличие кондиционера" : "Питание включено";
            }
        }

        private void OnCreateTrainClick(object sender, EventArgs e)
        {
            try
            {
                PassengerTrain train = new PassengerTrain { RouteTitle = _routeTitleInput.Text };
                _railwayService.CreateTrain(train);
                _routeTitleInput.Clear();
                ReloadTrains();
                MessageBox.Show("Пассажирский поезд успешно сформирован.", "Депо");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void OnDeleteTrainClick(object sender, EventArgs e)
        {
            PassengerTrain train = _trainsBox.SelectedItem as PassengerTrain;
            if (train == null)
            {
                MessageBox.Show("Выберите поезд для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Вы действительно хотите удалить поезд «{train.RouteTitle}»?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    _railwayService.RemoveTrain(train.TrainId);
                    ReloadTrains();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void OnAttachUnitClick(object sender, EventArgs e)
        {
            PassengerTrain train = _trainsBox.SelectedItem as PassengerTrain;
            if (train == null)
            {
                MessageBox.Show("Сначала выберите поезд из списка.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (!double.TryParse(_weightInput.Text.Trim(), out double weight))
                {
                    throw new ArgumentException("Масса тары должна быть корректным числом.");
                }

                string type = _unitTypeCombo.SelectedItem.ToString();
                int val1 = 0;
                int val2 = 0;

                if (type == "Локомотив")
                {
                    if (!int.TryParse(_param1Input.Text.Trim(), out val1))
                    {
                        throw new ArgumentException("Мощность локомотива должна быть целым числом.");
                    }
                }
                else if (type == "Багажный вагон")
                {
                    if (!int.TryParse(_param1Input.Text.Trim(), out val1))
                    {
                        throw new ArgumentException("Количество мест багажа должно быть целым числом.");
                    }
                }
                else
                {
                    if (!int.TryParse(_param1Input.Text.Trim(), out val1))
                    {
                        throw new ArgumentException("Количество пассажиров должно быть целым числом.");
                    }
                    if (!int.TryParse(_param2Input.Text.Trim(), out val2))
                    {
                        throw new ArgumentException("Количество мест багажа должно быть целым числом.");
                    }
                }

                RollingStock unit = null;

                if (type == "Локомотив")
                {
                    unit = new Locomotive { RegistrationNumber = _regNumberInput.Text, TareWeightTons = weight, PowerKw = val1 };
                }
                else if (type == "Плацкартный вагон")
                {
                    unit = new EconomyCarriage { RegistrationNumber = _regNumberInput.Text, TareWeightTons = weight, PassengersCount = val1, BaggageUnits = val2 };
                }
                else if (type == "Купейный вагон")
                {
                    unit = new CompartmentCarriage { RegistrationNumber = _regNumberInput.Text, TareWeightTons = weight, PassengersCount = val1, BaggageUnits = val2, HasAirConditioning = _extraFlagCheck.Checked };
                }
                else if (type == "Вагон СВ")
                {
                    unit = new LuxuryCarriage { RegistrationNumber = _regNumberInput.Text, TareWeightTons = weight, PassengersCount = val1, BaggageUnits = val2, IncludesMeals = _extraFlagCheck.Checked };
                }
                else if (type == "Багажный вагон")
                {
                    unit = new BaggageCarriage { RegistrationNumber = _regNumberInput.Text, TareWeightTons = weight, BaggageUnits = val1 };
                }

                _railwayService.AttachRollingStock(train.TrainId, unit);
                ReloadTrains();
                RefreshComposition(_railwayService.GetTrain(train.TrainId));
                MessageBox.Show("Единица подвижного состава успешно прицеплена.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void OnDetachUnitClick(object sender, EventArgs e)
        {
            PassengerTrain train = _trainsBox.SelectedItem as PassengerTrain;
            if (train == null)
            {
                MessageBox.Show("Сначала выберите поезд из списка.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_isFilteredView)
            {
                MessageBox.Show("Сначала нажмите «Показать весь состав», чтобы отцепить вагон.", "Режим фильтрации", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_compositionBox.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите в списке вагон или локомотив, который нужно отцепить.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _railwayService.DetachRollingStock(train.TrainId, _compositionBox.SelectedIndex);
                ReloadTrains();
                RefreshComposition(_railwayService.GetTrain(train.TrainId));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void OnSortAscClick(object sender, EventArgs e)
        {
            PassengerTrain train = _trainsBox.SelectedItem as PassengerTrain;
            if (train == null) return;

            _railwayService.SortCarriagesByComfort(train.TrainId, true);
            RefreshComposition(_railwayService.GetTrain(train.TrainId));
        }

        private void OnSortDescClick(object sender, EventArgs e)
        {
            PassengerTrain train = _trainsBox.SelectedItem as PassengerTrain;
            if (train == null) return;

            _railwayService.SortCarriagesByComfort(train.TrainId, false);
            RefreshComposition(_railwayService.GetTrain(train.TrainId));
        }

        private void OnFilterRangeClick(object sender, EventArgs e)
        {
            PassengerTrain train = _trainsBox.SelectedItem as PassengerTrain;
            if (train == null) return;

            try
            {
                if (!int.TryParse(_minPassInput.Text, out int minVal) || !int.TryParse(_maxPassInput.Text, out int maxVal))
                {
                    MessageBox.Show("Введите корректные целые числа для диапазона.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                List<PassengerCarriage> filtered = _railwayService.FindCarriagesByPassengerRange(train.TrainId, minVal, maxVal);
                _isFilteredView = true;
                _compositionBox.Items.Clear();

                if (filtered.Count == 0)
                {
                    _compositionBox.Items.Add($"Вагонов с числом пассажиров от {minVal} до {maxVal} не найдено.");
                }
                else
                {
                    for (int i = 0; i < filtered.Count; i++)
                    {
                        _compositionBox.Items.Add(filtered[i].GetUnitInfo());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка поиска", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void OnResetFilterClick(object sender, EventArgs e)
        {
            PassengerTrain train = _trainsBox.SelectedItem as PassengerTrain;
            if (train != null)
            {
                RefreshComposition(_railwayService.GetTrain(train.TrainId));
            }
        }
    }
}