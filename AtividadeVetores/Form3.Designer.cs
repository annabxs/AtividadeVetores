namespace AtividadeVetores
{
    partial class frmexercicio2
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
            this.lbltitulo = new System.Windows.Forms.Label();
            this.btncalcwhile = new System.Windows.Forms.Button();
            this.btncalcdowhile = new System.Windows.Forms.Button();
            this.btncalcfor = new System.Windows.Forms.Button();
            this.btnvoltar = new System.Windows.Forms.Button();
            this.btnlimpar = new System.Windows.Forms.Button();
            this.txtf = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lbltitulo
            // 
            this.lbltitulo.AutoSize = true;
            this.lbltitulo.Font = new System.Drawing.Font("Arial Narrow", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltitulo.Location = new System.Drawing.Point(146, 59);
            this.lbltitulo.Name = "lbltitulo";
            this.lbltitulo.Size = new System.Drawing.Size(440, 31);
            this.lbltitulo.TabIndex = 0;
            this.lbltitulo.Text = "Celsius em fahrenheit de 10 em 10, até 100.";
            this.lbltitulo.Click += new System.EventHandler(this.lbltitulo_Click);
            // 
            // btncalcwhile
            // 
            this.btncalcwhile.Font = new System.Drawing.Font("Arial Narrow", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncalcwhile.Location = new System.Drawing.Point(85, 348);
            this.btncalcwhile.Name = "btncalcwhile";
            this.btncalcwhile.Size = new System.Drawing.Size(85, 40);
            this.btncalcwhile.TabIndex = 4;
            this.btncalcwhile.Text = "Calcular  (Enquanto)";
            this.btncalcwhile.UseVisualStyleBackColor = true;
            this.btncalcwhile.Click += new System.EventHandler(this.btncalcwhile_Click);
            // 
            // btncalcdowhile
            // 
            this.btncalcdowhile.Font = new System.Drawing.Font("Arial Narrow", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncalcdowhile.Location = new System.Drawing.Point(201, 347);
            this.btncalcdowhile.Name = "btncalcdowhile";
            this.btncalcdowhile.Size = new System.Drawing.Size(106, 41);
            this.btncalcdowhile.TabIndex = 5;
            this.btncalcdowhile.Text = "Calcular (Faça...Enquanto)";
            this.btncalcdowhile.UseVisualStyleBackColor = true;
            this.btncalcdowhile.Click += new System.EventHandler(this.btncalcdowhile_Click);
            // 
            // btncalcfor
            // 
            this.btncalcfor.Font = new System.Drawing.Font("Arial Narrow", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncalcfor.Location = new System.Drawing.Point(341, 347);
            this.btncalcfor.Name = "btncalcfor";
            this.btncalcfor.Size = new System.Drawing.Size(75, 40);
            this.btncalcfor.TabIndex = 6;
            this.btncalcfor.Text = "Calcular (para)";
            this.btncalcfor.UseVisualStyleBackColor = true;
            this.btncalcfor.Click += new System.EventHandler(this.btncalcfor_Click);
            // 
            // btnvoltar
            // 
            this.btnvoltar.Font = new System.Drawing.Font("Arial Narrow", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnvoltar.Location = new System.Drawing.Point(636, 344);
            this.btnvoltar.Name = "btnvoltar";
            this.btnvoltar.Size = new System.Drawing.Size(100, 33);
            this.btnvoltar.TabIndex = 9;
            this.btnvoltar.Text = "Voltar";
            this.btnvoltar.UseVisualStyleBackColor = true;
            this.btnvoltar.Click += new System.EventHandler(this.btnvoltar_Click);
            // 
            // btnlimpar
            // 
            this.btnlimpar.Font = new System.Drawing.Font("Arial Narrow", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnlimpar.Location = new System.Drawing.Point(636, 306);
            this.btnlimpar.Name = "btnlimpar";
            this.btnlimpar.Size = new System.Drawing.Size(100, 33);
            this.btnlimpar.TabIndex = 8;
            this.btnlimpar.Text = "Limpar";
            this.btnlimpar.UseVisualStyleBackColor = true;
            this.btnlimpar.Click += new System.EventHandler(this.btnlimpar_Click);
            // 
            // txtf
            // 
            this.txtf.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtf.Location = new System.Drawing.Point(242, 93);
            this.txtf.Multiline = true;
            this.txtf.Name = "txtf";
            this.txtf.ReadOnly = true;
            this.txtf.Size = new System.Drawing.Size(243, 212);
            this.txtf.TabIndex = 10;
            // 
            // frmexercicio2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtf);
            this.Controls.Add(this.btnvoltar);
            this.Controls.Add(this.btnlimpar);
            this.Controls.Add(this.btncalcfor);
            this.Controls.Add(this.btncalcdowhile);
            this.Controls.Add(this.btncalcwhile);
            this.Controls.Add(this.lbltitulo);
            this.Name = "frmexercicio2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Exercício 2 - Looping";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbltitulo;
        private System.Windows.Forms.Button btncalcwhile;
        private System.Windows.Forms.Button btncalcdowhile;
        private System.Windows.Forms.Button btncalcfor;
        private System.Windows.Forms.Button btnvoltar;
        private System.Windows.Forms.Button btnlimpar;
        private System.Windows.Forms.TextBox txtf;
    }
}