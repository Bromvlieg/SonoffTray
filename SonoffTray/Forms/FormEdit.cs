using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SonoffTray.Helpers;
using SonoffTray.Interfaces;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SonoffTray.Forms
{
    internal partial class FormEdit : Form
    {
        private Config config;
        private Device? selectedDevice => dataGridViewDevices.CurrentRow?.DataBoundItem as Device;
        private BindingList<Device> boundList;

        public FormEdit(Config config, List<Device> devices)
        {
            InitializeComponent();
            this.config = config;

            boundList = new BindingList<Device>(devices);

            dataGridViewDevices.AutoGenerateColumns = false;
            dataGridViewDevices.Columns.Clear();
            dataGridViewDevices.MultiSelect = false;
            dataGridViewDevices.RowHeadersVisible = false;
            dataGridViewDevices.ColumnHeadersVisible = false;
            dataGridViewDevices.AllowUserToAddRows = false;
            dataGridViewDevices.Font = FontHelper.Find("Consolas", dataGridViewDevices.Font.Size);

            dataGridViewDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colName",
                HeaderText = "Device",
                DataPropertyName = "name",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                ReadOnly = true
            });

            dataGridViewDevices.DataSource = boundList;

            dataGridViewDevices.SelectionChanged += (_, __) => LoadSelectedDeviceIntoEditors();
            dataGridViewDevices.Refresh();

            checkBoxRunOnStartup.Checked = Helpers.Win32.IsRunAtLoginEnabled();
        }

        private void buttonNew_Click(object sender, EventArgs e)
        {
            boundList.Add(new());
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            var d = selectedDevice;
            if (d is null) return;

            d.config.name = textBoxName.Text;
            d.config.ip = textBoxIp.Text;
            config.Save();

            dataGridViewDevices.Refresh();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            var d = selectedDevice;
            if (d is null) return;

            boundList.Remove(d);
        }

        private void LoadSelectedDeviceIntoEditors()
        {
            var d = selectedDevice;
            if (d is null)
            {
                textBoxName.Text = "";
                textBoxIp.Text = "";
                return;
            }

            textBoxName.Text = d.config.name;
            textBoxIp.Text = d.config.ip;
        }

        private void FormEdit_FormClosing(object sender, FormClosingEventArgs e)
        {
            config.StoreDevices(boundList.ToList());
            config.Save();
        }

        private void checkBoxRunOnStartup_CheckedChanged(object? sender, EventArgs e)
        {
            try
            {
                Helpers.Win32.SetRunAtLogin(checkBoxRunOnStartup.Checked);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                checkBoxRunOnStartup.CheckedChanged -= checkBoxRunOnStartup_CheckedChanged;
                checkBoxRunOnStartup.Checked = Helpers.Win32.IsRunAtLoginEnabled();
                checkBoxRunOnStartup.CheckedChanged += checkBoxRunOnStartup_CheckedChanged;
            }
        }
    }
}
