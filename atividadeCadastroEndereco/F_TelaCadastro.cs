using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Security.Cryptography;
using BCrypt.Net;

namespace atividadeCadastroEndereco
{
    public partial class F_TelaCadastro : Form
    {
        string linhaDB = "server=localhost;database=cadastro_usuarios;uid=root;pwd=''";
        string rua = "";
        string bairro = "";
        string cidade = "";
        string estado = "";
        string ddd = "";
        string cep = "";
        string nomeEnviado = "";
        public F_TelaCadastro(string nome)
        {
            nomeEnviado = nome;
            InitializeComponent();
        }

        /*private void cadastrarDadosPessoias()
        {
            string loginAdd = txtLogin.Text.Trim();
            string senhaAdd = txtSenha.Text.Trim();
            string nome = txtNome.Text.Trim();
            string cpf = mskCPF.Text.Trim();
            cep = mskCEP.Text;
            rua = txtRua.Text;
            bairro = txtBairro.Text;
            cidade = txtCidade.Text;
            estado = txtEstado.Text;
            ddd = txtDDD2.Text;

            //string hashSenha = criptografarSenhaMD5(senhaAdd);=

            string hashSenha = criptografarSenhaBcrypt(senhaAdd);

            using (MySqlConnection conexao = new MySqlConnection(linhaDB))
            {
                string sql = "INSERT INTO cliente (cpf, nome, login, senha) VALUES (@cpf, @nome, @login, @senha); " +
                    "INSERT INTO endereco(rua, bairro, cep, cidade, estado, ddd) VALUES(@rua, @bairro, @cep, @cidade, @estado, @ddd);";

                using (MySqlCommand cmd = new MySqlCommand(sql, conexao))
                {
                    cmd.Parameters.AddWithValue("@login", loginAdd);
                    cmd.Parameters.AddWithValue("@senha", hashSenha);
                    cmd.Parameters.AddWithValue("@nome", nome);
                    cmd.Parameters.AddWithValue("@cpf", cpf);
                    cmd.Parameters.AddWithValue("@rua", rua);
                    cmd.Parameters.AddWithValue("@bairro", bairro);
                    cmd.Parameters.AddWithValue("@cep", cep);
                    cmd.Parameters.AddWithValue("@cidade", cidade);
                    cmd.Parameters.AddWithValue("@estado", estado);
                    cmd.Parameters.AddWithValue("@ddd", ddd);

                    try
                    {
                        conexao.Open();
                        int resultado = cmd.ExecuteNonQuery();

                        if (resultado > 0)
                        {
                            MessageBox.Show("Cadastro efetuado!");
                        }

                        else
                        {
                            MessageBox.Show("Erro ao efetuar o cadastro!");
                        }
                    }

                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }*/

        private void registrar()
        {
            string loginCad = txtLogin.Text.Trim();
            string senhaCad = txtSenha.Text.Trim();
            string hashSenha = criptografarSenhaBcrypt(senhaCad);

            string nome = txtNome.Text;
            string cpf = mskCPF.Text;
            string rua = txtRua.Text;
            string bairro = txtBairro.Text;
            string cidade = txtCidade.Text;
            string estado = txtEstado.Text;
            string cep = mskCEP.Text.Trim();
            ddd = txtDDD2.Text;

            MySqlConnection conexao = new MySqlConnection(linhaDB);

            conexao.Open();

            try
            {
                using (var trans = conexao.BeginTransaction())
                {
                    var cmd = conexao.CreateCommand();
                    cmd.Transaction = trans;

                    cmd.CommandText = "INSERT INTO cliente (nome, cpf, login, senha) values (@nome, @cpf, @login, @senha);";
                    cmd.Parameters.AddWithValue("@nome", nome);
                    cmd.Parameters.AddWithValue("@cpf", cpf);
                    cmd.Parameters.AddWithValue("@login", loginCad);
                    cmd.Parameters.AddWithValue("@senha", hashSenha);
                    cmd.ExecuteNonQuery();


                    cmd = new MySqlCommand("SELECT LAST_INSERT_ID();", conexao, trans);
                    int novoIdCliente = Convert.ToInt32(cmd.ExecuteScalar());

                    cmd.CommandText = "INSERT INTO endereco (rua, bairro, cep, cidade, estado, ddd, id_cliente) values (@rua, @bairro, @cep, @cidade, @estado, @ddd, @id_cliente)";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@rua", rua);
                    cmd.Parameters.AddWithValue("@bairro", bairro);
                    cmd.Parameters.AddWithValue("@cidade", cidade);
                    cmd.Parameters.AddWithValue("@estado", estado);
                    cmd.Parameters.AddWithValue("@cep", cep);
                    cmd.Parameters.AddWithValue("@ddd", ddd);
                    cmd.Parameters.AddWithValue("@id_cliente", novoIdCliente);

                    cmd.ExecuteNonQuery();

                    trans.Commit();
                    MessageBox.Show("Cadastro Efetuado!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                {
                    if (ex.Message.Contains("PRIMARY"))
                    {
                        MessageBox.Show("CPF já Cadastrado");
                    }
                    else if (ex.Message.Contains("nome"))
                    {
                        MessageBox.Show("Login já existente");
                    }
                }
                else
                {
                    MessageBox.Show("Erro: " + ex.Message);
                }
            }
        }

        private void buscaCEP()
        {
            if (!int.TryParse(mskCEP.Text, out int cep))
            {
                MessageBox.Show("CEP Inválido");
                return;
            }

            BuscaCEP buscaCEP = BuscaCEP.Buscar(cep);

            if (buscaCEP != null)
            {
                txtRua.Text = buscaCEP.Rua;
                txtBairro.Text = buscaCEP.Bairro;
                txtCidade.Text = buscaCEP.Cidade;
                txtEstado.Text = buscaCEP.Estado;
                txtDDD2.Text = buscaCEP.Ddd;
            }

            else
            {
                limparCampos();
                MessageBox.Show("Erro ao buscar os dados!");
            }
        }

        public void limparCampos()
        {
            txtRua.Text = String.Empty;
            txtBairro.Text = String.Empty;
            txtCidade.Text = String.Empty;
            txtEstado.Text = String.Empty;
            txtDdd.Text = String.Empty;
        }

        private string criptografarSenhaBcrypt(string texto)
        {
            //string textoCriptografado = texto.Trim();

            //textoCriptografado = BCrypt.Net.BCrypt.HashPassword(texto);
            return BCrypt.Net.BCrypt.HashPassword(texto.Trim());
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            buscaCEP();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            //cadastrarDadosPessoias();
            registrar();
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            F_TelaPrincipal f1 = new F_TelaPrincipal(nomeEnviado);
            f1.Show();
            this.Hide();
        }

        private void chkExibir_CheckedChanged(object sender, EventArgs e)
        {
            txtSenha.UseSystemPasswordChar = !chkExibir.Checked;
        }

        private void F_TelaCadastro_Load(object sender, EventArgs e)
        {

        }
    }
}
