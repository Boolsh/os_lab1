namespace os_lab1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ListBox buffer1ListBox;
        private System.Windows.Forms.ListBox buffer2ListBox;
        private System.Windows.Forms.ListBox logListBox;
        private System.Windows.Forms.Label buffer1Label;
        private System.Windows.Forms.Label buffer2Label;
        private System.Windows.Forms.Button startButton;
        private System.Windows.Forms.Button stopButton;
        private System.Windows.Forms.Button pauseButton;
        private System.Windows.Forms.Button resumeButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.buffer1ListBox = new System.Windows.Forms.ListBox();
            this.buffer2ListBox = new System.Windows.Forms.ListBox();
            this.logListBox = new System.Windows.Forms.ListBox();
            this.buffer1Label = new System.Windows.Forms.Label();
            this.buffer2Label = new System.Windows.Forms.Label();
            this.startButton = new System.Windows.Forms.Button();
            this.stopButton = new System.Windows.Forms.Button();
            this.pauseButton = new System.Windows.Forms.Button();
            this.resumeButton = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.buffer1ListBox.Location = new System.Drawing.Point(12, 35);
            this.buffer1ListBox.Size = new System.Drawing.Size(200, 120);

            this.buffer2ListBox.Location = new System.Drawing.Point(230, 35);
            this.buffer2ListBox.Size = new System.Drawing.Size(200, 120);

            this.logListBox.Location = new System.Drawing.Point(12, 180);
            this.logListBox.Size = new System.Drawing.Size(418, 200);

            this.buffer1Label.Location = new System.Drawing.Point(12, 10);
            this.buffer1Label.Text = "Буфер 1:";

            this.buffer2Label.Location = new System.Drawing.Point(230, 10);
            this.buffer2Label.Text = "Буфер 2:";

            this.startButton.Location = new System.Drawing.Point(450, 35);
            this.startButton.Size = new System.Drawing.Size(100, 30);
            this.startButton.Text = "Start";
            this.startButton.Click += new System.EventHandler(this.startButton_Click);

            this.stopButton.Location = new System.Drawing.Point(450, 75);
            this.stopButton.Size = new System.Drawing.Size(100, 30);
            this.stopButton.Text = "Stop";
            this.stopButton.Click += new System.EventHandler(this.stopButton_Click);

            this.pauseButton.Location = new System.Drawing.Point(450, 115);
            this.pauseButton.Size = new System.Drawing.Size(100, 30);
            this.pauseButton.Text = "Pause";
            this.pauseButton.Click += new System.EventHandler(this.pauseButton_Click);

            this.resumeButton.Location = new System.Drawing.Point(450, 155);
            this.resumeButton.Size = new System.Drawing.Size(100, 30);
            this.resumeButton.Text = "Resume";
            this.resumeButton.Click += new System.EventHandler(this.resumeButton_Click);

            this.ClientSize = new System.Drawing.Size(570, 400);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                buffer1ListBox, buffer2ListBox, logListBox,
                buffer1Label, buffer2Label,
                startButton, stopButton, pauseButton, resumeButton
            });
            this.Text = "Поставщик–Потребитель (стек, Monitor)";
            this.ResumeLayout(false);
        }
    }
}