
using System;
using System.Windows.Forms;

namespace Dictionary
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // DataGridView тохиргоо
            dgvWords.Columns.Clear();

            dgvWords.Columns.Add("colEnglish", "English Word");
            dgvWords.Columns.Add("colMongolian", "Mongolian Meaning");
            dgvWords.Columns.Add("colDescription", "Description");

            dgvWords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWords.MultiSelect = false;
            dgvWords.ReadOnly = true;
            dgvWords.AllowUserToAddRows = false;
            dgvWords.AllowUserToDeleteRows = false;
            dgvWords.RowHeadersVisible = false;
            dgvWords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Button event холбох
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnSearch.Click += btnSearch_Click;
            btnAbout.Click += btnAbout_Click;

            // Хүснэгт сонгох event
            dgvWords.CellClick += dgvWords_CellClick;
        }

        // ҮГ НЭМЭХ
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string english = txtEnglish.Text.Trim();
            string mongolian = txtMongolian.Text.Trim();
            string description = txtDescription.Text.Trim();

            if (english == "" || mongolian == "")
            {
                MessageBox.Show("Англи үг болон Монгол утгыг оруулна уу!");
                return;
            }

            foreach (DataGridViewRow row in dgvWords.Rows)
            {
                if (string.Equals(
                    Convert.ToString(row.Cells[0].Value),
                    english,
                    StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Энэ үг аль хэдийн бүртгэгдсэн байна!");
                    return;
                }
            }

            dgvWords.Rows.Add(english, mongolian, description);

            MessageBox.Show("Үг амжилттай нэмэгдлээ!");
            ClearFields();
        }

        // ХҮСНЭГТЭЭС ҮГ СОНГОХ
        private void dgvWords_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvWords.Rows[e.RowIndex];

                txtEnglish.Text = Convert.ToString(row.Cells[0].Value);
                txtMongolian.Text = Convert.ToString(row.Cells[1].Value);
                txtDescription.Text = Convert.ToString(row.Cells[2].Value);
            }
        }

        // ҮГ ЗАСАХ
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvWords.SelectedRows.Count == 0)
            {
                MessageBox.Show("Эхлээд хүснэгтээс үг сонгоно уу!");
                return;
            }

            string english = txtEnglish.Text.Trim();
            string mongolian = txtMongolian.Text.Trim();
            string description = txtDescription.Text.Trim();

            if (english == "" || mongolian == "")
            {
                MessageBox.Show("Шаардлагатай талбаруудыг бөглөнө үү!");
                return;
            }

            DataGridViewRow selectedRow = dgvWords.SelectedRows[0];

            foreach (DataGridViewRow row in dgvWords.Rows)
            {
                if (row.Index != selectedRow.Index &&
                    string.Equals(
                        Convert.ToString(row.Cells[0].Value),
                        english,
                        StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Энэ үг аль хэдийн бүртгэгдсэн байна!");
                    return;
                }
            }

            selectedRow.Cells[0].Value = english;
            selectedRow.Cells[1].Value = mongolian;
            selectedRow.Cells[2].Value = description;

            MessageBox.Show("Үг амжилттай шинэчлэгдлээ!");
            ClearFields();
        }

        // ҮГ УСТГАХ
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvWords.SelectedRows.Count == 0)
            {
                MessageBox.Show("Устгах үгээ сонгоно уу!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Та энэ үгийг устгахдаа итгэлтэй байна уу?",
                "Үг устгах",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                dgvWords.Rows.Remove(dgvWords.SelectedRows[0]);

                MessageBox.Show("Үг амжилттай устгагдлаа!");
                ClearFields();
            }
        }

        // ТАЛБАРУУД ЦЭВЭРЛЭХ
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtEnglish.Clear();
            txtMongolian.Clear();
            txtDescription.Clear();

            dgvWords.ClearSelection();

            foreach (DataGridViewRow row in dgvWords.Rows)
            {
                row.Visible = true;
            }

            txtSearch.Clear();
        }

        // ҮГ ХАЙХ
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            foreach (DataGridViewRow row in dgvWords.Rows)
            {
                bool found = false;

                for (int i = 0; i < 3; i++)
                {
                    string value = Convert.ToString(row.Cells[i].Value);

                    if (value.IndexOf(
                        keyword,
                        StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        found = true;
                        break;
                    }
                }

                row.Visible = found;
            }

            dgvWords.ClearSelection();

            if (keyword == "")
            {
                MessageBox.Show("Бүх үгийг харуулж байна.");
            }
        }

        // ТУХАЙ ЦОНХ НЭЭХ
        private void btnAbout_Click(object sender, EventArgs e)
        {
            AboutForm about = new AboutForm();
            about.ShowDialog();
        }
    }
}
