using MySql.Data.MySqlClient;
using System.Data;
namespace atividadepratica
{
    public partial class Form1 : Form



    {
        MySqlConnection conn;
        public Form1()
        {
            InitializeComponent();

            conn = new MySqlConnection("server=localhost;database=escolegio;uid=root;pwd=;");
        }

        private void button1_Click(object sender, EventArgs e)
        {   
            

            {
                try
                {
                    conn.Open();
                    string conexao = "INSERT INTO alunos (nome, email) VALUES (@nome, @email)";
                    MySqlCommand cmd = new MySqlCommand(conexao, conn);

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

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                
                string sqldatagrid = "SELECT id_aluno, nome_aluno, email FROM Alunos";

                
                MySqlDataAdapter da = new MySqlDataAdapter(sqldatagrid, conn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar: " + ex.Message);
            }
        }
    }
    }
