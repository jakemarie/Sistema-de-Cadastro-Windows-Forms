using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaCadastro
{
    public partial class Form1 : Form
    {
        List<Pessoa> pessoas;
        public Form1()
        {
            InitializeComponent();

            pessoas = new List<Pessoa>();

            comboEC.Items.Add("Solteiro");
            comboEC.Items.Add("Casado");
            comboEC.Items.Add("Viuvo");
            comboEC.Items.Add("Separado");

            comboEC.SelectedIndex = 0;

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            int index = -1;
            foreach (Pessoa pessoa in pessoas) 
            {
                if (pessoa.nome == txtNomebox.Text) 
                {
                    index = pessoas.IndexOf(pessoa);
                }
            }

            if (txtNomebox.Text == "") 
            {
                MessageBox.Show("Preencha o campo Nome.");
                txtNomebox.Focus();
                return;
            }

            if (txtTelefone.Text == "(  )           ")
            {
                MessageBox.Show("Preencha o campo Telefone.");
                txtTelefone.Focus();
                return ;
            }

            char sexo;
            if (radioM.Checked)
            {
                sexo = 'M';
            }
            else if (radioF.Checked)
            {
                sexo = 'F';
            }
            else
            {
                sexo = 'O';
            }

            Pessoa p = new Pessoa();
            p.nome = txtNomebox.Text;
            p.datadeNascimento = txtData.Text;
            p.telefone = txtTelefone.Text;
            p.estadoSivil = comboEC.SelectedItem.ToString();
            p.casaPropria = checcasa.Checked;
            p.veiculo = checkveiculo.Checked;
            p.sexo = sexo;

            if (index < 0)
            {
                pessoas.Add(p);
            }
            else 
            {
                pessoas[index] = p;
            }

            btnLimpar_Click(btnLimpar, EventArgs.Empty);
            listar();
        }


        private void btnExcluir_Click(object sender, EventArgs e)
        {
            int indice = Lista.SelectedIndex;
            pessoas.RemoveAt(indice);
            listar();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtNomebox.Text = "";
            txtData.Text = "";
            comboEC.SelectedIndex = 0;
            txtTelefone.Text = "";
            checcasa.Checked = false;
            checkveiculo.Checked = false;
            radioF.Checked = false;
            radioM.Checked = true;
            txtNomebox.Focus(); 
            
        }

        private void listar() 
        {
            Lista.Items.Clear();
            foreach (Pessoa p in pessoas) 
            {
                Lista.Items.Add(p.nome);
            }
        }

        private void radioM_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void lista_MouseDoubleClik(object sender, EventArgs e)
        {
            int indice = Lista.SelectedIndex;
            Pessoa p = pessoas[indice];

            txtNomebox.Text = p.nome;
            txtData.Text = p.datadeNascimento;
            comboEC.SelectedItem = p.estadoSivil;
            txtTelefone.Text= p.telefone;
            checcasa.Checked = p.casaPropria;

            switch (p.sexo) 
            {
                case 'M':
                    radioM.Checked= true;
                    break;
                case 'F':
                    radioF.Checked = true;
                    break ;
                default:
                    break;
            }
        }


    }
}
