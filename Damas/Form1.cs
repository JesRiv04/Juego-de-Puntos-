using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace Damas
{
    public partial class Form1 : Form
    {
        public static int[,] Puntaje = new int[3, 3];
        public static Random Ran = new Random();
        public static int[] circuloPuntaje = new int[9];
        public static int cuadranteActivo, posX, posY, i, j, total, circuloValor;
        public static bool[] rellenarCirculos = new bool[9];
        public static DialogResult continuarSalir;
        public static bool reiniciar = true;

        public static void llenarPtos(int[,] matriz)
        {
            for (i = 0; i <= 2; i++)
            {
                for (j = 0; j <= 2; j++)
                {
                    Puntaje[i, j] = Ran.Next(0, 2);
                }
            }
            circuloPuntaje[0] = Puntaje[0, 0];
            circuloPuntaje[1] = Puntaje[0, 1];
            circuloPuntaje[2] = Puntaje[0, 2];
            circuloPuntaje[3] = Puntaje[1, 0];
            circuloPuntaje[4] = Puntaje[1, 1];
            circuloPuntaje[5] = Puntaje[1, 2];
            circuloPuntaje[6] = Puntaje[2, 0];
            circuloPuntaje[7] = Puntaje[2, 1];
            circuloPuntaje[8] = Puntaje[2, 2];
        }

        public static int AreasCuadrante(int x, int y)
        {
            if ((x >= 110 && x <= 217) && (y >= 110 && y <= 217))
            {
                // cuadranteActivo = 1;
                return 0;
            }
            if ((x >= 110 && x <= 217) && (y >= 247 && y <= 354))
            {
                //cuadranteActivo = 2;
                return 1;
            }
            if (x >= 110 && x <= 217 && y >= 384 && y <= 491)
            {
                //cuadranteActivo = 3;
                return 2;
            }
            if (x >= 247 && x <= 354 && y >= 110 && y <= 217)
            {
                //cuadranteActivo = 4;
                return 3;
            }
            if (x >= 247 && x <= 354 && y >= 247 && y <= 354)
            {
                // cuadranteActivo = 5;
                return 4;
            }
            if (x >= 247 && x <= 354 && y >= 384 && y <= 491)
            {
                //cuadranteActivo = 6;
                return 5;
            }
            if (x >= 384 && x <= 491 && y >= 110 && y <= 217)
            {
                //cuadranteActivo = 7;
                return 6;
            }
            if (x >= 384 && x <= 491 && y >= 247 && y <= 354)
            {
                //cuadranteActivo = 8;
                return 7;
            }
            if (x >= 384 && x <= 491 && y >= 384 && y <= 491)
            {
                //cuadranteActivo = 9;
                return 8;
            }
            //return cuadranteActivo;
            return -1;
        }
        

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            llenarPtos(Puntaje);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Pen lapizCirculo = new Pen(Color.Black, 5);
            Brush Relleno = new SolidBrush(Color.Black);
            Brush Relleno2 = new SolidBrush(Color.White);

            g.DrawEllipse(lapizCirculo, 110, 110, 107, 107);
                g.DrawEllipse(lapizCirculo, 110, 247, 107, 107);
                g.DrawEllipse(lapizCirculo, 110, 384, 107, 107);
                g.DrawEllipse(lapizCirculo, 247, 110, 107, 107);
                g.DrawEllipse(lapizCirculo, 247, 247, 107, 107);
                g.DrawEllipse(lapizCirculo, 247, 384, 107, 107);
                g.DrawEllipse(lapizCirculo, 384, 110, 107, 107);
                g.DrawEllipse(lapizCirculo, 384, 247, 107, 107);
                g.DrawEllipse(lapizCirculo, 384, 384, 107, 107);

                
                if(reiniciar==true)
                {
                for (int i = 0; i < 9; i++)
                {
                    if (rellenarCirculos[i])
                    {
                        switch (i + 1)
                        {
                            case 1:
                                g.FillEllipse(Relleno, 110, 110, 107, 107);
                                break;
                            case 2:
                                g.FillEllipse(Relleno, 110, 247, 107, 107);
                                break;
                            case 3:
                                g.FillEllipse(Relleno, 110, 384, 107, 107);
                                break;
                            case 4:
                                g.FillEllipse(Relleno, 247, 110, 107, 107);
                                break;
                            case 5:
                                g.FillEllipse(Relleno, 247, 247, 107, 107);
                                break;
                            case 6:
                                g.FillEllipse(Relleno, 247, 384, 107, 107);
                                break;
                            case 7:
                                g.FillEllipse(Relleno, 384, 110, 107, 107);
                                break;
                            case 8:
                                g.FillEllipse(Relleno, 384, 247, 107, 107);
                                break;
                            case 9:
                                g.FillEllipse(Relleno, 384, 384, 107, 107);
                                break;
                        }
                    }
                }
                }
                else
                {  
                    g.FillEllipse(Relleno2, 110, 110, 107, 107);
                    g.FillEllipse(Relleno2, 110, 247, 107, 107);
                    g.FillEllipse(Relleno2, 110, 384, 107, 107);
                    g.FillEllipse(Relleno2, 247, 110, 107, 107);
                    g.FillEllipse(Relleno2, 247, 247, 107, 107);
                    g.FillEllipse(Relleno2, 247, 384, 107, 107);
                    g.FillEllipse(Relleno2, 384, 110, 107, 107);
                    g.FillEllipse(Relleno2, 384, 247, 107, 107);
                    g.FillEllipse(Relleno2, 384, 384, 107, 107);
                for (int i = 0; i < 9; i++)
                {
                    if (rellenarCirculos[i])
                    {
                        switch (i + 1)
                        {
                            case 1:
                                g.FillEllipse(Relleno, 110, 110, 107, 107);
                                break;
                            case 2:
                                g.FillEllipse(Relleno, 110, 247, 107, 107);
                                break;
                            case 3:
                                g.FillEllipse(Relleno, 110, 384, 107, 107);
                                break;
                            case 4:
                                g.FillEllipse(Relleno, 247, 110, 107, 107);
                                break;
                            case 5:
                                g.FillEllipse(Relleno, 247, 247, 107, 107);
                                break;
                            case 6:
                                g.FillEllipse(Relleno, 247, 384, 107, 107);
                                break;
                            case 7:
                                g.FillEllipse(Relleno, 384, 110, 107, 107);
                                break;
                            case 8:
                                g.FillEllipse(Relleno, 384, 247, 107, 107);
                                break;
                            case 9:
                                g.FillEllipse(Relleno, 384, 384, 107, 107);
                                break;
                        }
                    }
                }
            }
            Relleno.Dispose();
            Relleno2.Dispose();
            lapizCirculo.Dispose();
        }

        private void Form1_Click(object sender, EventArgs e)
        {
        }


        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            circuloValor = AreasCuadrante(e.X, e.Y);
            if (circuloValor >= 0 && circuloValor < 9)
            {
                if (!rellenarCirculos[circuloValor])
                {
                    rellenarCirculos[circuloValor] = true;
                    total += circuloPuntaje[circuloValor];
                    Invalidate();
                }

                if (rellenarCirculos.All(x => x))
                {
                    continuarSalir=MessageBox.Show($"Puntaje Total: {total}", "Volver a jugar", MessageBoxButtons.YesNo,MessageBoxIcon.Question);
                    if (continuarSalir==DialogResult.Yes)
                    {
                        llenarPtos(Puntaje);
                        reiniciar = !reiniciar;
                        Array.Clear(rellenarCirculos, 0, rellenarCirculos.Length); 
                        total = 0; 
                        Invalidate();
                    }
                    else
                    {
                        this.Close();
                    }
                }
            }
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            posX = e.X;
            posY = e.Y;
        }
    }
}