using MySql.Data.MySqlClient;

namespace revisao.Dados // <--- ONDE ELE MORA
{
    public static class Db // <--- O NOME DA CLASSE
    {
        // LEMBRE DE POR SUA SENHA AQUI SE PRECISAR
        private static string ConnectionString = "Server=localhost;Database=filarapida;Uid=root;Pwd=;";

        public static MySqlConnection GetConnection()
        {
            var connection = new MySqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }
    }
}