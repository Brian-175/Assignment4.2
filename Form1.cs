namespace Assignment4._2
{
    public partial class LoginScreen : Form
    {
        public LoginScreen()
        {
            InitializeComponent();
        }

        private void signinButton_Click(object sender, EventArgs e)
        {
            string username = usernameTextBox.Text;
            string password = passwordTextBox.Text;
            if(username == "Teacher" && password == "Admin" )
            {
                StudentDatabase newSd = new StudentDatabase();
                newSd.Show();
                //this.Hide(); Good way not to be able to close your program and run it again
            }
            else
            {
                MessageBox.Show("Invalid Login", "Error");
                return;
            }
        }
    }
}
