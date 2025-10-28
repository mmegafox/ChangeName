using System;
using System.Windows.Forms;
using Npgsql;

namespace ChageNameInTabe
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private (int id, string a) selectit(string oldname)
        {
            string connString = "Host=localhost;Port=5432;Username=postgres;Password=12345;Database=Test1";
            using (var x = new NpgsqlConnection(connString))
            {
                x.Open();

                string sql = "SELECT id, name, password FROM users WHERE name=@name";
                using (var cmd = new NpgsqlCommand(sql, x))
                {
                    cmd.Parameters.AddWithValue("name", oldname);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int dbID = Convert.ToInt32(reader["id"]);
                            string dbPass = reader["password"].ToString();
                            MessageBox.Show(dbPass.ToString() + " "+ dbID.ToString());
                            return(dbID, dbPass);
                        }
                        else
                        {
                            return (-1 , "");
                        }
                    }
                }
            }
        }
        private void changename(string oldname, string oldpass, string newname, string newpass)
        {
            string connString = "Host=localhost;Port=5432;Username=postgres;Password=12345;Database=Test1";
            using (var x = new NpgsqlConnection(connString))
            {
                x.Open();

                (int id, string bdpass) = selectit(oldname);
                if (id == -1)
                    MessageBox.Show("Пользователя нет в системе");
                else
                {
                    string sql = "UPDATE users SET name = @name, password = @pass WHERE id = @id";
                    using (var cmd = new NpgsqlCommand(sql, x))
                    {
                        cmd.Parameters.AddWithValue("id", id);
                        cmd.Parameters.AddWithValue("name", newname);
                        cmd.Parameters.AddWithValue("pass", newpass);

                        if (cmd.ExecuteNonQuery() > 0)
                        {
                            MessageBox.Show("Данные были успешно обновлены");

                            olduser.Text = "";
                            oldpassword.Text = "";
                            newuser.Text = "";
                            newpassword.Text = null;
                        }
                        else
                        {
                            MessageBox.Show("Данные не были обновлены");
                        }
                    }
                }
                
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (olduser.Text == "" && oldpassword.Text == "")
            {
                MessageBox.Show("Поле ввода путое");
                return;
            }

            string oldname = olduser.Text;
            string oldpass = oldpassword.Text;

            string newname = newuser.Text;
            string newpass = newpassword.Text;

            changename(oldname, oldpass, newname, newpass);

        }
    }
}
