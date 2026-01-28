namespace wypo
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // ===== Labelki =====
        private System.Windows.Forms.Label lblAddClient;
        private System.Windows.Forms.Label lblVehicleHeader;
        private System.Windows.Forms.Label lblRentHeader;
        private System.Windows.Forms.Label lblReturnHeader;
        private System.Windows.Forms.Label lblChangeStatusHeader;
        private System.Windows.Forms.Label lblClientName;

        // ===== Przyciski =====
        private System.Windows.Forms.Button btnProgramInfo;
        private System.Windows.Forms.Button btnAddClient;
        private System.Windows.Forms.Button btnDeleteClients;
        private System.Windows.Forms.Button btnAddVehicle;
        private System.Windows.Forms.Button btnDeleteSelectedVehicles;
        private System.Windows.Forms.Button btnReserve;
        private System.Windows.Forms.Button btnChangeStatus;
        private System.Windows.Forms.Button btnReturn;
        private System.Windows.Forms.Button btnClearReturned;
        private System.Windows.Forms.Button btnExportCSV;

        // ===== TextBoxy =====
        private System.Windows.Forms.TextBox txtClientName;
        private System.Windows.Forms.TextBox txtClientPhone;
        private System.Windows.Forms.TextBox txtVehicleModel;
        private System.Windows.Forms.TextBox txtVehiclePrice;

        // ===== ComboBoxy =====
        private System.Windows.Forms.ComboBox cbVehicleType;
        private System.Windows.Forms.ComboBox cbClients;
        private System.Windows.Forms.ComboBox cbVehicles;
        private System.Windows.Forms.ComboBox cbChangeStatusVehicle;
        private System.Windows.Forms.ComboBox cbRentalsToReturn;
        private System.Windows.Forms.ComboBox cbReturnCondition;

        // ===== DataGridView =====
        private System.Windows.Forms.DataGridView dgvVehicles;
        private System.Windows.Forms.DataGridView dgvRentals;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // ===== Labelki =====
            lblAddClient = new System.Windows.Forms.Label
            {
                Text = "Dodawanie klienta",
                Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(12, 10),
                Size = new System.Drawing.Size(200, 25)
            };

            lblClientName = new System.Windows.Forms.Label
            {
                Text = "Imię i nazwisko",
                Location = new System.Drawing.Point(12, 35),
                Size = new System.Drawing.Size(100, 20)
            };

            lblVehicleHeader = new System.Windows.Forms.Label
            {
                Text = "Zarządzanie samochodem",
                Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(12, 90),
                Size = new System.Drawing.Size(300, 25)
            };

            lblRentHeader = new System.Windows.Forms.Label
            {
                Text = "Wypożycz samochód",
                Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(12, 360),
                Size = new System.Drawing.Size(200, 25)
            };

            lblReturnHeader = new System.Windows.Forms.Label
            {
                Text = "Zwrot pojazdów",
                Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(12, 440),
                Size = new System.Drawing.Size(200, 25)
            };

            lblChangeStatusHeader = new System.Windows.Forms.Label
            {
                Text = "Zmień status samochodu",
                Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(12, 700),
                Size = new System.Drawing.Size(250, 25)
            };

            // ===== Klienci =====
            txtClientName = new System.Windows.Forms.TextBox
            {
                Location = new System.Drawing.Point(12, 60),
                Size = new System.Drawing.Size(180, 25)
            };

            txtClientPhone = new System.Windows.Forms.TextBox
            {
                Location = new System.Drawing.Point(200, 60),
                Size = new System.Drawing.Size(100, 25)
            };
            txtClientPhone.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '+' && e.KeyChar != '-')
                    e.Handled = true;
            };

            btnAddClient = new System.Windows.Forms.Button
            {
                Text = "Dodaj klienta",
                Location = new System.Drawing.Point(310, 60),
                Size = new System.Drawing.Size(120, 25)
            };

            btnDeleteClients = new System.Windows.Forms.Button
            {
                Text = "Lista klientów",
                Location = new System.Drawing.Point(440, 60),
                Size = new System.Drawing.Size(120, 25)
            };

            btnProgramInfo = new System.Windows.Forms.Button
            {
                Text = "O Programie",
                Location = new System.Drawing.Point(610, 10),
                Size = new System.Drawing.Size(120, 25)
            };

            // ===== Pojazdy =====
            txtVehicleModel = new System.Windows.Forms.TextBox
            {
                Location = new System.Drawing.Point(12, 120),
                Size = new System.Drawing.Size(180, 25)
            };

            cbVehicleType = new System.Windows.Forms.ComboBox
            {
                Location = new System.Drawing.Point(200, 120),
                Size = new System.Drawing.Size(100, 25)
            };

            txtVehiclePrice = new System.Windows.Forms.TextBox
            {
                Location = new System.Drawing.Point(310, 120),
                Size = new System.Drawing.Size(80, 25)
            };
            txtVehiclePrice.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                    e.Handled = true;
            };

            btnAddVehicle = new System.Windows.Forms.Button
            {
                Text = "Dodaj samochód",
                Location = new System.Drawing.Point(400, 120),
                Size = new System.Drawing.Size(120, 25)
            };

            btnDeleteSelectedVehicles = new System.Windows.Forms.Button
            {
                Text = "Usuń samochody",
                Location = new System.Drawing.Point(530, 120),
                Size = new System.Drawing.Size(120, 25)
            };

            dgvVehicles = new System.Windows.Forms.DataGridView
            {
                Location = new System.Drawing.Point(12, 150),
                Size = new System.Drawing.Size(700, 200),
                ReadOnly = true,
                AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
            };

            // ===== Wypożyczanie =====
            cbClients = new System.Windows.Forms.ComboBox
            {
                Location = new System.Drawing.Point(12, 400),
                Size = new System.Drawing.Size(180, 25)
            };

            cbVehicles = new System.Windows.Forms.ComboBox
            {
                Location = new System.Drawing.Point(200, 400),
                Size = new System.Drawing.Size(180, 25)
            };

            btnReserve = new System.Windows.Forms.Button
            {
                Text = "Wypożycz",
                Location = new System.Drawing.Point(400, 400),
                Size = new System.Drawing.Size(100, 25)
            };

            // ===== Zwrot pojazdów =====
            cbRentalsToReturn = new System.Windows.Forms.ComboBox
            {
                Location = new System.Drawing.Point(12, 480),
                Size = new System.Drawing.Size(250, 25)
            };

            cbReturnCondition = new System.Windows.Forms.ComboBox
            {
                Location = new System.Drawing.Point(270, 480),
                Size = new System.Drawing.Size(120, 25)
            };

            btnReturn = new System.Windows.Forms.Button
            {
                Text = "Zwróć",
                Location = new System.Drawing.Point(400, 480),
                Size = new System.Drawing.Size(100, 25)
            };

            dgvRentals = new System.Windows.Forms.DataGridView
            {
                Location = new System.Drawing.Point(12, 510),
                Size = new System.Drawing.Size(700, 180),
                ReadOnly = true,
                AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
            };

            // ===== Zmień status samochodu =====
            cbChangeStatusVehicle = new System.Windows.Forms.ComboBox
            {
                Location = new System.Drawing.Point(12, 730),
                Size = new System.Drawing.Size(300, 25),
                DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            };

            btnChangeStatus = new System.Windows.Forms.Button
            {
                Text = "Zmień stan",
                Location = new System.Drawing.Point(320, 730),
                Size = new System.Drawing.Size(100, 25)
            };

            btnExportCSV = new System.Windows.Forms.Button
            {
                Text = "Eksport CSV",
                Location = new System.Drawing.Point(440, 730),
                Size = new System.Drawing.Size(120, 25)
            };
            btnExportCSV.Click += new System.EventHandler(this.ExportCSV_Click);

            btnClearReturned = new System.Windows.Forms.Button
            {
                Text = "Usuń zakończone",
                Location = new System.Drawing.Point(570, 730),
                Size = new System.Drawing.Size(120, 25)
            };

            // ===== Dodawanie kontrolek do formularza =====
            this.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                lblAddClient, lblClientName, lblVehicleHeader, lblRentHeader, lblReturnHeader, lblChangeStatusHeader,
                txtClientName, txtClientPhone, btnAddClient, btnDeleteClients, btnProgramInfo,
                txtVehicleModel, cbVehicleType, txtVehiclePrice, btnAddVehicle, btnDeleteSelectedVehicles, dgvVehicles,
                cbClients, cbVehicles, btnReserve,
                cbRentalsToReturn, cbReturnCondition, btnReturn, btnClearReturned, dgvRentals,
                cbChangeStatusVehicle, btnChangeStatus, btnExportCSV
            });

            this.ClientSize = new System.Drawing.Size(750, 800);
            this.Text = "Wypożyczalnia samochodów";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        }
    }
}
