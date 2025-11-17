using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace atividadeCadastroEndereco
{
    public partial class F_TelaPrincipal : Form
    {
        public F_TelaPrincipal(string nome)
        {
            InitializeComponent();
            lblNome.Text = nome;
        }

        private void btnEncerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            F_TelaCadastro f1 = new F_TelaCadastro(lblNome.Text);
            f1.Show();
            this.Hide();
        }
    }
}
