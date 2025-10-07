using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calculadoraSimples
{
    
    public partial class frmCalculadora : Form
    {
        
        private enum Operacao
        {
            adicao,
            subtracao,
            mutiplicacao,
            divisao
        }

        private Operacao operacaoSelecionada {  get; set; }

        public decimal resultado { get; set; }
        public decimal valor { get; set; }

        public frmCalculadora()
        {
            InitializeComponent();
        }

        private void btnVirgula_Click(object sender, EventArgs e)
        {
            if (!txtResultado.Text.Contains(",")) // validação para verificar se tem a vírgula
            txtResultado.Text += ",";
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "0";
        }

        private void btnIgual_Click(object sender, EventArgs e)
        {
            switch (operacaoSelecionada)
            {
                case Operacao.adicao:
                    resultado = valor + Convert.ToDecimal(txtResultado.Text);
                    break;
                case Operacao.subtracao:
                    resultado = valor - Convert.ToDecimal(txtResultado.Text);
                    break;
                case Operacao.mutiplicacao:
                    resultado = valor * Convert.ToDecimal(txtResultado.Text);
                    break;
                case Operacao.divisao:
                    resultado = valor / Convert.ToDecimal(txtResultado.Text);
                    break;
            }
            txtResultado.Text = Convert.ToString(resultado);
            lblOperacao.Text = "=";
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "1";
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "2";
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "3";
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "4";
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "5";
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "6";
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "7";
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "8";
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "9";
        }

        private void btnSoma_Click(object sender, EventArgs e)
        {
            operacaoSelecionada = Operacao.adicao;
            valor = Convert.ToDecimal(txtResultado.Text);
            txtResultado.Text = "";
            //chamar a Label para aparecer a opeção selecionada
            lblOperacao.Text = "+";
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtResultado.Text = "";
            lblOperacao.Text = "";
        }

        private void btnSubtracao_Click(object sender, EventArgs e)
        {
            operacaoSelecionada = Operacao.subtracao;
            valor = Convert.ToDecimal(txtResultado.Text);
            txtResultado.Text = "";
            lblOperacao.Text = "-";
        }

        private void btnMultiplicacao_Click(object sender, EventArgs e)
        {
            operacaoSelecionada = Operacao.mutiplicacao;
            valor = Convert.ToDecimal(txtResultado.Text);
            txtResultado.Text = "";
            lblOperacao.Text = "x";
        }

        private void btnDivisao_Click(object sender, EventArgs e)
        {
            operacaoSelecionada = Operacao.divisao;
            valor = Convert.ToDecimal(txtResultado.Text);
            txtResultado.Text = "";
            lblOperacao.Text = "/";
        }
    }
}
