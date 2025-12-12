using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

namespace TableOfAcces.Forms
{
    public partial class AccessForm : Form
    {
        public AccessForm()
        {
            InitializeComponent();
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            Close();
        }

        public void DisplayData()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();

            DataGridViewTextBoxColumn userColumn = new DataGridViewTextBoxColumn();
            userColumn.Name = "User";
            userColumn.HeaderText = "Пользователь";
            userColumn.ReadOnly = true;
            userColumn.Width = 150;
            dataGridView1.Columns.Add(userColumn);

            DataGridViewComboBoxColumn adminColumn = new DataGridViewComboBoxColumn();
            adminColumn.Name = "Admin";
            adminColumn.HeaderText = "Admin";
            adminColumn.Width = 100;

            adminColumn.Items.AddRange("0", "1");

            adminColumn.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
            adminColumn.FlatStyle = FlatStyle.Flat;
            dataGridView1.Columns.Add(adminColumn);

            foreach (string file in ModelsAccess.files)
            {
                DataGridViewComboBoxColumn fileColumn = new DataGridViewComboBoxColumn();
                fileColumn.Name = file;
                fileColumn.HeaderText = file;
                fileColumn.Width = 100;

                fileColumn.Items.AddRange("0", "1", "2");

                fileColumn.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
                fileColumn.FlatStyle = FlatStyle.Flat;
                dataGridView1.Columns.Add(fileColumn);
            }

            for (int i = 0; i < ModelsAccess.users.Count; i++)
            {
                int rowIndex = dataGridView1.Rows.Add();

                dataGridView1.Rows[rowIndex].Cells["User"].Value = ModelsAccess.users[i];

                if (ModelsAccess.access[i].Count > 0)
                {
                    dataGridView1.Rows[rowIndex].Cells["Admin"].Value =
                        ModelsAccess.access[i][0].ToString();
                }

                for (int j = 0; j < ModelsAccess.files.Count; j++)
                {
                    if (j + 1 < ModelsAccess.access[i].Count)
                    {
                        dataGridView1.Rows[rowIndex].Cells[ModelsAccess.files[j]].Value =
                            ModelsAccess.access[i][j + 1].ToString();
                    }
                }
            }

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.RowHeadersVisible = false;

        }

        private void SaveData()
        {
            ModelsAccess.access.Clear();

            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                if (dataGridView1.Rows[i].IsNewRow)
                    continue;

                List<int> userRights = new List<int>();

                string adminValue = dataGridView1.Rows[i].Cells["Admin"].Value?.ToString();
                userRights.Add(adminValue == "1" ? 1 : 0);

                foreach (string file in ModelsAccess.files)
                {
                    string fileValue = dataGridView1.Rows[i].Cells[file].Value?.ToString();

                    if (fileValue == "2")
                        userRights.Add(2);
                    else if (fileValue == "1")
                        userRights.Add(1);
                    else
                        userRights.Add(0);
                }

                ModelsAccess.access.Add(userRights);
            }

            MessageBox.Show("Данные сохранены!");
        }

        private void addUserBtn_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                textBox1.Text = "Пользователь 1";
            }

            string user = textBox1.Text;

            for (int i = 0; i < ModelsAccess.users.Count; i++)
            {
                if (ModelsAccess.users[i] == user)
                {
                    MessageBox.Show("Пользователь с таким именем уже есть");
                    return;
                }
            }

            ModelsAccess.users.Add(user);
            List<int> newAccess = new List<int>();

            if (adminCheckBox.Checked)
            {
                newAccess.Add(1);
            }
            else
            {
                newAccess.Add(0);
            }

            for (int i = 0; i < ModelsAccess.files.Count; i++)
            {
                newAccess.Add(0);
            }

            ModelsAccess.access.Add(newAccess);
            MessageBox.Show($"Пользователь {user} создан");
            textBox1.Text = "";
            SaveData();
            DisplayData();
        }

        private void addFileBtn_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                textBox1.Text = "Файл 1";
            }
            string file = textBox1.Text;

            for(int i = 0; i < ModelsAccess.files.Count; i++)
            {
                if (ModelsAccess.files[i] == file)
                {
                    MessageBox.Show("Файл с таким именем уже есть");
                    return;
                }
            }

            ModelsAccess.files.Add(file);
            for (int i = 0; i < ModelsAccess.access.Count; i++)
            {
                ModelsAccess.access[i].Add(0);
                string data = string.Join("|",ModelsAccess.access[i]);

                
            }

            MessageBox.Show($"Файл {file} создан");
            textBox1.Text = "";
            SaveData();
            DisplayData();

        }

        private void AccessForm_Load(object sender, EventArgs e)
        {
            DisplayData();
        }

        private void refreshBtn_Click(object sender, EventArgs e)
        {
            SaveData();
            DisplayData();
        }
    }
}
