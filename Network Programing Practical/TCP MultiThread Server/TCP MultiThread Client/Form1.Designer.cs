namespace TCP_MultiThread_Client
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
            btnSend = new Button();
            txtClientMsg = new TextBox();
            txtServerMsg = new TextBox();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // btnSend
            // 
            btnSend.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSend.Location = new Point(645, 184);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(109, 43);
            btnSend.TabIndex = 0;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click_1;
            // 
            // txtClientMsg
            // 
            txtClientMsg.Location = new Point(33, 45);
            txtClientMsg.Multiline = true;
            txtClientMsg.Name = "txtClientMsg";
            txtClientMsg.Size = new Size(721, 112);
            txtClientMsg.TabIndex = 1;
            // 
            // txtServerMsg
            // 
            txtServerMsg.Location = new Point(33, 277);
            txtServerMsg.Multiline = true;
            txtServerMsg.Name = "txtServerMsg";
            txtServerMsg.Size = new Size(721, 112);
            txtServerMsg.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(33, 9);
            label1.Name = "label1";
            label1.Size = new Size(164, 28);
            label1.TabIndex = 3;
            label1.Text = "Send To Server :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(33, 232);
            label2.Name = "label2";
            label2.Size = new Size(217, 28);
            label2.TabIndex = 4;
            label2.Text = "Recieve From Server :";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(792, 422);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtServerMsg);
            Controls.Add(txtClientMsg);
            Controls.Add(btnSend);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSend;
        private TextBox txtClientMsg;
        private TextBox txtServerMsg;
        private Label label1;
        private Label label2;
    }
}
