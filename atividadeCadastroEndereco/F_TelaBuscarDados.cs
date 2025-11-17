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

namespace atividadeCadastroEndereco
{
    public partial class F_TelaBuscarDados : Form
    {
        string linhaDB = "server=localhost;database=cadastro_usuarios;uid=root;pwd=''";
        public F_TelaBuscarDados()
        {
            InitializeComponent();
            carregarDados();
        }

        private void carregarDados()
        {
            using(var conexao = new MySqlConnection(linhaDB))
            {
                string sql = "SELECT * FROM vendedor";
                var da = new MySqlDataAdapter(sql, conexao);
                var dt = new DataTable();
                da.Fill(dt);
                dtgDados2.DataSource = dt;
            }
        }

        private void buscarVendedor()
        {
            string nome = txtNome.Text.Trim();

            using (var conexao = new MySqlConnection(linhaDB))
            {
                if(txtNome.Text == "")
                {
                    MessageBox.Show("Procure por um nome!");
                }

                else
                {
                    string sql = "SELECT * FROM vendedor WHERE nome LIKE @nome";

                    var cmd = new MySqlCommand(sql, conexao);
                    cmd.Parameters.AddWithValue("@nome", $"%{nome}%");
                    var da = new MySqlDataAdapter(cmd);
                    var dt = new DataTable();
                    da.Fill(dt);
                    dtgDados2.DataSource = dt;
                }
                
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            buscarVendedor();
        }

        private void btnLimparBusca_Click(object sender, EventArgs e)
        {
            carregarDados();
        }
    }
}
