namespace TableOfAcces
{
    partial class MainForm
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
            userComboBox = new ComboBox();
            label1 = new Label();
            fileListBox = new ListBox();
            label2 = new Label();
            textBox1 = new TextBox();
            exitBtn = new Button();
            accessBtn = new Button();
            refreshBtn = new Button();
            saveBtn = new Button();
            SuspendLayout();
            // 
            // userComboBox
            // 
            userComboBox.FormattingEnabled = true;
            userComboBox.Location = new Point(12, 46);
            userComboBox.Name = "userComboBox";
            userComboBox.Size = new Size(216, 23);
            userComboBox.TabIndex = 0;
            userComboBox.SelectedIndexChanged += userComboBox_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 18);
            label1.Name = "label1";
            label1.Size = new Size(84, 15);
            label1.TabIndex = 1;
            label1.Text = "Пользователь";
            // 
            // fileListBox
            // 
            fileListBox.FormattingEnabled = true;
            fileListBox.Location = new Point(12, 153);
            fileListBox.Name = "fileListBox";
            fileListBox.Size = new Size(216, 274);
            fileListBox.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 92);
            label2.Name = "label2";
            label2.Size = new Size(36, 15);
            label2.TabIndex = 3;
            label2.Text = "Файл";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 121);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(216, 23);
            textBox1.TabIndex = 4;
            // 
            // exitBtn
            // 
            exitBtn.BackColor = Color.FromArgb(192, 64, 0);
            exitBtn.ForeColor = SystemColors.ControlLightLight;
            exitBtn.Location = new Point(234, 390);
            exitBtn.Name = "exitBtn";
            exitBtn.Size = new Size(105, 37);
            exitBtn.TabIndex = 5;
            exitBtn.Text = "Exit";
            exitBtn.UseVisualStyleBackColor = false;
            exitBtn.Click += exitBtn_Click;
            // 
            // accessBtn
            // 
            accessBtn.BackColor = Color.FromArgb(224, 224, 224);
            accessBtn.ForeColor = SystemColors.ActiveCaptionText;
            accessBtn.Location = new Point(234, 46);
            accessBtn.Name = "accessBtn";
            accessBtn.Size = new Size(105, 44);
            accessBtn.TabIndex = 6;
            accessBtn.Text = "Права доступа";
            accessBtn.UseVisualStyleBackColor = false;
            accessBtn.Click += accessBtn_Click;
            // 
            // refreshBtn
            // 
            refreshBtn.BackColor = Color.FromArgb(224, 224, 224);
            refreshBtn.ForeColor = SystemColors.ActiveCaptionText;
            refreshBtn.Location = new Point(234, 340);
            refreshBtn.Name = "refreshBtn";
            refreshBtn.Size = new Size(105, 44);
            refreshBtn.TabIndex = 7;
            refreshBtn.Text = "Обновить";
            refreshBtn.UseVisualStyleBackColor = false;
            refreshBtn.Click += refreshBtn_Click;
            // 
            // saveBtn
            // 
            saveBtn.BackColor = Color.FromArgb(224, 224, 224);
            saveBtn.ForeColor = SystemColors.ActiveCaptionText;
            saveBtn.Location = new Point(234, 121);
            saveBtn.Name = "saveBtn";
            saveBtn.Size = new Size(105, 44);
            saveBtn.TabIndex = 8;
            saveBtn.Text = "Сохранить";
            saveBtn.UseVisualStyleBackColor = false;
            saveBtn.Click += saveBtn_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(351, 450);
            Controls.Add(saveBtn);
            Controls.Add(refreshBtn);
            Controls.Add(accessBtn);
            Controls.Add(exitBtn);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(fileListBox);
            Controls.Add(label1);
            Controls.Add(userComboBox);
            Name = "MainForm";
            Text = "Form1";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox userComboBox;
        private Label label1;
        private ListBox fileListBox;
        private Label label2;
        private TextBox textBox1;
        private Button exitBtn;
        private Button accessBtn;
        private Button refreshBtn;
        private Button saveBtn;
    }
}
