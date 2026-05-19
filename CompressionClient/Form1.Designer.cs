namespace CompressionClient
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
            lblServerIp = new Label();
            txtServerIp = new TextBox();
            lblPort = new Label();
            txtPort = new TextBox();
            btnChooseFile = new Button();
            txtFilePath = new TextBox();
            lblOriginalSize = new Label();
            lblCompressedSize = new Label();
            lblStatus = new Label();
            progressBarTransfer = new ProgressBar();
            btnSend = new Button();
            rtbLog = new RichTextBox();
            SuspendLayout();
            // 
            // lblServerIp
            // 
            lblServerIp.AutoSize = true;
            lblServerIp.Location = new Point(30, 30);
            lblServerIp.Name = "lblServerIp";
            lblServerIp.Size = new Size(55, 15);
            lblServerIp.TabIndex = 0;
            lblServerIp.Text = "Server IP:";
            // 
            // txtServerIp
            // 
            txtServerIp.Location = new Point(130, 27);
            txtServerIp.Name = "txtServerIp";
            txtServerIp.Size = new Size(160, 23);
            txtServerIp.TabIndex = 1;
            txtServerIp.Text = "127.0.0.1";
            // 
            // lblPort
            // 
            lblPort.AutoSize = true;
            lblPort.Location = new Point(320, 30);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(32, 15);
            lblPort.TabIndex = 2;
            lblPort.Text = "Port:";
            // 
            // txtPort
            // 
            txtPort.Location = new Point(370, 27);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(90, 23);
            txtPort.TabIndex = 3;
            txtPort.Text = "9000";
            // 
            // btnChooseFile
            // 
            btnChooseFile.Location = new Point(30, 80);
            btnChooseFile.Name = "btnChooseFile";
            btnChooseFile.Size = new Size(120, 35);
            btnChooseFile.TabIndex = 4;
            btnChooseFile.Text = "Choose File";
            btnChooseFile.UseVisualStyleBackColor = true;
            btnChooseFile.Click += btnChooseFile_Click;
            // 
            // txtFilePath
            // 
            txtFilePath.Location = new Point(170, 85);
            txtFilePath.Name = "txtFilePath";
            txtFilePath.ReadOnly = true;
            txtFilePath.Size = new Size(530, 23);
            txtFilePath.TabIndex = 5;
            // 
            // lblOriginalSize
            // 
            lblOriginalSize.AutoSize = true;
            lblOriginalSize.Location = new Point(30, 140);
            lblOriginalSize.Name = "lblOriginalSize";
            lblOriginalSize.Size = new Size(83, 15);
            lblOriginalSize.TabIndex = 6;
            lblOriginalSize.Text = "Original Size: -";
            // 
            // lblCompressedSize
            // 
            lblCompressedSize.AutoSize = true;
            lblCompressedSize.Location = new Point(30, 175);
            lblCompressedSize.Name = "lblCompressedSize";
            lblCompressedSize.Size = new Size(107, 15);
            lblCompressedSize.TabIndex = 7;
            lblCompressedSize.Text = "Compressed Size: -";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(30, 210);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(86, 15);
            lblStatus.TabIndex = 8;
            lblStatus.Text = "Status: Waiting";
            // 
            // progressBarTransfer
            // 
            progressBarTransfer.Location = new Point(30, 255);
            progressBarTransfer.Name = "progressBarTransfer";
            progressBarTransfer.Size = new Size(670, 30);
            progressBarTransfer.TabIndex = 9;
            // 
            // btnSend
            // 
            btnSend.Location = new Point(30, 310);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(170, 40);
            btnSend.TabIndex = 10;
            btnSend.Text = "Send and Compress";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // rtbLog
            // 
            rtbLog.Location = new Point(30, 370);
            rtbLog.Name = "rtbLog";
            rtbLog.ReadOnly = true;
            rtbLog.Size = new Size(670, 90);
            rtbLog.TabIndex = 11;
            rtbLog.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(744, 481);
            Controls.Add(rtbLog);
            Controls.Add(btnSend);
            Controls.Add(progressBarTransfer);
            Controls.Add(lblStatus);
            Controls.Add(lblCompressedSize);
            Controls.Add(lblOriginalSize);
            Controls.Add(txtFilePath);
            Controls.Add(btnChooseFile);
            Controls.Add(txtPort);
            Controls.Add(lblPort);
            Controls.Add(txtServerIp);
            Controls.Add(lblServerIp);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Network File Compression Client";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblServerIp;
        private TextBox txtServerIp;
        private Label lblPort;
        private TextBox txtPort;
        private Button btnChooseFile;
        private TextBox txtFilePath;
        private Label lblOriginalSize;
        private Label lblCompressedSize;
        private Label lblStatus;
        private ProgressBar progressBarTransfer;
        private Button btnSend;
        private RichTextBox rtbLog;
    }
}
