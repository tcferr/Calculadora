namespace Calculadora
{
    public partial class Form1 : Form
    {
        //Variaveis -- melhorar elas e colocar todas em decimal
        private decimal Resultado { get; set; }
        private decimal Valor { get; set; }        
        private bool NovoNumero { get; set; }
        private bool AguardandoNumero { get; set; }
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

        //Metodo de inserir número
        private void InserirNumero(string numero)
        {
            if (NovoNumero)
            {
                txtResultado.Clear();

                if (OperacaoSelecionada == Operacao.Nenhum)
                    label1.Text = "";

                NovoNumero = false;
            }

            AguardandoNumero = false;

            if (txtResultado.Text == "0" && numero != ",")
            {
                txtResultado.Text = numero;
            }
            else
            {
                txtResultado.Text += numero;
            }
        }

        //Modificado para pegar a variavel inserir número 
        private void btnZero_Click(object sender, EventArgs e)
        {
            InserirNumero("0");
        }

        private void btnUm_Click(object sender, EventArgs e)
        {
            InserirNumero("1");
        }

        private void btnDois_Click(object sender, EventArgs e)
        {
            InserirNumero("2");
        }

        private void btnTres_Click(object sender, EventArgs e)
        {
            InserirNumero("3");
        }

        private void btnQuatro_Click(object sender, EventArgs e)
        {
            InserirNumero("4");
        }

        private void btnCinco_Click(object sender, EventArgs e)
        {
            InserirNumero("5");
        }

        private void btnSeis_Click(object sender, EventArgs e)
        {
            InserirNumero("6");
        }

        private void btnSete_Click(object sender, EventArgs e)
        {
            InserirNumero("7");
        }

        private void btnOito_Click(object sender, EventArgs e)
        {
            InserirNumero("8");
        }

        private void btnNove_Click(object sender, EventArgs e)
        {
            InserirNumero("9");
        }

        //Botão da virgula, ajustado para não permitir colocar somente ela
        private void InserirVirgula()
        {
            if (NovoNumero || txtResultado.Text == "")
            {
                InserirNumero("0,");
            }
            else if (!txtResultado.Text.Contains(','))
            {
                InserirNumero(",");
            }
        }
        private void btnVirgula_Click(object sender, EventArgs e)
        {
            InserirVirgula();
        }

        //Permissão parcial para digitar, falta implementar a opção de digito de operadores, está sendo possível digitar números somente.
        private void txtResultado_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar))
            {
                InserirNumero(e.KeyChar.ToString());
                e.Handled = true;
            }
            else if (e.KeyChar == ',')
            {
                InserirVirgula();
                e.Handled = true;
            }
            else if (!char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        //Melhorado o botão de limpeza
        private void btnLimpeza_Click(object sender, EventArgs e)
        {
            txtResultado.Text = "0";
            label1.Text = "";

            Valor = 0;
            Resultado = 0;

            NovoNumero = true;
            AguardandoNumero = false;

            OperacaoSelecionada = Operacao.Nenhum;
        }

        //Metodo para calcular e permitir ser possível realizar calculos sequencias. Só que não está tratando a logica matematica ajustar depois
        private bool Calcular()
        {
            if (!decimal.TryParse(txtResultado.Text, out decimal numero))
            {
                MessageBox.Show("Informe um número válido");
                return false;
            }

            string simbolo = "";

            try
            {
                switch (OperacaoSelecionada)
                {
                    case Operacao.Adicao:
                        Resultado = Valor + numero;
                        simbolo = "+";
                        break;

                    case Operacao.Subtracao:
                        Resultado = Valor - numero;
                        simbolo = "-";
                        break;

                    case Operacao.Multiplicacao:
                        Resultado = Valor * numero;
                        simbolo = "*";
                        break;

                    case Operacao.Divisão:
                        if (numero == 0)
                        {
                            MessageBox.Show("Não é possível dividir por zero");
                            return false;
                        }

                        Resultado = Valor / numero;
                        simbolo = "/";
                        break;

                    case Operacao.Porcentagem:
                        Resultado = Valor * numero / 100;
                        simbolo = "%";
                        break;

                    case Operacao.Potencia:
                        Resultado = (decimal)Math.Pow((double)Valor, (double)numero);
                        simbolo = "^";
                        break;

                    default:
                        return false;
                }
            }
            catch (OverflowException)
            {
                MessageBox.Show("Resultado inválido ou fora do limite");
                return false;
            }


            label1.Text = $"{Valor} {simbolo} {numero} =";
            txtResultado.Text = Resultado.ToString();

            Valor = Resultado;
            NovoNumero = true;

            return true;
        }

        //Metodo para selecionar operações para permitir contas consecutivas
        private void SelecionarOperacao(Operacao operacao, string simbolo)
        {
            //Permite trocar a operação antes de digitar o segundo número
            if (AguardandoNumero && OperacaoSelecionada != Operacao.Nenhum)
            {
                OperacaoSelecionada = operacao;
                label1.Text = $"{Valor} {simbolo}";
                return;
            }

            if (!decimal.TryParse(txtResultado.Text, out decimal numero))
            {
                MessageBox.Show("Informe um número válido");
                return;
            }

            //Realiza a opareação anterior
            if (OperacaoSelecionada != Operacao.Nenhum)
            {
                if (!Calcular())
                    return;
            }
            else
            {
                Valor = numero;
            }

            OperacaoSelecionada = operacao;

            label1.Text = $"{Valor} {simbolo}";
            txtResultado.Text = Valor.ToString();

            NovoNumero = true;
            AguardandoNumero = true;
        }

        //Botões das operações
        private void btnAdicao_Click(object sender, EventArgs e)
        {
            SelecionarOperacao(Operacao.Adicao, "+");
        }

        private void btnSubtracao_Click(object sender, EventArgs e)
        {
            SelecionarOperacao(Operacao.Subtracao, "-");
        }

        private void btnMultiplicacao_Click(object sender, EventArgs e)
        {
            SelecionarOperacao(Operacao.Multiplicacao, "*");
        }

        private void btnDivisao_Click(object sender, EventArgs e)
        {
            SelecionarOperacao(Operacao.Divisão, "/");
        }
        private void btnInverte_Click(object sender, EventArgs e)
        {
            if (AguardandoNumero)
                return;

            if (decimal.TryParse(txtResultado.Text, out decimal numero))
            {
                txtResultado.Text = (-numero).ToString();
            }
            else
            {
                MessageBox.Show("Informe um número válido!");
            }
        }
        private void btnPorcentagem_Click(object sender, EventArgs e)
        {
            SelecionarOperacao(Operacao.Porcentagem, "%");
        }
        //melhorado a forma da raiz quadrada e colocado um limite de casas decimais após a virgula.
        private void btnRaizQuadrada_Click(object sender, EventArgs e)
        {
            if (AguardandoNumero)
                return;

            if (!decimal.TryParse(txtResultado.Text, out decimal numero))
            {
                MessageBox.Show("Informe um número válido");
                return;
            }

            if (numero < 0)
            {
                MessageBox.Show("Não é possível calcular a raiz de um número negativo");
                return;
            }

            Resultado = Math.Round(
                (decimal)Math.Sqrt((double)numero), 4);

            txtResultado.Text = Resultado.ToString();

            if (OperacaoSelecionada == Operacao.Nenhum)
            {
                label1.Text = $"√({numero}) =";
                Valor = Resultado;
            }

            NovoNumero = true;
            AguardandoNumero = false;
        }

        private void btnPotencia_Click(object sender, EventArgs e)
        {
            SelecionarOperacao(Operacao.Potencia, "^");
        }
        //fim das operações
        

        //Botão de igual, feito melhorias para mostrar somente o que foi realizado no metodo de calculo
        private void btnIgual_Click(object sender, EventArgs e)
        {

            if (OperacaoSelecionada == Operacao.Nenhum || AguardandoNumero)
                return;

            if (Calcular())
            {
                OperacaoSelecionada = Operacao.Nenhum;
                NovoNumero = true;
                AguardandoNumero = false;
            }
        }
        
    }

}
