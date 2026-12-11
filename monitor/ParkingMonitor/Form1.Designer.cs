namespace ParkingMonitor
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblPort = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnConnect = new System.Windows.Forms.Button();
            this.lblConnection = new System.Windows.Forms.Label();
            this.lblVehicles = new System.Windows.Forms.Label();
            this.txtVehicles = new System.Windows.Forms.TextBox();
            this.lblLight = new System.Windows.Forms.Label();
            this.txtLight = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.listLog = new System.Windows.Forms.ListBox();
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 9);
            this.lblTitle.Size = new System.Drawing.Size(400, 45);
            this.lblTitle.Text = "Parking Monitor\r\nATmega8535 over UART, 9600 8N1";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblPort
            //
            this.lblPort.Location = new System.Drawing.Point(12, 68);
            this.lblPort.Size = new System.Drawing.Size(60, 20);
            this.lblPort.Text = "COM Port";
            //
            // comboBox1
            //
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.Location = new System.Drawing.Point(78, 65);
            this.comboBox1.Size = new System.Drawing.Size(110, 23);
            //
            // btnRefresh
            //
            this.btnRefresh.Location = new System.Drawing.Point(194, 64);
            this.btnRefresh.Size = new System.Drawing.Size(80, 25);
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // btnConnect
            //
            this.btnConnect.Location = new System.Drawing.Point(280, 64);
            this.btnConnect.Size = new System.Drawing.Size(132, 25);
            this.btnConnect.Text = "Connect";
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            //
            // lblConnection
            //
            this.lblConnection.ForeColor = System.Drawing.Color.Red;
            this.lblConnection.Location = new System.Drawing.Point(12, 95);
            this.lblConnection.Size = new System.Drawing.Size(400, 20);
            this.lblConnection.Text = "Not connected";
            //
            // lblVehicles
            //
            this.lblVehicles.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblVehicles.Location = new System.Drawing.Point(12, 130);
            this.lblVehicles.Size = new System.Drawing.Size(130, 25);
            this.lblVehicles.Text = "Vehicles";
            //
            // txtVehicles
            //
            this.txtVehicles.Font = new System.Drawing.Font("Consolas", 16F, System.Drawing.FontStyle.Bold);
            this.txtVehicles.Location = new System.Drawing.Point(150, 122);
            this.txtVehicles.ReadOnly = true;
            this.txtVehicles.Size = new System.Drawing.Size(262, 33);
            this.txtVehicles.Text = "-";
            this.txtVehicles.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            //
            // lblLight
            //
            this.lblLight.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLight.Location = new System.Drawing.Point(12, 172);
            this.lblLight.Size = new System.Drawing.Size(130, 25);
            this.lblLight.Text = "Light (LDR)";
            //
            // txtLight
            //
            this.txtLight.Font = new System.Drawing.Font("Consolas", 16F, System.Drawing.FontStyle.Bold);
            this.txtLight.Location = new System.Drawing.Point(150, 164);
            this.txtLight.ReadOnly = true;
            this.txtLight.Size = new System.Drawing.Size(262, 33);
            this.txtLight.Text = "-";
            this.txtLight.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            //
            // lblStatus
            //
            this.lblStatus.BackColor = System.Drawing.Color.LightGray;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblStatus.Location = new System.Drawing.Point(12, 210);
            this.lblStatus.Size = new System.Drawing.Size(400, 35);
            this.lblStatus.Text = "-";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // listLog
            //
            this.listLog.Font = new System.Drawing.Font("Consolas", 9F);
            this.listLog.ItemHeight = 14;
            this.listLog.Location = new System.Drawing.Point(12, 255);
            this.listLog.Size = new System.Drawing.Size(400, 130);
            //
            // serialPort1
            //
            this.serialPort1.BaudRate = 9600;
            this.serialPort1.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.serialPort1_DataReceived);
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(424, 397);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblPort);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnConnect);
            this.Controls.Add(this.lblConnection);
            this.Controls.Add(this.lblVehicles);
            this.Controls.Add(this.txtVehicles);
            this.Controls.Add(this.lblLight);
            this.Controls.Add(this.txtLight);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.listLog);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Text = "Parking Monitor";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Label lblConnection;
        private System.Windows.Forms.Label lblVehicles;
        private System.Windows.Forms.TextBox txtVehicles;
        private System.Windows.Forms.Label lblLight;
        private System.Windows.Forms.TextBox txtLight;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ListBox listLog;
        private System.IO.Ports.SerialPort serialPort1;
    }
}
