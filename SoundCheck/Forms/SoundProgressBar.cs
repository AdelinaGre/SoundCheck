using Microsoft.VisualBasic.Devices;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using ScottPlot;
using ScottPlot.WinForms;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using static System.Resources.ResXFileRef;

namespace SoundCheck.Forms
{

    // Am folosit documentatia https://github.com/naudio/NAudio/blob/master/Docs/RecordingLevelMeter.md
    public partial class SoundProgressBar : Form
    {
        private string _username;
        private Panel particlePanel;
        private Timer timer = new Timer();
        private WaveIn waveIn;
        private double[] lastBuffer;
        private const int SAMPLE_RATE = 22100;
        private float audioLevel;
        // Elemente ScottPlot
        private ScottPlot.Plottables.Signal signalPlot;
        private double[] fftPower;

        //Pentru animatii

   
        private List<PointF> wavePoints = new List<PointF>(); // Punctele pentru unda sonoră
        private const int MAX_POINTS = 500; // Numărul maxim de puncte pentru undă
        private int wave_move = 0; // Offset pentru mișcarea undei sonore
        private const int AMPLITUDE_SCALE = 100; // Scalarea amplitudinii undei sonore

       
        public SoundProgressBar(string username)
        {
            InitializeComponent();
            LoadDevices();
            _username = username;

            // Configurare WaveIn din NAudio pentru a inregistra sunetul de la microfon, ulterior in folosesc la progressbar si unda
            waveIn = new WaveIn();
            waveIn.WaveFormat = new WaveFormat(SAMPLE_RATE, 1);
            waveIn.DataAvailable += Wave_find_data;
            waveIn.StartRecording();

            //adaug si configurez timerul
            timer.Interval = 50; // Actualizare la fiecare 50 ms
            timer.Tick += Timer_Tick;
            timer.Start();

            // Adaug si un ScottPlot pentru frecventele sunetului
            formsPlot1.Plot.XLabel("Frequency (Hz)");
            formsPlot1.Plot.YLabel("Magnitude");
        }

        private void LoadDevices() //aici adaug toate de4vice-urile disponibile 0pentru dispozitivul curent
        {
            comboBox1.Items.Clear();
            MMDeviceEnumerator en = new MMDeviceEnumerator();
            var devices = en.EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active);
            foreach (var device in devices)
            {
                comboBox1.Items.Add(device);
            }

            if (devices.Count > 0)
            {
                comboBox1.SelectedIndex = 0;
            }
            else
            {
                MessageBox.Show("Nici un microfon activ !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Wave_find_data(object sender, WaveInEventArgs e) //e contine datele audio
        {
            byte[] buffer = e.Buffer; //bufer e un array care contine date audio brute
            int bytesRecorded = e.BytesRecorded;// indică câte bytes au fost înregistrate

            //Nivelul Audio se calculeaza prin RMS(Root Mean Square)  este valoarea medie al amplitudinei semnalului sonor, pentru detectarea zgomotului
            double sum = 0;
            for (int i = 0; i < bytesRecorded; i += 2)
            {                                                   // sample ii o valoare a amplitudinii semnalului la un moment dat specific
                short sample = BitConverter.ToInt16(buffer, i); //Fiecare sample audio este convertit dintr-un array de bytes într-un short de 16 biți
                double sample32 = sample / 32768.0; 
                sum += sample32 * sample32;
            }

            double rms = Math.Sqrt(sum / (bytesRecorded / 2)); // RMS-ul mediu
            audioLevel = (float)(rms * 100); // RMS-ul este apoi calculat și convertit într-un procentaj 0-100%

            int bytesPerSample = waveIn.WaveFormat.BitsPerSample / 8;
            int samplesRecorded = e.BytesRecorded / bytesPerSample; //Se determină câte samples au fost înregistrate pe baza formatului audio

            if (lastBuffer == null || lastBuffer.Length != samplesRecorded)// dacă lastBuffer e null sau dacă dimensiunea sa nu se potrivește cu numărul de samples înregistrate.
                lastBuffer = new double[samplesRecorded]; // Daca e adevarat se aloca un nou buffer pentru a asigura că există suficient spațiu pentru a stoca toate samples-urile audio înregistrate 
            for (int i = 0; i < samplesRecorded; i++)
                lastBuffer[i] = BitConverter.ToInt16(e.Buffer, i * bytesPerSample); //Se umple lastBuffer cu valorile audio convertite din bytes în short
        }


        private void Timer_Tick(object sender, EventArgs e)
        {
          
            int level = Math.Min((int)audioLevel, 100); 
            progressBar1.Value = level;
            label1.Text = $"{level}%";

     
            int prag = 10; 
            if (level > prag)
            {
               
                prag_atins_label.Text = $"Pragul de {prag}% a fost atins!";
               
            }
            else
            {
                prag_atins_label.Text = "";
            }

            if (lastBuffer == null)
                return;

            //aici am folosit biblioteca FftSharp pentru a calcula frecventa si a reprezenta grafic https://github.com/swharden/FftSharp



            // Aplicăm transformata Fourier pentru calcularea frecvenței
            var hanningWindow = new FftSharp.Windows.Hanning(); // Creează o instanță
            double[] windowed = hanningWindow.Apply(lastBuffer); // Aplică fereastra Hanning

            double[] zeroPadded = FftSharp.Pad.ZeroPad(windowed); // Zero padding pentru mai multă precizie
            var spectrum = FftSharp.FFT.Forward(zeroPadded);
            fftPower = FftSharp.FFT.Magnitude(spectrum);
            double[] fftFreq = FftSharp.FFT.FrequencyScale(fftPower.Length, SAMPLE_RATE);

            // Actualizăm graficul
            UpdatePlot(fftFreq, fftPower);

            // Detectăm frecvența maximă
            double peakFreq = 0;
            double peakPower = 0;
            for (int i = 0; i < fftPower.Length; i++)
            {
                if (fftPower[i] > peakPower)
                {
                    peakPower = fftPower[i];
                    peakFreq = fftFreq[i];
                }
            }

            // calculez amplitudinea pentru undă
            float amplitude = (float)(audioLevel * AMPLITUDE_SCALE / 100);

            // adaug un nou punct în lista undei sonore
            wavePoints.Add(new PointF(wave_move, amplitude));

            // daca ajunge nr max de puncte, eliminăm punctul cel mai vechi pentru a emite o msica cat mai fluida
            if (wavePoints.Count > MAX_POINTS)
            {
                wavePoints.RemoveAt(0);
              
            }

            wave_move += 5; // cresc offset-ul pentru a misca unda pe orizontala
            if (wave_move > pictureBox1.Width)
            {
                wave_move = 0;  // resetez offset-ul pentru a începe unda de la stanga
                wavePoints.Clear();
            }
            // curatim si din nou o desenam
            pictureBox1.Invalidate();
        }
        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            if (wavePoints.Count == 0)
                return;

            Graphics g = e.Graphics;
            Pen pen = new Pen(System.Drawing.Color.Blue, 2);
            PointF previousPoint = wavePoints[0];

            // aici se deseneaza linia curbata care va reprezenta unda sonora
            foreach (var point in wavePoints)
            {
                g.DrawLine(pen, previousPoint, point);
                previousPoint = point;
            }
        }
       
        private void UpdatePlot(double[] fftFreq, double[] fftPower)
        {
            if (signalPlot == null)
            {
                double samplePeriod = 1.0 / (2.0 * fftPower.Length / SAMPLE_RATE);
                // se creeaza graficul
                signalPlot = formsPlot1.Plot.Add.Signal(fftPower);

                formsPlot1.Plot.Axes.SetLimits(0, SAMPLE_RATE / 2);

                
            }
            else
            {
                
                formsPlot1.Plot.Clear(); 
                signalPlot = formsPlot1.Plot.Add.Signal(fftPower);

                
                formsPlot1.Refresh();

            }

            formsPlot1.Refresh();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem is MMDevice selectedDevice)
            {
                MessageBox.Show($"Device '{selectedDevice.FriendlyName}' selected!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void SoundProgressBar_FormClosing(object sender, FormClosingEventArgs e)
        {
            
            if (waveIn != null)
            {
                waveIn.StopRecording();
                waveIn.Dispose();
            }
        }

        private void OnFormLoad(object sender, EventArgs e)
        {
            //stopwatch=new Stopwatch();
        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Hide();
            MenuForm form = new MenuForm(_username);
            form.ShowDialog();
            Close();
        }

    }
}
