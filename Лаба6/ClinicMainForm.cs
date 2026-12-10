using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using BusinessObjects;
using ServiceLayer;

namespace HospitalUI
{
    public class ClinicMainForm : Form
    {
        private readonly IClinicService _clinicService = new ClinicService();

        private ListBox _patientsBox;
        private ListBox _ordersBox;
        private ComboBox _employeesCombo;
        private ComboBox _wardsCombo;
        private ComboBox _orderTypeCombo;
        private TextBox _nameInput;
        private TextBox _ageInput;
        private TextBox _diagnosisInput;
        private TextBox _examInput;
        private TextBox _orderTitleInput;
        private TextBox _extraField1;
        private TextBox _extraField2;
        private Label _cardHeaderLabel;
        private Label _extraLabel1;
        private Label _extraLabel2;

        public ClinicMainForm()
        {
            Text = "Автоматизированная система «Больница»";
            Size = new Size(1060, 645);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(232, 240, 254);
            Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            BuildLayout();
            ReloadLists();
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
                Text = "МЕДИЦИНСКИЙ ЦЕНТР • СТАЦИОНАР И ЭЛЕКТРОННЫЕ КАРТЫ",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                Location = new Point(16, 11),
                AutoSize = true
            };
            topBanner.Controls.Add(bannerTitle);
            Controls.Add(topBanner);

            GroupBox admissionGroup = new GroupBox
            {
                Text = "Приемное отделение",
                Location = new Point(12, 56),
                Size = new Size(300, 295),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(13, 71, 161),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            admissionGroup.Controls.Add(CreateFieldLabel("ФИО поступающего:", 10, 25));
            _nameInput = CreateStyledTextBox(10, 45, 275);

            admissionGroup.Controls.Add(CreateFieldLabel("Полных лет:", 10, 75));
            _ageInput = CreateStyledTextBox(10, 95, 100);

            admissionGroup.Controls.Add(CreateFieldLabel("Отделение:", 120, 75));
            _wardsCombo = CreateStyledComboBox(120, 95, 165);
            _wardsCombo.DataSource = Enum.GetValues(typeof(HospitalWard));

            admissionGroup.Controls.Add(CreateFieldLabel("Первичный диагноз:", 10, 125));
            _diagnosisInput = CreateStyledTextBox(10, 145, 275);

            admissionGroup.Controls.Add(CreateFieldLabel("Результаты осмотра:", 10, 175));
            _examInput = CreateStyledTextBox(10, 195, 275);

            Button admitButton = CreateAccentButton(
                "Оформить ЭМК и направить",
                10,
                238,
                275,
                38,
                Color.FromArgb(0, 184, 148)
            );
            admitButton.Click += OnAdmitButtonClick;

            admissionGroup.Controls.AddRange(new Control[] { _nameInput, _ageInput, _wardsCombo, _diagnosisInput, _examInput, admitButton });

            GroupBox patientsGroup = new GroupBox
            {
                Text = "Текущие пациенты",
                Location = new Point(12, 360),
                Size = new Size(300, 235),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(0, 105, 92),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            _patientsBox = new ListBox
            {
                Location = new Point(10, 25),
                Size = new Size(275, 155),
                BackColor = Color.FromArgb(240, 253, 250),
                ForeColor = Color.FromArgb(17, 24, 39),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                BorderStyle = BorderStyle.FixedSingle
            };
            _patientsBox.SelectedIndexChanged += OnPatientSelectionChanged;

            Button releaseButton = CreateAccentButton(
                "Выписать пациента (Эпикриз)",
                10,
                188,
                275,
                36,
                Color.FromArgb(255, 118, 117)
            );
            releaseButton.Click += OnReleaseButtonClick;
            patientsGroup.Controls.AddRange(new Control[] { _patientsBox, releaseButton });

            GroupBox cardGroup = new GroupBox
            {
                Text = "Электронная медицинская карта",
                Location = new Point(325, 56),
                Size = new Size(390, 539),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(106, 27, 154),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            _cardHeaderLabel = new Label
            {
                Text = "Выберите пациента для просмотра карты...",
                Location = new Point(10, 26),
                Size = new Size(370, 76),
                BackColor = Color.FromArgb(243, 232, 255),
                ForeColor = Color.FromArgb(74, 20, 140),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Padding = new Padding(8)
            };

            cardGroup.Controls.Add(CreateFieldLabel("Список назначений:", 10, 110));
            _ordersBox = new ListBox
            {
                Location = new Point(10, 132),
                Size = new Size(370, 275),
                BackColor = Color.FromArgb(250, 245, 255),
                ForeColor = Color.FromArgb(31, 41, 55),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                BorderStyle = BorderStyle.FixedSingle
            };

            cardGroup.Controls.Add(CreateFieldLabel("Исполнитель процедуры:", 10, 418));
            _employeesCombo = CreateStyledComboBox(10, 440, 370);

            Button completeOrderButton = CreateAccentButton(
                "Отметить выполнение",
                10,
                480,
                370,
                42,
                Color.FromArgb(9, 132, 227)
            );
            completeOrderButton.Click += OnCompleteOrderClick;
            cardGroup.Controls.AddRange(new Control[] { _cardHeaderLabel, _ordersBox, _employeesCombo, completeOrderButton });

            GroupBox orderGroup = new GroupBox
            {
                Text = "Назначение лечения",
                Location = new Point(728, 56),
                Size = new Size(305, 315),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(230, 81, 0),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            orderGroup.Controls.Add(CreateFieldLabel("Категория назначения:", 10, 25));
            _orderTypeCombo = CreateStyledComboBox(10, 45, 280);
            _orderTypeCombo.Items.AddRange(new object[] { "Инъекции", "Таблетки", "Диагностика", "Профилактика" });
            _orderTypeCombo.SelectedIndexChanged += OnOrderTypeChanged;

            orderGroup.Controls.Add(CreateFieldLabel("Наименование:", 10, 80));
            _orderTitleInput = CreateStyledTextBox(10, 100, 280);

            _extraLabel1 = CreateFieldLabel("Параметр 1:", 10, 135);
            _extraField1 = CreateStyledTextBox(10, 155, 280);

            _extraLabel2 = CreateFieldLabel("Параметр 2:", 10, 190);
            _extraField2 = CreateStyledTextBox(10, 210, 280);

            Button createOrderButton = CreateAccentButton(
                "Назначить пациенту",
                10,
                252,
                280,
                40,
                Color.FromArgb(255, 159, 67)
            );
            createOrderButton.Click += OnCreateOrderClick;

            orderGroup.Controls.AddRange(new Control[] { _orderTypeCombo, _orderTitleInput, _extraLabel1, _extraField1, _extraLabel2, _extraField2, createOrderButton });

            Controls.AddRange(new Control[] { admissionGroup, patientsGroup, cardGroup, orderGroup });
            _orderTypeCombo.SelectedIndex = 0;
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
        private void ReloadLists()
        {
            List<HospitalPatient> everyPatient = _clinicService.GetAllPatients();
            List<HospitalPatient> activeList = new List<HospitalPatient>();

            for (int i = 0; i < everyPatient.Count; i++)
            {
                if (!everyPatient[i].IsReleased)
                {
                    activeList.Add(everyPatient[i]);
                }
            }

            _patientsBox.DataSource = null;
            _patientsBox.DataSource = activeList;

            _employeesCombo.DataSource = null;
            _employeesCombo.DataSource = _clinicService.GetAllEmployees();
        }

        private void DisplayCardDetails(HospitalPatient patient)
        {
            MedicalCard card = _clinicService.GetCardForPatient(patient.PatientId);
            List<MedicalEmployee> staff = _clinicService.GetAllEmployees();
            string physicianName = "Не закреплен";

            for (int i = 0; i < staff.Count; i++)
            {
                if (staff[i].EmployeeId == patient.DoctorId)
                {
                    physicianName = staff[i].Name;
                    break;
                }
            }

            string examText = card != null ? card.InitialExamSummary : string.Empty;
            _cardHeaderLabel.Text = $"Пациент: {patient.Name} | Отделение: {patient.Ward}\n" +
                                   $"Лечащий врач: {physicianName}\n" +
                                   $"Первичный осмотр: {examText}";

            _ordersBox.Items.Clear();
            if (card != null)
            {
                for (int i = 0; i < card.Orders.Count; i++)
                {
                    MedicalOrder order = card.Orders[i];
                    string state = order.Done ? $"[ВЫПОЛНЕНО: {order.PerformerName}]" : "[НАЗНАЧЕНО]";
                    _ordersBox.Items.Add($"{state} {order.FormatSummary()}");
                }
            }
        }

        private void OnPatientSelectionChanged(object sender, EventArgs e)
        {
            HospitalPatient selected = _patientsBox.SelectedItem as HospitalPatient;
            if (selected != null)
            {
                DisplayCardDetails(selected);
            }
        }

        private void OnOrderTypeChanged(object sender, EventArgs e)
        {
            string kind = _orderTypeCombo.SelectedItem.ToString();
            _extraLabel1.Visible = _extraField1.Visible = (kind == "Инъекции" || kind == "Таблетки");
            _extraLabel2.Visible = _extraField2.Visible = (kind == "Таблетки");

            if (kind == "Инъекции")
            {
                _extraLabel1.Text = "Количество процедур:";
            }
            else if (kind == "Таблетки")
            {
                _extraLabel1.Text = "Дозировка препарата:";
                _extraLabel2.Text = "Длительность (дней):";
            }
        }

        private void OnAdmitButtonClick(object sender, EventArgs e)
        {
            try
            {
                int.TryParse(_ageInput.Text, out int parsedAge);
                HospitalPatient newPatient = new HospitalPatient
                {
                    Name = _nameInput.Text,
                    YearsOld = parsedAge,
                    Ward = (HospitalWard)_wardsCombo.SelectedItem,
                    PrimaryDiagnosis = _diagnosisInput.Text
                };

                _clinicService.RegisterHospitalization(newPatient, _examInput.Text);

                List<MedicalEmployee> employees = _clinicService.GetAllEmployees();
                MedicalEmployee wardDoctor = null;

                for (int i = 0; i < employees.Count; i++)
                {
                    if (employees[i].Position == EmployeePosition.WardPhysician && employees[i].AssignedWard == newPatient.Ward)
                    {
                        wardDoctor = employees[i];
                        break;
                    }
                }

                if (wardDoctor != null)
                {
                    _clinicService.LinkAttendingDoctor(newPatient.PatientId, wardDoctor.EmployeeId);
                }

                ReloadLists();
                MessageBox.Show("Пациент успешно оформлен в отделение.", "Госпитализация");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void OnCreateOrderClick(object sender, EventArgs e)
        {
            HospitalPatient patient = _patientsBox.SelectedItem as HospitalPatient;
            if (patient == null) return;
            try
            {
                MedicalOrder order = null;
                string kind = _orderTypeCombo.SelectedItem.ToString();
                if (kind == "Инъекции")
                {
                    int.TryParse(_extraField1.Text, out int qty);
                    order = new InjectionOrder { Description = _orderTitleInput.Text, Amount = qty };
                }
                else if (kind == "Таблетки")
                {
                    int.TryParse(_extraField2.Text, out int days);
                    order = new TabletOrder { Description = _orderTitleInput.Text, DoseInfo = _extraField1.Text, DurationDays = days };
                }
                else if (kind == "Диагностика")
                {
                    order = new ExaminationOrder { Description = _orderTitleInput.Text };
                }
                else if (kind == "Профилактика")
                {
                    order = new TherapyOrder { Description = _orderTitleInput.Text };
                }
                _clinicService.PrescribeOrder(patient.PatientId, order);
                DisplayCardDetails(patient);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка назначения", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void OnCompleteOrderClick(object sender, EventArgs e)
        {
            HospitalPatient patient = _patientsBox.SelectedItem as HospitalPatient;
            if (patient == null) return;
            if (_ordersBox.SelectedIndex < 0) return;
            MedicalEmployee employee = _employeesCombo.SelectedItem as MedicalEmployee;
            if (employee == null) return;
            try
            {
                MedicalCard card = _clinicService.GetCardForPatient(patient.PatientId);
                MedicalOrder order = card.Orders[_ordersBox.SelectedIndex];
                _clinicService.PerformOrder(patient.PatientId, order.OrderId, employee);
                DisplayCardDetails(patient);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void OnReleaseButtonClick(object sender, EventArgs e)
        {
            HospitalPatient patient = _patientsBox.SelectedItem as HospitalPatient;
            if (patient == null) return;
            EpicrisisReport reportData = _clinicService.ReleasePatient(patient.PatientId);
            string listText = reportData.FinishedOrders.Count > 0
            ? string.Join("\n", reportData.FinishedOrders)
            : "Выполненные процедуры отсутствуют";
            string message = $"ВЫПИСНОЙ ЭПИКРИЗ\n" +
            $"ФИО пациента: {reportData.FullName} ({reportData.Age} лет)\n" +
            $"Сроки лечения: {reportData.HospitalizationPeriod}\n" +
            $"Диагноз при поступлении: {reportData.InitialDiagnosis}\n\n" +
            $"Перечень выполненных назначений:\n{listText}";
            MessageBox.Show(message, "Выписной эпикриз", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ReloadLists();
        }
    }
}