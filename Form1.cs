using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace SimuladorDijkstra;

public partial class Form1 : Form
{
    class Nodo { public int Id { get; set; } public Point Posicion { get; set; } }
    class Arco  { public int Origen { get; set; } public int Destino { get; set; } public int Peso { get; set; } }

    // ── Lienzo ────────────────────────────────────────────────────────────────
    Panel lienzo = new Panel();

    // ── Sección 1: Editar grafo ────────────────────────────────────────────────
    Button btnNodo = new Button();
    Button btnArco = new Button();
    TextBox txtPeso = new TextBox();

    // ── Sección 2: Grafo aleatorio ─────────────────────────────────────────────
    NumericUpDown nudNodos = new NumericUpDown();
    NumericUpDown nudArcos = new NumericUpDown();
    Button btnGrafoAleatorio = new Button();

    // ── Sección 3: Eliminar ────────────────────────────────────────────────────
    ComboBox cboEliminarNodo = new ComboBox();
    Button   btnEliminarNodo = new Button();
    ComboBox cboEliminarArco = new ComboBox();
    Button   btnEliminarArco = new Button();
    Button   btnLimpiar      = new Button();

    // ── Sección 4: Calcular ────────────────────────────────────────────────────
    ComboBox cboMetodo  = new ComboBox();
    ComboBox cboInicio  = new ComboBox();
    ComboBox cboFinal   = new ComboBox();
    Button   btnCalcular      = new Button();
    Button   btnConsultarRuta = new Button();

    // ── Sección 5: Resultados ──────────────────────────────────────────────────
    TextBox txtTiempo      = new TextBox();
    TextBox txtResumen     = new TextBox();
    TextBox txtCaminos     = new TextBox();
    TextBox txtConclusion  = new TextBox();
    TextBox txtCaminoCorto = new TextBox();
    TextBox txtCostoTotal  = new TextBox();

    DataGridView dgvMatrizDistancias = new DataGridView();
    DataGridView dgvMatrizSiguiente  = new DataGridView();

    // ── Estado ─────────────────────────────────────────────────────────────────
    List<Nodo> nodos = new List<Nodo>();
    List<Arco> arcos = new List<Arco>();
    List<int>  caminoMasCorto = new List<int>();

    int[,]? ultimaDistancia = null;
    int[,]? ultimaSiguiente = null;
    int nodosCuandoSeCalculoFloyd = 0;

    bool modoAgregarNodo = true;
    int? nodoOrigen = null;
    int  radio = 22;
    const int INFINITO = 999_999_999;
    Random rng = new Random();

    // ──────────────────────────────────────────────────────────────────────────

    public Form1()
    {
        InitializeComponent();
        Text          = "Simulador de caminos mas cortos";
        Width         = 1180;
        Height        = 760;
        MinimumSize   = new Size(1050, 680);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor     = Color.FromArgb(240, 242, 246);
        Font          = new Font("Segoe UI", 9);
        CrearInterfaz();
    }

    // =========================================================================
    // INTERFAZ — organizada en secciones con separadores visuales
    // =========================================================================

    private void CrearInterfaz()
    {
        // ── Barra de título ────────────────────────────────────────────────────
        var barraTop = new Panel
        {
            Location  = new Point(0, 0),
            Size      = new Size(1200, 46),
            Anchor    = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            BackColor = Color.FromArgb(30, 41, 59)
        };
        Controls.Add(barraTop);

        barraTop.Controls.Add(new Label
        {
            Text      = "  Simulador — Camino más corto",
            Location  = new Point(0, 0),
            Size      = new Size(800, 46),
            Font      = new Font("Segoe UI", 13, FontStyle.Bold),
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleLeft
        });

        // Indicador de modo (arriba derecha)
        Label lblModo = new Label
        {
            Name      = "lblModo",
            Text      = "● Modo: agregar NODO",
            Location  = new Point(750, 0),
            Size      = new Size(380, 46),
            Font      = new Font("Segoe UI", 9, FontStyle.Bold),
            ForeColor = Color.FromArgb(134, 239, 172),
            TextAlign = ContentAlignment.MiddleRight,
            Anchor    = AnchorStyles.Top | AnchorStyles.Right
        };
        barraTop.Controls.Add(lblModo);

        // ── Lienzo ─────────────────────────────────────────────────────────────
        lienzo.Location    = new Point(16, 58);
        lienzo.Size        = new Size(680, 640);
        lienzo.Anchor      = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lienzo.BackColor   = Color.FromArgb(252, 253, 255);
        lienzo.BorderStyle = BorderStyle.FixedSingle;
        lienzo.Paint      += DibujarGrafo;
        lienzo.MouseClick += Lienzo_MouseClick;
        Controls.Add(lienzo);

        // ── Panel lateral (scroll) ──────────────────────────────────────────────
        var panel = new Panel
        {
            Location    = new Point(712, 58),
            Size        = new Size(430, 640),
            Anchor      = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right,
            BackColor   = Color.FromArgb(240, 242, 246),
            AutoScroll  = true
        };
        Controls.Add(panel);

        int y = 10;   // cursor vertical dentro del panel

        // ══════════════════════════════════════════════════════════════════════
        // SECCIÓN 1 — EDITAR GRAFO
        // ══════════════════════════════════════════════════════════════════════
        AgregarSeparador(panel, "1  Editar grafo", ref y);

        // Fila: [Agregar nodo] [Agregar arco]
        btnNodo.Text     = "＋ Agregar nodo";
        btnNodo.Location = new Point(12, y);
        btnNodo.Size     = new Size(196, 36);
        btnNodo.Click   += (s, e) =>
        {
            modoAgregarNodo = true;
            nodoOrigen = null;
            lblModo.Text      = "● Modo: agregar NODO";
            lblModo.ForeColor = Color.FromArgb(134, 239, 172);
            lienzo.Invalidate();
        };
        panel.Controls.Add(btnNodo);

        btnArco.Text     = "⟶ Agregar arco";
        btnArco.Location = new Point(216, y);
        btnArco.Size     = new Size(196, 36);
        btnArco.Click   += (s, e) =>
        {
            modoAgregarNodo = false;
            nodoOrigen = null;
            lblModo.Text      = "● Modo: agregar ARCO";
            lblModo.ForeColor = Color.FromArgb(253, 224, 71);
            lienzo.Invalidate();
        };
        panel.Controls.Add(btnArco);
        y += 44;

        // Peso del arco
        AgregarLabel(panel, "Peso del arco", y); y += 20;
        txtPeso.Location    = new Point(12, y);
        txtPeso.Size        = new Size(100, 28);
        txtPeso.Text        = "1";
        txtPeso.BorderStyle = BorderStyle.FixedSingle;
        txtPeso.BackColor   = Color.White;
        panel.Controls.Add(txtPeso);

        // Nota aclaratoria al lado del peso
        panel.Controls.Add(new Label
        {
            Text      = "← ingresar antes de conectar dos nodos",
            Location  = new Point(120, y + 5),
            Size      = new Size(280, 18),
            ForeColor = Color.FromArgb(100, 116, 139),
            Font      = new Font("Segoe UI", 8)
        });
        y += 36;

        // ══════════════════════════════════════════════════════════════════════
        // SECCIÓN 2 — GRAFO ALEATORIO
        // ══════════════════════════════════════════════════════════════════════
        AgregarSeparador(panel, "2  Grafo aleatorio", ref y);

        AgregarLabel(panel, "Nodos", y);
        var lblArcosRnd = new Label { Text = "Arcos", Location = new Point(120, y), Size = new Size(60, 18), ForeColor = Color.FromArgb(51, 65, 85) };
        panel.Controls.Add(lblArcosRnd);
        y += 20;

        nudNodos.Location = new Point(12,  y);
        nudNodos.Size     = new Size(80, 26);
        nudNodos.Minimum  = 2; nudNodos.Maximum = 15; nudNodos.Value = 5;
        nudNodos.BackColor = Color.White;
        panel.Controls.Add(nudNodos);

        nudArcos.Location = new Point(120, y);
        nudArcos.Size     = new Size(80, 26);
        nudArcos.Minimum  = 1; nudArcos.Maximum = 50; nudArcos.Value = 7;
        nudArcos.BackColor = Color.White;
        panel.Controls.Add(nudArcos);

        btnGrafoAleatorio.Text     = "Generar grafo";
        btnGrafoAleatorio.Location = new Point(216, y - 1);
        btnGrafoAleatorio.Size     = new Size(196, 28);
        btnGrafoAleatorio.Click   += (s, e) => GenerarGrafoAleatorio();
        panel.Controls.Add(btnGrafoAleatorio);
        y += 36;

        // ══════════════════════════════════════════════════════════════════════
        // SECCIÓN 3 — ELIMINAR / LIMPIAR
        // ══════════════════════════════════════════════════════════════════════
        AgregarSeparador(panel, "3  Eliminar", ref y);

        // Fila eliminar nodo
        AgregarLabel(panel, "Nodo a eliminar", y); y += 20;
        cboEliminarNodo.Location      = new Point(12, y);
        cboEliminarNodo.Size          = new Size(290, 26);
        cboEliminarNodo.DropDownStyle = ComboBoxStyle.DropDownList;
        cboEliminarNodo.BackColor     = Color.White;
        panel.Controls.Add(cboEliminarNodo);

        btnEliminarNodo.Text     = "Eliminar";
        btnEliminarNodo.Location = new Point(312, y);
        btnEliminarNodo.Size     = new Size(100, 26);
        btnEliminarNodo.Click   += (s, e) => EliminarNodo();
        panel.Controls.Add(btnEliminarNodo);
        y += 34;

        // Fila eliminar arco
        AgregarLabel(panel, "Arco a eliminar", y); y += 20;
        cboEliminarArco.Location      = new Point(12, y);
        cboEliminarArco.Size          = new Size(290, 26);
        cboEliminarArco.DropDownStyle = ComboBoxStyle.DropDownList;
        cboEliminarArco.BackColor     = Color.White;
        panel.Controls.Add(cboEliminarArco);

        btnEliminarArco.Text     = "Eliminar";
        btnEliminarArco.Location = new Point(312, y);
        btnEliminarArco.Size     = new Size(100, 26);
        btnEliminarArco.Click   += (s, e) => EliminarArco();
        panel.Controls.Add(btnEliminarArco);
        y += 34;

        // Limpiar todo
        btnLimpiar.Text     = "🗑  Limpiar todo el grafo";
        btnLimpiar.Location = new Point(12, y);
        btnLimpiar.Size     = new Size(400, 30);
        btnLimpiar.Click   += (s, e) => Limpiar();
        panel.Controls.Add(btnLimpiar);
        y += 38;

        // ══════════════════════════════════════════════════════════════════════
        // SECCIÓN 4 — CALCULAR
        // ══════════════════════════════════════════════════════════════════════
        AgregarSeparador(panel, "4  Calcular camino más corto", ref y);

        // Fila: Método
        AgregarLabel(panel, "Algoritmo", y); y += 20;
        cboMetodo.Location      = new Point(12, y);
        cboMetodo.Size          = new Size(400, 26);
        cboMetodo.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMetodo.BackColor     = Color.White;
        cboMetodo.Items.AddRange(new object[] { "Dijkstra", "Floyd-Warshall" });
        cboMetodo.SelectedIndex = 0;
        cboMetodo.SelectedIndexChanged += (s, e) =>
        {
            bool esDijkstra = cboMetodo.SelectedItem?.ToString() == "Dijkstra";
            btnConsultarRuta.Visible    = !esDijkstra;
            dgvMatrizDistancias.Visible = false;
            dgvMatrizSiguiente.Visible  = false;
        };
        panel.Controls.Add(cboMetodo);
        y += 34;

        // Fila: Nodo inicio y fin lado a lado
        AgregarLabel(panel, "Nodo origen", y);
        var lblFin = new Label { Text = "Nodo destino", Location = new Point(216, y), Size = new Size(196, 18), ForeColor = Color.FromArgb(51, 65, 85) };
        panel.Controls.Add(lblFin);
        y += 20;

        cboInicio.Location      = new Point(12, y);
        cboInicio.Size          = new Size(196, 26);
        cboInicio.DropDownStyle = ComboBoxStyle.DropDownList;
        cboInicio.BackColor     = Color.White;
        panel.Controls.Add(cboInicio);

        cboFinal.Location      = new Point(216, y);
        cboFinal.Size          = new Size(196, 26);
        cboFinal.DropDownStyle = ComboBoxStyle.DropDownList;
        cboFinal.BackColor     = Color.White;
        panel.Controls.Add(cboFinal);
        y += 34;

        // Botones calcular / consultar
        btnCalcular.Text     = "▶  Calcular";
        btnCalcular.Location = new Point(12, y);
        btnCalcular.Size     = new Size(196, 36);
        btnCalcular.Click   += (s, e) => CalcularSegunMetodo();
        panel.Controls.Add(btnCalcular);

        btnConsultarRuta.Text     = "Consultar ruta (Floyd)";
        btnConsultarRuta.Location = new Point(216, y);
        btnConsultarRuta.Size     = new Size(196, 36);
        btnConsultarRuta.Visible  = false;
        btnConsultarRuta.Click   += (s, e) => ConsultarRutaFloyd();
        panel.Controls.Add(btnConsultarRuta);
        y += 44;

        // ══════════════════════════════════════════════════════════════════════
        // SECCIÓN 5 — RESULTADOS
        // ══════════════════════════════════════════════════════════════════════
        AgregarSeparador(panel, "5  Resultados", ref y);

        // Tiempo de ejecución — caja especial verde
        AgregarLabel(panel, "Tiempo de ejecución", y); y += 20;
        txtTiempo.Location    = new Point(12, y);
        txtTiempo.Size        = new Size(400, 90);
        txtTiempo.Multiline   = true;
        txtTiempo.ReadOnly    = true;
        txtTiempo.BackColor   = Color.FromArgb(236, 253, 245);
        txtTiempo.ForeColor   = Color.FromArgb(6, 95, 70);
        txtTiempo.BorderStyle = BorderStyle.FixedSingle;
        txtTiempo.Font        = new Font("Consolas", 8, FontStyle.Bold);
        panel.Controls.Add(txtTiempo);
        y += 98;

        // Cajas de resultado estándar
        AgregarCajaResultado(panel, "Resumen",           txtResumen,     ref y, 50);
        AgregarCajaResultado(panel, "Todos los caminos", txtCaminos,     ref y, 110);
        AgregarCajaResultado(panel, "Conclusión",        txtConclusion,  ref y, 42);
        AgregarCajaResultado(panel, "Camino más corto",  txtCaminoCorto, ref y, 36);
        AgregarCajaResultado(panel, "Costo total",       txtCostoTotal,  ref y, 36);

        // Matrices Floyd (ocultas por defecto)
        AgregarLabel(panel, "Matriz de distancias (Floyd-Warshall)", y); y += 20;
        dgvMatrizDistancias.Location          = new Point(12, y);
        dgvMatrizDistancias.Size              = new Size(400, 160);
        dgvMatrizDistancias.ReadOnly          = true;
        dgvMatrizDistancias.AllowUserToAddRows    = false;
        dgvMatrizDistancias.AllowUserToDeleteRows = false;
        dgvMatrizDistancias.RowHeadersVisible = true;
        dgvMatrizDistancias.Visible           = false;
        dgvMatrizDistancias.BackgroundColor   = Color.White;
        panel.Controls.Add(dgvMatrizDistancias);
        y += 168;

        AgregarLabel(panel, "Matriz siguiente (Floyd-Warshall)", y); y += 20;
        dgvMatrizSiguiente.Location          = new Point(12, y);
        dgvMatrizSiguiente.Size              = new Size(400, 160);
        dgvMatrizSiguiente.ReadOnly          = true;
        dgvMatrizSiguiente.AllowUserToAddRows    = false;
        dgvMatrizSiguiente.AllowUserToDeleteRows = false;
        dgvMatrizSiguiente.RowHeadersVisible = true;
        dgvMatrizSiguiente.Visible           = false;
        dgvMatrizSiguiente.BackgroundColor   = Color.White;
        panel.Controls.Add(dgvMatrizSiguiente);
        y += 168;

        // ── Aplicar estilos ────────────────────────────────────────────────────
        EstiloBoton(btnNodo,           Color.FromArgb(37,  99, 235));
        EstiloBoton(btnArco,           Color.FromArgb(14, 165, 133));
        EstiloBoton(btnCalcular,       Color.FromArgb(220,  38,  38));
        EstiloBoton(btnConsultarRuta,  Color.FromArgb(37,  99, 235));
        EstiloBoton(btnLimpiar,        Color.FromArgb(100, 116, 139));
        EstiloBoton(btnEliminarNodo,   Color.FromArgb(234,  88,  12));
        EstiloBoton(btnEliminarArco,   Color.FromArgb(234,  88,  12));
        EstiloBoton(btnGrafoAleatorio, Color.FromArgb(109,  40, 217));
    }

    // ── Helpers de UI ──────────────────────────────────────────────────────────

    /// Dibuja un bloque de sección con fondo gris oscuro y título en blanco
    private void AgregarSeparador(Panel panel, string titulo, ref int y)
    {
        y += 6;
        var bg = new Panel
        {
            Location  = new Point(0, y),
            Size      = new Size(430, 26),
            BackColor = Color.FromArgb(51, 65, 85)
        };
        bg.Controls.Add(new Label
        {
            Text      = titulo,
            Location  = new Point(12, 0),
            Size      = new Size(400, 26),
            Font      = new Font("Segoe UI", 9, FontStyle.Bold),
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleLeft
        });
        panel.Controls.Add(bg);
        y += 32;
    }

    private void AgregarLabel(Panel panel, string texto, int y)
    {
        panel.Controls.Add(new Label
        {
            Text      = texto,
            Location  = new Point(12, y),
            Size      = new Size(400, 18),
            ForeColor = Color.FromArgb(51, 65, 85),
            Font      = new Font("Segoe UI", 8)
        });
    }

    private void AgregarCajaResultado(Panel panel, string titulo, TextBox cuadro, ref int y, int alto)
    {
        AgregarLabel(panel, titulo, y); y += 19;
        cuadro.Location    = new Point(12, y);
        cuadro.Size        = new Size(400, alto);
        cuadro.Multiline   = true;
        cuadro.ScrollBars  = ScrollBars.Vertical;
        cuadro.ReadOnly    = true;
        cuadro.BackColor   = Color.White;
        cuadro.BorderStyle = BorderStyle.FixedSingle;
        cuadro.Font        = new Font("Consolas", 8);
        panel.Controls.Add(cuadro);
        y += alto + 10;
    }

    private void EstiloBoton(Button b, Color color)
    {
        b.BackColor = color;
        b.ForeColor = Color.White;
        b.FlatStyle = FlatStyle.Flat;
        b.FlatAppearance.BorderSize = 0;
        b.Font   = new Font("Segoe UI", 9, FontStyle.Bold);
        b.Cursor = Cursors.Hand;
    }

    // =========================================================================
    // GRAFO ALEATORIO
    // =========================================================================

    private void GenerarGrafoAleatorio()
    {
        Limpiar();

        int cantNodos = (int)nudNodos.Value;
        int cantArcos = (int)nudArcos.Value;

        int anchoL = lienzo.Width  - 80;
        int altoL  = lienzo.Height - 80;

        for (int i = 0; i < cantNodos; i++)
        {
            double angulo = 2 * Math.PI * i / cantNodos - Math.PI / 2;
            int cx = lienzo.Width  / 2 + (int)(anchoL / 2.2 * Math.Cos(angulo));
            int cy = lienzo.Height / 2 + (int)(altoL  / 2.2 * Math.Sin(angulo));
            nodos.Add(new Nodo { Id = i + 1, Posicion = new Point(cx, cy) });
        }

        // Garantizar conectividad mínima
        for (int i = 1; i < cantNodos; i++)
            arcos.Add(new Arco { Origen = i, Destino = i + 1, Peso = rng.Next(1, 20) });

        // Arcos extra aleatorios
        int extra = Math.Max(0, cantArcos - (cantNodos - 1));
        int intentos = 0;
        while (extra > 0 && intentos++ < 500)
        {
            int o = rng.Next(1, cantNodos + 1);
            int d = rng.Next(1, cantNodos + 1);
            if (o == d || arcos.Any(a => a.Origen == o && a.Destino == d)) continue;
            arcos.Add(new Arco { Origen = o, Destino = d, Peso = rng.Next(1, 20) });
            extra--;
        }

        ActualizarDesplegables();
        LimpiarResultados();
        lienzo.Invalidate();
    }

    // =========================================================================
    // INTERACCIÓN CON EL LIENZO
    // =========================================================================

    private void Lienzo_MouseClick(object? sender, MouseEventArgs e)
    {
        caminoMasCorto.Clear();

        if (modoAgregarNodo)
        {
            nodos.Add(new Nodo { Id = nodos.Count + 1, Posicion = e.Location });
            ActualizarDesplegables();
            LimpiarResultados();
            lienzo.Invalidate();
            return;
        }

        Nodo? nodoClic = BuscarNodo(e.Location);
        if (nodoClic == null) return;

        if (nodoOrigen == null) { nodoOrigen = nodoClic.Id; lienzo.Invalidate(); return; }

        int origen = nodoOrigen.Value, destino = nodoClic.Id;
        nodoOrigen = null;

        if (origen == destino) { lienzo.Invalidate(); return; }

        if (!int.TryParse(txtPeso.Text, out int peso) || peso <= 0)
        { MessageBox.Show("Ingrese un peso válido mayor que cero."); lienzo.Invalidate(); return; }

        if (!arcos.Any(a => a.Origen == origen && a.Destino == destino && a.Peso == peso))
            arcos.Add(new Arco { Origen = origen, Destino = destino, Peso = peso });

        InvalidarMatricesFloyd();
        ActualizarDesplegables();
        LimpiarResultados();
        lienzo.Invalidate();
    }

    private Nodo? BuscarNodo(Point p)
    {
        foreach (Nodo n in nodos)
        {
            double d = Math.Sqrt(Math.Pow(p.X - n.Posicion.X, 2) + Math.Pow(p.Y - n.Posicion.Y, 2));
            if (d <= radio) return n;
        }
        return null;
    }

    // =========================================================================
    // DIBUJO
    // =========================================================================

    private void DibujarGrafo(object? sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.FromArgb(252, 253, 255));

        foreach (Arco arco in arcos)
        {
            Nodo? on = nodos.FirstOrDefault(n => n.Id == arco.Origen);
            Nodo? dn = nodos.FirstOrDefault(n => n.Id == arco.Destino);
            if (on == null || dn == null) continue;

            Point ini = AcortarLinea(on.Posicion, dn.Posicion, radio);
            Point fin = AcortarLinea(dn.Posicion, on.Posicion, radio);

            if (arcos.Any(a => a.Origen == arco.Destino && a.Destino == arco.Origen))
            { var sep = SepararLinea(ini, fin, 12); ini = sep[0]; fin = sep[1]; }

            bool enCamino = ArcoEstaEnCaminoCorto(arco);
            using Pen lapiz = enCamino ? new Pen(Color.FromArgb(220, 38, 38), 4) : new Pen(Color.FromArgb(37, 99, 235), 2);
            lapiz.CustomEndCap = enCamino ? new AdjustableArrowCap(8, 8) : new AdjustableArrowCap(6, 6);
            g.DrawLine(lapiz, ini, fin);

            int mx = (ini.X + fin.X) / 2, my = (ini.Y + fin.Y) / 2;
            var caja = new Rectangle(mx - 16, my - 13, 40, 26);
            using var fp = new SolidBrush(Color.White);
            using var bp = new Pen(Color.FromArgb(203, 213, 225));
            using var ff = new Font("Segoe UI", 9, FontStyle.Bold);
            g.FillRectangle(fp, caja); g.DrawRectangle(bp, caja);
            g.DrawString(arco.Peso.ToString(), ff, Brushes.Black, mx - 5, my - 8);
        }

        foreach (Nodo nodo in nodos)
        {
            var circ  = new Rectangle(nodo.Posicion.X - radio, nodo.Posicion.Y - radio, radio * 2, radio * 2);
            Color c   = Color.FromArgb(219, 234, 254);
            if (caminoMasCorto.Contains(nodo.Id)) c = Color.FromArgb(254, 202, 202);
            if (nodoOrigen == nodo.Id)             c = Color.FromArgb(253, 230, 138);

            using var rel = new SolidBrush(c);
            using var bor = new Pen(Color.FromArgb(45, 55, 72), 2);
            using var fn  = new Font("Segoe UI", 10, FontStyle.Bold);
            using var sf  = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.FillEllipse(rel, circ); g.DrawEllipse(bor, circ);
            g.DrawString(nodo.Id.ToString(), fn, Brushes.Black, circ, sf);
        }
    }

    private bool ArcoEstaEnCaminoCorto(Arco arco)
    {
        for (int i = 0; i < caminoMasCorto.Count - 1; i++)
            if (caminoMasCorto[i] == arco.Origen && caminoMasCorto[i + 1] == arco.Destino)
            {
                int min = arcos.Where(a => a.Origen == arco.Origen && a.Destino == arco.Destino).Min(a => a.Peso);
                return arco.Peso == min;
            }
        return false;
    }

    private Point AcortarLinea(Point desde, Point hacia, int dist)
    {
        double dx = hacia.X - desde.X, dy = hacia.Y - desde.Y;
        double lon = Math.Sqrt(dx * dx + dy * dy);
        if (lon == 0) return desde;
        return new Point(desde.X + (int)(dx / lon * dist), desde.Y + (int)(dy / lon * dist));
    }

    private Point[] SepararLinea(Point ini, Point fin, int sep)
    {
        double dx = fin.X - ini.X, dy = fin.Y - ini.Y;
        double lon = Math.Sqrt(dx * dx + dy * dy);
        if (lon == 0) return new[] { ini, fin };
        double nx = -dy / lon, ny = dx / lon;
        return new[]
        {
            new Point(ini.X + (int)(nx * sep), ini.Y + (int)(ny * sep)),
            new Point(fin.X + (int)(nx * sep), fin.Y + (int)(ny * sep))
        };
    }

    // =========================================================================
    // CÁLCULO
    // =========================================================================

    private void CalcularSegunMetodo()
    {
        if (cboMetodo.SelectedItem?.ToString() == "Dijkstra") CalcularDijkstra();
        else CalcularFloydWarshall();
    }

    // ── Dijkstra ──────────────────────────────────────────────────────────────

    private void CalcularDijkstra()
    {
        dgvMatrizDistancias.Visible = false;
        dgvMatrizSiguiente.Visible  = false;

        if (nodos.Count == 0) { MessageBox.Show("No hay nodos en el grafo."); return; }
        if (cboInicio.SelectedItem == null || cboFinal.SelectedItem == null)
        { MessageBox.Show("Seleccione nodo origen y destino."); return; }

        int inicio = Convert.ToInt32(cboInicio.SelectedItem);
        int final  = Convert.ToInt32(cboFinal.SelectedItem);
        if (inicio == final) { MessageBox.Show("El origen y el destino no pueden ser el mismo nodo."); return; }

        int maxId = nodos.Max(n => n.Id);

        var swBrute = Stopwatch.StartNew();
        var todosCaminos = new List<List<int>>();
        BuscarCaminos(inicio, final, new bool[maxId + 1], new List<int>(), todosCaminos, maxId);
        swBrute.Stop();

        var swDijk = Stopwatch.StartNew();
        var (camino, costo) = Dijkstra(inicio, final);
        swDijk.Stop();

        caminoMasCorto = camino;
        LimpiarResultados();
        MostrarTiempo("Dijkstra", swDijk.Elapsed, swBrute.Elapsed);

        txtResumen.Text =
            "Método : Dijkstra" + Environment.NewLine +
            "Nodos  : " + nodos.Count + "   Arcos : " + arcos.Count + Environment.NewLine +
            "Caminos encontrados : " + todosCaminos.Count;

        if (todosCaminos.Count == 0)
            txtCaminos.Text = "No existe ningún camino entre estos nodos.";
        else
            foreach (var c in todosCaminos)
                txtCaminos.AppendText("• " + string.Join(" → ", c) + "  (costo " + CalcularCostoCamino(c) + ")" + Environment.NewLine);

        EscribirConclusion(inicio, final, caminoMasCorto, costo);
        lienzo.Invalidate();
    }

    private (List<int> camino, int costo) Dijkstra(int inicio, int final)
    {
        int n = nodos.Count;
        int[] dist = new int[n + 1]; bool[] vis = new bool[n + 1]; int[] ant = new int[n + 1];
        for (int i = 1; i <= n; i++) { dist[i] = INFINITO; ant[i] = -1; }
        dist[inicio] = 0;

        for (int iter = 0; iter < n; iter++)
        {
            int actual = -1, menor = INFINITO;
            for (int j = 1; j <= n; j++)
                if (!vis[j] && dist[j] < menor) { menor = dist[j]; actual = j; }
            if (actual == -1 || actual == final) break;
            vis[actual] = true;

            foreach (var g in arcos.Where(a => a.Origen == actual).GroupBy(a => a.Destino)
                                   .Select(g => new { g.Key, Peso = g.Min(a => a.Peso) }))
            {
                if (vis[g.Key]) continue;
                int nueva = dist[actual] + g.Peso;
                if (nueva < dist[g.Key]) { dist[g.Key] = nueva; ant[g.Key] = actual; }
            }
        }

        if (dist[final] == INFINITO) return (new List<int>(), INFINITO);

        var camino = new List<int>();
        for (int nodo = final; nodo != -1; nodo = ant[nodo]) camino.Add(nodo);
        camino.Reverse();
        if (camino[0] != inicio) return (new List<int>(), INFINITO);
        return (camino, dist[final]);
    }

    private void BuscarCaminos(int actual, int final, bool[] vis, List<int> actual2, List<List<int>> caminos, int maxId)
    {
        if (actual < 0 || actual > maxId) return;
        vis[actual] = true; actual2.Add(actual);
        if (actual == final) caminos.Add(new List<int>(actual2));
        else foreach (Arco a in arcos.Where(a => a.Origen == actual))
            if (a.Destino <= maxId && !vis[a.Destino])
                BuscarCaminos(a.Destino, final, vis, actual2, caminos, maxId);
        actual2.RemoveAt(actual2.Count - 1); vis[actual] = false;
    }

    // ── Floyd-Warshall ────────────────────────────────────────────────────────

    private void CalcularFloydWarshall()
    {
        if (nodos.Count == 0) { MessageBox.Show("No hay nodos en el grafo."); return; }

        var sw = Stopwatch.StartNew();
        var (distancias, siguiente) = FloydWarshall();
        sw.Stop();

        ultimaDistancia = distancias; ultimaSiguiente = siguiente;
        nodosCuandoSeCalculoFloyd = nodos.Count;

        MostrarMatrizDistancias(ultimaDistancia);
        MostrarMatrizSiguiente(ultimaSiguiente);
        LimpiarResultados();
        caminoMasCorto.Clear();
        MostrarTiempo("Floyd-Warshall", sw.Elapsed, null);

        txtResumen.Text =
            "Método : Floyd-Warshall" + Environment.NewLine +
            "Nodos  : " + nodos.Count + "   Arcos : " + arcos.Count + Environment.NewLine +
            "Calcula caminos mínimos entre TODOS los pares.";

        txtCaminos.Text   = "Seleccione origen y destino, luego presione 'Consultar ruta (Floyd)'.";
        txtConclusion.Text = "Ver matriz de distancias para todos los pares.";

        dgvMatrizDistancias.Visible = true;
        dgvMatrizSiguiente.Visible  = true;
        lienzo.Invalidate();
    }

    private (int[,], int[,]) FloydWarshall()
    {
        int n = nodos.Count;
        var dist = new int[n + 1, n + 1]; var sig = new int[n + 1, n + 1];
        for (int i = 1; i <= n; i++) for (int j = 1; j <= n; j++)
        { dist[i,j] = (i==j) ? 0 : INFINITO; sig[i,j] = (i==j) ? j : -1; }

        foreach (Arco a in arcos)
            if (a.Peso < dist[a.Origen, a.Destino]) { dist[a.Origen, a.Destino] = a.Peso; sig[a.Origen, a.Destino] = a.Destino; }

        for (int k = 1; k <= n; k++) for (int i = 1; i <= n; i++)
        {
            if (dist[i,k] == INFINITO) continue;
            for (int j = 1; j <= n; j++)
            {
                if (dist[k,j] == INFINITO) continue;
                int nv = dist[i,k] + dist[k,j];
                if (nv < dist[i,j]) { dist[i,j] = nv; sig[i,j] = sig[i,k]; }
            }
        }
        return (dist, sig);
    }

    private void ConsultarRutaFloyd()
    {
        if (ultimaDistancia == null || ultimaSiguiente == null)
        { MessageBox.Show("Primero ejecute Floyd-Warshall."); return; }
        if (nodos.Count != nodosCuandoSeCalculoFloyd)
        { MessageBox.Show("El grafo cambió. Ejecute Floyd-Warshall de nuevo."); return; }
        if (cboInicio.SelectedItem == null || cboFinal.SelectedItem == null)
        { MessageBox.Show("Seleccione origen y destino."); return; }

        int inicio = Convert.ToInt32(cboInicio.SelectedItem);
        int final  = Convert.ToInt32(cboFinal.SelectedItem);

        if (inicio == final) { txtCaminoCorto.Text = inicio.ToString(); txtCostoTotal.Text = "0"; lienzo.Invalidate(); return; }

        caminoMasCorto = ReconstruirCaminoFloyd(inicio, final, ultimaSiguiente, nodosCuandoSeCalculoFloyd);
        if (caminoMasCorto.Count == 0)
        { txtCaminoCorto.Text = "No existe camino"; txtCostoTotal.Text = "INF"; }
        else
        { txtCaminoCorto.Text = string.Join(" → ", caminoMasCorto); txtCostoTotal.Text = ultimaDistancia[inicio, final].ToString(); }
        lienzo.Invalidate();
    }

    private List<int> ReconstruirCaminoFloyd(int inicio, int final, int[,] sig, int n)
    {
        if (sig[inicio, final] == -1) return new List<int>();
        var camino = new List<int> { inicio };
        int actual = inicio, pasos = 0;
        while (actual != final)
        {
            actual = sig[actual, final];
            if (actual == -1) return new List<int>();
            camino.Add(actual);
            if (++pasos > n) return new List<int>();
        }
        return camino;
    }

    // =========================================================================
    // TIEMPO
    // =========================================================================

    private void MostrarTiempo(string metodo, TimeSpan t, TimeSpan? tBrute)
    {
        int v = nodos.Count, e = arcos.Count;
        long opsDijk  = (long)v * v;
        long opsFloyd = (long)v * v * v;

        string lineas =
            $"Algoritmo   : {metodo}" + Environment.NewLine +
            $"Tiempo      : {FormatTiempo(t)}" +
            (tBrute.HasValue ? $"  (+búsqueda exhaustiva: {FormatTiempo(tBrute.Value)})" : "") + Environment.NewLine +
            $"Nodos V={v}  Arcos E={e}" + Environment.NewLine +
            (metodo == "Dijkstra"
                ? $"O(V²) = {opsDijk:N0} ops  |  Floyd sería O(V³) = {opsFloyd:N0} ops"
                : $"O(V³) = {opsFloyd:N0} ops  |  Dijkstra sería O(V²) = {opsDijk:N0} ops");

        txtTiempo.Text = lineas;
    }

    private static string FormatTiempo(TimeSpan t)
    {
        if (t.TotalMilliseconds < 0.001) return "< 0.001 ms";
        if (t.TotalMilliseconds < 1)     return $"{t.TotalMilliseconds:F4} ms";
        if (t.TotalSeconds < 1)          return $"{t.TotalMilliseconds:F2} ms";
        return $"{t.TotalSeconds:F3} s";
    }

    // =========================================================================
    // RESULTADOS
    // =========================================================================

    private void EscribirConclusion(int inicio, int final, List<int> camino, int costo)
    {
        txtConclusion.Text = $"Camino más corto de nodo {inicio} → nodo {final}:";
        if (camino.Count == 0) { txtCaminoCorto.Text = "No existe camino."; txtCostoTotal.Text = "—"; return; }
        txtCaminoCorto.Text = string.Join(" → ", camino);
        txtCostoTotal.Text  = DetalleCosto(camino) + " = " + costo;
    }

    private void MostrarMatrizDistancias(int[,] m)
    {
        dgvMatrizDistancias.Columns.Clear(); dgvMatrizDistancias.Rows.Clear();
        int n = nodos.Count; dgvMatrizDistancias.ColumnCount = n;
        for (int i = 0; i < n; i++) { dgvMatrizDistancias.Columns[i].Name = (i+1).ToString(); dgvMatrizDistancias.Columns[i].Width = 42; }
        for (int f = 1; f <= n; f++)
        {
            object[] d = new object[n];
            for (int c = 1; c <= n; c++) d[c-1] = m[f,c] >= INFINITO ? "∞" : m[f,c].ToString();
            dgvMatrizDistancias.Rows.Add(d);
            dgvMatrizDistancias.Rows[f-1].HeaderCell.Value = f.ToString();
        }
    }

    private void MostrarMatrizSiguiente(int[,] m)
    {
        dgvMatrizSiguiente.Columns.Clear(); dgvMatrizSiguiente.Rows.Clear();
        int n = nodos.Count; dgvMatrizSiguiente.ColumnCount = n;
        for (int i = 0; i < n; i++) { dgvMatrizSiguiente.Columns[i].Name = (i+1).ToString(); dgvMatrizSiguiente.Columns[i].Width = 42; }
        for (int f = 1; f <= n; f++)
        {
            object[] d = new object[n];
            for (int c = 1; c <= n; c++) d[c-1] = m[f,c] == -1 ? "—" : m[f,c].ToString();
            dgvMatrizSiguiente.Rows.Add(d);
            dgvMatrizSiguiente.Rows[f-1].HeaderCell.Value = f.ToString();
        }
    }

    private int CalcularCostoCamino(List<int> camino)
    {
        int costo = 0;
        for (int i = 0; i < camino.Count - 1; i++)
        {
            var a = arcos.Where(x => x.Origen == camino[i] && x.Destino == camino[i+1]).OrderBy(x => x.Peso).FirstOrDefault();
            if (a != null) costo += a.Peso;
        }
        return costo;
    }

    private string DetalleCosto(List<int> camino)
    {
        var p = new List<string>();
        for (int i = 0; i < camino.Count - 1; i++)
        {
            var a = arcos.Where(x => x.Origen == camino[i] && x.Destino == camino[i+1]).OrderBy(x => x.Peso).FirstOrDefault();
            if (a != null) p.Add(a.Peso.ToString());
        }
        return p.Count == 0 ? "0" : string.Join(" + ", p);
    }

    // =========================================================================
    // GESTIÓN NODOS / ARCOS
    // =========================================================================

    private void ActualizarDesplegables()
    {
        cboInicio.Items.Clear(); cboFinal.Items.Clear();
        cboEliminarNodo.Items.Clear(); cboEliminarArco.Items.Clear();
        foreach (Nodo n in nodos.OrderBy(n => n.Id))
        { cboInicio.Items.Add(n.Id); cboFinal.Items.Add(n.Id); cboEliminarNodo.Items.Add(n.Id); }
        foreach (Arco a in arcos)
            cboEliminarArco.Items.Add($"{a.Origen} → {a.Destino}  (peso {a.Peso})");
        if (cboInicio.Items.Count > 0)       cboInicio.SelectedIndex = 0;
        if (cboFinal.Items.Count > 0)        cboFinal.SelectedIndex  = cboFinal.Items.Count > 1 ? 1 : 0;
        if (cboEliminarNodo.Items.Count > 0) cboEliminarNodo.SelectedIndex = 0;
        if (cboEliminarArco.Items.Count > 0) cboEliminarArco.SelectedIndex = 0;
    }

    private void EliminarNodo()
    {
        if (cboEliminarNodo.SelectedItem == null) return;
        int id = Convert.ToInt32(cboEliminarNodo.SelectedItem);
        nodos.RemoveAll(n => n.Id == id);
        arcos.RemoveAll(a => a.Origen == id || a.Destino == id);
        RenumerarNodos(); InvalidarMatricesFloyd();
        caminoMasCorto.Clear(); nodoOrigen = null;
        LimpiarResultados(); ActualizarDesplegables(); lienzo.Invalidate();
    }

    private void EliminarArco()
    {
        int idx = cboEliminarArco.SelectedIndex;
        if (idx < 0 || idx >= arcos.Count) return;
        arcos.RemoveAt(idx);
        InvalidarMatricesFloyd(); caminoMasCorto.Clear(); nodoOrigen = null;
        LimpiarResultados(); ActualizarDesplegables(); lienzo.Invalidate();
    }

    private void RenumerarNodos()
    {
        var mapa = new Dictionary<int, int>();
        for (int i = 0; i < nodos.Count; i++) { mapa[nodos[i].Id] = i + 1; nodos[i].Id = i + 1; }
        foreach (Arco a in arcos) { a.Origen = mapa[a.Origen]; a.Destino = mapa[a.Destino]; }
    }

    private void InvalidarMatricesFloyd()
    { ultimaDistancia = null; ultimaSiguiente = null; nodosCuandoSeCalculoFloyd = 0; }

    private void LimpiarResultados()
    {
        txtResumen.Clear(); txtCaminos.Clear(); txtConclusion.Clear();
        txtCaminoCorto.Clear(); txtCostoTotal.Clear(); txtTiempo.Clear();
    }

    private void Limpiar()
    {
        nodos.Clear(); arcos.Clear(); caminoMasCorto.Clear(); InvalidarMatricesFloyd();
        cboInicio.Items.Clear(); cboFinal.Items.Clear();
        cboEliminarNodo.Items.Clear(); cboEliminarArco.Items.Clear();
        dgvMatrizDistancias.Columns.Clear(); dgvMatrizDistancias.Rows.Clear();
        dgvMatrizSiguiente.Columns.Clear();  dgvMatrizSiguiente.Rows.Clear();
        dgvMatrizDistancias.Visible = false; dgvMatrizSiguiente.Visible = false;
        LimpiarResultados(); nodoOrigen = null; lienzo.Invalidate();
    }
}