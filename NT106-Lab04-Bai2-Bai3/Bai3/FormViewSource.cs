namespace Bai3
{
    public partial class FormViewSource : Form
    {
        public FormViewSource()
        {
            InitializeComponent();
        }

        public FormViewSource(string url, string htmlContent) : this()
        {
            Text = $"View Source - {url}";
            rtbSource.Text = htmlContent;
        }
    }
}
