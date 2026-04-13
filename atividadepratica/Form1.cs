using MySql.Data.MySqlClient;
namespace atividadepratica
{
    public partial class Form1 : Form
    {
        MySqlConnection con;
        public Form1()
        {
            InitializeComponent();

            con = new MySqlConnection("server=localhost;database=atividadepratica;uid=root;pwd=;");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            {
                try
                {
                    con.Open();
                    string query = "INSERT INTO alunos (nome, email) VALUES (@nome, @email)";
                    MySqlCommand cmd = new MySqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@nome", textBox1.Text);
                    cmd.Parameters.AddWithValue("@email", textBox2.Text);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Aluno cadastrado com sucesso!");






                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao conectar ao banco de dados: " + ex.Message);
                }
            }
        }
   }
}
