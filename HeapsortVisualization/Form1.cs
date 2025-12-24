using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HeapsortVisualization
{
    public partial class Form1 : Form
    {
        private List<StepInfo> steps;
        private int currentStep;
        private Timer animationTimer;

        public Form1()
        {
            InitializeComponent();
            InitializeCustomComponents();
        }

        private void InitializeCustomComponents()
        {
            steps = new List<StepInfo>();
            currentStep = 0;

            // Configuración del formulario
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Text = "Heapsort - MaxHeap y MinHeap";
            this.BackColor = Color.FromArgb(0,0,0);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Panel superior para controles
            Panel panelControls = new Panel
            {
                Location = new Point(20, 20),
                Size = new Size(1160, 180),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Label título
            Label lblTitulo = new Label
            {
                Text = "Algoritmo Heapsort",
                Location = new Point(20, 15),
                Size = new Size(1120, 35),
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(0,0,0),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Label y TextBox para datos
            Label lblDatos = new Label
            {
                Text = "Datos de entrada (separados por comas):",
                Location = new Point(20, 65),
                Size = new Size(300, 20),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            TextBox txtDatos = new TextBox
            {
                Name = "txtDatos",
                Text = "12, 11, 13, 5, 6, 7",
                Location = new Point(20, 90),
                Size = new Size(500, 30),
                Font = new Font("Segoe UI", 12)
            };

            // Label y ComboBox para tipo de heap
            Label lblTipo = new Label
            {
                Text = "Tipo de Heap:",
                Location = new Point(540, 65),
                Size = new Size(150, 20),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            ComboBox cmbTipo = new ComboBox
            {
                Name = "cmbTipo",
                Location = new Point(540, 90),
                Size = new Size(300, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 12)
            };
            cmbTipo.Items.AddRange(new object[] { "MaxHeap (Descendente)", "MinHeap (Ascendente)" });
            cmbTipo.SelectedIndex = 0;

            // Botón Ejecutar
            Button btnEjecutar = new Button
            {
                Name = "btnEjecutar",
                Text = "Ejecutar Heapsort",
                Location = new Point(860, 85),
                Size = new Size(280, 40),
                BackColor = Color.FromArgb(124, 58, 237),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnEjecutar.FlatAppearance.BorderSize = 0;
            btnEjecutar.Click += BtnEjecutar_Click;

            // Botones de navegación
            Button btnReiniciar = new Button
            {
                Name = "btnReiniciar",
                Text = "⟲ Reiniciar",
                Location = new Point(20, 135),
                Size = new Size(150, 35),
                BackColor = Color.FromArgb(75, 85, 99),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnReiniciar.FlatAppearance.BorderSize = 0;
            btnReiniciar.Click += BtnReiniciar_Click;

            Button btnAnterior = new Button
            {
                Name = "btnAnterior",
                Text = "◄ Anterior",
                Location = new Point(180, 135),
                Size = new Size(150, 35),
                BackColor = Color.FromArgb(124, 58, 237),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnAnterior.FlatAppearance.BorderSize = 0;
            btnAnterior.Click += BtnAnterior_Click;

            Button btnSiguiente = new Button
            {
                Name = "btnSiguiente",
                Text = "Siguiente ►",
                Location = new Point(340, 135),
                Size = new Size(150, 35),
                BackColor = Color.FromArgb(124, 58, 237),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSiguiente.FlatAppearance.BorderSize = 0;
            btnSiguiente.Click += BtnSiguiente_Click;

            Button btnAutoPlay = new Button
            {
                Name = "btnAutoPlay",
                Text = "▶ Auto Play",
                Location = new Point(500, 135),
                Size = new Size(150, 35),
                BackColor = Color.FromArgb(34, 197, 94),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnAutoPlay.FlatAppearance.BorderSize = 0;
            btnAutoPlay.Click += BtnAutoPlay_Click;

            // Panel para visualización
            Panel panelVisualizacion = new Panel
            {
                Name = "panelVisualizacion",
                Location = new Point(20, 220),
                Size = new Size(1160, 400),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            panelVisualizacion.Paint += PanelVisualizacion_Paint;

            // Label para descripción del paso
            Label lblPaso = new Label
            {
                Name = "lblPaso",
                Text = "Ingresa datos y presiona 'Ejecutar Heapsort'",
                Location = new Point(20, 630),
                Size = new Size(1160, 60),
                BackColor = Color.White,
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.FromArgb(88, 28, 135),
                TextAlign = ContentAlignment.MiddleCenter,
                BorderStyle = BorderStyle.FixedSingle
            };

            

            // Agregar controles
            panelControls.Controls.AddRange(new Control[] {
                lblTitulo, lblDatos, txtDatos, lblTipo, cmbTipo, btnEjecutar,
                btnReiniciar, btnAnterior, btnSiguiente, btnAutoPlay
            });

            

            this.Controls.AddRange(new Control[] {
                panelControls, panelVisualizacion, lblPaso
            });

            // Timer para animación
            animationTimer = new Timer();
            animationTimer.Interval = 1500;
            animationTimer.Tick += AnimationTimer_Tick;
        }

        private void BtnEjecutar_Click(object sender, EventArgs e)
        {
            TextBox txtDatos = this.Controls.Find("txtDatos", true)[0] as TextBox;
            ComboBox cmbTipo = this.Controls.Find("cmbTipo", true)[0] as ComboBox;

            try
            {
                int[] data = txtDatos.Text.Split(',')
                    .Select(x => int.Parse(x.Trim()))
                    .ToArray();

                if (data.Length == 0)
                {
                    MessageBox.Show("Por favor ingresa números válidos", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool isMaxHeap = cmbTipo.SelectedIndex == 0;

                if (isMaxHeap)
                {
                    MaxHeap heap = new MaxHeap();
                    steps = heap.BuildAndSort(data);
                }
                else
                {
                    MinHeap heap = new MinHeap();
                    steps = heap.BuildAndSort(data);
                }

                currentStep = 0;
                ActualizarVisualizacion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al procesar los datos: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnReiniciar_Click(object sender, EventArgs e)
        {
            currentStep = 0;
            animationTimer.Stop();

            Button btnAutoPlay = this.Controls.Find("btnAutoPlay", true)[0] as Button;
            if (btnAutoPlay != null)
            {
                btnAutoPlay.Text = "▶ Auto Play";
                btnAutoPlay.BackColor = Color.FromArgb(34, 197, 94);
            }

            ActualizarVisualizacion();
        }

        private void BtnAnterior_Click(object sender, EventArgs e)
        {
            if (currentStep > 0)
            {
                currentStep--;
                ActualizarVisualizacion();
            }
        }

        private void BtnSiguiente_Click(object sender, EventArgs e)
        {
            if (steps.Count > 0 && currentStep < steps.Count - 1)
            {
                currentStep++;
                ActualizarVisualizacion();
            }
        }

        private void BtnAutoPlay_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (animationTimer.Enabled)
            {
                animationTimer.Stop();
                btn.Text = "▶ Auto Play";
                btn.BackColor = Color.FromArgb(34, 197, 94);
            }
            else
            {
                if (steps.Count > 0)
                {
                    animationTimer.Start();
                    btn.Text = "⏸ Pausar";
                    btn.BackColor = Color.FromArgb(239, 68, 68);
                }
            }
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            if (currentStep < steps.Count - 1)
            {
                currentStep++;
                ActualizarVisualizacion();
            }
            else
            {
                animationTimer.Stop();
                Button btnAutoPlay = this.Controls.Find("btnAutoPlay", true)[0] as Button;
                if (btnAutoPlay != null)
                {
                    btnAutoPlay.Text = "▶ Auto Play";
                    btnAutoPlay.BackColor = Color.FromArgb(34, 197, 94);
                }
            }
        }

        private void ActualizarVisualizacion()
        {
            Panel panel = this.Controls.Find("panelVisualizacion", true).FirstOrDefault() as Panel;
            Label lblPaso = this.Controls.Find("lblPaso", true).FirstOrDefault() as Label;

            if (steps.Count > 0 && lblPaso != null)
            {
                lblPaso.Text = string.Format("Paso {0} de {1}: {2}",
                    currentStep + 1, steps.Count, steps[currentStep].Description);
            }

            if (panel != null)
            {
                panel.Invalidate();
            }
        }

        private void DibujarNodo(Graphics g, int value, int x, int y, Color color, List<int> highlight, int index, bool isNewNode)
        {
            int radius = 30;

            // Color del nodo
            Color nodeColor = color;
            if (isNewNode)
            {
                nodeColor = Color.FromArgb(251, 191, 36); // Amarillo para nuevo nodo
            }
            else if (highlight.Contains(index))
            {
                nodeColor = Color.FromArgb(168, 85, 247); // Morado para comparación
            }

            // Dibujar círculo
            using (SolidBrush brush = new SolidBrush(nodeColor))
            {
                g.FillEllipse(brush, x - radius, y - radius, radius * 2, radius * 2);
            }

            // Borde del círculo más grueso si es nuevo
            using (Pen pen = new Pen(Color.FromArgb(88, 28, 135), isNewNode ? 4 : 3))
            {
                g.DrawEllipse(pen, x - radius, y - radius, radius * 2, radius * 2);
            }

            // Dibujar valor
            string text = value.ToString();
            using (Font font = new Font("Segoe UI", 14, FontStyle.Bold))
            using (SolidBrush textBrush = new SolidBrush(Color.White))
            {
                SizeF textSize = g.MeasureString(text, font);
                g.DrawString(text, font, textBrush,
                    x - textSize.Width / 2, y - textSize.Height / 2);
            }

            // Dibujar índice debajo del nodo
            string indexText = string.Format("[{0}]", index);
            using (Font font = new Font("Segoe UI", 9))
            using (SolidBrush textBrush = new SolidBrush(Color.Gray))
            {
                SizeF textSize = g.MeasureString(indexText, font);
                g.DrawString(indexText, font, textBrush,
                    x - textSize.Width / 2, y + radius + 5);
            }
        }

        private void DibujarArbol(Graphics g, int[] array, int visibleNodes, int index, int x, int y, int offsetX, List<int> highlight, int newNodeIndex, string heapType)
        {
            if (index >= visibleNodes) return;

            int leftChild = 2 * index + 1;
            int rightChild = 2 * index + 2;

            // Determinar color del nodo
            Color nodeColor;
            if (heapType == "MaxHeap")
            {
                nodeColor = Color.FromArgb(220, 38, 38); // Rojo para MaxHeap
            }
            else
            {
                nodeColor = Color.FromArgb(37, 99, 235); // Azul para MinHeap
            }

            // Dibujar líneas a los hijos primero
            if (leftChild < visibleNodes)
            {
                int childX = x - offsetX;
                int childY = y + 80;
                using (Pen pen = new Pen(Color.FromArgb(156, 163, 175), 2))
                {
                    g.DrawLine(pen, x, y + 30, childX, childY - 30);
                }
                DibujarArbol(g, array, visibleNodes, leftChild, childX, childY, offsetX / 2, highlight, newNodeIndex, heapType);
            }

            if (rightChild < visibleNodes)
            {
                int childX = x + offsetX;
                int childY = y + 80;
                using (Pen pen = new Pen(Color.FromArgb(156, 163, 175), 2))
                {
                    g.DrawLine(pen, x, y + 30, childX, childY - 30);
                }
                DibujarArbol(g, array, visibleNodes, rightChild, childX, childY, offsetX / 2, highlight, newNodeIndex, heapType);
            }

            // Dibujar el nodo actual
            bool isNew = (index == newNodeIndex);
            DibujarNodo(g, array[index], x, y, nodeColor, highlight, index, isNew);
        }

        private void PanelVisualizacion_Paint(object sender, PaintEventArgs e)
        {
            if (steps.Count == 0 || currentStep >= steps.Count) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            StepInfo step = steps[currentStep];
            int[] array = step.Array;
            int visibleNodes = step.VisibleNodes;

            if (visibleNodes == 0) return;

            Panel panel = (Panel)sender;
            int panelWidth = panel.Width;
            int panelHeight = panel.Height;

            // Calcular posición inicial del árbol
            int startX = panelWidth / 2;
            int startY = 50;

            // Calcular el offset horizontal
            int initialOffset = Math.Min(panelWidth / 4, 200);

            // Dibujar solo los nodos visibles
            DibujarArbol(g, array, visibleNodes, 0, startX, startY, initialOffset, step.Highlight, step.NewNodeIndex, step.Type);

            // Dibujar leyenda
            int legendY = panelHeight - 40;
            int legendX = 20;

            // MaxHeap color
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(220, 38, 38)))
            {
                g.FillEllipse(brush, legendX, legendY, 20, 20);
            }
            using (Pen pen = new Pen(Color.FromArgb(88, 28, 135), 2))
            {
                g.DrawEllipse(pen, legendX, legendY, 20, 20);
            }
            using (Font font = new Font("Segoe UI", 9))
            using (SolidBrush textBrush = new SolidBrush(Color.Black))
            {
                g.DrawString("MaxHeap", font, textBrush, legendX + 30, legendY + 2);
            }

            // MinHeap color
            legendX += 120;
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(37, 99, 235)))
            {
                g.FillEllipse(brush, legendX, legendY, 20, 20);
            }
            using (Pen pen = new Pen(Color.FromArgb(88, 28, 135), 2))
            {
                g.DrawEllipse(pen, legendX, legendY, 20, 20);
            }
            using (Font font = new Font("Segoe UI", 9))
            using (SolidBrush textBrush = new SolidBrush(Color.Black))
            {
                g.DrawString("MinHeap", font, textBrush, legendX + 30, legendY + 2);
            }

            // Nuevo nodo
            legendX += 120;
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(251, 191, 36)))
            {
                g.FillEllipse(brush, legendX, legendY, 20, 20);
            }
            using (Pen pen = new Pen(Color.FromArgb(88, 28, 135), 4))
            {
                g.DrawEllipse(pen, legendX, legendY, 20, 20);
            }
            using (Font font = new Font("Segoe UI", 9))
            using (SolidBrush textBrush = new SolidBrush(Color.Black))
            {
                g.DrawString("Insertando", font, textBrush, legendX + 30, legendY + 2);
            }

            // Comparando
            legendX += 130;
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(168, 85, 247)))
            {
                g.FillEllipse(brush, legendX, legendY, 20, 20);
            }
            using (Pen pen = new Pen(Color.FromArgb(88, 28, 135), 2))
            {
                g.DrawEllipse(pen, legendX, legendY, 20, 20);
            }
            using (Font font = new Font("Segoe UI", 9))
            using (SolidBrush textBrush = new SolidBrush(Color.Black))
            {
                g.DrawString("Comparando", font, textBrush, legendX + 30, legendY + 2);
            }
        }
    }

    // Clase para almacenar información de cada paso
    public class StepInfo
    {
        public int[] Array { get; set; }
        public string Description { get; set; }
        public List<int> Highlight { get; set; }
        public int VisibleNodes { get; set; }
        public int NewNodeIndex { get; set; }
        public string Type { get; set; }

        public StepInfo()
        {
            Highlight = new List<int>();
            NewNodeIndex = -1;
        }
    }

    // Clase MaxHeap con inserción incremental
    public class MaxHeap
    {
        private List<int> heap;
        private List<StepInfo> steps;

        public MaxHeap()
        {
            heap = new List<int>();
            steps = new List<StepInfo>();
        }

        private void HeapifyUp(int index)
        {
            if (index == 0) return;

            int parent = (index - 1) / 2;

            if (heap[index] > heap[parent])
            {
                steps.Add(new StepInfo
                {
                    Array = heap.ToArray(),
                    Description = string.Format("Comparando {0} (hijo) con {1} (padre). {0} > {1}, intercambiando...", heap[index], heap[parent]),
                    Highlight = new List<int> { index, parent },
                    VisibleNodes = heap.Count,
                    Type = "MaxHeap"
                });

                // Intercambiar
                int temp = heap[index];
                heap[index] = heap[parent];
                heap[parent] = temp;

                steps.Add(new StepInfo
                {
                    Array = heap.ToArray(),
                    Description = string.Format("Intercambiado: {0} subió a la posición [{1}]", temp, parent),
                    Highlight = new List<int> { parent },
                    VisibleNodes = heap.Count,
                    Type = "MaxHeap"
                });

                HeapifyUp(parent);
            }
            else
            {
                steps.Add(new StepInfo
                {
                    Array = heap.ToArray(),
                    Description = string.Format("{0} <= {1}. Propiedad MaxHeap cumplida", heap[index], heap[parent]),
                    Highlight = new List<int> { index, parent },
                    VisibleNodes = heap.Count,
                    Type = "MaxHeap"
                });
            }
        }

        private void Insert(int value)
        {
            heap.Add(value);
            int index = heap.Count - 1;

            steps.Add(new StepInfo
            {
                Array = heap.ToArray(),
                Description = string.Format("Insertando {0} en posición [{1}]", value, index),
                VisibleNodes = heap.Count,
                NewNodeIndex = index,
                Type = "MaxHeap"
            });

            if (index > 0)
            {
                HeapifyUp(index);
            }
            else
            {
                steps.Add(new StepInfo
                {
                    Array = heap.ToArray(),
                    Description = "Primera inserción - raíz del árbol",
                    VisibleNodes = heap.Count,
                    Type = "MaxHeap"
                });
            }
        }

        public List<StepInfo> BuildAndSort(int[] data)
        {
            steps.Add(new StepInfo
            {
                Array = new int[0],
                Description = "Iniciando construcción del MaxHeap insertando nodos uno por uno",
                VisibleNodes = 0,
                Type = "MaxHeap"
            });

            // Construir el heap insertando uno por uno
            for (int i = 0; i < data.Length; i++)
            {
                Insert(data[i]);
            }

            steps.Add(new StepInfo
            {
                Array = heap.ToArray(),
                Description = "MaxHeap construido completamente. El mayor elemento está en la raíz.",
                VisibleNodes = heap.Count,
                Type = "MaxHeap"
            });

            return steps;
        }
    }

    // Clase MinHeap con inserción incremental
    public class MinHeap
    {
        private List<int> heap;
        private List<StepInfo> steps;

        public MinHeap()
        {
            heap = new List<int>();
            steps = new List<StepInfo>();
        }

        private void HeapifyUp(int index)
        {
            if (index == 0) return;

            int parent = (index - 1) / 2;

            if (heap[index] < heap[parent])
            {
                steps.Add(new StepInfo
                {
                    Array = heap.ToArray(),
                    Description = string.Format("Comparando {0} (hijo) con {1} (padre). {0} < {1}, intercambiando...", heap[index], heap[parent]),
                    Highlight = new List<int> { index, parent },
                    VisibleNodes = heap.Count,
                    Type = "MinHeap"
                });

                // Intercambiar
                int temp = heap[index];
                heap[index] = heap[parent];
                heap[parent] = temp;

                steps.Add(new StepInfo
                {
                    Array = heap.ToArray(),
                    Description = string.Format("Intercambiado: {0} subió a la posición [{1}]", temp, parent),
                    Highlight = new List<int> { parent },
                    VisibleNodes = heap.Count,
                    Type = "MinHeap"
                });

                HeapifyUp(parent);
            }
            else
            {
                steps.Add(new StepInfo
                {
                    Array = heap.ToArray(),
                    Description = string.Format("{0} >= {1}. Propiedad MinHeap cumplida", heap[index], heap[parent]),
                    Highlight = new List<int> { index, parent },
                    VisibleNodes = heap.Count,
                    Type = "MinHeap"
                });
            }
        }

        private void Insert(int value)
        {
            heap.Add(value);
            int index = heap.Count - 1;

            steps.Add(new StepInfo
            {
                Array = heap.ToArray(),
                Description = string.Format("Insertando {0} en posición [{1}]", value, index),
                VisibleNodes = heap.Count,
                NewNodeIndex = index,
                Type = "MinHeap"
            });

            if (index > 0)
            {
                HeapifyUp(index);
            }
            else
            {
                steps.Add(new StepInfo
                {
                    Array = heap.ToArray(),
                    Description = "Primera inserción - raíz del árbol",
                    VisibleNodes = heap.Count,
                    Type = "MinHeap"
                });
            }
        }

        public List<StepInfo> BuildAndSort(int[] data)
        {
            steps.Add(new StepInfo
            {
                Array = new int[0],
                Description = "Iniciando construcción del MinHeap insertando nodos uno por uno",
                VisibleNodes = 0,
                Type = "MinHeap"
            });

            // Construir el heap insertando uno por uno
            for (int i = 0; i < data.Length; i++)
            {
                Insert(data[i]);
            }

            steps.Add(new StepInfo
            {
                Array = heap.ToArray(),
                Description = "MinHeap construido completamente. El menor elemento está en la raíz.",
                VisibleNodes = heap.Count,
                Type = "MinHeap"
            });

            return steps;
        }
    }
}