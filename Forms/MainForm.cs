using TableOfAcces.Forms;
using static TableOfAcces.ModelsAccess;

namespace TableOfAcces
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void accessBtn_Click(object sender, EventArgs e)
        {
            AccessForm frm = new AccessForm();
            frm.Show();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            userComboBox.DataSource = ModelsAccess.users;
            fileListBox.DataSource = ModelsAccess.files;
        }

        private void refreshBtn_Click(object sender, EventArgs e)
        {
            userComboBox.DataSource = null;
            fileListBox.DataSource = null;
            userComboBox.DataSource = ModelsAccess.users;
            fileListBox.DataSource = ModelsAccess.files;
        }

        private void userComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            int userIndex = userComboBox.SelectedIndex;
            if (ModelsAccess.access[userIndex][0] == 0)
            {
                accessBtn.Enabled = false;
            }
            else
            {
                accessBtn.Enabled = true;
            }

            int fileIndex = fileListBox.SelectedIndex;
            int fileAccess = ModelsAccess.access[userIndex][fileIndex + 1];
            switch (fileAccess)
            {
                case 0:
                    textBox1.Text = "Нет доступа";
                    textBox1.ReadOnly = true;
                    saveBtn.Enabled = false;
                    break;
                case 1:
                    textBox1.Text = ModelsAccess.files[fileIndex];
                    textBox1.ReadOnly = true;
                    saveBtn.Enabled = false;
                    break;
                case 2:
                    textBox1.Text = ModelsAccess.files[fileIndex];
                    textBox1.ReadOnly = false;
                    saveBtn.Enabled = true;
                    break;
            }

        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            int fileIndex = fileListBox.SelectedIndex;
            
            for (int i = 0; i < ModelsAccess.files.Count; i++)
            {
                if (ModelsAccess.files[i] == textBox1.Text)
                {
                    MessageBox.Show("Файл с таким именем уже есть");
                    return;
                }
            }

            ModelsAccess.files[fileIndex] = textBox1.Text;
            MessageBox.Show($"Файл {textBox1.Text} изменен");
        }
    }
}
