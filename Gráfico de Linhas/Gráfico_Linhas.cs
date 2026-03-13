using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;

public class LinhaUsoNotebookForm : Form
{
    public LinhaUsoNotebookForm()
    {
        this.Text = "Monitoramento de Uso do Notebook";
        this.Size = new Size(800, 500);
        this.Paint += new PaintEventHandler(DesenharGraficoLinha);
        this.DoubleBuffered = true;
    }

    private void DesenharGraficoLinha(object sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        var dados = new[] {
            new { Dia = "Dom", Minutos = 405, Original = "6h 45m" },
            new { Dia = "Seg", Minutos = 195, Original = "3h 15m" },
            new { Dia = "Ter", Minutos = 250, Original = "4h 10m" },
            new { Dia = "Qua", Minutos = 272, Original = "4h 32m" },
            new { Dia = "Qui", Minutos = 217, Original = "3h 37m" },
            new { Dia = "Sex", Minutos = 205, Original = "3h 25m" },
            new { Dia = "Sáb", Minutos = 342, Original = "5h 42m" }
        };

        float valorMaximoHoras = 8; // Escala máxima para o desenho
        float valorMaximoMinutos = valorMaximoHoras * 60; 
        int margemEsquerda = 70;
        int baseGrafico = 350;
        int alturaGrafico = 250;
        int larguraEixoX = 600;
        int espacamentoX = larguraEixoX / (dados.Length - 1);

        // --- MELHORIA: Desenhar Escala de Horas (Eixo Y) ---
        Font fonteEixo = new Font("Segoe UI", 9);
        for (int h = 1; h <= 6; h++)
        {
            // Calcula a posição Y baseada na proporção de minutos (h * 60)
            float yMarcacao = baseGrafico - (((h * 60) / valorMaximoMinutos) * alturaGrafico);
            
            // Desenha o número da hora
            g.DrawString(h.ToString() + "h", fonteEixo, Brushes.Gray, margemEsquerda - 35, yMarcacao - 7);
            
            // Desenha um pequeno traço (tick) no eixo Y
            g.DrawLine(Pens.Black, margemEsquerda - 5, yMarcacao, margemEsquerda, yMarcacao);
            
            // Linha de grade sutil para cada hora
            Pen penGradeHora = new Pen(Color.FromArgb(50, Color.LightGray), 1);
            g.DrawLine(penGradeHora, margemEsquerda, yMarcacao, margemEsquerda + larguraEixoX, yMarcacao);
        }
        // --------------------------------------------------

        List<PointF> pontos = new List<PointF>();

        for (int i = 0; i < dados.Length; i++)
        {
            float x = margemEsquerda + (i * espacamentoX);
            float y = baseGrafico - ((dados[i].Minutos / valorMaximoMinutos) * alturaGrafico);
            pontos.Add(new PointF(x, y));

            g.DrawString(dados[i].Dia, fonteEixo, Brushes.Black, x - 15, baseGrafico + 10);
            g.DrawString(dados[i].Original, new Font("Segoe UI", 8, FontStyle.Bold), Brushes.DarkBlue, x - 20, y - 25);
        }

        // Linha de limite superior (8h)
        Pen penGradeTopo = new Pen(Color.LightGray, 1) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash };
        g.DrawLine(penGradeTopo, margemEsquerda, baseGrafico - alturaGrafico, margemEsquerda + larguraEixoX, baseGrafico - alturaGrafico);

        // Linha do gráfico
        using (Pen penLinha = new Pen(Color.DodgerBlue, 3))
        {
            g.DrawLines(penLinha, pontos.ToArray());
        }

        foreach (var p in pontos)
        {
            g.FillEllipse(Brushes.White, p.X - 5, p.Y - 5, 10, 10);
            g.DrawEllipse(new Pen(Color.DodgerBlue, 2), p.X - 5, p.Y - 5, 10, 10);
        }

        // Eixos principais
        g.DrawLine(Pens.Black, margemEsquerda, baseGrafico, margemEsquerda + larguraEixoX, baseGrafico); // X
        g.DrawLine(Pens.Black, margemEsquerda, baseGrafico, margemEsquerda, baseGrafico - alturaGrafico - 20); // Y
    }

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new LinhaUsoNotebookForm());
    }
}