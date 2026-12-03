using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ZapretControl.Extensions;
using ZapretControl.Locales;
using ZapretControl.Model;

namespace ZapretControl.Forms
{
    public partial class FormSettings : Form
    {
        private readonly ControlSettings Settings = Config.Current;

        public FormSettings()
        {
            InitializeComponent();
            this.BindSettings();
            CB_Minimized.Checked = Settings.LaunchMinimized;
            CB_Autostart.Checked = Settings.AutostartControl;
            CB_StopDriver.Checked = Settings.StopDriver;
            //
            var mode = Settings.GameFilterMode;
            CB_TCP.Checked = mode.TCP;
            TB_TCP.Text = mode.TCPRange;
            CB_UDP.Checked = mode.UDP;
            TB_UDP.Text = mode.UDPRange;
            //
            CB_YoutubeWS.Items.AddRange(YoutubeWS.Keys);
            CB_YoutubeWS.SelectedItem = Settings.YoutubeWSMode;
            //
            Text = Strings.Settings;
            CB_Minimized.Text = Strings.SettingsMinimized;
            CB_Autostart.Text = Strings.SettingsAutostart;
            CB_StopDriver.Text = Strings.SettingsStop;
            GB_GameFilter.Text = Strings.SettingsGameFilter;
            L_Note.Text = Strings.SettingsGameFilterNote;
            L_Mode.Text = Strings.YoutubeWSMode;
            //
            B_OK.Text = Strings.OK;
            B_Cancel.Text = Strings.Cancel;

            AlignColumns(new[] { TLP_GameFilter, TLP_YoutubeWS }, 0);
        }

        private static void AlignColumns(IEnumerable<TableLayoutPanel> tables, int column)
        {
            var width = tables.Max(T => T.GetColumnWidths()[column]);
            foreach (var table in tables)
            {
                var style = table.ColumnStyles[column];
                style.Width = width;
                style.SizeType = SizeType.Absolute;
            }
        }

        private void B_Cancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void B_OK_Click(object sender, EventArgs e)
        {
            Settings.LaunchMinimized = CB_Minimized.Checked;
            Settings.AutostartControl = CB_Autostart.Checked;
            Settings.StopDriver = CB_StopDriver.Checked;
            // GameFilter
            var mode = new GameFilterMode();
            // TODO Add regex check
            // https://regex101.com/r/IGp7iB/1
            // private readonly Regex R = new("^(\\d+(?:-\\d+)?(?:,\\d+(?:-\\d+)?)*)$", RegexOptions.Compiled);
            if (!string.IsNullOrWhiteSpace(TB_TCP.Text)) { mode.TCPRange = TB_TCP.Text; }
            mode.TCP = CB_TCP.Checked;
            if (!string.IsNullOrWhiteSpace(CB_UDP.Text)) { mode.UDPRange = TB_UDP.Text; }
            mode.UDP = CB_UDP.Checked;
            Settings.GameFilterMode = mode;
            // YoutubeWS
            var YTmode = (string)CB_YoutubeWS.SelectedItem;
            Settings.YoutubeWSMode = YTmode;

            Close();
        }
    }
}