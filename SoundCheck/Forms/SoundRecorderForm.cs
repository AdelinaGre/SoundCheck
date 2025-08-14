using NAudio.CoreAudioApi;
using NAudio.Wave;

using System;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;
using System.Drawing;

namespace SoundCheck.Forms
{
    //aici m-am documentat din https://github.com/naudio/NAudio/blob/master/Docs/RecordWavFileWinFormsWaveIn.md
    public partial class SoundRecorderForm : Form
    {
        private Timer timer = new Timer();
        private WaveIn waveIn;
      
        private Stopwatch stopwatch;
        private WaveIn sourceStream;
        private WaveFileWriter waveWriter;
        private DateTime startTime;
        private IWavePlayer waveOutDevice;
        private AudioFileReader audioFileReader;
        private Timer audioTimer;
        private string _username;
        //am animat un microfon care pulseaza atat timp cat merge recordingul la audio
        private Timer animationTimer;
        private bool isGrowing = true;
        private int pulseStep = 2;  // Pași pentru modificarea dimensiunii


        
        public SoundRecorderForm(string username)
        {
            InitializeComponent();
            stopwatch = new Stopwatch();
            timer = new Timer { Interval = 1000 }; // Timp în milisecunde
            timer.Tick += TimerTick;
            LoadDevices();

            audioTimer = new Timer { Interval = 1000 }; // Actualizare la fiecare secundă
            audioTimer.Tick += AudioTimerTick;
            _username = username;

            btn_stop.Paint += Button_Paint;
            btn_stop_audio.Paint += Button_Paint;
            btn_play.Paint += Button_Paint;
            btn_record.Paint += Button_Paint;

            animationTimer = new Timer { Interval = 100 };  // Interval de 100 ms
            animationTimer.Tick += AnimateMicrophone;

        }

        private void LoadDevices()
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
                MessageBox.Show("Niciun microfon activ gasit!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem is MMDevice selectedDevice)
            {
                MessageBox.Show($"Device '{selectedDevice.FriendlyName}' selected!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnRecord_Clicked(object sender, EventArgs e)
        {
            animationTimer.Start();

            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "Wave files (*.wav)|*.wav|All files (*.*)|*.*",
                    DefaultExt = "wav",
                    Title = "Save Recording"
                };

                if (saveFileDialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                string selectedPath = saveFileDialog.FileName;

                int inputDeviceIndex = 0; //by default se alege primul dispozitiv gasit in combobox pentru inregistrarea 
                sourceStream = new WaveIn
                {
                    DeviceNumber = inputDeviceIndex,
                    WaveFormat = new WaveFormat(44100, WaveIn.GetCapabilities(inputDeviceIndex).Channels)
                };

                sourceStream.DataAvailable += SourceStreamDataAvailable;
                waveWriter = new WaveFileWriter(selectedPath, sourceStream.WaveFormat);

                sourceStream.StartRecording();
                MessageBox.Show("Recording started!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

                btn_record.Enabled = false;
                btn_stop.Enabled = true;

                startTime = DateTime.Now;
                stopwatch.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error starting recording: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SourceStreamDataAvailable(object sender, WaveInEventArgs e)
        {
            if (waveWriter == null) return;

            waveWriter.Write(e.Buffer, 0, e.BytesRecorded);
            waveWriter.Flush();
        }

        private void BtnStop_Clicked(object sender, EventArgs e)
        {
            animationTimer.Stop();
            pictureBoxMicrophone.Size = new Size(32, 32);

            try
            {
                if (sourceStream != null)
                {
                    sourceStream.StopRecording();
                    sourceStream.Dispose();
                    sourceStream = null;
                }

                if (waveWriter != null)
                {
                    waveWriter.Dispose();
                    waveWriter = null;
                }

                stopwatch.Stop();
                stopwatch.Reset();

                MessageBox.Show("Recording stopped and saved!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

                btn_record.Enabled = true;
                btn_stop.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error stopping recording: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnPlay_Clicked(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog
                {
                    Filter = "Audio files (*.wav;*.mp3)|*.wav;*.mp3|All files (*.*)|*.*",
                    Title = "Open Audio File"
                };

                if (openFileDialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                string filePath = openFileDialog.FileName;

                waveOutDevice = new WaveOutEvent();
                audioFileReader = new AudioFileReader(filePath);
                waveOutDevice.Init(audioFileReader);
                waveOutDevice.Play();

                audioTimer.Start();  // Pornim timer-ul audio
                lbl_Timer2.Text = "00:00:00"; // Resetăm timer-ul

                MessageBox.Show("Playing audio!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

                btn_play.Enabled = false;
                btn_stop_audio.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error playing audio: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnStopAudio_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (waveOutDevice != null)
                {
                    waveOutDevice.Stop();
                    waveOutDevice.Dispose();
                    waveOutDevice = null;
                }

                if (audioFileReader != null)
                {
                    audioFileReader.Dispose();
                    audioFileReader = null;
                }

                audioTimer.Stop();  // Oprim timer-ul audio
                lbl_Timer2.Text = "00:00:00"; // Resetăm timer-ul

                MessageBox.Show("Audio stopped!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

                btn_play.Enabled = true;
                btn_stop_audio.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error stopping audio: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void AudioTimerTick(object sender, EventArgs e)
        {
            if (audioFileReader != null)
            {
                TimeSpan currentTime = audioFileReader.CurrentTime;
             //   lbl_Timer.Text = string.Format("{0:hh\\:mm\\:ss}", currentTime);
                lbl_Timer2.Text = string.Format("{0:hh\\:mm\\:ss}", currentTime);
            }
        }

        private void FormClosingHandler(object sender, FormClosingEventArgs e)
        {
            if (sourceStream != null)
            {
                sourceStream.StopRecording();
                sourceStream.Dispose();
            }

            if (waveWriter != null)
            {
                waveWriter.Dispose();
            }

            if (waveOutDevice != null)
            {
                waveOutDevice.Stop();
                waveOutDevice.Dispose();
            }

            if (audioFileReader != null)
            {
                audioFileReader.Dispose();
            }
        }

        private void TimerTick(object sender, EventArgs e)
        {
            if (stopwatch == null)
            {
                stopwatch = new Stopwatch();
            }

            lbl_Timer.Text = string.Format("{0:hh\\:mm\\:ss}", stopwatch.Elapsed);
          
        }

        private void lbl_Timer2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Hide();
            MenuForm form = new MenuForm(_username);
            form.ShowDialog();
            Close();
        }

        private void Button_Paint(object sender, PaintEventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
            {
                e.Graphics.Clear(btn.BackColor);

                // Verificăm starea butonului și alegem culoarea textului
                Color textColor = btn.Enabled ? System.Drawing.Color.Cyan : System.Drawing.Color.White;

                TextRenderer.DrawText(
                    e.Graphics,
                    btn.Text,
                    btn.Font,
                    btn.ClientRectangle,
                    textColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                );
            }
        }

        private void AnimateMicrophone(object sender, EventArgs e)
        {
            int maxSize = 40; // Dimensiunea maximă
            int minSize = 25;  // Dimensiunea minimă

            if (isGrowing)
            {
                pictureBoxMicrophone.Width += pulseStep;
                pictureBoxMicrophone.Height += pulseStep;

                if (pictureBoxMicrophone.Width >= maxSize)
                {
                    isGrowing = false;
                }
            }
            else
            {
                pictureBoxMicrophone.Width -= pulseStep;
                pictureBoxMicrophone.Height -= pulseStep;

                if (pictureBoxMicrophone.Width <= minSize)
                {
                    isGrowing = true;
                }
            }
        }

    }
}
