using MySql.Data.MySqlClient;
using System.Security.Cryptography;
using System.Text;
using BCrypt.Net;
namespace atividadeCadastroEndereco
{
    public partial class F_TelaLogin : Form
    {
        string linhaDB = "server=localhost;database=cadastro_usuarios;uid=root;pwd=''";
        public F_TelaLogin()
        {
            InitializeComponent();
        }

        private void acessarSistema()
        {
            string loginDigitado = txtLogin.Text.Trim();
            string senhaDigitado = txtSenha.Text.Trim();
            string nome;
            string senhaHashBanco = null;

            using (MySqlConnection conexao = new MySqlConnection(linhaDB))
            {
                string sql = "SELECT * FROM cliente WHERE login = @login";

                using (MySqlCommand cmd = new MySqlCommand(sql, conexao))
                {
                    cmd.Parameters.AddWithValue("@login", loginDigitado);

                    conexao.Open();

                    using (MySqlDataReader leitor = cmd.ExecuteReader())
                    {
                        if (!leitor.HasRows)
                        {
                            MessageBox.Show("Dados não foram encontrados");
                            return;
                        }

                        leitor.Read();
                        nome = leitor["nome"].ToString().Trim();
                        senhaHashBanco = leitor["senha"].ToString().Trim();



                        bool resultado = BCrypt.Net.BCrypt.Verify(senhaDigitado, senhaHashBanco);
                        //string resultado = criptografarSenhaMD5(senhaDigitado);

                        if (resultado)
                        {
                            F_TelaPrincipal f1 = new F_TelaPrincipal(nome);
                            f1.Show();
                            this.Hide();
                        }

                        else
                        {
                            MessageBox.Show("Login ou senha incorretos! Tente novamente!");
                        }
                    }
                }
            }
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            acessarSistema();
        }

        private void btnEncerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void chkExibir_CheckedChanged(object sender, EventArgs e)
        {
            txtSenha.UseSystemPasswordChar = !chkExibir.Checked;
        }
    }
}