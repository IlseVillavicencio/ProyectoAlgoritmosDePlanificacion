using System.Drawing;
using System.Windows.Forms;

namespace ProyectoAlgoritmos
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabControl tabControl1;

        private System.Windows.Forms.TabPage tabFCFS;
        private System.Windows.Forms.DataGridView dgvEntradaFCFS;
        private System.Windows.Forms.DataGridView dgvSalidaFCFS;
        private System.Windows.Forms.Panel panelGanttFCFS;
        private System.Windows.Forms.Button btnIniciarFCFS;

        private System.Windows.Forms.TabPage tabSJF;
        private System.Windows.Forms.DataGridView dgvEntradaSJF;
        private System.Windows.Forms.DataGridView dgvSalidaSJF;
        private System.Windows.Forms.Panel panelGanttSJF;
        private System.Windows.Forms.Button btnIniciarSJF;

        private System.Windows.Forms.TabPage tabPrioridad;
        private System.Windows.Forms.DataGridView dgvEntradaP;
        private System.Windows.Forms.DataGridView dgvSalidaP;
        private System.Windows.Forms.Panel panelGanttP;
        private System.Windows.Forms.Button btnIniciarP;

        private System.Windows.Forms.TabPage tabRR;
        private System.Windows.Forms.DataGridView dgvEntradaRR;
        private System.Windows.Forms.DataGridView dgvSalidaRR;
        private System.Windows.Forms.Panel panelGanttRR;
        private System.Windows.Forms.Button btnIniciarRR;

        private System.Windows.Forms.TabPage tabSRT;
        private System.Windows.Forms.DataGridView dgvEntradaSRT;
        private System.Windows.Forms.DataGridView dgvSalidaSRT;
        private System.Windows.Forms.Panel panelGanttSRT;
        private System.Windows.Forms.Button btnIniciarSRT;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tabControl1 = new System.Windows.Forms.TabControl();

            // --- TAB FCFS ---
            this.tabFCFS = new System.Windows.Forms.TabPage();
            this.dgvEntradaFCFS = new System.Windows.Forms.DataGridView();
            this.dgvSalidaFCFS = new System.Windows.Forms.DataGridView();
            this.panelGanttFCFS = new System.Windows.Forms.Panel();
            this.btnIniciarFCFS = new System.Windows.Forms.Button();

            // --- TAB SJF ---
            this.tabSJF = new System.Windows.Forms.TabPage();
            this.dgvEntradaSJF = new System.Windows.Forms.DataGridView();
            this.dgvSalidaSJF = new System.Windows.Forms.DataGridView();
            this.panelGanttSJF = new System.Windows.Forms.Panel();
            this.btnIniciarSJF = new System.Windows.Forms.Button();

            // --- TAB PRIORIDAD ---
            this.tabPrioridad = new System.Windows.Forms.TabPage();
            this.dgvEntradaP = new System.Windows.Forms.DataGridView();
            this.dgvSalidaP = new System.Windows.Forms.DataGridView();
            this.panelGanttP = new System.Windows.Forms.Panel();
            this.btnIniciarP = new System.Windows.Forms.Button();

            // --- TAB RR ---
            this.tabRR = new System.Windows.Forms.TabPage();
            this.dgvEntradaRR = new System.Windows.Forms.DataGridView();
            this.dgvSalidaRR = new System.Windows.Forms.DataGridView();
            this.panelGanttRR = new System.Windows.Forms.Panel();
            this.btnIniciarRR = new System.Windows.Forms.Button();

            // --- TAB SRT ---
            this.tabSRT = new System.Windows.Forms.TabPage();
            this.dgvEntradaSRT = new System.Windows.Forms.DataGridView();
            this.dgvSalidaSRT = new System.Windows.Forms.DataGridView();
            this.panelGanttSRT = new System.Windows.Forms.Panel();
            this.btnIniciarSRT = new System.Windows.Forms.Button();

            // --- CONFIG TABCONTROL ---
            this.tabControl1.Controls.Add(this.tabFCFS);
            this.tabControl1.Controls.Add(this.tabSJF);
            this.tabControl1.Controls.Add(this.tabPrioridad);
            this.tabControl1.Controls.Add(this.tabRR);
            this.tabControl1.Controls.Add(this.tabSRT);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.ItemSize = new System.Drawing.Size(120, 40);
            this.tabControl1.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;

            // --- CONFIG TAB FCFS ---
            this.tabFCFS.Text = "FCFS";
            this.tabFCFS.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.tabFCFS.Controls.Add(this.dgvEntradaFCFS);
            this.tabFCFS.Controls.Add(this.dgvSalidaFCFS);
            this.tabFCFS.Controls.Add(this.panelGanttFCFS);
            this.tabFCFS.Controls.Add(this.btnIniciarFCFS);

            this.dgvEntradaFCFS.Columns.Add("Genero", "Genero");
            this.dgvEntradaFCFS.Columns.Add("Llegada", "Llegada");
            this.dgvEntradaFCFS.Columns.Add("Rafaga", "Ráfaga");
            this.dgvEntradaFCFS.Location = new System.Drawing.Point(20, 20);
            this.dgvEntradaFCFS.Size = new System.Drawing.Size(300, 150);

            this.dgvSalidaFCFS.Columns.Add("Genero", "Genero");
            this.dgvSalidaFCFS.Columns.Add("Llegada", "Llegada");
            this.dgvSalidaFCFS.Columns.Add("Rafaga", "Ráfaga");
            this.dgvSalidaFCFS.Location = new System.Drawing.Point(350, 20);
            this.dgvSalidaFCFS.Size = new System.Drawing.Size(300, 150);

            this.panelGanttFCFS.Location = new System.Drawing.Point(20, 190);
            this.panelGanttFCFS.Size = new System.Drawing.Size(630, 60);

            this.btnIniciarFCFS.Text = "Iniciar FCFS";
            this.btnIniciarFCFS.Location = new System.Drawing.Point(20, 270);

            // --- CONFIG TAB SJF ---
            this.tabSJF.Text = "SJF";
            this.tabSJF.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.tabSJF.Controls.Add(this.dgvEntradaSJF);
            this.tabSJF.Controls.Add(this.dgvSalidaSJF);
            this.tabSJF.Controls.Add(this.panelGanttSJF);
            this.tabSJF.Controls.Add(this.btnIniciarSJF);

            this.dgvEntradaSJF.Columns.Add("Genero", "Genero");
            this.dgvEntradaSJF.Columns.Add("Llegada", "Llegada");
            this.dgvEntradaSJF.Columns.Add("Rafaga", "Ráfaga");
            this.dgvEntradaSJF.Location = new System.Drawing.Point(20, 20);
            this.dgvEntradaSJF.Size = new System.Drawing.Size(300, 150);

            this.dgvSalidaSJF.Columns.Add("Genero", "Genero");
            this.dgvSalidaSJF.Columns.Add("Llegada", "Llegada");
            this.dgvSalidaSJF.Columns.Add("Rafaga", "Ráfaga");
            this.dgvSalidaSJF.Location = new System.Drawing.Point(350, 20);
            this.dgvSalidaSJF.Size = new System.Drawing.Size(300, 150);

            this.panelGanttSJF.Location = new System.Drawing.Point(20, 190);
            this.panelGanttSJF.Size = new System.Drawing.Size(630, 60);

            this.btnIniciarSJF.Text = "Iniciar SJF";
            this.btnIniciarSJF.Location = new System.Drawing.Point(20, 270);

            // --- CONFIG TAB PRIORIDAD ---
            this.tabPrioridad.Text = "Prioridad";
            this.tabPrioridad.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.tabPrioridad.Controls.Add(this.dgvEntradaP);
            this.tabPrioridad.Controls.Add(this.dgvSalidaP);
            this.tabPrioridad.Controls.Add(this.panelGanttP);
            this.tabPrioridad.Controls.Add(this.btnIniciarP);

            this.dgvEntradaP.Columns.Add("Genero", "Genero");
            this.dgvEntradaP.Columns.Add("Llegada", "Llegada");
            this.dgvEntradaP.Columns.Add("Rafaga", "Ráfaga");
            this.dgvEntradaP.Columns.Add("Prioridad", "Prioridad");
            this.dgvEntradaP.Location = new System.Drawing.Point(20, 20);
            this.dgvEntradaP.Size = new System.Drawing.Size(300, 150);

            this.dgvSalidaP.Columns.Add("Genero", "Genero");
            this.dgvSalidaP.Columns.Add("Llegada", "Llegada");
            this.dgvSalidaP.Columns.Add("Rafaga", "Ráfaga");
            this.dgvSalidaP.Columns.Add("Prioridad", "Prioridad");
            this.dgvSalidaP.Location = new System.Drawing.Point(350, 20);
            this.dgvSalidaP.Size = new System.Drawing.Size(300, 150);

            this.panelGanttP.Location = new System.Drawing.Point(20, 190);
            this.panelGanttP.Size = new System.Drawing.Size(630, 60);

            this.btnIniciarP.Text = "Iniciar Prioridad";
            this.btnIniciarP.Location = new System.Drawing.Point(20, 270);

            // --- CONFIG TAB RR ---
            this.tabRR.Text = "RR";
            this.tabRR.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.tabRR.Controls.Add(this.dgvEntradaRR);
            this.tabRR.Controls.Add(this.dgvSalidaRR);
            this.tabRR.Controls.Add(this.panelGanttRR);
            this.tabRR.Controls.Add(this.btnIniciarRR);

            this.dgvEntradaRR.Columns.Add("Genero", "Genero");
            this.dgvEntradaRR.Columns.Add("Llegada", "Llegada");
            this.dgvEntradaRR.Columns.Add("Rafaga", "Ráfaga");
            this.dgvEntradaRR.Location = new System.Drawing.Point(20, 20);
            this.dgvEntradaRR.Size = new System.Drawing.Size(300, 150);

            this.dgvSalidaRR.Columns.Add("Genero", "Genero");
            this.dgvSalidaRR.Columns.Add("Llegada", "Llegada");
            this.dgvSalidaRR.Columns.Add("Rafaga", "Ráfaga");
            this.dgvSalidaRR.Location = new System.Drawing.Point(350, 20);
            this.dgvSalidaRR.Size = new System.Drawing.Size(300, 150);

            this.panelGanttRR.Location = new System.Drawing.Point(20, 190);
            this.panelGanttRR.Size = new System.Drawing.Size(630, 60);

            this.btnIniciarRR.Text = "Iniciar RR";
            this.btnIniciarRR.Location = new System.Drawing.Point(20, 270);

            // --- CONFIG TAB SRT ---
            this.tabSRT.Text = "SRT";
            this.tabSRT.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.tabSRT.Controls.Add(this.dgvEntradaSRT);
            this.tabSRT.Controls.Add(this.dgvSalidaSRT);
            this.tabSRT.Controls.Add(this.panelGanttSRT);
            this.tabSRT.Controls.Add(this.btnIniciarSRT);

            this.dgvEntradaSRT.Columns.Add("Genero", "Genero");
            this.dgvEntradaSRT.Columns.Add("Llegada", "Llegada");
            this.dgvEntradaSRT.Columns.Add("Rafaga", "Ráfaga");
            this.dgvEntradaSRT.Location = new System.Drawing.Point(20, 20);
            this.dgvEntradaSRT.Size = new System.Drawing.Size(300, 150);

            this.dgvSalidaSRT.Columns.Add("Genero", "Genero");
            this.dgvSalidaSRT.Columns.Add("Llegada", "Llegada");
            this.dgvSalidaSRT.Columns.Add("Rafaga", "Ráfaga");
            this.dgvSalidaSRT.Location = new System.Drawing.Point(350, 20);
            this.dgvSalidaSRT.Size = new System.Drawing.Size(300, 150);

            this.panelGanttSRT.Location = new System.Drawing.Point(20, 190);
            this.panelGanttSRT.Size = new System.Drawing.Size(630, 60);

            this.btnIniciarSRT.Text = "Iniciar SRT";
            this.btnIniciarSRT.Location = new System.Drawing.Point(20, 270);

            // --- ADD TABCONTROL TO FORM ---
            this.Controls.Add(this.tabControl1);
            this.Text = "Simulador de Algoritmos de Planificación";
            this.ClientSize = new System.Drawing.Size(700, 400);
        }
    }
}
