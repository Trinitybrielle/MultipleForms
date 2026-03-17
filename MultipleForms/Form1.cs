namespace MultipleForms
{
    public partial class Form1 : Form
    {
        public Customer CustomerData { get; private set; }
        public Form1()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            NewCustomerForm form = new NewCustomerForm();

            if (form.ShowDialog() == DialogResult.OK)
            {
                // We will grab data here next
            }
        }

        private void btnAddCustomer_Click_1(object sender, EventArgs e)
        {

        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            NewCustomerForm form = new NewCustomerForm();
            form.ShowDialog();
        }
    }
}
