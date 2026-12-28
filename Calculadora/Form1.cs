using System.Runtime.InteropServices;


namespace Calculadora
{
    public partial class Form1 : Form
    {
        private double Resultado { get; set; }
        private double Valor { get; set; }
        private Operacao OperacaoSelecionada { get; set; }

        enum Operacao
        {
            Adicao,
            Subtracao,
            Multiplicacao,
            Divisão,
            Porcentagem
        }

        public Form1()
        {
            InitializeComponent();
        }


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

        private void btnVirgula_Click(object sender, EventArgs e)
        {
            if (!txtResultado.Text.Contains(','))
            {
                txtResultado.Text += ",";
            }
        }

        private void txtResultado_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8)
                e.Handled = true;
        }

        private void btnLimpeza_Click(object sender, EventArgs e)
        {
            txtResultado.Clear();
            label1.Text = "";
        }

        private void btnAdicao_Click(object sender, EventArgs e)
        {
            if (txtResultado.Text == "")
            {
                MessageBox.Show("Não a nenhum número na tela");
                return;
            }           
            
            OperacaoSelecionada = Operacao.Adicao;
            Valor = Convert.ToDouble(txtResultado.Text);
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
            Valor = Convert.ToDouble(txtResultado.Text);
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
            Valor = Convert.ToDouble(txtResultado.Text);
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
            Valor = Convert.ToDouble(txtResultado.Text);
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
            if (txtResultado.Text != "")
            {
                txtResultado.Text = Convert.ToString(Convert.ToDouble(txtResultado.Text) * -1
                );
            }
        }
        private void btnPorcentagem_Click(object sender, EventArgs e)
        {
            if (txtResultado.Text == "")
            {
                MessageBox.Show("Não a nenhum número na tela");
                return;
            }
            OperacaoSelecionada = Operacao.Porcentagem;
            Valor = Convert.ToDouble(txtResultado.Text);
            txtResultado.Text = "";
            label1.Text = "%";
        }

        private void btnIgual_Click(object sender, EventArgs e)
        {
            switch (OperacaoSelecionada)
            {
                case Operacao.Adicao:                    
                    Resultado = Valor + Convert.ToDouble(txtResultado.Text);
                    break;
                case Operacao.Subtracao:
                    Resultado = Valor - Convert.ToDouble(txtResultado.Text);
                    break;
                case Operacao.Multiplicacao:
                    Resultado = Valor * Convert.ToDouble(txtResultado.Text);
                    break;
                case Operacao.Divisão:
                    if (Convert.ToDouble(txtResultado.Text) == 0)
                    {
                        MessageBox.Show("Divisão não é possível");
                        txtResultado.Text = "";
                        label1.Text = "";
                        return;
                    }
                    Resultado = Valor / Convert.ToDouble(txtResultado.Text);
                    break;
                case Operacao.Porcentagem:
                    Resultado = Valor * Convert.ToDouble(txtResultado.Text) / 100;
                    break;
            }
            txtResultado.Text = Convert.ToString(Resultado);
            label1.Text = "=";
        }
                
    }

}
