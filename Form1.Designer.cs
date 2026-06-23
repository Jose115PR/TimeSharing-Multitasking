/*Universidad Interamericana de Puerto Rico Bayamon
                                Nombre de la clase: COMP3500.OPERATING SYSTEMS
                                Nombre del Profesor: Jose Rodriguez Ortega
                                Asig05___TimeSharing_Multitasking                               
                                Nombre del estudiante: Jose G. Hernandez Roman
                                Numero estudiantil: Y00594285
                                Ultima actualizacion de la asignacion: 4 / 07 / 2025 9:50pm
                                Dia limite de la asignacion 3/16/2025

                                                  Aviso
                        Esta asignacion me ayudo un profesor llamado Nelliud Torre de la univerdidad de UPR 
                        Tambien utilize W3school y  tutorialspoint.com
                        
*/


namespace Asig05___TimeSharing_Multitasking_Actualizado
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            lstCPU = new ListBox();
            lstDispatcher = new ListBox();
            lstFinished = new ListBox();
            btnClockTick = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(474, 39);
            label1.Name = "label1";
            label1.Size = new Size(534, 46);
            label1.TabIndex = 0;
            label1.Text = "Simulador de Sistema Operativo";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.Red;
            label2.Location = new Point(150, 217);
            label2.Name = "label2";
            label2.Size = new Size(114, 28);
            label2.TabIndex = 0;
            label2.Text = "Dispatcher";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = Color.Red;
            label3.Location = new Point(633, 217);
            label3.Name = "label3";
            label3.Size = new Size(50, 28);
            label3.TabIndex = 0;
            label3.Text = "CPU";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = Color.Red;
            label4.Location = new Point(1085, 217);
            label4.Name = "label4";
            label4.Size = new Size(210, 28);
            label4.TabIndex = 0;
            label4.Text = "Procesos Terminados";
            // 
            // lstCPU
            // 
            lstCPU.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lstCPU.FormattingEnabled = true;
            lstCPU.Location = new Point(431, 249);
            lstCPU.Margin = new Padding(3, 4, 3, 4);
            lstCPU.Name = "lstCPU";
            lstCPU.Size = new Size(419, 340);
            lstCPU.TabIndex = 1;
            // 
            // lstDispatcher
            // 
            lstDispatcher.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lstDispatcher.FormattingEnabled = true;
            lstDispatcher.Location = new Point(34, 249);
            lstDispatcher.Margin = new Padding(3, 4, 3, 4);
            lstDispatcher.Name = "lstDispatcher";
            lstDispatcher.Size = new Size(378, 340);
            lstDispatcher.TabIndex = 1;
            // 
            // lstFinished
            // 
            lstFinished.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lstFinished.FormattingEnabled = true;
            lstFinished.Location = new Point(872, 249);
            lstFinished.Margin = new Padding(3, 4, 3, 4);
            lstFinished.Name = "lstFinished";
            lstFinished.ScrollAlwaysVisible = true;
            lstFinished.Size = new Size(586, 340);
            lstFinished.TabIndex = 1;
            // 
            // btnClockTick
            // 
            btnClockTick.BackColor = SystemColors.ActiveBorder;
            btnClockTick.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnClockTick.Location = new Point(474, 639);
            btnClockTick.Margin = new Padding(3, 4, 3, 4);
            btnClockTick.Name = "btnClockTick";
            btnClockTick.Size = new Size(207, 113);
            btnClockTick.TabIndex = 2;
            btnClockTick.Text = "ClockTick";
            btnClockTick.UseVisualStyleBackColor = false;
            btnClockTick.Click += btnClockTick_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = SystemColors.ActiveBorder;
            btnExit.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnExit.Location = new Point(715, 639);
            btnExit.Margin = new Padding(3, 4, 3, 4);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(215, 113);
            btnExit.TabIndex = 2;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1454, 835);
            Controls.Add(btnExit);
            Controls.Add(btnClockTick);
            Controls.Add(lstDispatcher);
            Controls.Add(lstFinished);
            Controls.Add(lstCPU);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private ListBox lstCPU;
        private ListBox lstDispatcher;
        private ListBox lstFinished;
        private Button btnClockTick;
        private Button btnExit;
    }
}
