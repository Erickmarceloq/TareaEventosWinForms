namespace TareaEventosWinForms
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblEstado = new System.Windows.Forms.Label();
            this.txtDigitos = new System.Windows.Forms.TextBox();
            this.panelDrop = new System.Windows.Forms.Panel();
            this.btnIniciarTimer = new System.Windows.Forms.Button();
            this.timerTarea = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location = new System.Drawing.Point(77, 62);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(132, 16);
            this.lblEstado.TabIndex = 0;
            this.lblEstado.Text = "Estado: Esperando...";
            // 
            // txtDigitos
            // 
            this.txtDigitos.Location = new System.Drawing.Point(525, 62);
            this.txtDigitos.Name = "txtDigitos";
            this.txtDigitos.Size = new System.Drawing.Size(100, 22);
            this.txtDigitos.TabIndex = 1;
            // 
            // panelDrop
            // 
            this.panelDrop.AllowDrop = true;
            this.panelDrop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelDrop.Location = new System.Drawing.Point(130, 120);
            this.panelDrop.Name = "panelDrop";
            this.panelDrop.Size = new System.Drawing.Size(473, 100);
            this.panelDrop.TabIndex = 2;
            // 
            // btnIniciarTimer
            // 
            this.btnIniciarTimer.Location = new System.Drawing.Point(80, 306);
            this.btnIniciarTimer.Name = "btnIniciarTimer";
            this.btnIniciarTimer.Size = new System.Drawing.Size(75, 23);
            this.btnIniciarTimer.TabIndex = 3;
            this.btnIniciarTimer.Text = "Iniciar Timer";
            this.btnIniciarTimer.UseVisualStyleBackColor = true;
            // 
            // timerTarea
            // 
            this.timerTarea.Interval = 1000;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnIniciarTimer);
            this.Controls.Add(this.panelDrop);
            this.Controls.Add(this.txtDigitos);
            this.Controls.Add(this.lblEstado);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.TextBox txtDigitos;
        private System.Windows.Forms.Panel panelDrop;
        private System.Windows.Forms.Button btnIniciarTimer;
        private System.Windows.Forms.Timer timerTarea;
    }
}

