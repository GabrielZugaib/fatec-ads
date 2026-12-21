namespace Atividade7
{
    partial class Form3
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
            this.txtnumeroN = new System.Windows.Forms.TextBox();
            this.btngerarh = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtnumeroN
            // 
            this.txtnumeroN.Location = new System.Drawing.Point(264, 95);
            this.txtnumeroN.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtnumeroN.Name = "txtnumeroN";
            this.txtnumeroN.Size = new System.Drawing.Size(96, 22);
            this.txtnumeroN.TabIndex = 0;
            // 
            // btngerarh
            // 
            this.btngerarh.Location = new System.Drawing.Point(264, 194);
            this.btngerarh.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btngerarh.Name = "btngerarh";
            this.btngerarh.Size = new System.Drawing.Size(110, 59);
            this.btngerarh.TabIndex = 1;
            this.btngerarh.Text = "Clique para gerar o número H";
            this.btngerarh.UseVisualStyleBackColor = true;
            this.btngerarh.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(711, 360);
            this.Controls.Add(this.btngerarh);
            this.Controls.Add(this.txtnumeroN);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form3";
            this.Text = "Form3";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtnumeroN;
        private System.Windows.Forms.Button btngerarh;
    }
}