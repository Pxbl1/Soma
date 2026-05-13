namespace SomaPares
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblNum      = new System.Windows.Forms.Label();
            this.lblSoma     = new System.Windows.Forms.Label();
            this.txtNum      = new System.Windows.Forms.TextBox();
            this.txtSoma     = new System.Windows.Forms.TextBox();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnLimpar   = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblNum
            this.lblNum.AutoSize = true;
            this.lblNum.Location = new System.Drawing.Point(12, 15);
            this.lblNum.Name     = "lblNum";
            this.lblNum.Text     = "Informe N:";

            // txtNum
            this.txtNum.Location = new System.Drawing.Point(100, 12);
            this.txtNum.Name     = "txtNum";
            this.txtNum.Size     = new System.Drawing.Size(150, 23);
            this.txtNum.TabIndex = 0;

            // lblSoma
            this.lblSoma.AutoSize = true;
            this.lblSoma.Location = new System.Drawing.Point(12, 50);
            this.lblSoma.Name     = "lblSoma";
            this.lblSoma.Text     = "Soma dos Pares:";

            // txtSoma
            this.txtSoma.Location  = new System.Drawing.Point(120, 47);
            this.txtSoma.Name      = "txtSoma";
            this.txtSoma.Size      = new System.Drawing.Size(130, 23);
            this.txtSoma.TabIndex  = 1;
            this.txtSoma.ReadOnly  = true;

            // btnCalcular
            this.btnCalcular.Location = new System.Drawing.Point(12, 90);
            this.btnCalcular.Name     = "btnCalcular";
            this.btnCalcular.Size     = new System.Drawing.Size(110, 32);
            this.btnCalcular.TabIndex = 2;
            this.btnCalcular.Text     = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);

            // btnLimpar
            this.btnLimpar.Location = new System.Drawing.Point(140, 90);
            this.btnLimpar.Name     = "btnLimpar";
            this.btnLimpar.Size     = new System.Drawing.Size(110, 32);
            this.btnLimpar.TabIndex = 3;
            this.btnLimpar.Text     = "Limpar";
            this.btnLimpar.UseVisualStyleBackColor = true;
            this.btnLimpar.Click += new System.EventHandler(this.btnLimpar_Click);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(280, 145);
            this.Controls.Add(this.lblNum);
            this.Controls.Add(this.txtNum);
            this.Controls.Add(this.lblSoma);
            this.Controls.Add(this.txtSoma);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.btnLimpar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.Name            = "Form1";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text            = "Soma Pares";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label   lblNum;
        private System.Windows.Forms.Label   lblSoma;
        private System.Windows.Forms.TextBox txtNum;
        private System.Windows.Forms.TextBox txtSoma;
        private System.Windows.Forms.Button  btnCalcular;
        private System.Windows.Forms.Button  btnLimpar;
    }
}
