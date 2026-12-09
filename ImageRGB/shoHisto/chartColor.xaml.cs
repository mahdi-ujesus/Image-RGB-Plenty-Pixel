using System.Windows;
using System.Diagnostics.Metrics;
using Telerik.Windows.Documents.Model.Drawing.Charts;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView; // <-- Add this using directive
using System.Windows.Controls;

namespace ImageRGB.shoHisto
{
    /// <summary>
    /// Interaction logic for chartColor.xaml
    /// </summary>
    public partial class chartColor : Window
    {
        public chartColor()
        {
            InitializeComponent();
        }

        // Fully qualify LineSeries to resolve ambiguity
        public void DisplayHistogram(
            Telerik.Windows.Controls.ChartView.LineSeries redSeries,
            Telerik.Windows.Controls.ChartView.LineSeries greenSeries,
            Telerik.Windows.Controls.ChartView.LineSeries blueSeries,string title)
        {
            textBlogtitle.Text = title;
           
            histogramChart.Series.Add(redSeries);
            histogramChart.Series.Add(greenSeries);
            histogramChart.Series.Add(blueSeries);
        }
    }
}


