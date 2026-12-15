namespace HTTP_Client_Browser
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
            btnCapture = new Button();
            txtURL = new TextBox();
            label1 = new Label();
            txtSource = new TextBox();
            txtSource1 = new Label();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            SuspendLayout();
            // 
            // btnCapture
            // 
            btnCapture.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCapture.Location = new Point(647, 68);
            btnCapture.Name = "btnCapture";
            btnCapture.Size = new Size(132, 50);
            btnCapture.TabIndex = 0;
            btnCapture.Text = "Capture";
            btnCapture.UseVisualStyleBackColor = true;
            btnCapture.Click += btnCapture_Click;
            // 
            // txtURL
            // 
            txtURL.Location = new Point(23, 68);
            txtURL.Multiline = true;
            txtURL.Name = "txtURL";
            txtURL.Size = new Size(586, 50);
            txtURL.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(23, 25);
            label1.Name = "label1";
            label1.Size = new Size(215, 28);
            label1.TabIndex = 2;
            label1.Text = "Enter Your URL Here :";
            // 
            // txtSource
            // 
            txtSource.Location = new Point(12, 197);
            txtSource.Multiline = true;
            txtSource.Name = "txtSource";
            txtSource.ScrollBars = ScrollBars.Both;
            txtSource.Size = new Size(403, 404);
            txtSource.TabIndex = 3;
            // 
            // txtSource1
            // 
            txtSource1.AutoSize = true;
            txtSource1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtSource1.Location = new Point(12, 142);
            txtSource1.Name = "txtSource1";
            txtSource1.Size = new Size(76, 28);
            txtSource1.TabIndex = 4;
            txtSource1.Text = "Source";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(859, 613);
            Controls.Add(txtSource1);
            Controls.Add(txtSource);
            Controls.Add(label1);
            Controls.Add(txtURL);
            Controls.Add(btnCapture);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCapture;
        private TextBox txtURL;
        private Label label1;
        private TextBox txtSource;
        private Label txtSource1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
    }
}
