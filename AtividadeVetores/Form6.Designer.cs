namespace AtividadeVetores
{
    partial class frmexercicio2ve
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
            this.lblnega = new System.Windows.Forms.Label();
            this.txtnega = new System.Windows.Forms.TextBox();
            this.lbldigit = new System.Windows.Forms.Label();
            this.txtdigit = new System.Windows.Forms.TextBox();
            this.btncalcular = new System.Windows.Forms.Button();
            this.btnlimpar = new System.Windows.Forms.Button();
            this.btnvoltar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblvalores
            // 
            this.lblvalores.AutoSize = true;
            this.lblvalores.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblvalores.Location = new System.Drawing.Point(66, 103);
            this.lblvalores.Name = "lblvalores";
            this.lblvalores.Size = new System.Drawing.Size(171, 20);
            this.lblvalores.TabIndex = 13;
            this.lblvalores.Text = "Digite 10 valores positivos:";
            // 
            // txtvalores
            // 
            this.txtvalores.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtvalores.Location = new System.Drawing.Point(70, 130);
            this.txtvalores.Name = "txtvalores";
            this.txtvalores.Size = new System.Drawing.Size(268, 26);
            this.txtvalores.TabIndex = 14;
            // 
            // lblnega
            // 
            this.lblnega.AutoSize = true;
            this.lblnega.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblnega.Location = new System.Drawing.Point(468, 69);
            this.lblnega.Name = "lblnega";
            this.lblnega.Size = new System.Drawing.Size(121, 20);
            this.lblnega.TabIndex = 15;
            this.lblnega.Text = "Valores negativos:";
            // 
            // txtnega
            // 
            this.txtnega.Location = new System.Drawing.Point(462, 96);
            this.txtnega.Multiline = true;
            this.txtnega.Name = "txtnega";
            this.txtnega.ReadOnly = true;
            this.txtnega.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtnega.Size = new System.Drawing.Size(220, 134);
            this.txtnega.TabIndex = 16;
            // 
            // lbldigit
            // 
            this.lbldigit.AutoSize = true;
            this.lbldigit.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldigit.Location = new System.Drawing.Point(468, 233);
            this.lbldigit.Name = "lbldigit";
            this.lbldigit.Size = new System.Drawing.Size(118, 20);
            this.lbldigit.TabIndex = 17;
            this.lbldigit.Text = "Valores digitados:";
            // 
            // txtdigit
            // 
            this.txtdigit.Location = new System.Drawing.Point(462, 256);
            this.txtdigit.Multiline = true;
            this.txtdigit.Name = "txtdigit";
            this.txtdigit.ReadOnly = true;
            this.txtdigit.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtdigit.Size = new System.Drawing.Size(220, 144);
            this.txtdigit.TabIndex = 18;
            // 
            // btncalcular
            // 
            this.btncalcular.Location = new System.Drawing.Point(137, 209);
            this.btncalcular.Name = "btncalcular";
            this.btncalcular.Size = new System.Drawing.Size(107, 40);
            this.btncalcular.TabIndex = 19;
            this.btncalcular.Text = "Calcular";
            this.btncalcular.UseVisualStyleBackColor = true;
            this.btncalcular.Click += new System.EventHandler(this.btncalcular_Click);
            // 
            // btnlimpar
            // 
            this.btnlimpar.Location = new System.Drawing.Point(137, 255);
            this.btnlimpar.Name = "btnlimpar";
            this.btnlimpar.Size = new System.Drawing.Size(107, 42);
            this.btnlimpar.TabIndex = 20;
            this.btnlimpar.Text = "Limpar";
            this.btnlimpar.UseVisualStyleBackColor = true;
            this.btnlimpar.Click += new System.EventHandler(this.btnlimpar_Click);
            // 
            // btnvoltar
            // 
            this.btnvoltar.Location = new System.Drawing.Point(137, 303);
            this.btnvoltar.Name = "btnvoltar";
            this.btnvoltar.Size = new System.Drawing.Size(107, 39);
            this.btnvoltar.TabIndex = 21;
            this.btnvoltar.Text = "Voltar";
            this.btnvoltar.UseVisualStyleBackColor = true;
            this.btnvoltar.Click += new System.EventHandler(this.btnvoltar_Click);
            // 
            // frmexercicio2ve
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnvoltar);
            this.Controls.Add(this.btnlimpar);
            this.Controls.Add(this.btncalcular);
            this.Controls.Add(this.txtdigit);
            this.Controls.Add(this.lbldigit);
            this.Controls.Add(this.txtnega);
            this.Controls.Add(this.lblnega);
            this.Controls.Add(this.txtvalores);
            this.Controls.Add(this.lblvalores);
            this.Name = "frmexercicio2ve";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Exercício 2 - Vetores";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblvalores;
        private System.Windows.Forms.TextBox txtvalores;
        private System.Windows.Forms.Label lblnega;
        private System.Windows.Forms.TextBox txtnega;
        private System.Windows.Forms.Label lbldigit;
        private System.Windows.Forms.TextBox txtdigit;
        private System.Windows.Forms.Button btncalcular;
        private System.Windows.Forms.Button btnlimpar;
        private System.Windows.Forms.Button btnvoltar;
    }
}