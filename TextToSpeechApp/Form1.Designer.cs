namespace TextToSpeechApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            richTextBoxText = new RichTextBox();
            btnSpeak = new Button();
            cmbVoice = new ComboBox();
            trkRate = new TrackBar();
            btnStop = new Button();
            ((System.ComponentModel.ISupportInitialize)trkRate).BeginInit();
            SuspendLayout();
            // 
            // richTextBoxText
            // 
            richTextBoxText.Location = new Point(58, 159);
            richTextBoxText.Name = "richTextBoxText";
            richTextBoxText.Size = new Size(707, 221);
            richTextBoxText.TabIndex = 0;
            richTextBoxText.Text = "";
            // 
            // btnSpeak
            // 
            btnSpeak.Location = new Point(58, 101);
            btnSpeak.Name = "btnSpeak";
            btnSpeak.Size = new Size(112, 34);
            btnSpeak.TabIndex = 2;
            btnSpeak.Text = "Speak";
            btnSpeak.UseVisualStyleBackColor = true;
            btnSpeak.Click += btnSpeak_Click;
            // 
            // cmbVoice
            // 
            cmbVoice.FormattingEnabled = true;
            cmbVoice.Location = new Point(378, 103);
            cmbVoice.Name = "cmbVoice";
            cmbVoice.Size = new Size(182, 33);
            cmbVoice.TabIndex = 3;
            cmbVoice.Text = "Voice selection";
            // 
            // trkRate
            // 
            trkRate.Location = new Point(609, 66);
            trkRate.Name = "trkRate";
            trkRate.Size = new Size(156, 69);
            trkRate.TabIndex = 4;
            // 
            // btnStop
            // 
            btnStop.Location = new Point(207, 103);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(112, 34);
            btnStop.TabIndex = 5;
            btnStop.Text = "Stop";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnStop);
            Controls.Add(trkRate);
            Controls.Add(cmbVoice);
            Controls.Add(btnSpeak);
            Controls.Add(richTextBoxText);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)trkRate).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox richTextBoxText;
        private Button button1;
        private Button btnSpeak;
        private ComboBox cmbVoice;
        private TrackBar trkRate;
        private Button btnStop;
    }
}
