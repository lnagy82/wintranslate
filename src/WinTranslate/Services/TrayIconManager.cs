using WinTranslate.Localization;

namespace WinTranslate.Services;

public sealed class TrayIconManager : IDisposable
{
    private readonly System.Windows.Forms.NotifyIcon _notifyIcon;
    private readonly System.Windows.Forms.ToolStripMenuItem _settingsItem;
    private readonly System.Windows.Forms.ToolStripMenuItem _exitItem;

    public event Action? SettingsRequested;
    public event Action? ExitRequested;

    public TrayIconManager()
    {
        _settingsItem = new System.Windows.Forms.ToolStripMenuItem(Strings.Get("Tray.Settings"));
        _settingsItem.Click += (_, _) => SettingsRequested?.Invoke();

        _exitItem = new System.Windows.Forms.ToolStripMenuItem(Strings.Get("Tray.Exit"));
        _exitItem.Click += (_, _) => ExitRequested?.Invoke();

        var menu = new System.Windows.Forms.ContextMenuStrip();
        menu.Items.Add(_settingsItem);
        menu.Items.Add(new System.Windows.Forms.ToolStripSeparator());
        menu.Items.Add(_exitItem);

        _notifyIcon = new System.Windows.Forms.NotifyIcon
        {
            Icon = System.Drawing.SystemIcons.Application,
            Visible = true,
            Text = Strings.Get("Tray.Tooltip"),
            ContextMenuStrip = menu,
        };

        _notifyIcon.DoubleClick += (_, _) => SettingsRequested?.Invoke();
    }

    public void RefreshLabels()
    {
        _settingsItem.Text = Strings.Get("Tray.Settings");
        _exitItem.Text = Strings.Get("Tray.Exit");
        _notifyIcon.Text = Strings.Get("Tray.Tooltip");
    }

    public void Dispose()
    {
        _notifyIcon.Visible = false;
        _notifyIcon.Dispose();
    }
}
