using System;
using System.Speech.Synthesis;
using System.Windows.Forms;


namespace TextToSpeechApp
{
    public partial class Form1 : Form
    {
        private readonly SpeechSynthesizer _speechSynthesizer;
        public Form1()
        {
            InitializeComponent();


            _speechSynthesizer = new SpeechSynthesizer();

            LoadInstalledVoices();

            trkRate.Minimum = -10;
            trkRate.Maximum = 10;
            trkRate.Value = 0;

            btnSpeak.Click += btnSpeak_Click;
            btnStop.Click += btnStop_Click;
        }

        private void LoadInstalledVoices()
        {
            cmbVoice.Items.Clear();

            foreach (InstalledVoice installedVoice
                     in _speechSynthesizer.GetInstalledVoices())
            {
                if (installedVoice.Enabled)
                {
                    cmbVoice.Items.Add(
                        installedVoice.VoiceInfo.Name);
                }
            }

            if (cmbVoice.Items.Count > 0)
            {
                cmbVoice.SelectedIndex = 0;
            }
        }

        private void btnSpeak_Click(object? sender, EventArgs e)
        {
            string text = richTextBoxText.Text.Trim();

            if (string.IsNullOrWhiteSpace(text))
            {
                MessageBox.Show(
                    "Please write or paste some English text first.",
                    "No Text",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                richTextBoxText.Focus();
                return;
            }

            try
            {
                // Stop any speech already playing.
                _speechSynthesizer.SpeakAsyncCancelAll();

                if (cmbVoice.SelectedItem != null)
                {
                    _speechSynthesizer.SelectVoice(
                        cmbVoice.SelectedItem.ToString()!);
                }

                _speechSynthesizer.Rate = trkRate.Value;
                _speechSynthesizer.Volume = 100;

                // SpeakAsync prevents the form from freezing.
                _speechSynthesizer.SpeakAsync(text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"The text could not be spoken.\n\n{ex.Message}",
                    "Text-to-Speech Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            _speechSynthesizer.SpeakAsyncCancelAll();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _speechSynthesizer.SpeakAsyncCancelAll();
            _speechSynthesizer.Dispose();

            base.OnFormClosed(e);
        }
    }
}
