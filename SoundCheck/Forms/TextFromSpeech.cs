using System;
using System.Globalization;
using System.IO; // Adăugat pentru operațiuni cu fișiere
using System.Speech.Synthesis;
using System.Speech.Recognition;
using System.Windows.Forms;

namespace SoundCheck.Forms
{
    public partial class TextFromSpeech : Form
    {
        private string _username;
        public TextFromSpeech(string username)
        {
            InitializeComponent();
            PopulateLanguageOptions();
            _username = username;
        }

        private void PopulateLanguageOptions()
        {
            var installedRecognizers = SpeechRecognitionEngine.InstalledRecognizers();
            bool romanianSupported = false;

            foreach (var recognizer in installedRecognizers)
            {
                string cultureName = recognizer.Culture.Name;
                string displayName = recognizer.Culture.DisplayName;

                comboBox1.Items.Add($"{cultureName} ({displayName})");

                if (cultureName == "ro-RO")
                {
                    romanianSupported = true;
                }
            }

            if (!romanianSupported)
            {
                MessageBox.Show(
                    "Romanian (ro-RO) nu este suportata pe acest sistem.l instalati pe Windows!",
                    "Language Not Supported",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }

            if (comboBox1.Items.Count > 0)
            {
                comboBox1.SelectedIndex = 0;
            }
            else
            {
                MessageBox.Show("Pe acest sistem nicio limba nu este suportata.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                SpeechSynthesizer speechSynthesizer = new SpeechSynthesizer();
                speechSynthesizer.Volume = trackBar1.Value;
                speechSynthesizer.Speak(textBox1.Text);
            }
            else
            {
                MessageBox.Show("Intai de toate scrieti ceva!");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string selectedLanguage = comboBox1.SelectedItem.ToString();
            string cultureCode = selectedLanguage.Split(' ')[0];

            try
            {
                SpeechRecognitionEngine speechRecognition = new SpeechRecognitionEngine(new CultureInfo(cultureCode));
                Grammar word = new DictationGrammar();
                speechRecognition.LoadGrammar(word);

                textBox2.Text = "Listening now...";
                speechRecognition.SetInputToDefaultAudioDevice();

                RecognitionResult result = speechRecognition.Recognize();
                textBox2.Clear();
                textBox2.Text = result.Text;

                speechRecognition.UnloadAllGrammars();
            }
            catch (InvalidOperationException)
            {
                textBox2.Text = "";
                MessageBox.Show("Nicio limba nu este suportata de acest sitem!", "Language Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch
            {
                textBox2.Text = "";
                MessageBox.Show("Microfonul nu s-a putu gasi!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string textToSave = textBox2.Text;

            if (!string.IsNullOrWhiteSpace(textToSave))
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "Text Files (*.txt)|*.txt",
                    Title = "Save Recognized Text"
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        File.WriteAllText(saveFileDialog.FileName, textToSave);
                        MessageBox.Show("Textul salvat cu succes!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"An error occurred while saving the file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("There is no text to save!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Hide();
            MenuForm form = new MenuForm(_username);
            form.ShowDialog();
            Close();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void TextFromSpeech_Load(object sender, EventArgs e)
        {

        }
    }
}
