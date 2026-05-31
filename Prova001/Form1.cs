using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Prova001
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void buttonCompilar_Click(object sender, EventArgs e)
        {
            // Recebe a entrada do usuário
            string stringEntrada = textBoxEntrada.Text;

            // Limpa o log e o campo de entrada
            listBoxLog.Items.Clear();
            textBoxEntrada.Text = "";

            // Cria o autômato
            AutomatoFinitoDeterministico automato = new AutomatoFinitoDeterministico();

            // Executa o reconhecimento
            bool resultado = automato.Reconhecer(stringEntrada, listBoxLog);

            // Exibe o resultado
            if (resultado == true)
                label2.Text = "VARIÁVEL";
            else
                label2.Text = "NÃO É VARIÁVEL";

        }

        private void textBoxEntrada_TextChanged(object sender, EventArgs e)
        {

        }

        private void listBoxLog_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox_Click(object sender, EventArgs e)
        {

        }
    }
}
