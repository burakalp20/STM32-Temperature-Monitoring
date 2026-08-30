namespace STM32_Sıcaklık
{
    using System.IO.Ports;

    public partial class Form1 : Form
    {
        SerialPort serialPort = new SerialPort();

        int olcumNo = 0;

        double minimumSicaklik = double.MaxValue;
        double maksimumSicaklik = double.MinValue;
        double toplamSicaklik = 0;
        int sicaklikSayisi = 0;

        public Form1()
        {
            InitializeComponent();

            // Grafik ayarları
            chart1.Series["Series1"].ChartType =
                System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;

            chart1.Series["Series1"].BorderWidth = 3;

            chart1.Series["Series1"].MarkerStyle =
                System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle;

            chart1.Series["Series1"].MarkerSize = 5;

            chart1.ChartAreas[0].AxisY.Minimum = 20;
            chart1.ChartAreas[0].AxisY.Maximum = 35;

            chart1.ChartAreas[0].AxisX.Minimum = 0;
            chart1.ChartAreas[0].AxisX.Title = "Ölçüm";

            chart1.Legends[0].Enabled = false;


            // Ana sıcaklık label
            label1.AutoSize = false;
            label1.Width = 500;
            label1.Height = 40;

            label1.Left = (ClientSize.Width - label1.Width) / 2;
            label1.Top = 35;

            label1.TextAlign = ContentAlignment.MiddleCenter;


            // Grafik konumu
            chart1.Width = 500;
            chart1.Height = 230;

            chart1.Left = (ClientSize.Width - chart1.Width) / 2;
            chart1.Top = 100;


            // COM Port ComboBox
            comboBox1.Width = 140;

            comboBox1.Left =
                chart1.Left + 30;

            comboBox1.Top =
                chart1.Bottom + 30;


            // Min, Max ve Ortalama label'ları
            labelMin.AutoSize = true;
            labelMax.AutoSize = true;
            labelOrt.AutoSize = true;

            labelMin.Top = chart1.Top - 25;
            labelMax.Top = chart1.Top - 25;
            labelOrt.Top = chart1.Top - 25;

            labelMin.Left = chart1.Left;

            labelOrt.Left =
                chart1.Left +
                (chart1.Width - labelOrt.Width) / 2;

            labelMax.Left =
                chart1.Right - labelMax.Width;


            // Bağlan butonu
            button1.Width = 100;
            button1.Height = 35;

            button1.Left =
                chart1.Right -
                button1.Width -
                30;

            button1.Top =
                chart1.Bottom + 25;


            // COM portlarını listele
            comboBox1.Items.Clear();

            comboBox1.Items.AddRange(
                SerialPort.GetPortNames());


            label1.Text =
                "Bağlantı Bekleniyor...";

            button1.Text =
                "Bağlan";


            // COM9 varsa otomatik seç
            if (comboBox1.Items.Contains("COM9"))
            {
                comboBox1.SelectedItem = "COM9";
            }


            if (serialPort.IsOpen)
            {
                serialPort.Close();
            }
        }


        private void SerialPort_DataReceived(
            object sender,
            SerialDataReceivedEventArgs e)
        {
            string gelenVeri =
                serialPort.ReadLine().Trim();


            if (double.TryParse(
                gelenVeri,
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out double sicaklik))
            {
                Invoke(new Action(() =>
                {
                    // Anlık sıcaklığı göster
                    label1.Text =
                        gelenVeri + " °C";


                    // Grafiğe ölçüm numarası ve sıcaklık ekle
                    chart1.Series["Series1"]
                        .Points.AddXY(
                            olcumNo,
                            sicaklik);

                    olcumNo++;


                    // Minimum sıcaklık
                    if (sicaklik < minimumSicaklik)
                    {
                        minimumSicaklik =
                            sicaklik;
                    }


                    // Maksimum sıcaklık
                    if (sicaklik > maksimumSicaklik)
                    {
                        maksimumSicaklik =
                            sicaklik;
                    }


                    // Ortalama sıcaklık
                    toplamSicaklik += sicaklik;
                    sicaklikSayisi++;

                    double ortalamaSicaklik =
                        toplamSicaklik /
                        sicaklikSayisi;


                    // Label güncellemeleri
                    labelMin.Text =
                        "Min: " +
                        minimumSicaklik.ToString("F2") +
                        " °C";

                    labelMax.Text =
                        "Max: " +
                        maksimumSicaklik.ToString("F2") +
                        " °C";

                    labelOrt.Text =
                        "Ort: " +
                        ortalamaSicaklik.ToString("F2") +
                        " °C";


                    // Grafikte son 30 ölçümü tut
                    if (chart1.Series["Series1"]
                        .Points.Count > 30)
                    {
                        chart1.Series["Series1"]
                            .Points.RemoveAt(0);
                    }


                    // X eksenini son 30 ölçüme göre kaydır
                    chart1.ChartAreas[0]
                        .AxisX.Minimum =
                        Math.Max(
                            0,
                            olcumNo - 30);

                    chart1.ChartAreas[0]
                        .AxisX.Maximum =
                        olcumNo;
                }));
            }
        }


        private void button1_Click(
            object sender,
            EventArgs e)
        {
            if (!serialPort.IsOpen)
            {
                if (comboBox1.SelectedItem == null)
                {
                    MessageBox.Show(
                        "Lütfen bir COM portu seçin.");

                    return;
                }


                serialPort.PortName =
                    comboBox1.SelectedItem.ToString();

                serialPort.BaudRate = 115200;
                serialPort.DataBits = 8;
                serialPort.Parity = Parity.None;
                serialPort.StopBits = StopBits.One;


                serialPort.DataReceived -=
                    SerialPort_DataReceived;

                serialPort.DataReceived +=
                    SerialPort_DataReceived;


                try
                {
                    serialPort.Open();

                    button1.Text =
                        "Bağlantıyı Kes";

                    label1.Text =
                        "Bağlandı";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Bağlantı hatası: " +
                        ex.Message);
                }
            }
            else
            {
                try
                {
                    serialPort.Close();

                    button1.Text =
                        "Bağlan";

                    label1.Text =
                        "Bağlantı Bekleniyor...";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Bağlantı kapatma hatası: " +
                        ex.Message);
                }
            }
        }
    }
}