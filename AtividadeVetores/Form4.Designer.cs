namespace AtividadeVetores
{
    partial class frmexercicio3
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
            this.btnvoltar = new System.Windows.Forms.Button();
            this.btnlimpar = new System.Windows.Forms.Button();
            this.btncalc = new System.Windows.Forms.Button();
            this.lblqtd = new System.Windows.Forms.Label();
            this.txtlarg = new System.Windows.Forms.TextBox();
            this.lblareacom = new System.Windows.Forms.Label();
            this.txtarea = new System.Windows.Forms.TextBox();
            this.lblareatotal = new System.Windows.Forms.Label();
            this.txtareatotal = new System.Windows.Forms.TextBox();
            this.lblcomp = new System.Windows.Forms.Label();
            this.txtcomp = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btnvoltar
            // 
            this.btnvoltar.Font = new System.Drawing.Font("Arial Narrow", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnvoltar.Location = new System.Drawing.Point(479, 341);
            this.btnvoltar.Name = "btnvoltar";
            this.btnvoltar.Size = new System.Drawing.Size(110, 40);
            this.btnvoltar.TabIndex = 9;
            this.btnvoltar.Text = "Voltar";
            this.btnvoltar.UseVisualStyleBackColor = true;
            this.btnvoltar.Click += new System.EventHandler(this.btnvoltar_Click);
            // 
            // btnlimpar
            // 
            this.btnlimpar.Font = new System.Drawing.Font("Arial Narrow", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnlimpar.Location = new System.Drawing.Point(336, 341);
            this.btnlimpar.Name = "btnlimpar";
            this.btnlimpar.Size = new System.Drawing.Size(110, 40);
            this.btnlimpar.TabIndex = 8;
            this.btnlimpar.Text = "Limpar";
            this.btnlimpar.UseVisualStyleBackColor = true;
            this.btnlimpar.Click += new System.EventHandler(this.btnlimpar_Click);
            // 
            // btncalc
            // 
            this.btncalc.Font = new System.Drawing.Font("Arial Narrow", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncalc.Location = new System.Drawing.Point(175, 341);
            this.btncalc.Name = "btncalc";
            this.btncalc.Size = new System.Drawing.Size(129, 40);
            this.btncalc.TabIndex = 10;
            this.btncalc.Text = "Calcular  ";
            this.btncalc.UseVisualStyleBackColor = true;
            this.btncalc.Click += new System.EventHandler(this.btncalcwhile_Click);
            // 
            // lblqtd
            // 
            this.lblqtd.AutoSize = true;
            this.lblqtd.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblqtd.Location = new System.Drawing.Point(161, 83);
            this.lblqtd.Name = "lblqtd";
            this.lblqtd.Size = new System.Drawing.Size(176, 20);
            this.lblqtd.TabIndex = 13;
            this.lblqtd.Text = "Digite a largura do cômodo:";
            // 
            // txtlarg
            // 
            this.txtlarg.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtlarg.Location = new System.Drawing.Point(165, 116);
            this.txtlarg.Name = "txtlarg";
            this.txtlarg.Size = new System.Drawing.Size(100, 26);
            this.txtlarg.TabIndex = 14;
            // 
            // lblareacom
            // 
            this.lblareacom.AutoSize = true;
            this.lblareacom.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblareacom.Location = new System.Drawing.Point(491, 83);
            this.lblareacom.Name = "lblareacom";
            this.lblareacom.Size = new System.Drawing.Size(158, 20);
            this.lblareacom.TabIndex = 15;
            this.lblareacom.Text = "A área do cômodo é de:";
            this.lblareacom.Click += new System.EventHandler(this.lblareacom_Click);
            // 
            // txtarea
            // 
            this.txtarea.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtarea.Location = new System.Drawing.Point(495, 116);
            this.txtarea.Name = "txtarea";
            this.txtarea.ReadOnly = true;
            this.txtarea.Size = new System.Drawing.Size(100, 26);
            this.txtarea.TabIndex = 16;
            this.txtarea.TextChanged += new System.EventHandler(this.txtqtdcom_TextChanged);
            // 
            // lblareatotal
            // 
            this.lblareatotal.AutoSize = true;
            this.lblareatotal.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblareatotal.Location = new System.Drawing.Point(491, 203);
            this.lblareatotal.Name = "lblareatotal";
            this.lblareatotal.Size = new System.Drawing.Size(143, 20);
            this.lblareatotal.TabIndex = 17;
            this.lblareatotal.Text = "A área total da casa é:";
            // 
            // txtareatotal
            // 
            this.txtareatotal.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtareatotal.Location = new System.Drawing.Point(495, 235);
            this.txtareatotal.Name = "txtareatotal";
            this.txtareatotal.ReadOnly = true;
            this.txtareatotal.Size = new System.Drawing.Size(100, 26);
            this.txtareatotal.TabIndex = 18;
            // 
            // lblcomp
            // 
            this.lblcomp.AutoSize = true;
            this.lblcomp.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcomp.Location = new System.Drawing.Point(165, 189);
            this.lblcomp.Name = "lblcomp";
            this.lblcomp.Size = new System.Drawing.Size(219, 20);
            this.lblcomp.TabIndex = 19;
            this.lblcomp.Text = "Digite o comprimento do cômodo: ";
            // 
            // txtcomp
            // 
            this.txtcomp.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcomp.Location = new System.Drawing.Point(169, 224);
            this.txtcomp.Name = "txtcomp";
            this.txtcomp.Size = new System.Drawing.Size(100, 26);
            this.txtcomp.TabIndex = 20;
            // 
            // frmexercicio3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtcomp);
            this.Controls.Add(this.lblcomp);
            this.Controls.Add(this.txtareatotal);
            this.Controls.Add(this.lblareatotal);
            this.Controls.Add(this.txtarea);
            this.Controls.Add(this.lblareacom);
            this.Controls.Add(this.txtlarg);
            this.Controls.Add(this.lblqtd);
            this.Controls.Add(this.btncalc);
            this.Controls.Add(this.btnvoltar);
            this.Controls.Add(this.btnlimpar);
            this.Name = "frmexercicio3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Exercício 3 - Looping";
            this.Load += new System.EventHandler(this.frmexercicio3_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnvoltar;
        private System.Windows.Forms.Button btnlimpar;
        private System.Windows.Forms.Button btncalc;
        private System.Windows.Forms.Label lblqtd;
        private System.Windows.Forms.TextBox txtlarg;
        private System.Windows.Forms.Label lblareacom;
        private System.Windows.Forms.TextBox txtarea;
        private System.Windows.Forms.Label lblareatotal;
        private System.Windows.Forms.TextBox txtareatotal;
        private System.Windows.Forms.Label lblcomp;
        private System.Windows.Forms.TextBox txtcomp;
    }
}