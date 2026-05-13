using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO.Ports;
using System.Windows.Forms.DataVisualization.Charting; // ¡Importante para manejar la gráfica!
using System;
using System.Drawing;
using System.IO.Ports;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace proyecto_esp
{
    public partial class Form1 : Form
    {
        private SerialPort puertoSerial;
        private Timer timerAnimacion;

        // Variables para la animación
        private bool[] sensorActivo = new bool[8];
        private int[] alturaBarras = new int[8];

        public Form1()
        {
            InitializeComponent();

            ConfigurarGraficaBase();
            ConfigurarPuertoSerial();
            ConfigurarMotorAnimacion();
        }

        private void ConfigurarGraficaBase()
        {
            chart1.ChartAreas[0].AxisY.Minimum = 0;
            chart1.ChartAreas[0].AxisY.Maximum = 100;

            Color[] paletaColores = new Color[] {
                Color.Red, Color.Orange, Color.Yellow, Color.Lime,
                Color.Cyan, Color.DodgerBlue, Color.BlueViolet, Color.Magenta
            };

            chart1.Series["Nivel"].Points.Clear();

            for (int i = 0; i < 8; i++)
            {
                int indice = chart1.Series["Nivel"].Points.AddXY("T" + i, 0);
                chart1.Series["Nivel"].Points[indice].Color = paletaColores[i];
            }
        }

        private void ConfigurarPuertoSerial()
        {
            puertoSerial = new SerialPort();
            puertoSerial.PortName = "COM3"; // Verifica tu puerto
            puertoSerial.BaudRate = 115200;
            puertoSerial.DataReceived += PuertoSerial_DataReceived;
        }

        private void ConfigurarMotorAnimacion()
        {
            timerAnimacion = new Timer();
            timerAnimacion.Interval = 20;
            timerAnimacion.Tick += TimerAnimacion_Tick;
            timerAnimacion.Start();
        }

        private void TimerAnimacion_Tick(object sender, EventArgs e)
        {
            bool huboCambio = false;

            for (int i = 0; i < 8; i++)
            {
                if (sensorActivo[i])
                {
                    if (alturaBarras[i] < 100) { alturaBarras[i] += 4; huboCambio = true; }
                }
                else
                {
                    if (alturaBarras[i] > 0) { alturaBarras[i] -= 4; huboCambio = true; }
                }

                chart1.Series["Nivel"].Points[i].YValues[0] = alturaBarras[i];
            }

            if (huboCambio) chart1.Invalidate();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (!puertoSerial.IsOpen)
                {
                    puertoSerial.Open();
                    button1.Text = "Desconectar";
                    button1.BackColor = Color.LightGreen;
                }
                else
                {
                    puertoSerial.Close();
                    button1.Text = "Conectar ESP32";
                    button1.BackColor = Control.DefaultBackColor;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir puerto: " + ex.Message);
            }
        }

        private void PuertoSerial_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                string dato = puertoSerial.ReadLine().Trim();

                if (dato.StartsWith("T") && dato.Contains("_"))
                {
                    string[] partes = dato.Split('_');
                    string numeroStr = partes[0].Substring(1);
                    string estadoStr = partes[1];

                    if (int.TryParse(numeroStr, out int indice) && indice >= 0 && indice < 8)
                    {
                        sensorActivo[indice] = (estadoStr == "ON");
                    }
                }
            }
            catch { }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            timerAnimacion.Stop();
            if (puertoSerial != null && puertoSerial.IsOpen) puertoSerial.Close();
            base.OnFormClosing(e);
        }
    }
}