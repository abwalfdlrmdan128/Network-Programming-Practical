namespace UDP_Client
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
            txtMsg = new Button();
            textBox1 = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // txtMsg
            // 
            txtMsg.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtMsg.Location = new Point(621, 108);
            txtMsg.Name = "txtMsg";
            txtMsg.Size = new Size(167, 75);
            txtMsg.TabIndex = 0;
            txtMsg.Text = "Send";
            txtMsg.UseVisualStyleBackColor = true;
            txtMsg.Click += button1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(24, 83);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(556, 121);
            textBox1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(24, 20);
            label1.Name = "label1";
            label1.Size = new Size(409, 28);
            label1.TabIndex = 2;
            label1.Text = "Write The Message and Click Send Button";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 271);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Controls.Add(txtMsg);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button txtMsg;
        private TextBox textBox1;
        private Label label1;
    }
}
