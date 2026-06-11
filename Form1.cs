using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace SimuladorDijkstra;

public partial class Form1 : Form
{
    class Nodo
    {
        public int Id { get; set; }
        public Point Posicion { get; set; }
    }

    class Arco
    {
        public int Origen { get; set; }
        public int Destino { get; set; }
        public int Peso { get; set; }
    }

    Panel lienzo = new Panel();

    Button btnNodo = new Button();
    Button btnArco = new Button();
    Button btnCalcular = new Button();
    Button btnLimpiar = new Button();
    Button btnEliminarNodo = new Button();
    Button btnEliminarArco = new Button();

    TextBox txtPeso = new TextBox();
    ComboBox cboInicio = new ComboBox();
    ComboBox cboFinal = new ComboBox();
    ComboBox cboEliminarNodo = new ComboBox();
    ComboBox cboEliminarArco = new ComboBox();
    TextBox txtResultados = new TextBox();

    List<Nodo> nodos = new List<Nodo>();
    List<Arco> arcos = new List<Arco>();
    List<int> caminoMasCorto = new List<int>();

    bool modoAgregarNodo = true;
    int? nodoOrigen = null;
    int radio = 22;

    public Form1()
    {
        InitializeComponent();

        Text = "Simulador Dijkstra";
        Width = 1080;
        Height = 720;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 10);

        CrearInterfaz();
    }

    private void CrearInterfaz()
    {
        Label titulo = new Label();
        titulo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        titulo.Text = "¿Cual es el camino mas corto?";
        titulo.Location = new Point(20, 10);
        titulo.Size = new Size(650, 35);
        titulo.Font = new Font("Segoe UI", 16, FontStyle.Bold);
        titulo.ForeColor = Color.White;
        titulo.TextAlign = ContentAlignment.MiddleLeft;
        titulo.BackColor = Color.DarkBlue;
        titulo.BorderStyle = BorderStyle.FixedSingle;
        Controls.Add(titulo);

        lienzo.Location = new Point(20, 55);
        lienzo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lienzo.Size = new Size(660, 590);
        lienzo.BackColor = Color.FromArgb(252, 253, 255);
        lienzo.BorderStyle = BorderStyle.FixedSingle;
        lienzo.Paint += DibujarGrafo;
        lienzo.MouseClick += Lienzo_MouseClick;
        Controls.Add(lienzo);

        Panel panelLateral = new Panel();
        panelLateral.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
        panelLateral.Location = new Point(705, 55);
        panelLateral.Size = new Size(330, 590);
        panelLateral.BackColor = Color.White;
        panelLateral.BorderStyle = BorderStyle.FixedSingle;
        panelLateral.AutoScroll = true;
        Controls.Add(panelLateral);

        Label tituloPanel = new Label();
        tituloPanel.Text = "Controles";
        tituloPanel.Location = new Point(20, 15);
        tituloPanel.Size = new Size(250, 30);
        tituloPanel.Font = new Font("Segoe UI", 14, FontStyle.Bold);
        tituloPanel.ForeColor = Color.FromArgb(30, 41, 59);
        panelLateral.Controls.Add(tituloPanel);

        btnNodo.Text = "Agregar nodo";
        btnNodo.Location = new Point(20, 60);
        btnNodo.Size = new Size(285, 38);
        btnNodo.Click += (s, e) =>
        {
            modoAgregarNodo = true;
            nodoOrigen = null;
            lienzo.Invalidate();
        };
        panelLateral.Controls.Add(btnNodo);

        btnArco.Text = "Agregar arco";
        btnArco.Location = new Point(20, 108);
        btnArco.Size = new Size(285, 38);
        btnArco.Click += (s, e) =>
        {
            modoAgregarNodo = false;
            nodoOrigen = null;
            lienzo.Invalidate();
        };
        panelLateral.Controls.Add(btnArco);

        Label lblPeso = new Label();
        lblPeso.Text = "Peso del arco";
        lblPeso.Location = new Point(20, 165);
        lblPeso.Size = new Size(285, 25);
        lblPeso.ForeColor = Color.FromArgb(51, 65, 85);
        panelLateral.Controls.Add(lblPeso);

        txtPeso.Location = new Point(20, 192);
        txtPeso.Size = new Size(285, 30);
        txtPeso.Text = "1";
        txtPeso.BorderStyle = BorderStyle.FixedSingle;
        panelLateral.Controls.Add(txtPeso);

        Label lblInicio = new Label();
        lblInicio.Text = "Nodo inicial";
        lblInicio.Location = new Point(20, 235);
        lblInicio.Size = new Size(285, 25);
        lblInicio.ForeColor = Color.FromArgb(51, 65, 85);
        panelLateral.Controls.Add(lblInicio);

        cboInicio.Location = new Point(20, 262);
        cboInicio.Size = new Size(285, 30);
        cboInicio.DropDownStyle = ComboBoxStyle.DropDownList;
        panelLateral.Controls.Add(cboInicio);

        Label lblFinal = new Label();
        lblFinal.Text = "Nodo final";
        lblFinal.Location = new Point(20, 305);
        lblFinal.Size = new Size(285, 25);
        lblFinal.ForeColor = Color.FromArgb(51, 65, 85);
        panelLateral.Controls.Add(lblFinal);

        cboFinal.Location = new Point(20, 332);
        cboFinal.Size = new Size(285, 30);
        cboFinal.DropDownStyle = ComboBoxStyle.DropDownList;
        panelLateral.Controls.Add(cboFinal);

        btnCalcular.Text = "Calcular caminos";
        btnCalcular.Location = new Point(20, 382);
        btnCalcular.Size = new Size(285, 38);
        btnCalcular.Click += (s, e) => CalcularCaminos();
        panelLateral.Controls.Add(btnCalcular);

        btnLimpiar.Text = "Limpiar";
        btnLimpiar.Location = new Point(20, 430);
        btnLimpiar.Size = new Size(285, 38);
        btnLimpiar.Click += (s, e) => Limpiar();
        panelLateral.Controls.Add(btnLimpiar);

        Label lblEliminarNodo = new Label();
        lblEliminarNodo.Text = "Eliminar nodo";
        lblEliminarNodo.Location = new Point(20, 485);
        lblEliminarNodo.Size = new Size(285, 25);
        panelLateral.Controls.Add(lblEliminarNodo);

        cboEliminarNodo.Location = new Point(20, 512);
        cboEliminarNodo.Size = new Size(180, 30);
        cboEliminarNodo.DropDownStyle = ComboBoxStyle.DropDownList;
        panelLateral.Controls.Add(cboEliminarNodo);

        btnEliminarNodo.Text = "Eliminar";
        btnEliminarNodo.Location = new Point(210, 512);
        btnEliminarNodo.Size = new Size(95, 30);
        btnEliminarNodo.Click += (s, e) => EliminarNodo();
        panelLateral.Controls.Add(btnEliminarNodo);

        Label lblEliminarArco = new Label();
        lblEliminarArco.Text = "Eliminar arco";
        lblEliminarArco.Location = new Point(20, 552);
        lblEliminarArco.Size = new Size(285, 25);
        panelLateral.Controls.Add(lblEliminarArco);

        cboEliminarArco.Location = new Point(20, 579);
        cboEliminarArco.Size = new Size(180, 30);
        cboEliminarArco.DropDownStyle = ComboBoxStyle.DropDownList;
        panelLateral.Controls.Add(cboEliminarArco);

        btnEliminarArco.Text = "Eliminar";
        btnEliminarArco.Location = new Point(210, 579);
        btnEliminarArco.Size = new Size(95, 30);
        btnEliminarArco.Click += (s, e) => EliminarArco();
        panelLateral.Controls.Add(btnEliminarArco);

        Label lblResultados = new Label();
        lblResultados.Text = "Resultados";
        lblResultados.Location = new Point(45, 630);
        lblResultados.Size = new Size(285, 25);
        lblResultados.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        lblResultados.ForeColor = Color.FromArgb(30, 41, 59);
        panelLateral.Controls.Add(lblResultados);

        txtResultados.Location = new Point(20, 657);
        txtResultados.Size = new Size(285, 300);
        txtResultados.Multiline = true;
        txtResultados.ScrollBars = ScrollBars.Vertical;
        txtResultados.ReadOnly = true;
        txtResultados.BackColor = Color.FromArgb(248, 250, 252);
        txtResultados.BorderStyle = BorderStyle.FixedSingle;
        txtResultados.Font = new Font("Consolas", 8);
        panelLateral.Controls.Add(txtResultados);

        EstiloBoton(btnNodo, Color.FromArgb(37, 99, 235));
        EstiloBoton(btnArco, Color.FromArgb(14, 165, 133));
        EstiloBoton(btnCalcular, Color.FromArgb(220, 38, 38));
        EstiloBoton(btnLimpiar, Color.FromArgb(100, 116, 139));
        EstiloBoton(btnEliminarNodo, Color.FromArgb(234, 88, 12));
        EstiloBoton(btnEliminarArco, Color.FromArgb(234, 88, 12));
    }

    private void EstiloBoton(Button boton, Color color)
    {
        boton.BackColor = color;
        boton.ForeColor = Color.White;
        boton.FlatStyle = FlatStyle.Flat;
        boton.FlatAppearance.BorderSize = 0;
        boton.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        boton.Cursor = Cursors.Hand;
    }

    private void Lienzo_MouseClick(object? sender, MouseEventArgs e)
    {
        caminoMasCorto.Clear();

        if (modoAgregarNodo)
        {
            Nodo nuevo = new Nodo();
            nuevo.Id = nodos.Count + 1;
            nuevo.Posicion = e.Location;

            nodos.Add(nuevo);
            ActualizarDesplegables();
            lienzo.Invalidate();
        }
        else
        {
            Nodo? nodoClic = BuscarNodo(e.Location);

            if (nodoClic == null)
                return;

            if (nodoOrigen == null)
            {
                nodoOrigen = nodoClic.Id;
                lienzo.Invalidate();
            }
            else
            {
                int origen = nodoOrigen.Value;
                int destino = nodoClic.Id;

                if (origen == destino)
                {
                    nodoOrigen = null;
                    lienzo.Invalidate();
                    return;
                }

                if (!int.TryParse(txtPeso.Text, out int peso) || peso <= 0)
                {
                    MessageBox.Show("Ingrese un peso valido mayor que cero.");
                    nodoOrigen = null;
                    lienzo.Invalidate();
                    return;
                }

                arcos.Add(new Arco
                {
                    Origen = origen,
                    Destino = destino,
                    Peso = peso
                });

                ActualizarDesplegables();
                nodoOrigen = null;
                lienzo.Invalidate();
            }
        }
    }

    private Nodo? BuscarNodo(Point punto)
    {
        foreach (Nodo nodo in nodos)
        {
            double distancia = Math.Sqrt(
                Math.Pow(punto.X - nodo.Posicion.X, 2) +
                Math.Pow(punto.Y - nodo.Posicion.Y, 2)
            );

            if (distancia <= radio)
                return nodo;
        }

        return null;
    }

    private void DibujarGrafo(object? sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.FromArgb(252, 253, 255));

        foreach (Arco arco in arcos)
        {
            Nodo origen = nodos.First(n => n.Id == arco.Origen);
            Nodo destino = nodos.First(n => n.Id == arco.Destino);

            Point inicio = AcortarLinea(origen.Posicion, destino.Posicion, radio);
            Point fin = AcortarLinea(destino.Posicion, origen.Posicion, radio);

            bool hayArcoContrario = arcos.Any(a =>
                a.Origen == arco.Destino &&
                a.Destino == arco.Origen
            );

            if (hayArcoContrario)
            {
                Point[] puntosSeparados = SepararLinea(inicio, fin, 12);
                inicio = puntosSeparados[0];
                fin = puntosSeparados[1];
            }

            bool perteneceAlCaminoCorto = ArcoEstaEnCaminoCorto(arco);

            Pen lapiz = perteneceAlCaminoCorto
                ? new Pen(Color.FromArgb(220, 38, 38), 4)
                : new Pen(Color.FromArgb(37, 99, 235), 2);

            lapiz.CustomEndCap = perteneceAlCaminoCorto
                ? new AdjustableArrowCap(8, 8)
                : new AdjustableArrowCap(6, 6);

            g.DrawLine(lapiz, inicio, fin);

            int medioX = (inicio.X + fin.X) / 2;
            int medioY = (inicio.Y + fin.Y) / 2;

            Rectangle cajaPeso = new Rectangle(medioX - 16, medioY - 13, 40, 26);
            using SolidBrush fondoPeso = new SolidBrush(Color.White);
            using Pen bordePeso = new Pen(Color.FromArgb(203, 213, 225));
            using Font fuentePeso = new Font("Segoe UI", 9, FontStyle.Bold);

            g.FillRectangle(fondoPeso, cajaPeso);
            g.DrawRectangle(bordePeso, cajaPeso);
            g.DrawString(arco.Peso.ToString(), fuentePeso, Brushes.Black, medioX - 5, medioY - 8);

            lapiz.Dispose();
        }

        foreach (Nodo nodo in nodos)
        {
            Rectangle circulo = new Rectangle(
                nodo.Posicion.X - radio,
                nodo.Posicion.Y - radio,
                radio * 2,
                radio * 2
            );

            Color colorNodo = Color.FromArgb(219, 234, 254);

            if (caminoMasCorto.Contains(nodo.Id))
                colorNodo = Color.FromArgb(254, 202, 202);

            if (nodoOrigen == nodo.Id)
                colorNodo = Color.FromArgb(253, 230, 138);

            using SolidBrush relleno = new SolidBrush(colorNodo);
            using Pen bordeNodo = new Pen(Color.FromArgb(45, 55, 72), 2);
            using Font fuenteNodo = new Font("Segoe UI", 10, FontStyle.Bold);
            using StringFormat formato = new StringFormat();

            formato.Alignment = StringAlignment.Center;
            formato.LineAlignment = StringAlignment.Center;

            g.FillEllipse(relleno, circulo);
            g.DrawEllipse(bordeNodo, circulo);
            g.DrawString(nodo.Id.ToString(), fuenteNodo, Brushes.Black, circulo, formato);
        }
    }

    private bool ArcoEstaEnCaminoCorto(Arco arco)
    {
        for (int i = 0; i < caminoMasCorto.Count - 1; i++)
        {
            if (caminoMasCorto[i] == arco.Origen &&
                caminoMasCorto[i + 1] == arco.Destino)
            {
                int menorPeso = arcos
                    .Where(a => a.Origen == arco.Origen && a.Destino == arco.Destino)
                    .Min(a => a.Peso);

                return arco.Peso == menorPeso;
            }
        }

        return false;
    }

    private Point AcortarLinea(Point desde, Point hacia, int distancia)
    {
        double dx = hacia.X - desde.X;
        double dy = hacia.Y - desde.Y;
        double longitud = Math.Sqrt(dx * dx + dy * dy);

        if (longitud == 0)
            return desde;

        int x = desde.X + (int)(dx / longitud * distancia);
        int y = desde.Y + (int)(dy / longitud * distancia);

        return new Point(x, y);
    }

    private Point[] SepararLinea(Point inicio, Point fin, int separacion)
    {
        double dx = fin.X - inicio.X;
        double dy = fin.Y - inicio.Y;
        double longitud = Math.Sqrt(dx * dx + dy * dy);

        if (longitud == 0)
            return new Point[] { inicio, fin };

        double normalX = -dy / longitud;
        double normalY = dx / longitud;

        Point nuevoInicio = new Point(
            inicio.X + (int)(normalX * separacion),
            inicio.Y + (int)(normalY * separacion)
        );

        Point nuevoFin = new Point(
            fin.X + (int)(normalX * separacion),
            fin.Y + (int)(normalY * separacion)
        );

        return new Point[] { nuevoInicio, nuevoFin };
    }

    private void CalcularCaminos()
    {
        if (cboInicio.SelectedItem == null || cboFinal.SelectedItem == null)
        {
            MessageBox.Show("Seleccione nodo inicial y nodo final.");
            return;
        }

        int inicio = Convert.ToInt32(cboInicio.SelectedItem);
        int final = Convert.ToInt32(cboFinal.SelectedItem);

        List<List<int>> caminos = new List<List<int>>();
        List<int> caminoActual = new List<int>();
        bool[] visitado = new bool[nodos.Count + 1];

        BuscarCaminos(inicio, final, visitado, caminoActual, caminos);

        var resultadoDijkstra = Dijkstra(inicio, final);
        caminoMasCorto = resultadoDijkstra.camino;
        int costoCorto = resultadoDijkstra.costo;

        txtResultados.Clear();

        txtResultados.AppendText("Caminos encontrados: " + caminos.Count + Environment.NewLine);
        txtResultados.AppendText(Environment.NewLine);
        txtResultados.AppendText("Caminos:" + Environment.NewLine);

        foreach (var camino in caminos)
        {
            int costo = CalcularCostoCamino(camino);
            txtResultados.AppendText(". " + string.Join(" - ", camino) + " (costo " + costo + ")" + Environment.NewLine);
        }

        txtResultados.AppendText(Environment.NewLine);
        txtResultados.AppendText("Por tanto, el camino mas corto desde el nodo " + inicio);
        txtResultados.AppendText(" hasta el nodo " + final + " es:" + Environment.NewLine);
        txtResultados.AppendText(Environment.NewLine);

        if (caminoMasCorto.Count == 0)
        {
            txtResultados.AppendText("No existe camino." + Environment.NewLine);
            lienzo.Invalidate();
            return;
        }

        txtResultados.AppendText(string.Join("-", caminoMasCorto) + Environment.NewLine);
        txtResultados.AppendText(Environment.NewLine);
        txtResultados.AppendText("Costo total:" + Environment.NewLine);
        txtResultados.AppendText(DetalleCosto(caminoMasCorto) + " = " + costoCorto);

        lienzo.Invalidate();
    }

    private void BuscarCaminos(
        int actual,
        int final,
        bool[] visitado,
        List<int> caminoActual,
        List<List<int>> caminos)
    {
        visitado[actual] = true;
        caminoActual.Add(actual);

        if (actual == final)
        {
            caminos.Add(new List<int>(caminoActual));
        }
        else
        {
            foreach (Arco arco in arcos.Where(a => a.Origen == actual))
            {
                if (!visitado[arco.Destino])
                {
                    BuscarCaminos(arco.Destino, final, visitado, caminoActual, caminos);
                }
            }
        }

        caminoActual.RemoveAt(caminoActual.Count - 1);
        visitado[actual] = false;
    }

    private (List<int> camino, int costo) Dijkstra(int inicio, int final)
    {
        int cantidad = nodos.Count;
        int infinito = 999999;

        int[] distancia = new int[cantidad + 1];
        bool[] visitado = new bool[cantidad + 1];
        int[] anterior = new int[cantidad + 1];

        for (int i = 1; i <= cantidad; i++)
        {
            distancia[i] = infinito;
            visitado[i] = false;
            anterior[i] = -1;
        }

        distancia[inicio] = 0;

        for (int i = 1; i <= cantidad; i++)
        {
            int actual = -1;
            int menor = infinito;

            for (int j = 1; j <= cantidad; j++)
            {
                if (!visitado[j] && distancia[j] < menor)
                {
                    menor = distancia[j];
                    actual = j;
                }
            }

            if (actual == -1)
                break;

            visitado[actual] = true;

            foreach (Arco arco in arcos.Where(a => a.Origen == actual))
            {
                int nuevaDistancia = distancia[actual] + arco.Peso;

                if (nuevaDistancia < distancia[arco.Destino])
                {
                    distancia[arco.Destino] = nuevaDistancia;
                    anterior[arco.Destino] = actual;
                }
            }
        }

        if (distancia[final] == infinito)
            return (new List<int>(), infinito);

        List<int> camino = new List<int>();
        int nodo = final;

        while (nodo != -1)
        {
            camino.Add(nodo);
            nodo = anterior[nodo];
        }

        camino.Reverse();
        return (camino, distancia[final]);
    }

    private int CalcularCostoCamino(List<int> camino)
    {
        int costo = 0;

        for (int i = 0; i < camino.Count - 1; i++)
        {
            Arco arco = arcos
                .Where(a => a.Origen == camino[i] && a.Destino == camino[i + 1])
                .OrderBy(a => a.Peso)
                .First();

            costo += arco.Peso;
        }

        return costo;
    }

    private string DetalleCosto(List<int> camino)
    {
        List<string> pesos = new List<string>();

        for (int i = 0; i < camino.Count - 1; i++)
        {
            Arco arco = arcos
                .Where(a => a.Origen == camino[i] && a.Destino == camino[i + 1])
                .OrderBy(a => a.Peso)
                .First();

            pesos.Add(arco.Peso.ToString());
        }

        if (pesos.Count == 0)
            return "0";

        return string.Join(" + ", pesos);
    }

    private void ActualizarDesplegables()
    {
        cboInicio.Items.Clear();
        cboFinal.Items.Clear();
        cboEliminarNodo.Items.Clear();
        cboEliminarArco.Items.Clear();

        foreach (Nodo nodo in nodos.OrderBy(n => n.Id))
        {
            cboInicio.Items.Add(nodo.Id);
            cboFinal.Items.Add(nodo.Id);
            cboEliminarNodo.Items.Add(nodo.Id);
        }

        foreach (Arco arco in arcos)
        {
            cboEliminarArco.Items.Add(arco.Origen + " -> " + arco.Destino + " (peso " + arco.Peso + ")");
        }

        if (cboInicio.Items.Count > 0)
            cboInicio.SelectedIndex = 0;

        if (cboFinal.Items.Count > 0)
            cboFinal.SelectedIndex = 0;

        if (cboEliminarNodo.Items.Count > 0)
            cboEliminarNodo.SelectedIndex = 0;

        if (cboEliminarArco.Items.Count > 0)
            cboEliminarArco.SelectedIndex = 0;
    }

    private void EliminarNodo()
    {
        if (cboEliminarNodo.SelectedItem == null)
            return;

        int idNodo = Convert.ToInt32(cboEliminarNodo.SelectedItem);

        nodos.RemoveAll(n => n.Id == idNodo);
        arcos.RemoveAll(a => a.Origen == idNodo || a.Destino == idNodo);

        RenumerarNodos();

        caminoMasCorto.Clear();
        nodoOrigen = null;
        txtResultados.Clear();
        ActualizarDesplegables();
        lienzo.Invalidate();
    }

    private void EliminarArco()
    {
        if (cboEliminarArco.SelectedIndex < 0)
            return;

        int indice = cboEliminarArco.SelectedIndex;

        if (indice >= 0 && indice < arcos.Count)
            arcos.RemoveAt(indice);

        caminoMasCorto.Clear();
        nodoOrigen = null;
        txtResultados.Clear();
        ActualizarDesplegables();
        lienzo.Invalidate();
    }

    private void RenumerarNodos()
    {
        Dictionary<int, int> cambios = new Dictionary<int, int>();

        for (int i = 0; i < nodos.Count; i++)
        {
            int idAnterior = nodos[i].Id;
            int idNuevo = i + 1;

            cambios[idAnterior] = idNuevo;
            nodos[i].Id = idNuevo;
        }

        foreach (Arco arco in arcos)
        {
            arco.Origen = cambios[arco.Origen];
            arco.Destino = cambios[arco.Destino];
        }
    }

    private void Limpiar()
    {
        nodos.Clear();
        arcos.Clear();
        caminoMasCorto.Clear();
        cboInicio.Items.Clear();
        cboFinal.Items.Clear();
        cboEliminarNodo.Items.Clear();
        cboEliminarArco.Items.Clear();
        txtResultados.Clear();
        nodoOrigen = null;
        lienzo.Invalidate();
    }
}