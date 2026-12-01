using System;
using System.Windows.Forms;

namespace bai07
{
    public partial class FormKetQuaMonAn : Form
    {
        public FormKetQuaMonAn()
        {
            InitializeComponent();
        }
        public FormKetQuaMonAn(MonAn monAn)
        {
            InitializeComponent();
            this.Text = $"Ăn {monAn.TenMonAn} đi";

            MonAnCard card = new MonAnCard();
            card.Dock = DockStyle.Fill;
            card.SetData(monAn, false);
            pnlContainer.Controls.Add(card);
        }
    }
}
