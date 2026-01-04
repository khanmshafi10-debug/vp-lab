using System.Data;
using System.Data.SqlClient;

namespace vp_lab
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=(localdb)\\ProjectModels;Initial Catalog=vpdb;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trusted_Connection=True;");
            conn.Open();
            SqlDataAdapter da = new SqlDataAdapter("select *  from lab", conn);

            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;  
            conn.Close();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=(localdb)\\ProjectModels;Initial Catalog=vpdb;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trusted_Connection=True;");
            conn.Open();
            SqlCommand cmd = new SqlCommand("Delete from lab where id=@id", conn);
            cmd.Parameters.AddWithValue("@id", textBox2.Text);
            cmd.ExecuteNonQuery();
            conn.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=(localdb)\\ProjectModels;Initial Catalog=vpdb;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trusted_Connection=True;");
            conn.Open();
            SqlCommand cmd = new SqlCommand("insert into lab values(@name,@id,@country,@sex)", conn);

            cmd.Parameters.AddWithValue("@name", textBox1.Text);
            cmd.Parameters.AddWithValue("@id", textBox2.Text);
            cmd.Parameters.AddWithValue("@country", listBox1.Text);
            cmd.Parameters.AddWithValue("@sex", comboBox1.Text);
            cmd.ExecuteNonQuery();
            conn.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=(localdb)\\ProjectModels;Initial Catalog=vpdb;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trusted_Connection=True;");
            conn.Open();
            SqlCommand cmd = new SqlCommand("Update lab set name=@name, country=@country, sex=@sex where id=@id", conn);
            cmd.Parameters.AddWithValue("@name", textBox1.Text);
            cmd.Parameters.AddWithValue("@id", textBox2.Text);
            cmd.Parameters.AddWithValue("@country", listBox1.Text);
            cmd.Parameters.AddWithValue("@sex", comboBox1.Text);
            cmd.ExecuteNonQuery();
            conn.Close();
        }
    }
}
