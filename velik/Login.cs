
namespace velik
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (var context = new DB())
            {
                var users = context.users
                .Where(p => p.login == textBox1.Text)
                .ToList();

                if (users.Count > 0)
                {
                    if (users[0].password == textBox2.Text)
                    {
                        label1.Text = $"Добро пожаловать, {users[0].name}";
                        label1.Font = new Font("Arial", 12);
                        var products = new Products();
                        products.Show();
                    }
                    else
                    {
                        label1.Text = "Пароль неверный";
                    }
                }
                else
                {
                    label1.Text = "Неправильно указана почта";
                    return;
                }
            }
        }
    }
}
