namespace Calculadora
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtResultado = new TextBox();
            label1 = new Label();
            btnZero = new Button();
            btnUm = new Button();
            btnDois = new Button();
            btnTres = new Button();
            btnQuatro = new Button();
            btnCinco = new Button();
            btnSeis = new Button();
            btnSete = new Button();
            btnOito = new Button();
            btnNove = new Button();
            btnVirgula = new Button();
            btnIgual = new Button();
            btnAdicao = new Button();
            btnSubtracao = new Button();
            btnMultiplicacao = new Button();
            btnDivisao = new Button();
            btnLimpeza = new Button();
            btnPorcentagem = new Button();
            btnInverte = new Button();
            btnRaizQuadrada = new Button();
            btnPotencia = new Button();
            SuspendLayout();
            // 
            // txtResultado
            // 
            txtResultado.Font = new Font("Segoe UI", 15F);
            txtResultado.Location = new Point(12, 15);
            txtResultado.Multiline = true;
            txtResultado.Name = "txtResultado";
            txtResultado.Size = new Size(246, 32);
            txtResultado.TabIndex = 0;
            txtResultado.TextAlign = HorizontalAlignment.Right;
            txtResultado.KeyPress += txtResultado_KeyPress;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(17, 16);
            label1.Name = "label1";
            label1.Size = new Size(0, 28);
            label1.TabIndex = 1;
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // btnZero
            // 
            btnZero.Location = new Point(75, 341);
            btnZero.Name = "btnZero";
            btnZero.Size = new Size(57, 55);
            btnZero.TabIndex = 2;
            btnZero.Text = "0";
            btnZero.UseVisualStyleBackColor = true;
            btnZero.Click += btnZero_Click;
            // 
            // btnUm
            // 
            btnUm.Location = new Point(12, 280);
            btnUm.Name = "btnUm";
            btnUm.Size = new Size(57, 55);
            btnUm.TabIndex = 3;
            btnUm.Text = "1";
            btnUm.UseVisualStyleBackColor = true;
            btnUm.Click += btnUm_Click;
            // 
            // btnDois
            // 
            btnDois.Location = new Point(75, 280);
            btnDois.Name = "btnDois";
            btnDois.Size = new Size(57, 55);
            btnDois.TabIndex = 4;
            btnDois.Text = "2";
            btnDois.UseVisualStyleBackColor = true;
            btnDois.Click += btnDois_Click;
            // 
            // btnTres
            // 
            btnTres.Location = new Point(138, 280);
            btnTres.Name = "btnTres";
            btnTres.Size = new Size(57, 55);
            btnTres.TabIndex = 5;
            btnTres.Text = "3";
            btnTres.UseVisualStyleBackColor = true;
            btnTres.Click += btnTres_Click;
            // 
            // btnQuatro
            // 
            btnQuatro.Location = new Point(12, 219);
            btnQuatro.Name = "btnQuatro";
            btnQuatro.Size = new Size(57, 55);
            btnQuatro.TabIndex = 6;
            btnQuatro.Text = "4";
            btnQuatro.UseVisualStyleBackColor = true;
            btnQuatro.Click += btnQuatro_Click;
            // 
            // btnCinco
            // 
            btnCinco.Font = new Font("Segoe UI", 9F);
            btnCinco.Location = new Point(75, 219);
            btnCinco.Name = "btnCinco";
            btnCinco.Size = new Size(57, 55);
            btnCinco.TabIndex = 7;
            btnCinco.Text = "5";
            btnCinco.UseVisualStyleBackColor = true;
            btnCinco.Click += btnCinco_Click;
            // 
            // btnSeis
            // 
            btnSeis.Location = new Point(138, 219);
            btnSeis.Name = "btnSeis";
            btnSeis.Size = new Size(57, 55);
            btnSeis.TabIndex = 8;
            btnSeis.Text = "6";
            btnSeis.UseVisualStyleBackColor = true;
            btnSeis.Click += btnSeis_Click;
            // 
            // btnSete
            // 
            btnSete.Location = new Point(12, 158);
            btnSete.Name = "btnSete";
            btnSete.Size = new Size(57, 55);
            btnSete.TabIndex = 9;
            btnSete.Text = "7";
            btnSete.UseVisualStyleBackColor = true;
            btnSete.Click += btnSete_Click;
            // 
            // btnOito
            // 
            btnOito.Location = new Point(75, 158);
            btnOito.Name = "btnOito";
            btnOito.Size = new Size(57, 55);
            btnOito.TabIndex = 10;
            btnOito.Text = "8";
            btnOito.UseVisualStyleBackColor = true;
            btnOito.Click += btnOito_Click;
            // 
            // btnNove
            // 
            btnNove.Location = new Point(138, 158);
            btnNove.Name = "btnNove";
            btnNove.Size = new Size(57, 55);
            btnNove.TabIndex = 11;
            btnNove.Text = "9";
            btnNove.UseVisualStyleBackColor = true;
            btnNove.Click += btnNove_Click;
            // 
            // btnVirgula
            // 
            btnVirgula.Location = new Point(138, 341);
            btnVirgula.Name = "btnVirgula";
            btnVirgula.Size = new Size(57, 55);
            btnVirgula.TabIndex = 12;
            btnVirgula.Text = ",";
            btnVirgula.UseVisualStyleBackColor = true;
            btnVirgula.Click += btnVirgula_Click;
            // 
            // btnIgual
            // 
            btnIgual.Location = new Point(201, 341);
            btnIgual.Name = "btnIgual";
            btnIgual.Size = new Size(57, 55);
            btnIgual.TabIndex = 13;
            btnIgual.Text = "=";
            btnIgual.UseVisualStyleBackColor = true;
            btnIgual.Click += btnIgual_Click;
            // 
            // btnAdicao
            // 
            btnAdicao.Location = new Point(201, 280);
            btnAdicao.Name = "btnAdicao";
            btnAdicao.Size = new Size(57, 55);
            btnAdicao.TabIndex = 14;
            btnAdicao.Text = "+";
            btnAdicao.UseVisualStyleBackColor = true;
            btnAdicao.Click += btnAdicao_Click;
            // 
            // btnSubtracao
            // 
            btnSubtracao.Location = new Point(201, 219);
            btnSubtracao.Name = "btnSubtracao";
            btnSubtracao.Size = new Size(57, 55);
            btnSubtracao.TabIndex = 15;
            btnSubtracao.Text = "-";
            btnSubtracao.UseVisualStyleBackColor = true;
            btnSubtracao.Click += btnSubtracao_Click;
            // 
            // btnMultiplicacao
            // 
            btnMultiplicacao.Location = new Point(201, 158);
            btnMultiplicacao.Name = "btnMultiplicacao";
            btnMultiplicacao.Size = new Size(57, 55);
            btnMultiplicacao.TabIndex = 16;
            btnMultiplicacao.Text = "*";
            btnMultiplicacao.UseVisualStyleBackColor = true;
            btnMultiplicacao.Click += btnMultiplicacao_Click;
            // 
            // btnDivisao
            // 
            btnDivisao.Location = new Point(201, 97);
            btnDivisao.Name = "btnDivisao";
            btnDivisao.Size = new Size(57, 55);
            btnDivisao.TabIndex = 17;
            btnDivisao.Text = "/";
            btnDivisao.UseVisualStyleBackColor = true;
            btnDivisao.Click += btnDivisao_Click;
            // 
            // btnLimpeza
            // 
            btnLimpeza.Location = new Point(201, 57);
            btnLimpeza.Name = "btnLimpeza";
            btnLimpeza.Size = new Size(57, 34);
            btnLimpeza.TabIndex = 18;
            btnLimpeza.Text = "C";
            btnLimpeza.UseVisualStyleBackColor = true;
            btnLimpeza.Click += btnLimpeza_Click;
            // 
            // btnPorcentagem
            // 
            btnPorcentagem.Location = new Point(138, 97);
            btnPorcentagem.Name = "btnPorcentagem";
            btnPorcentagem.Size = new Size(57, 55);
            btnPorcentagem.TabIndex = 19;
            btnPorcentagem.Text = "%";
            btnPorcentagem.UseVisualStyleBackColor = true;
            btnPorcentagem.Click += btnPorcentagem_Click;
            // 
            // btnInverte
            // 
            btnInverte.Location = new Point(12, 341);
            btnInverte.Name = "btnInverte";
            btnInverte.Size = new Size(57, 55);
            btnInverte.TabIndex = 20;
            btnInverte.Text = "+/-";
            btnInverte.UseVisualStyleBackColor = true;
            btnInverte.Click += btnInverte_Click;
            // 
            // btnRaizQuadrada
            // 
            btnRaizQuadrada.Location = new Point(75, 97);
            btnRaizQuadrada.Name = "btnRaizQuadrada";
            btnRaizQuadrada.Size = new Size(57, 55);
            btnRaizQuadrada.TabIndex = 21;
            btnRaizQuadrada.Text = "√";
            btnRaizQuadrada.UseVisualStyleBackColor = true;
            btnRaizQuadrada.Click += btnRaizQuadrada_Click;
            // 
            // btnPotencia
            // 
            btnPotencia.Location = new Point(12, 97);
            btnPotencia.Name = "btnPotencia";
            btnPotencia.Size = new Size(57, 55);
            btnPotencia.TabIndex = 22;
            btnPotencia.Text = "^";
            btnPotencia.UseVisualStyleBackColor = true;
            btnPotencia.Click += btnPotencia_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(279, 401);
            Controls.Add(btnPotencia);
            Controls.Add(btnRaizQuadrada);
            Controls.Add(btnInverte);
            Controls.Add(btnPorcentagem);
            Controls.Add(btnLimpeza);
            Controls.Add(btnDivisao);
            Controls.Add(btnMultiplicacao);
            Controls.Add(btnSubtracao);
            Controls.Add(btnAdicao);
            Controls.Add(btnIgual);
            Controls.Add(btnVirgula);
            Controls.Add(btnNove);
            Controls.Add(btnOito);
            Controls.Add(btnSete);
            Controls.Add(btnSeis);
            Controls.Add(btnCinco);
            Controls.Add(btnQuatro);
            Controls.Add(btnTres);
            Controls.Add(btnDois);
            Controls.Add(btnUm);
            Controls.Add(btnZero);
            Controls.Add(label1);
            Controls.Add(txtResultado);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Calculadora";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtResultado;
        private Label label1;
        private Button btnZero;
        private Button btnUm;
        private Button btnDois;
        private Button btnTres;
        private Button btnQuatro;
        private Button btnCinco;
        private Button btnSeis;
        private Button btnSete;
        private Button btnOito;
        private Button btnNove;
        private Button btnVirgula;
        private Button btnIgual;
        private Button btnAdicao;
        private Button btnSubtracao;
        private Button btnMultiplicacao;
        private Button btnDivisao;
        private Button btnLimpeza;
        private Button btnPorcentagem;
        private Button btnInverte;
        private Button btnRaizQuadrada;
        private Button btnPotencia;
    }
}
