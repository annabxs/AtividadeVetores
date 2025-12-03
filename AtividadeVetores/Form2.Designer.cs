namespace AtividadeVetores
{
    partial class frmexercicio1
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
            this.lblnum = new System.Windows.Forms.Label();
            this.txtnum = new System.Windows.Forms.TextBox();
            this.lbltabuada = new System.Windows.Forms.Label();
            this.btncalcwhile = new System.Windows.Forms.Button();
            this.btncalcdowhile = new System.Windows.Forms.Button();
            this.btncalcfor = new System.Windows.Forms.Button();
            this.btnlimpar = new System.Windows.Forms.Button();
            this.btnvoltar = new System.Windows.Forms.Button();
            this.txttabuada = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblnum
            // 
            this.lblnum.AutoSize = true;
            this.lblnum.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblnum.Location = new System.Drawing.Point(54, 143);
            this.lblnum.Name = "lblnum";
            this.lblnum.Size = new System.Drawing.Size(329, 20);
            this.lblnum.TabIndex = 0;
            this.lblnum.Text = "Digite um número de 1 a 9 para o cálculo da tabuada:";
            // 
            // txtnum
            // 
            this.txtnum.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtnum.Location = new System.Drawing.Point(58, 175);
            this.txtnum.Name = "txtnum";
            this.txtnum.Size = new System.Drawing.Size(100, 26);
            this.txtnum.TabIndex = 1;
            this.txtnum.TextChanged += new System.EventHandler(this.txtnum_TextChanged);
            // 
            // lbltabuada
            // 
            this.lbltabuada.AutoSize = true;
            this.lbltabuada.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltabuada.Location = new System.Drawing.Point(442, 143);
            this.lbltabuada.Name = "lbltabuada";
            this.lbltabuada.Size = new System.Drawing.Size(99, 20);
            this.lbltabuada.TabIndex = 2;
            this.lbltabuada.Text = "Sua tabuada é:";
            // 
            // btncalcwhile
            // 
            this.btncalcwhile.Font = new System.Drawing.Font("Arial Narrow", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncalcwhile.Location = new System.Drawing.Point(44, 328);
            this.btncalcwhile.Name = "btncalcwhile";
            this.btncalcwhile.Size = new System.Drawing.Size(92, 40);
            this.btncalcwhile.TabIndex = 3;
            this.btncalcwhile.Text = "Calcular  (Enquanto)";
            this.btncalcwhile.UseVisualStyleBackColor = true;
            this.btncalcwhile.Click += new System.EventHandler(this.btncalcwhile_Click);
            // 
            // btncalcdowhile
            // 
            this.btncalcdowhile.Font = new System.Drawing.Font("Arial Narrow", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncalcdowhile.Location = new System.Drawing.Point(152, 328);
            this.btncalcdowhile.Name = "btncalcdowhile";
            this.btncalcdowhile.Size = new System.Drawing.Size(113, 41);
            this.btncalcdowhile.TabIndex = 4;
            this.btncalcdowhile.Text = "Calcular (Faça...Enquanto)";
            this.btncalcdowhile.UseVisualStyleBackColor = true;
            this.btncalcdowhile.Click += new System.EventHandler(this.btncalcdowhile_Click);
            // 
            // btncalcfor
            // 
            this.btncalcfor.Font = new System.Drawing.Font("Arial Narrow", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncalcfor.Location = new System.Drawing.Point(281, 328);
            this.btncalcfor.Name = "btncalcfor";
            this.btncalcfor.Size = new System.Drawing.Size(82, 40);
            this.btncalcfor.TabIndex = 5;
            this.btncalcfor.Text = "Calcular (para)";
            this.btncalcfor.UseVisualStyleBackColor = true;
            this.btncalcfor.Click += new System.EventHandler(this.btncalcfor_Click);
            // 
            // btnlimpar
            // 
            this.btnlimpar.Font = new System.Drawing.Font("Arial Narrow", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnlimpar.Location = new System.Drawing.Point(419, 316);
            this.btnlimpar.Name = "btnlimpar";
            this.btnlimpar.Size = new System.Drawing.Size(75, 23);
            this.btnlimpar.TabIndex = 6;
            this.btnlimpar.Text = "Limpar";
            this.btnlimpar.UseVisualStyleBackColor = true;
            this.btnlimpar.Click += new System.EventHandler(this.btnlimpar_Click);
            // 
            // btnvoltar
            // 
            this.btnvoltar.Font = new System.Drawing.Font("Arial Narrow", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnvoltar.Location = new System.Drawing.Point(419, 354);
            this.btnvoltar.Name = "btnvoltar";
            this.btnvoltar.Size = new System.Drawing.Size(75, 23);
            this.btnvoltar.TabIndex = 7;
            this.btnvoltar.Text = "Voltar";
            this.btnvoltar.UseVisualStyleBackColor = true;
            this.btnvoltar.Click += new System.EventHandler(this.btnvoltar_Click);
            // 
            // txttabuada
            // 
            this.txttabuada.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttabuada.Location = new System.Drawing.Point(547, 143);
            this.txttabuada.Multiline = true;
            this.txttabuada.Name = "txttabuada";
            this.txttabuada.ReadOnly = true;
            this.txttabuada.Size = new System.Drawing.Size(160, 215);
            this.txttabuada.TabIndex = 8;
            // 
            // frmexercicio1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txttabuada);
            this.Controls.Add(this.btnvoltar);
            this.Controls.Add(this.btnlimpar);
            this.Controls.Add(this.btncalcfor);
            this.Controls.Add(this.btncalcdowhile);
            this.Controls.Add(this.btncalcwhile);
            this.Controls.Add(this.lbltabuada);
            this.Controls.Add(this.txtnum);
            this.Controls.Add(this.lblnum);
            this.Name = "frmexercicio1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Exercício 1 - Looping";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblnum;
        private System.Windows.Forms.TextBox txtnum;
        private System.Windows.Forms.Label lbltabuada;
        private System.Windows.Forms.Button btncalcwhile;
        private System.Windows.Forms.Button btncalcdowhile;
        private System.Windows.Forms.Button btncalcfor;
        private System.Windows.Forms.Button btnlimpar;
        private System.Windows.Forms.Button btnvoltar;
        private System.Windows.Forms.TextBox txttabuada;
    }
}