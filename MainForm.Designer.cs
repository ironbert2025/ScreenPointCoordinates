namespace ScreenPointCoordinates;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;

    private DataGridView dgvCoordinates = null!;
    private Panel pnlBottom = null!;
    private Button btnToggleCapture = null!;
    private Button btnClear = null!;
    private Label lblStatus = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        dgvCoordinates = new DataGridView();
        pnlBottom = new Panel();
        btnToggleCapture = new Button();
        btnClear = new Button();
        lblStatus = new Label();

        // --- dgvCoordinates ---
        var colIndex = new DataGridViewTextBoxColumn { Name = "colIndex", HeaderText = "Index", Width = 80, ReadOnly = true };
        var colX     = new DataGridViewTextBoxColumn { Name = "colX",     HeaderText = "X",     Width = 100, ReadOnly = true };
        var colY     = new DataGridViewTextBoxColumn { Name = "colY",     HeaderText = "Y",     Width = 100, ReadOnly = true };

        dgvCoordinates.Columns.AddRange(colIndex, colX, colY);
        dgvCoordinates.AllowUserToAddRows = false;
        dgvCoordinates.AllowUserToDeleteRows = false;
        dgvCoordinates.ReadOnly = true;
        dgvCoordinates.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCoordinates.MultiSelect = false;
        dgvCoordinates.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCoordinates.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvCoordinates.Dock = DockStyle.Fill;

        // --- btnToggleCapture ---
        btnToggleCapture.Text = "Start Capturing";
        btnToggleCapture.Width = 130;
        btnToggleCapture.Height = 30;
        btnToggleCapture.Location = new Point(8, 10);
        btnToggleCapture.Click += OnToggleCaptureClicked;

        // --- btnClear ---
        btnClear.Text = "Clear";
        btnClear.Width = 80;
        btnClear.Height = 30;
        btnClear.Location = new Point(146, 10);
        btnClear.Click += OnClearClicked;

        // --- lblStatus ---
        lblStatus.Text = "Status: Idle";
        lblStatus.AutoSize = true;
        lblStatus.Location = new Point(238, 15);

        // --- pnlBottom ---
        pnlBottom.Height = 50;
        pnlBottom.Dock = DockStyle.Bottom;
        pnlBottom.Controls.AddRange(new Control[] { btnToggleCapture, btnClear, lblStatus });

        // --- MainForm ---
        Text = "Screen Point Coordinates";
        ClientSize = new Size(480, 380);
        MinimumSize = new Size(360, 280);
        StartPosition = FormStartPosition.CenterScreen;
        Controls.AddRange(new Control[] { dgvCoordinates, pnlBottom });

        components = new System.ComponentModel.Container();
    }
}
