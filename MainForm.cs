namespace ScreenPointCoordinates;

public partial class MainForm : Form
{
    private readonly MouseHook _mouseHook = new();
    private int _nextIndex = 1;

    public MainForm()
    {
        InitializeComponent();
        _mouseHook.LeftButtonDown += OnMouseLeftButtonDown;
    }

    private void OnToggleCaptureClicked(object sender, EventArgs e)
    {
        if (_mouseHook.IsInstalled)
        {
            _mouseHook.Uninstall();
            btnToggleCapture.Text = "Start Capturing";
            lblStatus.Text = "Status: Idle";
        }
        else
        {
            _mouseHook.Install();
            btnToggleCapture.Text = "Stop Capturing";
            lblStatus.Text = "Status: Capturing...";
        }
    }

    private void OnClearClicked(object sender, EventArgs e)
    {
        dgvCoordinates.Rows.Clear();
        _nextIndex = 1;
    }

    private void OnMouseLeftButtonDown(object? sender, Point screenPoint)
    {
        dgvCoordinates.Rows.Add(_nextIndex++, screenPoint.X, screenPoint.Y);

        // Scroll to the newest row.
        if (dgvCoordinates.Rows.Count > 0)
            dgvCoordinates.FirstDisplayedScrollingRowIndex = dgvCoordinates.Rows.Count - 1;
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _mouseHook.Dispose();
        base.OnFormClosing(e);
    }
}
