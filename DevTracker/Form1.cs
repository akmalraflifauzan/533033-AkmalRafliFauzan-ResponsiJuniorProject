using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace DevTracker
{

    public partial class Form1 : Form
    {

        private readonly string connString =
            "Host=localhost;Port=5432;Username=postgres;Password=postgres;Database=responsi533033";
        private string sql = "";
        private int idTerpilih = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cbContract.Items.Clear();
            cbContract.Items.Add("Freelance");
            cbContract.Items.Add("Fulltime");

            LoadProject();
            LoadData();
            BersihkanForm();
        }


        private void LoadProject()
        {
            try
            {
                using (NpgsqlConnection conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    sql = "SELECT id_project, project_name FROM project ORDER BY id_project";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);

                        cbProject.DisplayMember = "project_name";
                        cbProject.ValueMember = "id_project";
                        cbProject.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void LoadData()
        {
            try
            {
                using (NpgsqlConnection conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    sql = "SELECT * FROM dev_select()";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);
                        dgvDevelopers.DataSource = dt;
                    }
                }


                dgvDevelopers.Columns["id_dev"].Visible = false;
                dgvDevelopers.Columns["id_project"].Visible = false;


                dgvDevelopers.Columns["dev_name"].HeaderText = "Developer Name";
                dgvDevelopers.Columns["contract_status"].HeaderText = "Contract Status";
                dgvDevelopers.Columns["project_name"].HeaderText = "Project Name";
                dgvDevelopers.Columns["features_completed"].HeaderText = "Features Done";
                dgvDevelopers.Columns["bug_count"].HeaderText = "Bug Count";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BersihkanForm()
        {
            idTerpilih = 0;
            tbDevName.Clear();
            cbProject.SelectedIndex = -1;
            cbContract.SelectedIndex = -1;
            nudFeatures.Value = 0;
            nudBugs.Value = 0;
            dgvDevelopers.ClearSelection();
        }


        private Developer BuatDeveloperDariForm()
        {
            Developer dev;
            string status = Convert.ToString(cbContract.SelectedItem);

            if (status == "Fulltime")
                dev = new FulltimeDeveloper();
            else if (status == "Freelance")
                dev = new FreelanceDeveloper();
            else
                throw new ArgumentException("Contract status harus dipilih!");

            dev.IdDev = idTerpilih;
            dev.DevName = tbDevName.Text;
            dev.IdProject = cbProject.SelectedValue == null ? 0 : Convert.ToInt32(cbProject.SelectedValue);
            dev.FeaturesCompleted = (int)nudFeatures.Value;
            dev.BugCount = (int)nudBugs.Value;
            return dev;
        }


        private void dgvDevelopers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvDevelopers.Rows[e.RowIndex];
            idTerpilih = Convert.ToInt32(row.Cells["id_dev"].Value);
            tbDevName.Text = Convert.ToString(row.Cells["dev_name"].Value);
            cbProject.SelectedValue = Convert.ToInt32(row.Cells["id_project"].Value);
            cbContract.SelectedItem = Convert.ToString(row.Cells["contract_status"].Value);
            nudFeatures.Value = Convert.ToDecimal(row.Cells["features_completed"].Value);
            nudBugs.Value = Convert.ToDecimal(row.Cells["bug_count"].Value);
        }


        private void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                Developer dev = BuatDeveloperDariForm();

                using (NpgsqlConnection conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    sql = "SELECT dev_insert(@dev_name, @id_project, @contract_status, @features, @bugs)";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@dev_name", dev.DevName);
                        cmd.Parameters.AddWithValue("@id_project", dev.IdProject);
                        cmd.Parameters.AddWithValue("@contract_status", dev.ContractStatus);
                        cmd.Parameters.AddWithValue("@features", dev.FeaturesCompleted);
                        cmd.Parameters.AddWithValue("@bugs", dev.BugCount);

                        if (Convert.ToInt32(cmd.ExecuteScalar()) == 1)
                        {
                            MessageBox.Show("Data berhasil ditambahkan!\n" + dev.GetInfo(), "Berhasil",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                            BersihkanForm();
                        }
                        else
                        {
                            MessageBox.Show("Data gagal ditambahkan!", "Gagal",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (idTerpilih == 0)
            {
                MessageBox.Show("Pilih data yang akan diubah!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Developer dev = BuatDeveloperDariForm();

                using (NpgsqlConnection conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    sql = "SELECT dev_update(@id_dev, @dev_name, @id_project, @contract_status, @features, @bugs)";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id_dev", dev.IdDev);
                        cmd.Parameters.AddWithValue("@dev_name", dev.DevName);
                        cmd.Parameters.AddWithValue("@id_project", dev.IdProject);
                        cmd.Parameters.AddWithValue("@contract_status", dev.ContractStatus);
                        cmd.Parameters.AddWithValue("@features", dev.FeaturesCompleted);
                        cmd.Parameters.AddWithValue("@bugs", dev.BugCount);

                        if (Convert.ToInt32(cmd.ExecuteScalar()) == 1)
                        {
                            MessageBox.Show("Data berhasil diubah!\n" + dev.GetInfo(), "Berhasil",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                            BersihkanForm();
                        }
                        else
                        {
                            MessageBox.Show("Data gagal diubah!", "Gagal",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (idTerpilih == 0)
            {
                MessageBox.Show("Pilih data yang akan dihapus!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult jawab = MessageBox.Show("Yakin ingin menghapus data ini?", "Konfirmasi",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (jawab != DialogResult.Yes) return;

            try
            {
                using (NpgsqlConnection conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    sql = "SELECT dev_delete(@id_dev)";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id_dev", idTerpilih);

                        if (Convert.ToInt32(cmd.ExecuteScalar()) == 1)
                        {
                            MessageBox.Show("Data berhasil dihapus!", "Berhasil",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                            BersihkanForm();
                        }
                        else
                        {
                            MessageBox.Show("Data gagal dihapus!", "Gagal",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}