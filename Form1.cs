namespace GUI20261210
{
    public partial class FrmPocketMoney : Form
    {
        public FrmPocketMoney()
        {
            InitializeComponent();
            btnExit.Click += BtnExit_Click;
            btnAdd.Click += BtnAdd_Click;
            btnNewWeek.Click += BtnNewWeek_Click;

        }

        private void BtnNewWeek_Click(object? sender, EventArgs e)
        {
            lstExpenses.Items.Clear();
            spent = 0;
            left = 0;
            lblRemaining.Text = $"maradt: {left} Ft";
            lblSpent.Text = $"elköltve: {spent} Ft";
            lblCount.Text = $"kiadások száma: {lstExpenses.Items.Count}";
            lblFood.Text = $"Ebből étel: {spent} Ft";
        }

        private void BtnExit_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if(cmbCategory.SelectedItem == null)
            {
                MessageBox.Show("Kérlek válassz kategóriát!");
                return;
            }

            string row = $"{nudBudget.Value}, {txtName.Text}, {nudAmount.Value}, {cmbCategory.SelectedItem?.ToString()}";
           lstExpenses.Items.Add(row);
           spent = (int)nudAmount.Value;
           left = (int)nudBudget.Value - spent;
           lblRemaining.Text = $"maradt: {left} Ft";
           lblSpent.Text = $"elköltve: {spent} Ft";
           lblCount.Text = $"kiadások száma: {lstExpenses.Items.Count}";
           if(cmbCategory.SelectedItem?.ToString() == "Étel")
            {
                lblFood.Text = $"Ebből étel: {spent} Ft";
            }

        }

        

    public int left;
    public int spent = 0;
    }
    
}
