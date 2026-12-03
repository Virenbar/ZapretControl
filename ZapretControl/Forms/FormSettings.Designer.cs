namespace ZapretControl.Forms
{
    partial class FormSettings
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            CB_Minimized = new System.Windows.Forms.CheckBox();
            flowLayoutPanel3 = new System.Windows.Forms.FlowLayoutPanel();
            CB_AutostartControl = new System.Windows.Forms.CheckBox();
            CB_Autostart = new System.Windows.Forms.CheckBox();
            CB_StopDriver = new System.Windows.Forms.CheckBox();
            tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            B_OK = new System.Windows.Forms.Button();
            B_Cancel = new System.Windows.Forms.Button();
            CB_UDP = new System.Windows.Forms.CheckBox();
            CB_TCP = new System.Windows.Forms.CheckBox();
            GB_GameFilter = new System.Windows.Forms.GroupBox();
            TLP_GameFilter = new System.Windows.Forms.TableLayoutPanel();
            TB_UDP = new System.Windows.Forms.TextBox();
            TB_TCP = new System.Windows.Forms.TextBox();
            L_Note = new System.Windows.Forms.Label();
            CB_YoutubeWS = new System.Windows.Forms.ComboBox();
            GP_YoutubeWS = new System.Windows.Forms.GroupBox();
            TLP_YoutubeWS = new System.Windows.Forms.TableLayoutPanel();
            L_Mode = new System.Windows.Forms.Label();
            flowLayoutPanel3.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            GB_GameFilter.SuspendLayout();
            TLP_GameFilter.SuspendLayout();
            GP_YoutubeWS.SuspendLayout();
            TLP_YoutubeWS.SuspendLayout();
            SuspendLayout();
            // 
            // CB_Minimized
            // 
            CB_Minimized.AutoSize = true;
            CB_Minimized.Location = new System.Drawing.Point(3, 28);
            CB_Minimized.Name = "CB_Minimized";
            CB_Minimized.Size = new System.Drawing.Size(117, 19);
            CB_Minimized.TabIndex = 7;
            CB_Minimized.Text = "SettingsAutostart";
            // 
            // flowLayoutPanel3
            // 
            flowLayoutPanel3.AutoSize = true;
            flowLayoutPanel3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            flowLayoutPanel3.Controls.Add(CB_AutostartControl);
            flowLayoutPanel3.Controls.Add(CB_Minimized);
            flowLayoutPanel3.Controls.Add(CB_Autostart);
            flowLayoutPanel3.Controls.Add(CB_StopDriver);
            flowLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Top;
            flowLayoutPanel3.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            flowLayoutPanel3.Location = new System.Drawing.Point(3, 3);
            flowLayoutPanel3.Name = "flowLayoutPanel3";
            flowLayoutPanel3.Size = new System.Drawing.Size(278, 100);
            flowLayoutPanel3.TabIndex = 8;
            flowLayoutPanel3.WrapContents = false;
            // 
            // CB_AutostartControl
            // 
            CB_AutostartControl.AutoSize = true;
            CB_AutostartControl.Enabled = false;
            CB_AutostartControl.Location = new System.Drawing.Point(3, 3);
            CB_AutostartControl.Name = "CB_AutostartControl";
            CB_AutostartControl.Size = new System.Drawing.Size(118, 19);
            CB_AutostartControl.TabIndex = 7;
            CB_AutostartControl.Text = "Autostart Control";
            CB_AutostartControl.Visible = false;
            // 
            // CB_Autostart
            // 
            CB_Autostart.AutoSize = true;
            CB_Autostart.Location = new System.Drawing.Point(3, 53);
            CB_Autostart.Name = "CB_Autostart";
            CB_Autostart.Size = new System.Drawing.Size(124, 19);
            CB_Autostart.TabIndex = 7;
            CB_Autostart.Text = "SettingsMinimized";
            // 
            // CB_StopDriver
            // 
            CB_StopDriver.AutoSize = true;
            CB_StopDriver.Location = new System.Drawing.Point(3, 78);
            CB_StopDriver.Name = "CB_StopDriver";
            CB_StopDriver.Size = new System.Drawing.Size(92, 19);
            CB_StopDriver.TabIndex = 7;
            CB_StopDriver.Text = "SettingsStop";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.AutoSize = true;
            tableLayoutPanel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            tableLayoutPanel1.Controls.Add(flowLayoutPanel1, 1, 0);
            tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            tableLayoutPanel1.Location = new System.Drawing.Point(3, 275);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new System.Drawing.Size(278, 33);
            tableLayoutPanel1.TabIndex = 9;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Anchor = System.Windows.Forms.AnchorStyles.Right;
            flowLayoutPanel1.AutoSize = true;
            flowLayoutPanel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            flowLayoutPanel1.Controls.Add(B_OK);
            flowLayoutPanel1.Controls.Add(B_Cancel);
            flowLayoutPanel1.Location = new System.Drawing.Point(144, 0);
            flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new System.Drawing.Size(134, 33);
            flowLayoutPanel1.TabIndex = 9;
            flowLayoutPanel1.WrapContents = false;
            // 
            // B_OK
            // 
            B_OK.Anchor = System.Windows.Forms.AnchorStyles.None;
            B_OK.AutoSize = true;
            B_OK.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            B_OK.Image = icons8.Ok16;
            B_OK.Location = new System.Drawing.Point(3, 3);
            B_OK.Name = "B_OK";
            B_OK.Padding = new System.Windows.Forms.Padding(1);
            B_OK.Size = new System.Drawing.Size(51, 27);
            B_OK.TabIndex = 1;
            B_OK.Text = "OK";
            B_OK.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            B_OK.UseVisualStyleBackColor = true;
            B_OK.Click += B_OK_Click;
            // 
            // B_Cancel
            // 
            B_Cancel.AutoSize = true;
            B_Cancel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            B_Cancel.Image = icons8.Cancel16;
            B_Cancel.Location = new System.Drawing.Point(60, 3);
            B_Cancel.Name = "B_Cancel";
            B_Cancel.Padding = new System.Windows.Forms.Padding(1);
            B_Cancel.Size = new System.Drawing.Size(71, 27);
            B_Cancel.TabIndex = 5;
            B_Cancel.Text = "Cancel";
            B_Cancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            B_Cancel.UseVisualStyleBackColor = true;
            B_Cancel.Click += B_Cancel_Click;
            // 
            // CB_UDP
            // 
            CB_UDP.Anchor = System.Windows.Forms.AnchorStyles.Left;
            CB_UDP.AutoSize = true;
            CB_UDP.Location = new System.Drawing.Point(3, 34);
            CB_UDP.Name = "CB_UDP";
            CB_UDP.Size = new System.Drawing.Size(49, 19);
            CB_UDP.TabIndex = 10;
            CB_UDP.Text = "UDP";
            // 
            // CB_TCP
            // 
            CB_TCP.Anchor = System.Windows.Forms.AnchorStyles.Left;
            CB_TCP.AutoSize = true;
            CB_TCP.Location = new System.Drawing.Point(3, 5);
            CB_TCP.Name = "CB_TCP";
            CB_TCP.Size = new System.Drawing.Size(47, 19);
            CB_TCP.TabIndex = 11;
            CB_TCP.Text = "TCP";
            // 
            // GB_GameFilter
            // 
            GB_GameFilter.AutoSize = true;
            GB_GameFilter.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            GB_GameFilter.Controls.Add(TLP_GameFilter);
            GB_GameFilter.Dock = System.Windows.Forms.DockStyle.Top;
            GB_GameFilter.Location = new System.Drawing.Point(3, 103);
            GB_GameFilter.Name = "GB_GameFilter";
            GB_GameFilter.Size = new System.Drawing.Size(278, 95);
            GB_GameFilter.TabIndex = 12;
            GB_GameFilter.TabStop = false;
            GB_GameFilter.Text = "GameFilter";
            // 
            // TLP_GameFilter
            // 
            TLP_GameFilter.AutoSize = true;
            TLP_GameFilter.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            TLP_GameFilter.ColumnCount = 2;
            TLP_GameFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            TLP_GameFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            TLP_GameFilter.Controls.Add(TB_UDP, 1, 1);
            TLP_GameFilter.Controls.Add(TB_TCP, 1, 0);
            TLP_GameFilter.Controls.Add(CB_TCP, 0, 0);
            TLP_GameFilter.Controls.Add(CB_UDP, 0, 1);
            TLP_GameFilter.Controls.Add(L_Note, 0, 2);
            TLP_GameFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            TLP_GameFilter.Location = new System.Drawing.Point(3, 19);
            TLP_GameFilter.Name = "TLP_GameFilter";
            TLP_GameFilter.RowCount = 3;
            TLP_GameFilter.RowStyles.Add(new System.Windows.Forms.RowStyle());
            TLP_GameFilter.RowStyles.Add(new System.Windows.Forms.RowStyle());
            TLP_GameFilter.RowStyles.Add(new System.Windows.Forms.RowStyle());
            TLP_GameFilter.Size = new System.Drawing.Size(272, 73);
            TLP_GameFilter.TabIndex = 0;
            // 
            // TB_UDP
            // 
            TB_UDP.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            TB_UDP.Location = new System.Drawing.Point(58, 32);
            TB_UDP.Name = "TB_UDP";
            TB_UDP.Size = new System.Drawing.Size(211, 23);
            TB_UDP.TabIndex = 13;
            // 
            // TB_TCP
            // 
            TB_TCP.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            TB_TCP.Location = new System.Drawing.Point(58, 3);
            TB_TCP.Name = "TB_TCP";
            TB_TCP.Size = new System.Drawing.Size(211, 23);
            TB_TCP.TabIndex = 14;
            // 
            // L_Note
            // 
            L_Note.AutoSize = true;
            TLP_GameFilter.SetColumnSpan(L_Note, 2);
            L_Note.Location = new System.Drawing.Point(3, 58);
            L_Note.Name = "L_Note";
            L_Note.Size = new System.Drawing.Size(132, 15);
            L_Note.TabIndex = 15;
            L_Note.Text = "SettingsGameFilterNote";
            // 
            // CB_YoutubeWS
            // 
            CB_YoutubeWS.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            CB_YoutubeWS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            CB_YoutubeWS.FormattingEnabled = true;
            CB_YoutubeWS.Location = new System.Drawing.Point(47, 3);
            CB_YoutubeWS.Name = "CB_YoutubeWS";
            CB_YoutubeWS.Size = new System.Drawing.Size(108, 23);
            CB_YoutubeWS.TabIndex = 13;
            // 
            // GP_YoutubeWS
            // 
            GP_YoutubeWS.AutoSize = true;
            GP_YoutubeWS.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            GP_YoutubeWS.Controls.Add(TLP_YoutubeWS);
            GP_YoutubeWS.Dock = System.Windows.Forms.DockStyle.Top;
            GP_YoutubeWS.Location = new System.Drawing.Point(3, 198);
            GP_YoutubeWS.Name = "GP_YoutubeWS";
            GP_YoutubeWS.Size = new System.Drawing.Size(278, 51);
            GP_YoutubeWS.TabIndex = 14;
            GP_YoutubeWS.TabStop = false;
            GP_YoutubeWS.Text = "Youtube WS";
            // 
            // TLP_YoutubeWS
            // 
            TLP_YoutubeWS.AutoSize = true;
            TLP_YoutubeWS.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            TLP_YoutubeWS.ColumnCount = 3;
            TLP_YoutubeWS.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            TLP_YoutubeWS.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            TLP_YoutubeWS.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            TLP_YoutubeWS.Controls.Add(L_Mode, 0, 0);
            TLP_YoutubeWS.Controls.Add(CB_YoutubeWS, 1, 0);
            TLP_YoutubeWS.Dock = System.Windows.Forms.DockStyle.Top;
            TLP_YoutubeWS.Location = new System.Drawing.Point(3, 19);
            TLP_YoutubeWS.Name = "TLP_YoutubeWS";
            TLP_YoutubeWS.RowCount = 1;
            TLP_YoutubeWS.RowStyles.Add(new System.Windows.Forms.RowStyle());
            TLP_YoutubeWS.Size = new System.Drawing.Size(272, 29);
            TLP_YoutubeWS.TabIndex = 16;
            // 
            // L_Mode
            // 
            L_Mode.Anchor = System.Windows.Forms.AnchorStyles.Right;
            L_Mode.AutoSize = true;
            L_Mode.Location = new System.Drawing.Point(3, 7);
            L_Mode.Name = "L_Mode";
            L_Mode.Size = new System.Drawing.Size(38, 15);
            L_Mode.TabIndex = 15;
            L_Mode.Text = "Mode";
            // 
            // FormSettings
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
            ClientSize = new System.Drawing.Size(284, 311);
            ControlBox = false;
            Controls.Add(GP_YoutubeWS);
            Controls.Add(GB_GameFilter);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(flowLayoutPanel3);
            MaximumSize = new System.Drawing.Size(400, 350);
            MinimumSize = new System.Drawing.Size(300, 350);
            Name = "FormSettings";
            Padding = new System.Windows.Forms.Padding(3);
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Settings";
            flowLayoutPanel3.ResumeLayout(false);
            flowLayoutPanel3.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            GB_GameFilter.ResumeLayout(false);
            GB_GameFilter.PerformLayout();
            TLP_GameFilter.ResumeLayout(false);
            TLP_GameFilter.PerformLayout();
            GP_YoutubeWS.ResumeLayout(false);
            GP_YoutubeWS.PerformLayout();
            TLP_YoutubeWS.ResumeLayout(false);
            TLP_YoutubeWS.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.CheckBox CB_Minimized;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel3;
        private System.Windows.Forms.CheckBox CB_AutostartControl;
        private System.Windows.Forms.CheckBox CB_Autostart;
        private System.Windows.Forms.CheckBox CB_StopDriver;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button B_OK;
        private System.Windows.Forms.Button B_Cancel;
        private System.Windows.Forms.CheckBox CB_UDP;
        private System.Windows.Forms.CheckBox CB_TCP;
        private System.Windows.Forms.GroupBox GB_GameFilter;
        private System.Windows.Forms.TableLayoutPanel TLP_GameFilter;
        private System.Windows.Forms.TextBox TB_UDP;
        private System.Windows.Forms.TextBox TB_TCP;
        private System.Windows.Forms.Label L_Note;
        private System.Windows.Forms.ComboBox CB_YoutubeWS;
        private System.Windows.Forms.GroupBox GP_YoutubeWS;
        private System.Windows.Forms.TableLayoutPanel TLP_YoutubeWS;
        private System.Windows.Forms.Label L_Mode;
    }
}