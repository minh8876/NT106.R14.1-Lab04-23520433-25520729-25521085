using System;
using System.Windows.Forms;

namespace bai07
{
    public partial class FormThemMonAn : Form
    {
        public FormThemMonAn()
        {
            InitializeComponent();
        }

        private async void btnThem_Click(object sender, EventArgs e)
        {
            string tenMonAn = txtTenMonAn.Text.Trim();
            string diaChi = txtDiaChi.Text.Trim();
            string hinhAnh = txtHinhAnh.Text.Trim();
            string moTa = txtMoTa.Text.Trim();

            if (string.IsNullOrEmpty(tenMonAn))
            {
                MessageBox.Show("Vui lòng nhập tên món ăn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double gia;
            if (!double.TryParse(txtGia.Text.Trim(), out gia) || gia < 0)
            {
                MessageBox.Show("Giá món ăn phải là số không âm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AddMonAnRequest request = new AddMonAnRequest
            {
                TenMonAn = tenMonAn,
                Gia = gia,
                DiaChi = diaChi,
                HinhAnh = hinhAnh,
                MoTa = moTa
            };

            btnThem.Enabled = false;

            try
            {
                ApiResult<MonAn> result = await ApiService.AddMonAnAsync(request);
                if (!result.Success)
                {
                    MessageBox.Show(result.Message, "Thêm món ăn thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(result.Message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            finally
            {
                btnThem.Enabled = true;
            }
        }
    }
}
