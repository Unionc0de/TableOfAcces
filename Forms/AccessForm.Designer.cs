namespace TableOfAcces.Forms
{
    partial class AccessForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            exitBtn = new Button();
            dataGridView1 = new DataGridView();
            addUserBtn = new Button();
            addFileBtn = new Button();
            textBox1 = new TextBox();
            adminCheckBox = new CheckBox();
            refreshBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // exitBtn
            // 
            exitBtn.BackColor = Color.FromArgb(192, 0, 0);
            exitBtn.ForeColor = Color.White;
            exitBtn.Location = new Point(668, 413);
            exitBtn.Name = "exitBtn";
            exitBtn.Size = new Size(97, 50);
            exitBtn.TabIndex = 3;
            exitBtn.Text = "Exit";
            exitBtn.UseVisualStyleBackColor = false;
            exitBtn.Click += exitBtn_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(35, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(730, 338);
            dataGridView1.TabIndex = 2;
            // 
            // addUserBtn
            // 
            addUserBtn.Location = new Point(35, 388);
            addUserBtn.Name = "addUserBtn";
            addUserBtn.Size = new Size(129, 50);
            addUserBtn.TabIndex = 4;
            addUserBtn.Text = "Добавить пользователя";
            addUserBtn.UseVisualStyleBackColor = true;
            addUserBtn.Click += addUserBtn_Click;
            // 
            // addFileBtn
            // 
            addFileBtn.Location = new Point(185, 388);
            addFileBtn.Name = "addFileBtn";
            addFileBtn.Size = new Size(129, 50);
            addFileBtn.TabIndex = 5;
            addFileBtn.Text = "Добавить файл";
            addFileBtn.UseVisualStyleBackColor = true;
            addFileBtn.Click += addFileBtn_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(35, 359);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(279, 23);
            textBox1.TabIndex = 6;
            // 
            // adminCheckBox
            // 
            adminCheckBox.AutoSize = true;
            adminCheckBox.Location = new Point(35, 444);
            adminCheckBox.Name = "adminCheckBox";
            adminCheckBox.Size = new Size(62, 19);
            adminCheckBox.TabIndex = 7;
            adminCheckBox.Text = "Admin";
            adminCheckBox.UseVisualStyleBackColor = true;
            // 
            // refreshBtn
            // 
            refreshBtn.Location = new Point(668, 356);
            refreshBtn.Name = "refreshBtn";
            refreshBtn.Size = new Size(97, 50);
            refreshBtn.TabIndex = 8;
            refreshBtn.Text = "Сохранить";
            refreshBtn.UseVisualStyleBackColor = true;
            refreshBtn.Click += refreshBtn_Click;
            // 
            // AccessForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 477);
            Controls.Add(refreshBtn);
            Controls.Add(adminCheckBox);
            Controls.Add(textBox1);
            Controls.Add(addFileBtn);
            Controls.Add(addUserBtn);
            Controls.Add(exitBtn);
            Controls.Add(dataGridView1);
            Name = "AccessForm";
            Text = "AccessForm";
            Load += AccessForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button exitBtn;
        private DataGridView dataGridView1;
        private Button addUserBtn;
        private Button addFileBtn;
        private TextBox textBox1;
        private CheckBox adminCheckBox;
        private Button refreshBtn;
    }
}