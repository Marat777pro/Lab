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
            Size = new Size(1050, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BuildLayout();
            ReloadLists();
        }

        private void BuildLayout()
        {
            GroupBox admissionGroup = new GroupBox { Text = "Приемное отделение", Location = new Point(12, 12), Size = new Size(300, 290) };
            admissionGroup.Controls.Add(new Label { Text = "ФИО поступающего:", Location = new Point(10, 25), AutoSize = true });
            _nameInput = new TextBox { Location = new Point(10, 45), Width = 270 };

            admissionGroup.Controls.Add(new Label { Text = "Полных лет:", Location = new Point(10, 75), AutoSize = true });
            _ageInput = new TextBox { Location = new Point(10, 95), Width = 100 };

            admissionGroup.Controls.Add(new Label { Text = "Отделение:", Location = new Point(120, 75), AutoSize = true });
            _wardsCombo = new ComboBox { Location = new Point(120, 95), Width = 160, DropDownStyle = ComboBoxStyle.DropDownList };
            _wardsCombo.DataSource = Enum.GetValues(typeof(HospitalWard));

            admissionGroup.Controls.Add(new Label { Text = "Первичный диагноз:", Location = new Point(10, 125), AutoSize = true });
            _diagnosisInput = new TextBox { Location = new Point(10, 145), Width = 270 };

            admissionGroup.Controls.Add(new Label { Text = "Результаты осмотра:", Location = new Point(10, 175), AutoSize = true });
            _examInput = new TextBox { Location = new Point(10, 195), Width = 270 };

            Button admitButton = new Button { Text = "Оформить ЭМК и направить", Location = new Point(10, 235), Size = new Size(270, 35) };
            admitButton.Click += OnAdmitButtonClick;

            admissionGroup.Controls.AddRange(new Control[] { _nameInput, _ageInput, _wardsCombo, _diagnosisInput, _examInput, admitButton });

            GroupBox patientsGroup = new GroupBox { Text = "Текущие пациенты", Location = new Point(12, 310), Size = new Size(300, 250) };
            _patientsBox = new ListBox { Location = new Point(10, 25), Size = new Size(270, 175) };
            _patientsBox.SelectedIndexChanged += OnPatientSelectionChanged;

            Button releaseButton = new Button { Text = "Выписать пациента (Эпикриз)", Location = new Point(10, 205), Size = new Size(270, 32) };
            releaseButton.Click += OnReleaseButtonClick;
            patientsGroup.Controls.AddRange(new Control[] { _patientsBox, releaseButton });

            GroupBox cardGroup = new GroupBox { Text = "Электронная медицинская карта", Location = new Point(325, 12), Size = new Size(380, 548) };
            _cardHeaderLabel = new Label { Text = "Выберите пациента для просмотра карты...", Location = new Point(10, 25), Size = new Size(360, 75) };

            cardGroup.Controls.Add(new Label { Text = "Список назначений:", Location = new Point(10, 105), AutoSize = true });
            _ordersBox = new ListBox { Location = new Point(10, 125), Size = new Size(360, 290) };

            cardGroup.Controls.Add(new Label { Text = "Исполнитель процедуры:", Location = new Point(10, 425), AutoSize = true });
            _employeesCombo = new ComboBox { Location = new Point(10, 445), Width = 360, DropDownStyle = ComboBoxStyle.DropDownList };

            Button completeOrderButton = new Button { Text = "Отметить выполнение", Location = new Point(10, 485), Size = new Size(360, 40) };
            completeOrderButton.Click += OnCompleteOrderClick;
            cardGroup.Controls.AddRange(new Control[] { _cardHeaderLabel, _ordersBox, _employeesCombo, completeOrderButton });

            GroupBox orderGroup = new GroupBox { Text = "Назначение лечения", Location = new Point(718, 12), Size = new Size(300, 310) };
            orderGroup.Controls.Add(new Label { Text = "Категория назначения:", Location = new Point(10, 25), AutoSize = true });
            _orderTypeCombo = new ComboBox { Location = new Point(10, 45), Width = 270, DropDownStyle = ComboBoxStyle.DropDownList };
            _orderTypeCombo.Items.AddRange(new object[] { "Инъекции", "Таблетки", "Диагностика", "Профилактика" });
            _orderTypeCombo.SelectedIndexChanged += OnOrderTypeChanged;

            orderGroup.Controls.Add(new Label { Text = "Наименование:", Location = new Point(10, 80), AutoSize = true });
            _orderTitleInput = new TextBox { Location = new Point(10, 100), Width = 270 };

            _extraLabel1 = new Label { Text = "Параметр 1:", Location = new Point(10, 135), AutoSize = true };
            _extraField1 = new TextBox { Location = new Point(10, 155), Width = 270 };

            _extraLabel2 = new Label { Text = "Параметр 2:", Location = new Point(10, 190), AutoSize = true };
            _extraField2 = new TextBox { Location = new Point(10, 210), Width = 270 };

            Button createOrderButton = new Button { Text = "Назначить пациенту", Location = new Point(10, 250), Size = new Size(270, 35) };
            createOrderButton.Click += OnCreateOrderClick;

            orderGroup.Controls.AddRange(new Control[] { _orderTypeCombo, _orderTitleInput, _extraLabel1, _extraField1, _extraLabel2, _extraField2, createOrderButton });

            Controls.AddRange(new Control[] { admissionGroup, patientsGroup, cardGroup, orderGroup });
            _orderTypeCombo.SelectedIndex = 0;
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