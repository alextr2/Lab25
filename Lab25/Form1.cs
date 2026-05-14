using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Lab25
{
    public partial class Form1 : Form
    {
        private string dbFile;
        private string imageFolder;
        private OleDbConnection cn;
        private OleDbDataAdapter da;
        private DataTable table;

        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            string[] files =
            {
        Path.Combine(Application.StartupPath, "MedicinalPlants.mdb"),
    };

            dbFile = null;

            for (int i = 0; i < files.Length; i++)
            {
                string full = Path.GetFullPath(files[i]);
                if (File.Exists(full))
                {
                    dbFile = full;
                    break;
                }
            }

            if (string.IsNullOrEmpty(dbFile))
            {
                MessageBox.Show("Не знайдено файл MedicinalPlants.mdb");
                return;
            }

            imageFolder = Path.Combine(Path.GetDirectoryName(dbFile), "Images");

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            cn = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + dbFile);
            LoadData();
        }

        private void LoadData()
        {
            da = new OleDbDataAdapter(
                "SELECT PlantID, PlantName, LatinName, GroupID, ImageFile, ShortInfo FROM MedicinalPlants ORDER BY PlantName", cn);

            OleDbCommandBuilder b = new OleDbCommandBuilder(da);
            table = new DataTable();
            da.Fill(table);
            dataGridView1.DataSource = table;

            if (dataGridView1.Columns.Count > 0)
            {
                dataGridView1.Columns[0].Visible = false;
                dataGridView1.Columns[1].HeaderText = "Назва";
                dataGridView1.Columns[2].HeaderText = "Латинська назва";
                dataGridView1.Columns[3].HeaderText = "Група";
                dataGridView1.Columns[4].HeaderText = "Фото";
                dataGridView1.Columns[5].HeaderText = "Опис";
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            if (dataGridView1.CurrentRow.Cells.Count == 0) return;

            txtName.Text = Convert.ToString(dataGridView1.CurrentRow.Cells["PlantName"].Value);
            txtLatin.Text = Convert.ToString(dataGridView1.CurrentRow.Cells["LatinName"].Value);
            txtGroup.Text = Convert.ToString(dataGridView1.CurrentRow.Cells["GroupID"].Value);
            txtImage.Text = Convert.ToString(dataGridView1.CurrentRow.Cells["ImageFile"].Value);
            txtInfo.Text = Convert.ToString(dataGridView1.CurrentRow.Cells["ShortInfo"].Value);
            ShowImage();
        }

        private void ShowImage()
        {
            pictureBox1.Image = null;

            if (txtImage.Text.Trim() == "")
                return;

            string fileName = Path.Combine(imageFolder, txtImage.Text.Trim());

            if (!File.Exists(fileName))
            {
                MessageBox.Show("Не знайдено фото: " + fileName);
                return;
            }

            try
            {
                using (FileStream fs = new FileStream(fileName, FileMode.Open, FileAccess.Read))
                {
                    Image img = Image.FromStream(fs);
                    pictureBox1.Image = new Bitmap(img);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtImage_TextChanged(object sender, EventArgs e)
        {
            ShowImage();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            DataRow row = table.NewRow();
            row["PlantName"] = txtName.Text;
            row["LatinName"] = txtLatin.Text;
            row["GroupID"] = Val(txtGroup.Text);
            row["ImageFile"] = txtImage.Text;
            row["ShortInfo"] = txtInfo.Text;
            table.Rows.Add(row);

            try
            {
                da.Update(table);
                LoadData();
                MessageBox.Show("Новий запис додано");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private int Val(string s)
        {
            int x = 0;
            int.TryParse(s, out x);
            return x;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            if (dataGridView1.CurrentRow.IsNewRow) return;

            DialogResult r = MessageBox.Show(
                "Видалити запис?",
                "Підтвердження",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question);

            if (r != DialogResult.OK) return;

            int i = dataGridView1.CurrentRow.Index;
            if (i < 0 || i >= table.Rows.Count) return;

            table.Rows[i].Delete();

            try
            {
                da.Update(table);
                LoadData();
                MessageBox.Show("Запис видалено");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            if (dataGridView1.CurrentRow.IsNewRow) return;

            int i = dataGridView1.CurrentRow.Index;
            if (i < 0 || i >= table.Rows.Count) return;

            table.Rows[i]["PlantName"] = txtName.Text;
            table.Rows[i]["LatinName"] = txtLatin.Text;
            table.Rows[i]["GroupID"] = NewMethod();
            table.Rows[i]["ImageFile"] = txtImage.Text;
            table.Rows[i]["ShortInfo"] = txtInfo.Text;

            try
            {
                da.Update(table);
                LoadData();
                MessageBox.Show("Запис змінено");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private object NewMethod()
        {
            return Val(txtGroup.Text);
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (txtFind.Text.Trim().Length == 0)
            {
                LoadData();
                return;
            }

            da = new OleDbDataAdapter(
                "SELECT PlantID, PlantName, LatinName, GroupID, ImageFile, ShortInfo FROM MedicinalPlants WHERE PlantName LIKE ? ORDER BY PlantName", cn);
            da.SelectCommand.Parameters.AddWithValue("@p1", txtFind.Text.Trim() + "%");
            OleDbCommandBuilder b = new OleDbCommandBuilder(da);
            table = new DataTable();
            da.Fill(table);
            dataGridView1.DataSource = table;
        }

        private void btnAll_Click(object sender, EventArgs e)
        {
            txtFind.Text = "";
            LoadData();
        }

        private void btnReport1_Click(object sender, EventArgs e)
        {
            ShowReport(
                "SELECT PlantGroups.GroupName, MedicinalPlants.PlantName, MedicinalPlants.LatinName FROM PlantGroups INNER JOIN MedicinalPlants ON PlantGroups.GroupID = MedicinalPlants.GroupID ORDER BY PlantGroups.GroupName, MedicinalPlants.PlantName",
                "Звіт за групами");
        }

        private void btnReport2_Click(object sender, EventArgs e)
        {
            ShowReport(
                "SELECT MedicinalPlants.PlantName, Uses.Disease, Uses.UsageMethod, Uses.PlantPart FROM MedicinalPlants INNER JOIN Uses ON MedicinalPlants.PlantID = Uses.PlantID ORDER BY Uses.Disease, MedicinalPlants.PlantName",
                "Звіт за захворюваннями");
        }

        private void ShowReport(string sql, string title)
        {
            try
            {
                OleDbDataAdapter rep = new OleDbDataAdapter(sql, cn);
                DataTable t = new DataTable();
                rep.Fill(t);
                ReportForm f = new ReportForm();
                f.Text = title;
                f.SetTable(t);
                f.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
