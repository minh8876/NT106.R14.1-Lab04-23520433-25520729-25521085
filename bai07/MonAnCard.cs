using System;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bai07
{
    public partial class MonAnCard : UserControl
    {
        private static readonly HttpClient ImageClient = new HttpClient();
        private MonAn currentMonAn;
        public event EventHandler<MonAn> DeleteClicked;
        public MonAnCard()
        {
            InitializeComponent();
        }

        public void SetData(MonAn monAn, bool allowDelete)
        {
            currentMonAn = monAn;
            lblTenMonAn.Text = monAn.TenMonAn ?? string.Empty;
            lblGia.Text = monAn.Gia.ToString("N0");
            lblDiaChi.Text = monAn.DiaChi ?? string.Empty;
            lblDongGop.Text = monAn.NguoiDongGop ?? string.Empty;
            btnXoa.Visible = allowDelete;

            _ = LoadImageAsync(monAn.HinhAnh);
        }

        private async Task LoadImageAsync(string url)
        {
            picHinhAnh.Image = null;
            if (string.IsNullOrWhiteSpace(url))
            {
                return;
            }

            try
            {
                byte[] imageBytes = await ImageClient.GetByteArrayAsync(url);
                using (MemoryStream ms = new MemoryStream(imageBytes))
                {
                    using (Image img = Image.FromStream(ms))
                    {
                        if (!IsDisposed && !picHinhAnh.IsDisposed)
                        {
                            picHinhAnh.Image = new Bitmap(img);
                        }
                    }
                }
            }
            catch
            {
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (currentMonAn != null && DeleteClicked != null)
            {
                DeleteClicked(this, currentMonAn);
            }
        }
    }
}
