namespace SonoffTray.Forms
{
    partial class FormEdit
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
            dataGridViewDevices = new DataGridView();
            buttonNew = new Button();
            groupBoxDeviceInfo = new GroupBox();
            textBoxIp = new TextBox();
            labelIp = new Label();
            textBoxName = new TextBox();
            labelName = new Label();
            buttonDelete = new Button();
            buttonSave = new Button();
            checkBoxRunOnStartup = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDevices).BeginInit();
            groupBoxDeviceInfo.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewDevices
            // 
            dataGridViewDevices.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dataGridViewDevices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewDevices.Location = new Point(12, 12);
            dataGridViewDevices.Name = "dataGridViewDevices";
            dataGridViewDevices.Size = new Size(397, 385);
            dataGridViewDevices.TabIndex = 0;
            // 
            // buttonNew
            // 
            buttonNew.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonNew.Location = new Point(12, 408);
            buttonNew.Name = "buttonNew";
            buttonNew.Size = new Size(397, 23);
            buttonNew.TabIndex = 1;
            buttonNew.Text = "New";
            buttonNew.UseVisualStyleBackColor = true;
            buttonNew.Click += buttonNew_Click;
            // 
            // groupBoxDeviceInfo
            // 
            groupBoxDeviceInfo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxDeviceInfo.Controls.Add(textBoxIp);
            groupBoxDeviceInfo.Controls.Add(labelIp);
            groupBoxDeviceInfo.Controls.Add(textBoxName);
            groupBoxDeviceInfo.Controls.Add(labelName);
            groupBoxDeviceInfo.Controls.Add(buttonDelete);
            groupBoxDeviceInfo.Controls.Add(buttonSave);
            groupBoxDeviceInfo.Location = new Point(415, 3);
            groupBoxDeviceInfo.Name = "groupBoxDeviceInfo";
            groupBoxDeviceInfo.Size = new Size(337, 394);
            groupBoxDeviceInfo.TabIndex = 2;
            groupBoxDeviceInfo.TabStop = false;
            // 
            // textBoxIp
            // 
            textBoxIp.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxIp.Location = new Point(80, 45);
            textBoxIp.Name = "textBoxIp";
            textBoxIp.Size = new Size(252, 23);
            textBoxIp.TabIndex = 8;
            // 
            // labelIp
            // 
            labelIp.AutoSize = true;
            labelIp.Location = new Point(6, 48);
            labelIp.Name = "labelIp";
            labelIp.Size = new Size(17, 15);
            labelIp.TabIndex = 7;
            labelIp.Text = "Ip";
            // 
            // textBoxName
            // 
            textBoxName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxName.Location = new Point(80, 16);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(252, 23);
            textBoxName.TabIndex = 6;
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Location = new Point(6, 19);
            labelName.Name = "labelName";
            labelName.Size = new Size(39, 15);
            labelName.TabIndex = 5;
            labelName.Text = "Name";
            // 
            // buttonDelete
            // 
            buttonDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonDelete.Location = new Point(222, 365);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(108, 23);
            buttonDelete.TabIndex = 4;
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonSave
            // 
            buttonSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonSave.Location = new Point(6, 365);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(108, 23);
            buttonSave.TabIndex = 3;
            buttonSave.Text = "Save";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // checkBoxRunOnStartup
            // 
            checkBoxRunOnStartup.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            checkBoxRunOnStartup.AutoSize = true;
            checkBoxRunOnStartup.Location = new Point(648, 412);
            checkBoxRunOnStartup.Name = "checkBoxRunOnStartup";
            checkBoxRunOnStartup.Size = new Size(104, 19);
            checkBoxRunOnStartup.TabIndex = 3;
            checkBoxRunOnStartup.Text = "Run on startup";
            checkBoxRunOnStartup.UseVisualStyleBackColor = true;
            checkBoxRunOnStartup.CheckedChanged += checkBoxRunOnStartup_CheckedChanged;
            // 
            // FormEdit
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(759, 442);
            Controls.Add(checkBoxRunOnStartup);
            Controls.Add(groupBoxDeviceInfo);
            Controls.Add(buttonNew);
            Controls.Add(dataGridViewDevices);
            FormBorderStyle = FormBorderStyle.SizableToolWindow;
            MinimumSize = new Size(775, 481);
            Name = "FormEdit";
            Text = "Edit devices";
            FormClosing += FormEdit_FormClosing;
            ((System.ComponentModel.ISupportInitialize)dataGridViewDevices).EndInit();
            groupBoxDeviceInfo.ResumeLayout(false);
            groupBoxDeviceInfo.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewDevices;
        private Button buttonNew;
        private GroupBox groupBoxDeviceInfo;
        private Button buttonDelete;
        private Button buttonSave;
        private TextBox textBoxIp;
        private Label labelIp;
        private TextBox textBoxName;
        private Label labelName;
        private CheckBox checkBoxRunOnStartup;
    }
}