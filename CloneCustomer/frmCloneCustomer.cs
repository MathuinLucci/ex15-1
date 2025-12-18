namespace CloneCustomer
{
    public partial class frmCloneCustomer : Form
    {
        public frmCloneCustomer()
        {
            InitializeComponent();
        }

        private Customer customer = null!;

        private void Form1_Load(object sender, EventArgs e)
        {
            customer = new("John", "Mendez", "jmendez@msysco.com");
            lblCustomer.Text = customer.GetDisplayText();
        }

        public interface IDisplayable
        {
            string GetDisplayText();
        }

        private List<IDisplayable> MakeCopiesForDisplay(ICloneable obj, int copies)
        {
            
        }
        
        private void btnClone_Click(object sender, EventArgs e)
        {
            int count = Convert.ToInt32(txtCopies.Text);
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}