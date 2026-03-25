using System.Windows.Forms.DataVisualization.Charting;

namespace Task_2_List_4_graph_of_functions;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        var area = chart1.ChartAreas[0];
        area.AxisX.Crossing = 0;
        area.AxisY.Crossing = 0;
        area.AxisX.LineWidth = 2;
        area.AxisY.LineWidth = 2;
        area.AxisX.LineColor = Color.Black;
        area.AxisY.LineColor = Color.Black;
        area.AxisX.ArrowStyle = AxisArrowStyle.Triangle;
        area.AxisY.ArrowStyle = AxisArrowStyle.Triangle;
        area.AxisX.Title = "Wartości X";
        area.AxisY.Title = "Wartości Y";
        area.AxisX.Interval = 1;
        area.AxisX.MajorGrid.LineColor = Color.LightGray;
        
        area.AxisX.Minimum = Double.NaN;
        area.AxisY.Maximum = Double.NaN;
        
        var seria = chart1.Series[0];
        seria.ChartType = SeriesChartType.Line;
        seria.MarkerStyle = MarkerStyle.Circle;
        seria.MarkerSize = 8;
        seria.MarkerColor = Color.Red;
        seria.IsValueShownAsLabel = true;

    }
    

    private void drawChart()
    {
        chart1.Series[0].Points.Clear();
        listBox1.Items.Clear();
        double a = (double)numericUpDown1.Value;
        double b = (double)numericUpDown2.Value;

        for (double x = -5; x < 5; x++)
        {
            double y = 0;
            if (radioButton1.Checked == true)
                y = a * x * x;
            else
                y = a * x + b;
            
            listBox1.Items.Add("x=" + x + " y=" + y);
            chart1.Series[0].Points.AddXY(x, y);
        }
    }

    private void numericUpDown1_ValueChanged(object sender, EventArgs e)
    {
        drawChart();
    }

    private void numericUpDown2_ValueChanged(object sender, EventArgs e)
    {
        drawChart();
    }

    private void radioButton1_CheckedChanged(object sender, EventArgs e)
    {
        drawChart();
    }

    private void radioButton2_CheckedChanged(object sender, EventArgs e)
    {
        drawChart();
    }
}