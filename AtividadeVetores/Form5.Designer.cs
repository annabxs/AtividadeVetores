namespace AtividadeVetores
{
    partial class frmexercicio1ve
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblvalores = new System.Windows.Forms.Label();
            this.txtvalores = new System.Windows.Forms.TextBox();
            this.lblresul = new System.Windows.Forms.Label();
            this.txtresul = new System.Windows.Forms.TextBox();
            this.txtdigit = new System.Windows.Forms.TextBox();
            this.lbldigit = new System.Windows.Forms.Label();
            this.btncalcular = new System.Windows.Forms.Button();
            this.btnlimpar = new System.Windows.Forms.Button();
            this.btnvoltar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblvalores
            // 
            this.lblvalores.AutoSize = true;
            this.lblvalores.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblvalores.Location = new System.Drawing.Point(97, 107);
            this.lblvalores.Name = "lblvalores";
            this.lblvalores.Size = new System.Drawing.Size(135, 20);
            this.lblvalores.TabIndex = 4;
            this.lblvalores.Text = "Digite até 15 valores:";
            this.lblvalores.Click += new System.EventHandler(this.lblvalores_Click);
            // 
            // txtvalores
            // 
            this.txtvalores.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtvalores.Location = new System.Drawing.Point(91, 131);
            this.txtvalores.Name = "txtvalores";
            this.txtvalores.Size = new System.Drawing.Size(213, 26);
            this.txtvalores.TabIndex = 8;
            // 
            // lblresul
            // 
            this.lblresul.AutoSize = true;
            this.lblresul.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblresul.Location = new System.Drawing.Point(394, 104);
            this.lblresul.Name = "lblresul";
            this.lblresul.Size = new System.Drawing.Size(198, 20);
            this.lblresul.TabIndex = 9;
            this.lblresul.Text = "O quadrado de cada número é:";
            // 
            // txtresul
            // 
            this.txtresul.Location = new System.Drawing.Point(398, 131);
            this.txtresul.Multiline = true;
            this.txtresul.Name = "txtresul";
            this.txtresul.ReadOnly = true;
            this.txtresul.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtresul.Size = new System.Drawing.Size(220, 108);
            this.txtresul.TabIndex = 10;
            // 
            // txtdigit
            // 
            this.txtdigit.Location = new System.Drawing.Point(398, 291);
            this.txtdigit.Multiline = true;
            this.txtdigit.Name = "txtdigit";
            this.txtdigit.ReadOnly = true;
            this.txtdigit.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtdigit.Size = new System.Drawing.Size(220, 101);
            this.txtdigit.TabIndex = 11;
            // 
            // lbldigit
            // 
            this.lbldigit.AutoSize = true;
            this.lbldigit.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldigit.Location = new System.Drawing.Point(405, 258);
            this.lbldigit.Name = "lbldigit";
            this.lbldigit.Size = new System.Drawing.Size(171, 20);
            this.lbldigit.TabIndex = 12;
            this.lbldigit.Text = "Os valores digitados eram:";
            // 
            // btncalcular
            // 
            this.btncalcular.Location = new System.Drawing.Point(140, 197);
            this.btncalcular.Name = "btncalcular";
            this.btncalcular.Size = new System.Drawing.Size(101, 42);
            this.btncalcular.TabIndex = 13;
            this.btncalcular.Text = "Calcular";
            this.btncalcular.UseVisualStyleBackColor = true;
            this.btncalcular.Click += new System.EventHandler(this.btncalcular_Click);
            // 
            // btnlimpar
            // 
            this.btnlimpar.Location = new System.Drawing.Point(140, 245);
            this.btnlimpar.Name = "btnlimpar";
            this.btnlimpar.Size = new System.Drawing.Size(101, 40);
            this.btnlimpar.TabIndex = 14;
            this.btnlimpar.Text = "Limpar";
            this.btnlimpar.UseVisualStyleBackColor = true;
            this.btnlimpar.Click += new System.EventHandler(this.btnlimpar_Click);
            // 
            // btnvoltar
            // 
            this.btnvoltar.Location = new System.Drawing.Point(140, 291);
            this.btnvoltar.Name = "btnvoltar";
            this.btnvoltar.Size = new System.Drawing.Size(101, 38);
            this.btnvoltar.TabIndex = 15;
            this.btnvoltar.Text = "Voltar";
            this.btnvoltar.UseVisualStyleBackColor = true;
            this.btnvoltar.Click += new System.EventHandler(this.btnvoltar_Click);
            // 
            // frmexercicio1ve
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnvoltar);
            this.Controls.Add(this.btnlimpar);
            this.Controls.Add(this.btncalcular);
            this.Controls.Add(this.lbldigit);
            this.Controls.Add(this.txtdigit);
            this.Controls.Add(this.txtresul);
            this.Controls.Add(this.lblresul);
            this.Controls.Add(this.txtvalores);
            this.Controls.Add(this.lblvalores);
            this.Name = "frmexercicio1ve";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Exercício 1 - Vetores";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblvalores;
        private System.Windows.Forms.TextBox txtvalores;
        private System.Windows.Forms.Label lblresul;
        private System.Windows.Forms.TextBox txtresul;
        private System.Windows.Forms.TextBox txtdigit;
        private System.Windows.Forms.Label lbldigit;
        private System.Windows.Forms.Button btncalcular;
        private System.Windows.Forms.Button btnlimpar;
        private System.Windows.Forms.Button btnvoltar;
    }
}