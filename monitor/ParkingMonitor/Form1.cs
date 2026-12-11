using System;
using System.Drawing;
using System.IO.Ports;
using System.Windows.Forms;

namespace ParkingMonitor
{
    // Parking monitor dashboard.
    // Receives "vehicles,light" lines from the ATmega8535 firmware (9600 8N1)
    // and mirrors the LCD and buzzer state on the PC.
    public partial class Form1 : Form
    {
        // Must match CAPACITY and DARK_THRESHOLD in the firmware.
        const int CAPACITY = 20;
        const int DARK_THRESHOLD = 20;

        public Form1()
        {
            InitializeComponent();
            LoadPorts();
        }

        private void LoadPorts()
        {
            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(SerialPort.GetPortNames());
            if (comboBox1.Items.Count > 0) comboBox1.SelectedIndex = 0;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPorts();
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            if (!serialPort1.IsOpen)
            {
                try
                {
                    serialPort1.PortName = comboBox1.Text;
                    serialPort1.BaudRate = 9600;
                    serialPort1.NewLine = "\r\n";
                    serialPort1.Open();
                    btnConnect.Text = "Disconnect";
                    lblConnection.Text = "Connected to " + serialPort1.PortName;
                    lblConnection.ForeColor = Color.Green;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not open port: " + ex.Message);
                }
            }
            else
            {
                try { serialPort1.Close(); } catch { }
                btnConnect.Text = "Connect";
                lblConnection.Text = "Not connected";
                lblConnection.ForeColor = Color.Red;
            }
        }

        private void serialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                string line = serialPort1.ReadLine().Trim();
                string[] d = line.Split(',');
                int vehicles, light;
                if (d.Length != 2 || !int.TryParse(d[0], out vehicles) || !int.TryParse(d[1], out light))
                    return;   // skip the boot banner or a truncated line
                BeginInvoke((Action)(() => UpdateView(vehicles, light)));
            }
            catch { }
        }

        private void UpdateView(int vehicles, int light)
        {
            txtVehicles.Text = vehicles + " / " + CAPACITY;
            txtLight.Text = light + " %";

            bool full = vehicles >= CAPACITY;
            bool dark = light <= DARK_THRESHOLD;
            if (full && dark) lblStatus.Text = "BUZZER: LOT FULL & TOO DARK";
            else if (full) lblStatus.Text = "BUZZER: LOT FULL";
            else if (dark) lblStatus.Text = "BUZZER: TOO DARK";
            else lblStatus.Text = "Normal";
            lblStatus.BackColor = (full || dark) ? Color.Red : Color.LightGreen;

            listLog.Items.Insert(0, DateTime.Now.ToString("HH:mm:ss") +
                "  vehicles=" + vehicles + "  light=" + light + " %");
            if (listLog.Items.Count > 100) listLog.Items.RemoveAt(100);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (serialPort1.IsOpen) serialPort1.Close();
        }
    }
}
