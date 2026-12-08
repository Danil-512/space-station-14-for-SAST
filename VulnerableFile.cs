using System.Data.SqlClient;

namespace SecurityGateDemo
{
    public class VulnerableCode
    {
        public void FindUser(string username)
        {
            string query = "SELECT * FROM Users WHERE Username = '"
                + username + "'";

            SqlCommand command = new SqlCommand(query);
        }
    }
}
