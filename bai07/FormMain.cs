using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bai07
{
    public partial class FormMain : Form
    {
        private readonly Random random = new Random();
        private bool isUpdatingControls = false;
        private int currentPage = 1;
        private int currentPageSize = 5;
        private List<MonAn> currentPageDishes = new List<MonAn>();


        public FormMain()
        {
            InitializeComponent();
            flpAll.SizeChanged += FlpDishes_SizeChanged;
            flpMyDishes.SizeChanged += FlpDishes_SizeChanged;
        }

        private async void FormMain_Load(object sender, EventArgs e)
        {
            isUpdatingControls = true;
            cboPageSize.Items.Clear();
            cboPageSize.Items.Add(5);
            cboPageSize.Items.Add(10);
            cboPageSize.Items.Add(20);
            cboPageSize.SelectedIndex = 0;

            cboPage.Items.Clear();
            cboPage.Items.Add(1);
            cboPage.SelectedIndex = 0;
            isUpdatingControls = false;

            UpdateAuthUI();
            await ShowLoginDialogAsync();
        }

        private void FlpDishes_SizeChanged(object sender, EventArgs e)
        {
            FlowLayoutPanel flp = sender as FlowLayoutPanel;
            if (flp == null)
            {
                return;
            }

            int cardWidth = Math.Max(460, flp.ClientSize.Width - 26);
            foreach (Control ctrl in flp.Controls)
            {
                ctrl.Width = cardWidth;
            }
        }

        private void UpdateAuthUI()
        {
            if (ApiService.IsAuthenticated && ApiService.CurrentUser != null)
            {
                string displayName = !string.IsNullOrWhiteSpace(ApiService.CurrentUser.FirstName)
                    ? ApiService.CurrentUser.FirstName
                    : ApiService.CurrentUser.Username;

                lblAuthStatus.Text = $"Welcome, {displayName}";
                lblAuthStatus.ForeColor = Color.ForestGreen;
                lnkAuthAction.Text = "Logout";
                btnAnGiGio.Enabled = true;
                btnThemMonAn.Enabled = true;
            }
            else
            {
                lblAuthStatus.Text = "Unauthenticated";
                lblAuthStatus.ForeColor = Color.Firebrick;
                lnkAuthAction.Text = "Login";
                btnAnGiGio.Enabled = false;
                btnThemMonAn.Enabled = false;
            }

            lnkAuthAction.Left = lblAuthStatus.Right + 10;
            prgLoading.Left = lnkAuthAction.Right + 15;
        }

        private async Task ShowLoginDialogAsync()
        {
            using (FormLogin frmLogin = new FormLogin())
            {
                if (frmLogin.ShowDialog(this) == DialogResult.OK)
                {
                    UpdateAuthUI();
                    currentPage = 1;
                    await LoadCurrentTabDataAsync();
                }
            }
        }

        private void ClearDishesPanel(FlowLayoutPanel flp)
        {
            while (flp.Controls.Count > 0)
            {
                Control ctrl = flp.Controls[0];
                flp.Controls.RemoveAt(0);
                ctrl.Dispose();
            }
        }

        private void SetLoadingState(bool isLoading)
        {
            tabMain.Enabled = !isLoading;
            cboPage.Enabled = !isLoading;
            cboPageSize.Enabled = !isLoading;
            btnAnGiGio.Enabled = !isLoading && ApiService.IsAuthenticated;
            btnThemMonAn.Enabled = !isLoading && ApiService.IsAuthenticated;
            prgLoading.Value = isLoading ? 45 : 100;
        }

        private async Task LoadCurrentTabDataAsync()
        {
            if (!ApiService.IsAuthenticated)
            {
                ClearDishesPanel(flpAll);
                ClearDishesPanel(flpMyDishes);
                currentPageDishes.Clear();
                prgLoading.Value = 0;
                return;
            }

            bool isMyDishesTab = tabMain.SelectedTab == tabMyDishes;
            FlowLayoutPanel targetPanel = isMyDishesTab ? flpMyDishes : flpAll;

            SetLoadingState(true);

            try
            {
                ApiResult<MonAnListResponse> result = isMyDishesTab
                    ? await ApiService.GetMyMonAnAsync(currentPage, currentPageSize)
                    : await ApiService.GetAllMonAnAsync(currentPage, currentPageSize);

                if (!result.Success)
                {
                    MessageBox.Show(result.Message, "Lỗi tải dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MonAnListResponse payload = result.Data;
                currentPageDishes = payload.Data ?? new List<MonAn>();

                int totalItems = payload.Pagination != null ? payload.Pagination.Total : currentPageDishes.Count;
                int totalPages = Math.Max(1, (int)Math.Ceiling((double)totalItems / currentPageSize));
                if (currentPage > totalPages)
                {
                    currentPage = totalPages;
                }

                UpdatePageComboBox(totalPages);
                RenderDishes(targetPanel, currentPageDishes, isMyDishesTab);
            }
            finally
            {
                SetLoadingState(false);
            }
        }

        private void UpdatePageComboBox(int totalPages)
        {
            isUpdatingControls = true;
            cboPage.Items.Clear();
            for (int i = 1; i <= totalPages; i++)
            {
                cboPage.Items.Add(i);
            }

            int selectedIndex = Math.Min(currentPage - 1, cboPage.Items.Count - 1);
            cboPage.SelectedIndex = Math.Max(0, selectedIndex);
            isUpdatingControls = false;
        }

        private void RenderDishes(FlowLayoutPanel panel, List<MonAn> dishes, bool isMyDishesTab)
        {
            panel.SuspendLayout();
            ClearDishesPanel(panel);

            int cardWidth = Math.Max(460, panel.ClientSize.Width - 26);
            string currentUsername = ApiService.CurrentUser != null ? ApiService.CurrentUser.Username : string.Empty;

            foreach (MonAn monAn in dishes)
            {
                bool allowDelete = isMyDishesTab ||
                    (!string.IsNullOrEmpty(currentUsername) &&
                     string.Equals(monAn.NguoiDongGop, currentUsername, StringComparison.OrdinalIgnoreCase));

                MonAnCard card = new MonAnCard();
                card.Width = cardWidth;
                card.Margin = new Padding(0, 0, 0, 8);
                card.SetData(monAn, allowDelete);
                card.DeleteClicked += Card_DeleteClicked;
                panel.Controls.Add(card);
            }

            panel.ResumeLayout();
        }

        private async void Card_DeleteClicked(object sender, MonAn monAn)
        {
            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa món \"{monAn.TenMonAn}\" không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            SetLoadingState(true);
            try
            {
                ApiResult<string> result = await ApiService.DeleteMonAnAsync(monAn.Id);
                if (!result.Success)
                {
                    MessageBox.Show(result.Message, "Xóa thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (currentPageDishes.Count <= 1 && currentPage > 1)
                {
                    currentPage--;
                }
            }
            finally
            {
                SetLoadingState(false);
            }

            await LoadCurrentTabDataAsync();
        }

        private async void btnThemMonAn_Click(object sender, EventArgs e)
        {
            if (!ApiService.IsAuthenticated)
            {
                MessageBox.Show("Vui lòng đăng nhập để thêm món ăn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (FormThemMonAn frmThem = new FormThemMonAn())
            {
                if (frmThem.ShowDialog(this) == DialogResult.OK)
                {
                    currentPage = 1;
                    await LoadCurrentTabDataAsync();
                }
            }
        }

        private async void btnAnGiGio_Click(object sender, EventArgs e)
        {
            if (!ApiService.IsAuthenticated)
            {
                MessageBox.Show("Vui lòng đăng nhập trước.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool isMyDishesTab = tabMain.SelectedTab == tabMyDishes;
            SetLoadingState(true);

            try
            {
                ApiResult<MonAnListResponse> countResult = isMyDishesTab
                    ? await ApiService.GetMyMonAnAsync(1, 1)
                    : await ApiService.GetAllMonAnAsync(1, 1);

                MonAn chosenDish = null;

                if (countResult.Success && countResult.Data != null && countResult.Data.Pagination != null && countResult.Data.Pagination.Total > 0)
                {
                    int total = countResult.Data.Pagination.Total;
                    int randomPage = random.Next(1, total + 1);

                    ApiResult<MonAnListResponse> pickResult = isMyDishesTab
                        ? await ApiService.GetMyMonAnAsync(randomPage, 1)
                        : await ApiService.GetAllMonAnAsync(randomPage, 1);

                    if (pickResult.Success && pickResult.Data != null && pickResult.Data.Data != null && pickResult.Data.Data.Count > 0)
                    {
                        chosenDish = pickResult.Data.Data[0];
                    }
                }

                if (chosenDish == null && currentPageDishes.Count > 0)
                {
                    chosenDish = currentPageDishes[random.Next(currentPageDishes.Count)];
                }

                if (chosenDish == null)
                {
                    MessageBox.Show("Hiện chưa có món ăn nào trong danh sách này để chọn ngẫu nhiên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (FormKetQuaMonAn frmKetQua = new FormKetQuaMonAn(chosenDish))
                {
                    frmKetQua.ShowDialog(this);
                }
            }
            finally
            {
                SetLoadingState(false);
            }
        }

        private async void tabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isUpdatingControls)
            {
                return;
            }

            currentPage = 1;
            await LoadCurrentTabDataAsync();
        }

        private async void cboPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isUpdatingControls || cboPage.SelectedItem == null)
            {
                return;
            }

            currentPage = Convert.ToInt32(cboPage.SelectedItem);
            await LoadCurrentTabDataAsync();
        }

        private async void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isUpdatingControls || cboPageSize.SelectedItem == null)
            {
                return;
            }

            currentPageSize = Convert.ToInt32(cboPageSize.SelectedItem);
            currentPage = 1;
            await LoadCurrentTabDataAsync();
        }

        private async void lnkAuthAction_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (ApiService.IsAuthenticated)
            {
                ApiService.Logout();
                ClearDishesPanel(flpAll);
                ClearDishesPanel(flpMyDishes);
                currentPageDishes.Clear();
                prgLoading.Value = 0;
                UpdateAuthUI();
            }

            await ShowLoginDialogAsync();
        }
    }
}
