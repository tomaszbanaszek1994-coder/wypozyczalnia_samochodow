using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace wypo
{
    public partial class Form1 : Form
    {
        private List<Client> clients = new List<Client>();
        private List<Vehicle> vehicles = new List<Vehicle>();
        private List<Rental> rentals = new List<Rental>();

        public Form1()
        {
            InitializeComponent();

            cbVehicleType.DataSource = Enum.GetValues(typeof(VehicleType));
            cbReturnCondition.DataSource = new string[] { "Dobry", "Uszkodzony" };

            Directory.CreateDirectory("Data");
            if (!File.Exists("Data/clients.txt")) File.WriteAllText("Data/clients.txt", "");
            if (!File.Exists("Data/vehicles.txt")) File.WriteAllText("Data/vehicles.txt", "");
            if (!File.Exists("Data/rentals.txt")) File.WriteAllText("Data/rentals.txt", "");

            LoadAll();
            RefreshClients();
            RefreshVehicles();
            RefreshRentals();
            RefreshRentalsToReturn();
            RefreshChangeStatusList();

            // Podpinanie zdarzeń do przycisków
            btnAddClient.Click += btnAddClient_Click;
            btnDeleteClients.Click += btnDeleteClients_Click;
            btnAddVehicle.Click += btnAddVehicle_Click;
            btnDeleteSelectedVehicles.Click += btnDeleteSelectedVehicles_Click;
            btnReserve.Click += btnReserve_Click;
            btnReturn.Click += btnReturn_Click;
            btnClearReturned.Click += btnClearReturned_Click;
            btnChangeStatus.Click += btnChangeStatus_Click;
            btnProgramInfo.Click += BtnProgramInfo_Click;

            // Placeholdery
            SetupPlaceholders();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            RefreshVehicles();
            RefreshRentals();
        }

        #region Klienci

        private int GetNextClientId()
        {
            int id = 1;
            while (clients.Any(c => c.Id == id)) id++;
            return id;
        }

        private void btnAddClient_Click(object sender, EventArgs e)
        {
            string name = txtClientName.Text.Trim();
            string phone = txtClientPhone.Text.Trim();

            if (string.IsNullOrEmpty(name) || name == "Imię i nazwisko")
            {
                MessageBox.Show("Wprowadź imię i nazwisko klienta!");
                return;
            }

            if (!name.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
            {
                MessageBox.Show("Imię i nazwisko mogą zawierać tylko litery i spacje!");
                return;
            }

            if (string.IsNullOrEmpty(phone) || phone == "Telefon" || !phone.Any(char.IsDigit) || phone.Any(c => !char.IsDigit(c) && c != '+' && c != '-'))
            {
                MessageBox.Show("Nieprawidłowy numer telefonu!");
                return;
            }

            var result = MessageBox.Show(
                $"Czy na pewno chcesz dodać klienta do bazy?\n\nImię i nazwisko: {name}\nTelefon: {phone}",
                "Potwierdzenie dodania klienta",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes) return;

            clients.Add(new Client { Id = GetNextClientId(), Name = name, Phone = phone });

            SaveClients();
            RefreshClients();

            txtClientName.Text = "Imię i nazwisko";
            txtClientName.ForeColor = Color.Gray;
            txtClientPhone.Text = "Telefon";
            txtClientPhone.ForeColor = Color.Gray;

            MessageBox.Show($"Klient został dodany do bazy:\n\n{name}\nTelefon: {phone}", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDeleteClients_Click(object sender, EventArgs e)
        {
            Form selectForm = new Form
            {
                Text = "Wybierz klientów do usunięcia",
                Size = new Size(400, 400),
                StartPosition = FormStartPosition.CenterParent
            };

            CheckedListBox clb = new CheckedListBox { Dock = DockStyle.Fill };
            foreach (var c in clients) clb.Items.Add($"{c.Id}: {c.Name}", false);

            Button btnOk = new Button { Text = "Usuń zaznaczonych", Dock = DockStyle.Bottom, Height = 40 };
            btnOk.Click += (s, ev) =>
            {
                if (clb.CheckedItems.Count == 0) { MessageBox.Show("Nie zaznaczono żadnych klientów."); return; }

                string selectedClients = string.Join("\n", clb.CheckedItems.Cast<object>().Select(i => i.ToString()));
                var result = MessageBox.Show($"Czy na pewno chcesz usunąć zaznaczonych klientów?\n\n{selectedClients}",
                    "Potwierdzenie usunięcia", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result != DialogResult.Yes) return;

                List<Client> toRemove = new List<Client>();
                foreach (var item in clb.CheckedItems)
                {
                    int id = int.Parse(item.ToString().Split(':')[0]);
                    var client = clients.FirstOrDefault(c => c.Id == id);
                    if (client != null) toRemove.Add(client);
                }
                foreach (var c in toRemove) clients.Remove(c);

                SaveClients();
                RefreshClients();
                selectForm.Close();
                MessageBox.Show("Zaznaczeni klienci zostali usunięci.", "Usunięto", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            selectForm.Controls.Add(clb);
            selectForm.Controls.Add(btnOk);
            selectForm.ShowDialog();
        }

        private void BtnProgramInfo_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                 "Informacje o programie\n\n" +
                 "Program powstał na zaliczenie przedmiotu\n" +
                 "„Wstęp do projektowania obiektowego”.\n\n" +
                 "Aplikacja służy do zarządzania wypożyczalnią pojazdów.\n" +
                 "Umożliwia dodawanie klientów i pojazdów,\n" +
                 "wypożyczanie oraz zwracanie pojazdów,\n" +
                 "a także automatyczne obliczanie czasu i kosztu wypożyczenia.\n\n" +
                 "Autorzy:\n\n" +
                 "Tomasz Banaszek\nNr albumu: 79601\n\n" +
                 "Maciej Krysiński\nNr albumu: 79560",
                 "Informacje",
                 MessageBoxButtons.OK,
                 MessageBoxIcon.Information
             );
        }


        private void RefreshClients()
        {
            cbClients.Items.Clear();
            foreach (var c in clients) cbClients.Items.Add($"{c.Id}: {c.Name}");
            if (cbClients.Items.Count > 0) cbClients.SelectedIndex = 0;
        }

        #endregion

        #region Pojazdy

        private int GetNextVehicleId()
        {
            int id = 1;
            while (vehicles.Any(v => v.Id == id)) id++;
            return id;
        }

        private void btnAddVehicle_Click(object sender, EventArgs e)
        {
            string model = txtVehicleModel.Text.Trim();
            if (!double.TryParse(txtVehiclePrice.Text.Trim(), out double price) || price <= 0)
            {
                MessageBox.Show("Nieprawidłowa cena!");
                return;
            }
            if (string.IsNullOrEmpty(model) || model == "Model i marka")
            {
                MessageBox.Show("Wprowadź model i markę pojazdu!");
                return;
            }

            VehicleType type = (VehicleType)cbVehicleType.SelectedItem;
            vehicles.Add(new Vehicle { Id = GetNextVehicleId(), Model = model, Type = type, PricePerHour = price, Condition = "Dobry", Status = VehicleStatus.Wolny });

            SaveVehicles();
            txtVehicleModel.Clear();
            txtVehiclePrice.Clear();
            RefreshVehicles();
        }

        private void btnDeleteSelectedVehicles_Click(object sender, EventArgs e)
        {
            Form selectForm = new Form { Text = "Wybierz pojazdy do usunięcia", Size = new Size(400, 400), StartPosition = FormStartPosition.CenterParent };
            CheckedListBox clb = new CheckedListBox { Dock = DockStyle.Fill };
            foreach (var v in vehicles) clb.Items.Add($"{v.Id}: {v.Model} ({v.Status})", false);

            Button btnOk = new Button { Text = "Usuń zaznaczone", Dock = DockStyle.Bottom, Height = 40 };
            btnOk.Click += (s, ev) =>
            {
                if (clb.CheckedItems.Count == 0) { MessageBox.Show("Nie zaznaczono żadnych pojazdów."); return; }

                List<Vehicle> toRemove = new List<Vehicle>();
                List<string> blocked = new List<string>();

                foreach (var item in clb.CheckedItems)
                {
                    int id = int.Parse(item.ToString().Split(':')[0]);
                    var vehicle = vehicles.FirstOrDefault(v => v.Id == id);
                    if (vehicle == null) continue;

                    if (vehicle.Status == VehicleStatus.Zajety) blocked.Add(vehicle.Model);
                    else toRemove.Add(vehicle);
                }

                if (blocked.Count > 0)
                {
                    MessageBox.Show("Nie można usunąć wypożyczonych pojazdów:\n\n" + string.Join("\n", blocked), "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                if (toRemove.Count == 0) return;

                string vehiclesToDelete = string.Join("\n", toRemove.Select(v => v.Model));
                var result = MessageBox.Show($"Czy na pewno chcesz usunąć następujące pojazdy?\n\n{vehiclesToDelete}", "Potwierdzenie usunięcia", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result != DialogResult.Yes) return;

                foreach (var v in toRemove) vehicles.Remove(v);
                SaveVehicles();
                RefreshVehicles();
                selectForm.Close();
                MessageBox.Show("Pojazdy zostały usunięte.", "Usunięto", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            selectForm.Controls.Add(clb);
            selectForm.Controls.Add(btnOk);
            selectForm.ShowDialog();
        }

        private void RefreshVehicles()
        {
            dgvVehicles.DataSource = null;
            dgvVehicles.DataSource = vehicles.Select(v => new { v.Id, v.Model, Typ = v.Type, Stan = v.Status, Cena_za_godzine = v.PricePerHour, Kondycja = v.Condition }).ToList();

            foreach (DataGridViewRow row in dgvVehicles.Rows)
            {
                var status = (VehicleStatus)Enum.Parse(typeof(VehicleStatus), row.Cells["Stan"].Value.ToString());
                row.DefaultCellStyle.BackColor = status switch
                {
                    VehicleStatus.Wolny => Color.LightGreen,
                    VehicleStatus.Zajety => Color.Yellow,
                    VehicleStatus.Serwis => Color.LightCoral,
                    _ => Color.White
                };
            }

            cbVehicles.Items.Clear();
            var availableVehicles = vehicles.Where(v => v.Status == VehicleStatus.Wolny && v.Condition == "Dobry").ToList();
            if (availableVehicles.Count > 0)
            {
                foreach (var v in availableVehicles) cbVehicles.Items.Add($"{v.Id}: {v.Model}");
                cbVehicles.SelectedIndex = 0;
            }
            else
            {
                cbVehicles.Items.Add("Brak dostępnych pojazdów");
                cbVehicles.SelectedIndex = 0;
            }

            RefreshChangeStatusList();
        }

        private void btnChangeStatus_Click(object sender, EventArgs e)
        {
            if (cbChangeStatusVehicle.SelectedIndex < 0) return;

            int vid = int.Parse(cbChangeStatusVehicle.SelectedItem.ToString().Split(':')[0]);
            var vehicle = vehicles.FirstOrDefault(v => v.Id == vid);
            if (vehicle == null) return;

            string newCondition = (vehicle.Condition == "Dobry") ? "Uszkodzony" : "Dobry";
            if (MessageBox.Show($"Zmień stan pojazdu {vehicle.Model} na {newCondition}?", "Potwierdzenie", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            vehicle.Condition = newCondition;
            vehicle.Status = (newCondition == "Dobry") ? VehicleStatus.Wolny : VehicleStatus.Serwis;

            SaveVehicles();
            RefreshVehicles();
            RefreshChangeStatusList();
        }

        private void RefreshChangeStatusList()
        {
            cbChangeStatusVehicle.Items.Clear();
            foreach (var v in vehicles.Where(v => v.Status != VehicleStatus.Zajety))
                cbChangeStatusVehicle.Items.Add($"{v.Id}: {v.Model} ({v.Condition})");
            if (cbChangeStatusVehicle.Items.Count > 0) cbChangeStatusVehicle.SelectedIndex = 0;
        }

        #endregion

        #region Wypożyczenia

        private void btnReserve_Click(object sender, EventArgs e)
        {
            if (cbClients.SelectedIndex < 0 || cbVehicles.SelectedIndex < 0) { MessageBox.Show("Wybierz klienta i pojazd!"); return; }
            string vehicleText = cbVehicles.SelectedItem.ToString();
            if (vehicleText == "Brak dostępnych pojazdów") { MessageBox.Show("Brak dostępnych samochodów do wypożyczenia!"); return; }

            int clientId = int.Parse(cbClients.SelectedItem.ToString().Split(':')[0]);
            var client = clients.FirstOrDefault(c => c.Id == clientId);
            int vehicleId = int.Parse(vehicleText.Split(':')[0]);
            var vehicle = vehicles.FirstOrDefault(v => v.Id == vehicleId);
            if (client == null || vehicle == null || vehicle.Status != VehicleStatus.Wolny || vehicle.Condition != "Dobry") { MessageBox.Show("Nie można wypożyczyć pojazdu!"); return; }

            var result = MessageBox.Show($"Czy na pewno chcesz wypożyczyć pojazd?\n\nKlient: {client.Name}\nPojazd: {vehicle.Model}", "Potwierdzenie wypożyczenia", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            DateTime start = DateTime.Now;
            vehicle.Status = VehicleStatus.Zajety;

            rentals.Add(new Rental
            {
                Id = rentals.Count > 0 ? rentals.Max(r => r.Id) + 1 : 1,
                Client = client,
                Vehicle = vehicle,
                Start = start,
                End = DateTime.MinValue,
                Cost = 0,
                IsReturned = false
            });

            SaveVehicles();
            SaveRentals();
            RefreshVehicles();
            RefreshRentals();
            RefreshRentalsToReturn();

            MessageBox.Show($"Sukces! Wypożyczono pojazd {vehicle.Model} dla {client.Name}.", "Wypożyczono", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (cbRentalsToReturn.SelectedIndex < 0) return;
            var rental = cbRentalsToReturn.SelectedItem as Rental;
            if (rental == null) return;

            var result = MessageBox.Show($"Czy potwierdzasz zwrot pojazdu?\n\nKlient: {rental.Client.Name}\nPojazd: {rental.Vehicle.Model}", "Potwierdzenie zwrotu", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            DateTime end = DateTime.Now;
            rental.End = end;

            TimeSpan duration = end - rental.Start;
            int quarters = (int)Math.Ceiling(duration.TotalMinutes / 15.0);
            double billableHours = quarters * 0.25;

            rental.Cost = Math.Round(billableHours * rental.Vehicle.PricePerHour, 2);
            string condition = cbReturnCondition.SelectedItem?.ToString() ?? "Dobry";
            rental.Vehicle.Condition = condition;
            rental.Vehicle.Status = (condition == "Dobry") ? VehicleStatus.Wolny : VehicleStatus.Serwis;
            rental.IsReturned = true;

            SaveVehicles();
            SaveRentals();
            RefreshVehicles();
            RefreshRentals();
            RefreshRentalsToReturn();

            string timeText = $"{(int)duration.TotalHours}h {duration.Minutes}min";
            string billableText = $"{quarters * 15} min";

            MessageBox.Show($"Zwrot zakończony\n\nCzas rzeczywisty: {timeText}\nCzas rozliczeniowy: {billableText}\nKoszt: {rental.Cost} zł", "Zwrócono", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClearReturned_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Czy na pewno chcesz usunąć zakończone wypożyczenia z listy?\n\nTa operacja usunie tylko zakończone wypożyczenia.", "Potwierdzenie", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            rentals = rentals.Where(r => !r.IsReturned).ToList();
            SaveRentals();
            RefreshRentals();
            RefreshRentalsToReturn();

            MessageBox.Show("Zakończone wypożyczenia zostały usunięte z listy.", "Gotowe", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void RefreshRentals()
        {
            dgvRentals.DataSource = null;
            dgvRentals.DataSource = rentals.Select(r => new
            {
                r.Id,
                Klient = r.Client.Name,
                Telefon = r.Client.Phone,
                Pojazd = r.Vehicle.Model,
                Od = r.Start,
                Do = r.IsReturned ? r.End : (DateTime?)null,
                Czas = r.IsReturned ? string.Format("{0}h {1}min", (int)(r.End - r.Start).TotalHours, (int)((r.End - r.Start).TotalMinutes % 60)) : "",
                Koszt = r.IsReturned ? r.Cost.ToString("0.00") + " zł" : "",
                Zwrócono = r.IsReturned
            }).ToList();

            foreach (DataGridViewRow row in dgvRentals.Rows)
            {
                if (row.Cells["Zwrócono"].Value == null) continue;
                bool isReturned = Convert.ToBoolean(row.Cells["Zwrócono"].Value);
                row.DefaultCellStyle.BackColor = isReturned ? Color.LightBlue : Color.LightPink;
            }

            dgvRentals.Columns["Czas"].DisplayIndex = dgvRentals.Columns["Do"].DisplayIndex + 1;
        }

        private void RefreshRentalsToReturn()
        {
            cbRentalsToReturn.Items.Clear();
            var rentalsToReturn = rentals.Where(r => !r.IsReturned).ToList();

            if (rentalsToReturn.Count == 0)
            {
                cbRentalsToReturn.Items.Add("Brak");
                cbRentalsToReturn.SelectedIndex = 0;
            }
            else
            {
                foreach (var r in rentalsToReturn) cbRentalsToReturn.Items.Add(r);
                cbRentalsToReturn.SelectedIndex = 0;
            }
        }

        private void ExportCSV_Click(object sender, EventArgs e)
        {
            using SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                FileName = "wypozyczenia.csv"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                using StreamWriter sw = new StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8);
                sw.WriteLine("Klient;Telefon;Pojazd;Od;Do;Koszt;Czas;Zwrócono");
                foreach (var r in rentals.Where(r => r.IsReturned))
                {
                    string czas = $"{(int)(r.End - r.Start).TotalHours}h {(r.End - r.Start).Minutes}min";
                    sw.WriteLine($"{r.Client.Name};{r.Client.Phone};{r.Vehicle.Model};{r.Start};{r.End};{r.Cost:0.00} zł;{czas};Tak");
                }
                MessageBox.Show("Eksport zakończony!", "Eksport CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd podczas eksportu: {ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Pliki

        private void LoadAll()
        {
            clients.Clear();
            vehicles.Clear();
            rentals.Clear();

            foreach (var line in File.ReadAllLines("Data/clients.txt"))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var p = line.Split(';');
                clients.Add(new Client { Id = int.Parse(p[0]), Name = p[1], Phone = p[2] });
            }

            foreach (var line in File.ReadAllLines("Data/vehicles.txt"))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var p = line.Split(';');
                vehicles.Add(new Vehicle
                {
                    Id = int.Parse(p[0]),
                    Model = p[1],
                    Type = Enum.Parse<VehicleType>(p[2]),
                    Status = Enum.Parse<VehicleStatus>(p[3]),
                    PricePerHour = double.Parse(p[4]),
                    Condition = p[5]
                });
            }

            foreach (var line in File.ReadAllLines("Data/rentals.txt"))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var p = line.Split(';');
                var client = clients.FirstOrDefault(c => c.Id == int.Parse(p[1]));
                var vehicle = vehicles.FirstOrDefault(v => v.Id == int.Parse(p[2]));
                if (client == null || vehicle == null) continue;

                rentals.Add(new Rental
                {
                    Id = int.Parse(p[0]),
                    Client = client,
                    Vehicle = vehicle,
                    Start = DateTime.Parse(p[3]),
                    End = DateTime.Parse(p[4]),
                    Cost = double.Parse(p[5]),
                    IsReturned = bool.Parse(p[6])
                });
            }
        }

        private void SaveClients() => File.WriteAllLines("Data/clients.txt", clients.Select(c => $"{c.Id};{c.Name};{c.Phone}"));
        private void SaveVehicles() => File.WriteAllLines("Data/vehicles.txt", vehicles.Select(v => $"{v.Id};{v.Model};{v.Type};{v.Status};{v.PricePerHour};{v.Condition}"));
        private void SaveRentals() => File.WriteAllLines("Data/rentals.txt", rentals.Select(r => $"{r.Id};{r.Client.Id};{r.Vehicle.Id};{r.Start};{r.End};{r.Cost};{r.IsReturned}"));

        #endregion

        private void SetupPlaceholders()
        {
            // Klienci
            txtClientName.Text = "Imię i nazwisko"; txtClientName.ForeColor = Color.Gray;
            txtClientPhone.Text = "Telefon"; txtClientPhone.ForeColor = Color.Gray;
            txtClientName.Enter += (s, e) => { if (txtClientName.Text == "Imię i nazwisko") { txtClientName.Text = ""; txtClientName.ForeColor = Color.Black; } };
            txtClientName.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(txtClientName.Text)) { txtClientName.Text = "Imię i nazwisko"; txtClientName.ForeColor = Color.Gray; } };
            txtClientPhone.Enter += (s, e) => { if (txtClientPhone.Text == "Telefon") { txtClientPhone.Text = ""; txtClientPhone.ForeColor = Color.Black; } };
            txtClientPhone.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(txtClientPhone.Text)) { txtClientPhone.Text = "Telefon"; txtClientPhone.ForeColor = Color.Gray; } };

            // Pojazdy
            txtVehicleModel.Text = "Model i marka"; txtVehicleModel.ForeColor = Color.Gray;
            txtVehiclePrice.Text = "Cena"; txtVehiclePrice.ForeColor = Color.Gray;
            txtVehicleModel.Enter += (s, e) => { if (txtVehicleModel.Text == "Model i marka") { txtVehicleModel.Text = ""; txtVehicleModel.ForeColor = Color.Black; } };
            txtVehicleModel.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(txtVehicleModel.Text)) { txtVehicleModel.Text = "Model i marka"; txtVehicleModel.ForeColor = Color.Gray; } };
            txtVehiclePrice.Enter += (s, e) => { if (txtVehiclePrice.Text == "Cena") { txtVehiclePrice.Text = ""; txtVehiclePrice.ForeColor = Color.Black; } };
            txtVehiclePrice.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(txtVehiclePrice.Text)) { txtVehiclePrice.Text = "Cena"; txtVehiclePrice.ForeColor = Color.Gray; } };
        }
    }

    public enum VehicleType { Kombi, Suv, Sedan, Hatchback, Bus, Sport, Inny }
    public enum VehicleStatus { Wolny, Zajety, Serwis }

    public class Client { public int Id; public string Name; public string Phone; }
    public class Vehicle { public int Id; public string Model; public VehicleType Type; public VehicleStatus Status; public double PricePerHour; public string Condition; }
    public class Rental
    {
        public int Id; public Client Client; public Vehicle Vehicle; public DateTime Start; public DateTime End; public double Cost; public bool IsReturned;
        public override string ToString() => $"{Vehicle.Model} - {Client.Name}";
    }
}
