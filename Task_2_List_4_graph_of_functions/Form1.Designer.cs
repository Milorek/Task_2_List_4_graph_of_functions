namespace Task_2_List_4_graph_of_functions;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
        System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
        System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
        tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
        panel1 = new System.Windows.Forms.Panel();
        numericUpDown2 = new System.Windows.Forms.NumericUpDown();
        numericUpDown1 = new System.Windows.Forms.NumericUpDown();
        radioButton2 = new System.Windows.Forms.RadioButton();
        radioButton1 = new System.Windows.Forms.RadioButton();
        label2 = new System.Windows.Forms.Label();
        label1 = new System.Windows.Forms.Label();
        chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
        listBox1 = new System.Windows.Forms.ListBox();
        tableLayoutPanel1.SuspendLayout();
        panel1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numericUpDown2).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
        ((System.ComponentModel.ISupportInitialize)chart1).BeginInit();
        SuspendLayout();
        // 
        // tableLayoutPanel1
        // 
        tableLayoutPanel1.ColumnCount = 2;
        tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 168F));
        tableLayoutPanel1.Controls.Add(panel1, 0, 0);
        tableLayoutPanel1.Controls.Add(chart1, 0, 1);
        tableLayoutPanel1.Controls.Add(listBox1, 1, 1);
        tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
        tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
        tableLayoutPanel1.Name = "tableLayoutPanel1";
        tableLayoutPanel1.RowCount = 2;
        tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
        tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 90F));
        tableLayoutPanel1.Size = new System.Drawing.Size(800, 450);
        tableLayoutPanel1.TabIndex = 0;
        // 
        // panel1
        // 
        panel1.Controls.Add(numericUpDown2);
        panel1.Controls.Add(numericUpDown1);
        panel1.Controls.Add(radioButton2);
        panel1.Controls.Add(radioButton1);
        panel1.Controls.Add(label2);
        panel1.Controls.Add(label1);
        panel1.Dock = System.Windows.Forms.DockStyle.Fill;
        panel1.Location = new System.Drawing.Point(3, 3);
        panel1.Name = "panel1";
        panel1.Size = new System.Drawing.Size(626, 39);
        panel1.TabIndex = 0;
        // 
        // numericUpDown2
        // 
        numericUpDown2.DecimalPlaces = 2;
        numericUpDown2.Location = new System.Drawing.Point(189, 5);
        numericUpDown2.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
        numericUpDown2.Minimum = new decimal(new int[] { 200, 0, 0, -2147483648 });
        numericUpDown2.Name = "numericUpDown2";
        numericUpDown2.Size = new System.Drawing.Size(72, 23);
        numericUpDown2.TabIndex = 9;
        numericUpDown2.ValueChanged += numericUpDown2_ValueChanged;
        // 
        // numericUpDown1
        // 
        numericUpDown1.DecimalPlaces = 2;
        numericUpDown1.Location = new System.Drawing.Point(46, 5);
        numericUpDown1.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
        numericUpDown1.Minimum = new decimal(new int[] { 200, 0, 0, -2147483648 });
        numericUpDown1.Name = "numericUpDown1";
        numericUpDown1.Size = new System.Drawing.Size(72, 23);
        numericUpDown1.TabIndex = 8;
        numericUpDown1.ValueChanged += numericUpDown1_ValueChanged;
        // 
        // radioButton2
        // 
        radioButton2.Location = new System.Drawing.Point(467, 6);
        radioButton2.Name = "radioButton2";
        radioButton2.Size = new System.Drawing.Size(104, 24);
        radioButton2.TabIndex = 7;
        radioButton2.Text = "y=a*x+b ";
        radioButton2.UseVisualStyleBackColor = true;
        radioButton2.CheckedChanged += radioButton2_CheckedChanged;
        // 
        // radioButton1
        // 
        radioButton1.Checked = true;
        radioButton1.Location = new System.Drawing.Point(357, 6);
        radioButton1.Name = "radioButton1";
        radioButton1.Size = new System.Drawing.Size(104, 24);
        radioButton1.TabIndex = 6;
        radioButton1.TabStop = true;
        radioButton1.Text = "y=a*x^2 ";
        radioButton1.UseVisualStyleBackColor = true;
        radioButton1.CheckedChanged += radioButton1_CheckedChanged;
        // 
        // label2
        // 
        label2.Location = new System.Drawing.Point(168, 7);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(15, 23);
        label2.TabIndex = 1;
        label2.Text = "b";
        // 
        // label1
        // 
        label1.Location = new System.Drawing.Point(26, 10);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(14, 23);
        label1.TabIndex = 0;
        label1.Text = "a";
        // 
        // chart1
        // 
        chartArea1.Name = "ChartArea1";
        chart1.ChartAreas.Add(chartArea1);
        chart1.Dock = System.Windows.Forms.DockStyle.Fill;
        legend1.Name = "Legend1";
        chart1.Legends.Add(legend1);
        chart1.Location = new System.Drawing.Point(3, 48);
        chart1.Name = "chart1";
        series1.ChartArea = "ChartArea1";
        series1.Legend = "Legend1";
        series1.Name = "Series1";
        chart1.Series.Add(series1);
        chart1.Size = new System.Drawing.Size(626, 399);
        chart1.TabIndex = 1;
        chart1.Text = "chart1";
        // 
        // listBox1
        // 
        listBox1.Dock = System.Windows.Forms.DockStyle.Fill;
        listBox1.FormattingEnabled = true;
        listBox1.Location = new System.Drawing.Point(635, 48);
        listBox1.Name = "listBox1";
        listBox1.Size = new System.Drawing.Size(162, 399);
        listBox1.TabIndex = 2;
        // 
        // Form1
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(800, 450);
        Controls.Add(tableLayoutPanel1);
        Text = "Form1";
        tableLayoutPanel1.ResumeLayout(false);
        panel1.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)numericUpDown2).EndInit();
        ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
        ((System.ComponentModel.ISupportInitialize)chart1).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.NumericUpDown numericUpDown1;
    private System.Windows.Forms.NumericUpDown numericUpDown2;

    private System.Windows.Forms.ListBox listBox1;

    private System.Windows.Forms.DataVisualization.Charting.Chart chart1;

    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.RadioButton radioButton1;
    private System.Windows.Forms.RadioButton radioButton2;

    private System.Windows.Forms.Panel panel1;

    private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;

    #endregion
}