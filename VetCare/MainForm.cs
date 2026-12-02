using System.Drawing;
using System.Windows.Forms;

namespace VetCare;

public class MainForm : Form
{
    private readonly TextBox txtMascota = new();
    private readonly TextBox txtPropietario = new();
    private readonly TextBox txtTelefono = new();
    private readonly TextBox txtVeterinario = new();
    private readonly TextBox txtMotivo = new();
    private readonly ComboBox cmbAnimal = new();
    private readonly DateTimePicker dtpFecha = new();
    private readonly DateTimePicker dtpHora = new();
    private readonly DataGridView grid = new();

    public MainForm()
    {
        Text = "VetCare | Gestión de citas veterinarias";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1000, 680);
        Size = new Size(1180, 760);
        BackColor = Color.FromArgb(245, 248, 250);
        Font = new Font("Segoe UI", 9.5F);

        BuildInterface();
    }

    private void BuildInterface()
    {
        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 92,
            BackColor = Color.FromArgb(25, 111, 105)
        };
        var title = new Label
        {
            Text = "🐾  VetCare",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 23, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(26, 13)
        };
        var subtitle = new Label
        {
            Text = "Sistema de gestión de citas veterinarias",
            ForeColor = Color.FromArgb(220, 245, 241),
            Font = new Font("Segoe UI", 10),
            AutoSize = true,
            Location = new Point(31, 57)
        };
        header.Controls.Add(title);
        header.Controls.Add(subtitle);
        Controls.Add(header);

        var content = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(22),
            ColumnCount = 1,
            RowCount = 2,
            BackColor = BackColor
        };
        content.RowStyles.Add(new RowStyle(SizeType.Absolute, 270));
        content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(content);
        content.BringToFront();
        header.BringToFront();

        var formCard = new GroupBox
        {
            Text = "  Registrar nueva cita  ",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            ForeColor = Color.FromArgb(40, 65, 70),
            Padding = new Padding(16)
        };
        content.Controls.Add(formCard, 0, 0);

        var fields = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 4,
            Padding = new Padding(8, 12, 8, 4)
        };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
        for (int i = 0; i < 4; i++) fields.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
        formCard.Controls.Add(fields);

        ConfigureText(txtMascota);
        ConfigureText(txtPropietario);
        ConfigureText(txtTelefono);
        ConfigureText(txtVeterinario);
        ConfigureText(txtMotivo);

        cmbAnimal.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbAnimal.Items.AddRange(new object[] { "Perro", "Gato", "Ave", "Conejo", "Otro" });
        cmbAnimal.SelectedIndex = 0;
        StyleInput(cmbAnimal);

        dtpFecha.Format = DateTimePickerFormat.Short;
        dtpFecha.MinDate = DateTime.Today;
        StyleInput(dtpFecha);

        dtpHora.Format = DateTimePickerFormat.Time;
        dtpHora.ShowUpDown = true;
        dtpHora.Value = DateTime.Today.AddHours(9);
        StyleInput(dtpHora);

        AddField(fields, "Mascota", txtMascota, 0, 0);
        AddField(fields, "Propietario", txtPropietario, 1, 0);
        AddField(fields, "Teléfono", txtTelefono, 2, 0);
        AddField(fields, "Tipo de animal", cmbAnimal, 3, 0);
        AddField(fields, "Veterinario", txtVeterinario, 0, 1);
        AddField(fields, "Fecha", dtpFecha, 1, 1);
        AddField(fields, "Hora", dtpHora, 2, 1);
        AddField(fields, "Motivo", txtMotivo, 3, 1);

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 48,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(0, 4, 4, 0)
        };
        var btnAdd = MakeButton("＋  Registrar cita", Color.FromArgb(25, 111, 105));
        btnAdd.Click += (_, _) => AddAppointment();
        var btnDelete = MakeButton("Eliminar seleccionada", Color.FromArgb(180, 65, 65));
        btnDelete.Click += (_, _) => DeleteAppointment();
        var btnClear = MakeButton("Limpiar", Color.FromArgb(100, 116, 125));
        btnClear.Click += (_, _) => ClearFields();
        actions.Controls.Add(btnAdd);
        actions.Controls.Add(btnDelete);
        actions.Controls.Add(btnClear);
        formCard.Controls.Add(actions);

        var listCard = new GroupBox
        {
            Text = "  Agenda de citas  ",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            ForeColor = Color.FromArgb(40, 65, 70),
            Padding = new Padding(12)
        };
        content.Controls.Add(listCard, 0, 1);

        grid.Dock = DockStyle.Fill;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.ReadOnly = true;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.RowHeadersVisible = false;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 241, 239);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(35, 70, 68);
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(203, 231, 225);
        grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 50, 50);
        grid.RowTemplate.Height = 30;
        grid.Columns.Add("Mascota", "Mascota");
        grid.Columns.Add("Propietario", "Propietario");
        grid.Columns.Add("Telefono", "Teléfono");
        grid.Columns.Add("Animal", "Animal");
        grid.Columns.Add("Veterinario", "Veterinario");
        grid.Columns.Add("Fecha", "Fecha");
        grid.Columns.Add("Hora", "Hora");
        grid.Columns.Add("Motivo", "Motivo");
        listCard.Controls.Add(grid);

        var footer = new Label
        {
            Text = "VetCare  •  Proyecto académico de ejemplo  •  Los datos se mantienen mientras la aplicación está abierta",
            Dock = DockStyle.Bottom,
            Height = 25,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.Gray,
            Font = new Font("Segoe UI", 8)
        };
        Controls.Add(footer);
        footer.BringToFront();
    }

    private static void ConfigureText(TextBox box)
    {
        box.Dock = DockStyle.Fill;
        box.BorderStyle = BorderStyle.FixedSingle;
        box.Margin = new Padding(4, 5, 12, 5);
    }

    private static void StyleInput(Control control)
    {
        control.Dock = DockStyle.Fill;
        control.Margin = new Padding(4, 5, 12, 5);
        control.Font = new Font("Segoe UI", 9.5F);
    }

    private static void AddField(TableLayoutPanel panel, string caption, Control input, int row, int pair)
    {
        int labelColumn = pair * 2;
        int inputColumn = labelColumn + 1;
        var label = new Label
        {
            Text = caption,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.FromArgb(55, 75, 78),
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            Margin = new Padding(3, 4, 3, 4)
        };
        panel.Controls.Add(label, labelColumn, row);
        panel.Controls.Add(input, inputColumn, row);
    }

    private static Button MakeButton(string text, Color color)
    {
        return new Button
        {
            Text = text,
            AutoSize = true,
            Height = 34,
            FlatStyle = FlatStyle.Flat,
            BackColor = color,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            Padding = new Padding(10, 2, 10, 2),
            Margin = new Padding(5, 2, 5, 2),
            Cursor = Cursors.Hand
        };
    }

    private void AddAppointment()
    {
        if (string.IsNullOrWhiteSpace(txtMascota.Text) ||
            string.IsNullOrWhiteSpace(txtPropietario.Text) ||
            string.IsNullOrWhiteSpace(txtTelefono.Text) ||
            string.IsNullOrWhiteSpace(txtVeterinario.Text) ||
            string.IsNullOrWhiteSpace(txtMotivo.Text))
        {
            MessageBox.Show("Completa todos los campos antes de registrar la cita.",
                "Datos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        grid.Rows.Add(
            txtMascota.Text.Trim(),
            txtPropietario.Text.Trim(),
            txtTelefono.Text.Trim(),
            cmbAnimal.Text,
            txtVeterinario.Text.Trim(),
            dtpFecha.Value.ToString("dd/MM/yyyy"),
            dtpHora.Value.ToString("HH:mm"),
            txtMotivo.Text.Trim()
        );

        MessageBox.Show("La cita se registró correctamente.",
            "VetCare", MessageBoxButtons.OK, MessageBoxIcon.Information);
        ClearFields();
    }

    private void DeleteAppointment()
    {
        if (grid.SelectedRows.Count == 0)
        {
            MessageBox.Show("Selecciona una cita de la agenda.",
                "Sin selección", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var answer = MessageBox.Show("¿Deseas eliminar la cita seleccionada?",
            "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (answer == DialogResult.Yes)
            grid.Rows.RemoveAt(grid.SelectedRows[0].Index);
    }

    private void ClearFields()
    {
        txtMascota.Clear();
        txtPropietario.Clear();
        txtTelefono.Clear();
        txtVeterinario.Clear();
        txtMotivo.Clear();
        cmbAnimal.SelectedIndex = 0;
        dtpFecha.Value = DateTime.Today;
        dtpHora.Value = DateTime.Today.AddHours(9);
        txtMascota.Focus();
    }
}
