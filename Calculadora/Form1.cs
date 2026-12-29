using System.Runtime.InteropServices;


namespace Calculadora
{
    public partial class Form1 : Form
    {
        //Variaveis -- melhorar elas e colocar todas em decimal
        private decimal Resultado { get; set; }
        private decimal Valor { get; set; }
        private double ValorD { get; set; }
        private double ResultadoD { get; set; }
        private bool Operacoes { get; set; }
        private Operacao OperacaoSelecionada { get; set; }

        //operações
        enum Operacao
        {
            Nenhum,
            Adicao,
            Subtracao,
            Multiplicacao,
            Divisão,
            Porcentagem,
            Potencia
        }

        public Form1()
        {
            InitializeComponent();
        }

        //Botões dos números
        private void btnZero_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "0";
        }

        private void btnUm_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "1";
        }

        private void btnDois_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "2";
        }

        private void btnTres_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "3";
        }

        private void btnQuatro_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "4";
        }

        private void btnCinco_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "5";
        }

        private void btnSeis_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "6";
        }

        private void btnSete_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "7";
        }

        private void btnOito_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "8";
        }

        private void btnNove_Click(object sender, EventArgs e)
        {
            txtResultado.Text += "9";
        }

        //Botão da virgula, ajustado para não permitir colocar somente ela e também retirado a possibilidade
        private void btnVirgula_Click(object sender, EventArgs e)
        {
            if (txtResultado.Text == "")
            {
                txtResultado.Text = "0,";
            }
            else if (!txtResultado.Text.Contains(','))
            {
                txtResultado.Text += ",";
            }
        }

        //permite digitar somente números e apagar com o backspace
        private void txtResultado_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8)
                e.Handled = true;
        }

        //agora está limpando e resetando - ajustar mais
        private void btnLimpeza_Click(object sender, EventArgs e)
        {
            txtResultado.Clear();
            label1.Text = "";
            Valor = 0;
            Resultado = 0;
            ValorD = 0;
            ResultadoD = 0;
            OperacaoSelecionada = Operacao.Nenhum;
        }

        //Botões das operações
        private void btnAdicao_Click(object sender, EventArgs e)
        {
            if (txtResultado.Text == "")
            {
                MessageBox.Show("Não a nenhum número na tela");
                return;
            }
            OperacaoSelecionada = Operacao.Adicao;
            Valor = Convert.ToDecimal(txtResultado.Text);
            txtResultado.Text = "";
            label1.Text = "+";

        }

        private void btnSubtracao_Click(object sender, EventArgs e)
        {
            if (txtResultado.Text == "")
            {
                MessageBox.Show("Não a nenhum número na tela");
                return;
            }
            OperacaoSelecionada = Operacao.Subtracao;
            Valor = Convert.ToDecimal(txtResultado.Text);
            txtResultado.Text = "";
            label1.Text = "-";
        }

        private void btnMultiplicacao_Click(object sender, EventArgs e)
        {
            if (txtResultado.Text == "")
            {
                MessageBox.Show("Não a nenhum número na tela");
                return;
            }
            OperacaoSelecionada = Operacao.Multiplicacao;
            Valor = Convert.ToDecimal(txtResultado.Text);
            txtResultado.Text = "";
            label1.Text = "*";
        }

        private void btnDivisao_Click(object sender, EventArgs e)
        {
            if (txtResultado.Text == "")
            {
                MessageBox.Show("Não a nenhum número na tela");
                return;
            }
            OperacaoSelecionada = Operacao.Divisão;
            Valor = Convert.ToDecimal(txtResultado.Text);
            txtResultado.Text = "";
            label1.Text = "/";
        }
        private void btnInverte_Click(object sender, EventArgs e)
        {
            if (txtResultado.Text == "")
            {
                MessageBox.Show("Não a nenhum número na tela");
                return;
            }
            txtResultado.Text = Convert.ToString(Convert.ToDouble(txtResultado.Text) * -1);            
        }
        private void btnPorcentagem_Click(object sender, EventArgs e)
        {
            if (txtResultado.Text == "")
            {
                MessageBox.Show("Não a nenhum número na tela");
                return;
            }
            OperacaoSelecionada = Operacao.Porcentagem;
            Valor = Convert.ToDecimal(txtResultado.Text);
            txtResultado.Text = "";
            label1.Text = "%";
        }
        private void btnRaizQuadrada_Click(object sender, EventArgs e)
        {
            if (txtResultado.Text == "")
            {
                MessageBox.Show("Não a nenhum número na tela");
                return;
            }
            ValorD = Convert.ToDouble(txtResultado.Text);
            if (ValorD < 0)
            {
                MessageBox.Show("Não é possível calcular a raiz quadrada de um número negativo.");
                return;
            }
            ResultadoD = (Double)Math.Sqrt(ValorD);
            txtResultado.Text = Convert.ToString(ResultadoD);
            label1.Text = "√";
        }

        private void btnPotencia_Click(object sender, EventArgs e)
        {
            if (txtResultado.Text == "")
            {
                MessageBox.Show("Não a nenhum número na tela");
                return;
            }
            OperacaoSelecionada = Operacao.Potencia;
            ValorD = Convert.ToDouble(txtResultado.Text);
            txtResultado.Text = "";
            label1.Text = "^";
        }
        //fim das operações


        //Botão de igual, melhorar e colocar operação sequencial.
        private void btnIgual_Click(object sender, EventArgs e)
        {
            
            switch (OperacaoSelecionada)
            {
                case Operacao.Nenhum:
                    break;
                case Operacao.Adicao:
                    Resultado = Valor + Convert.ToDecimal(txtResultado.Text);
                    break;
                case Operacao.Subtracao:
                    Resultado = Valor - Convert.ToDecimal(txtResultado.Text);
                    break;
                case Operacao.Multiplicacao:
                    Resultado = Valor * Convert.ToDecimal(txtResultado.Text);
                    break;
                case Operacao.Divisão:
                    if (Convert.ToDouble(txtResultado.Text) == 0)
                    {
                        MessageBox.Show("Divisão não é possível");
                        txtResultado.Text = "";
                        label1.Text = "";
                        return;
                    }
                    Resultado = Valor / Convert.ToDecimal(txtResultado.Text);
                    break;
                case Operacao.Porcentagem:
                    Resultado = Valor * Convert.ToDecimal(txtResultado.Text) / 100;
                    break;
                case Operacao.Potencia:
                    ResultadoD = Math.Pow(ValorD, Convert.ToDouble(txtResultado.Text));
                    txtResultado.Text = Convert.ToString(ResultadoD);
                    label1.Text = "=";
                    return;
            }
            
            txtResultado.Text = Convert.ToString(Resultado);
            label1.Text = "=";
        }
        
    }

}
