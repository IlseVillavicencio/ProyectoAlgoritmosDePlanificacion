using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ProyectoAlgoritmos
{
    public partial class Form1 : Form
    {
        private Dictionary<string, Color> coloresGenero = new Dictionary<string, Color>()
        {
            {"B", Color.Purple },
            {"C", Color.Red },
            {"H", Color.Orange },
            {"PH", Color.Green },
            {"P", Color.Blue },
            {"R", Color.DarkCyan }
        };

        private Dictionary<string, string> letraGenero = new Dictionary<string, string>()
        {
            {"B", "B"}, {"C", "C"}, {"H", "H"}, {"PH", "PH"}, {"P", "P"}, {"R", "R"}
        };

        public Form1()
        {
            InitializeComponent();
            AplicarEstilos();
            CargarDatosPrueba();
            AsignarEventos();
            tabControl1.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabControl1.DrawItem += TabControl1_DrawItem;
        }

        private void AplicarEstilos()
        {
            Color dgvBack = Color.FromArgb(200, 220, 240); // Fondo claro para DataGridView
            var dgvList = new[] { dgvEntradaFCFS, dgvSalidaFCFS,
                                  dgvEntradaSJF, dgvSalidaSJF,
                                  dgvEntradaP, dgvSalidaP,
                                  dgvEntradaRR, dgvSalidaRR,
                                  dgvEntradaSRT, dgvSalidaSRT };

            foreach (var dgv in dgvList)
            {
                dgv.EnableHeadersVisualStyles = false;
                dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.SteelBlue;
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10);
                dgv.DefaultCellStyle.SelectionBackColor = Color.LightGoldenrodYellow;
                dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
                dgv.RowHeadersVisible = false;
                dgv.BackgroundColor = dgvBack;
            }

            var pnlList = new[] { panelGanttFCFS, panelGanttSJF, panelGanttP, panelGanttRR, panelGanttSRT };
            foreach (var pnl in pnlList)
            {
                pnl.Paint += PanelGantt_Paint;
                pnl.BackColor = Color.FromArgb(220, 235, 250); // Fondo Gantt
            }
        }

        private void CargarDatosPrueba()
        {
            var procesos = new List<(string id, string genero, int llegada, int rafaga)>
            {
                ("1","B",0,5), ("2","C",1,3), ("3","H",2,4),
                ("4","PH",3,2), ("5","P",4,6), ("6","R",5,1)
            };

            foreach (var p in procesos)
            {
                foreach (var dgv in new[] { dgvEntradaFCFS, dgvEntradaSJF, dgvEntradaP, dgvEntradaRR, dgvEntradaSRT })
                {
                    dgv.Rows.Add(letraGenero[p.genero], p.llegada, p.rafaga);
                    AplicarColorFila(dgv, letraGenero[p.genero], coloresGenero[p.genero]);
                }
            }
        }

        private void AplicarColorFila(DataGridView dgv, string letra, Color color)
        {
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.Cells[0].Value?.ToString() == letra)
                {
                    row.DefaultCellStyle.BackColor = color;
                    row.DefaultCellStyle.ForeColor = Color.White;
                }
            }
        }

        private void PanelGantt_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            if (panel == null) return;

            e.Graphics.Clear(panel.BackColor);
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            var procesos = new List<(string letra, string genero, int rafaga)>
            {
                ("B","B",5), ("C","C",3), ("H","H",4),
                ("PH","PH",2), ("P","P",6), ("R","R",1)
            };

            int x = 10, y = 10, altura = 40;
            foreach (var p in procesos)
            {
                int ancho = p.rafaga * 30;
                using (SolidBrush brush = new SolidBrush(coloresGenero[p.genero]))
                {
                    e.Graphics.FillRectangle(brush, x, y, ancho, altura);
                    e.Graphics.DrawRectangle(Pens.Black, x, y, ancho, altura);
                    e.Graphics.DrawString(p.letra, new Font("Segoe UI", 10, FontStyle.Bold), Brushes.White, x + 5, y + 10);
                }
                x += ancho + 5;
            }
        }

        private void AsignarEventos()
        {
            btnIniciarFCFS.Click += (s, e) => MessageBox.Show("Procesos FCFS iniciados");
            btnIniciarSJF.Click += (s, e) => MessageBox.Show("Procesos SJF iniciados");
            btnIniciarP.Click += (s, e) => MessageBox.Show("Procesos Prioridad iniciados");
            btnIniciarRR.Click += (s, e) => MessageBox.Show("Procesos RR iniciados");
            btnIniciarSRT.Click += (s, e) => MessageBox.Show("Procesos SRT iniciados");
        }

        private void TabControl1_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabControl tc = sender as TabControl;
            TabPage page = tc.TabPages[e.Index];
            Rectangle bounds = e.Bounds;

            Color backColor = (tc.SelectedIndex == e.Index) ? Color.LightGray : Color.FromArgb(245, 245, 245);
            using (SolidBrush brush = new SolidBrush(backColor))
            {
                e.Graphics.FillRectangle(brush, bounds);
            }

            TextRenderer.DrawText(e.Graphics, page.Text, page.Font, bounds, Color.Black,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}

