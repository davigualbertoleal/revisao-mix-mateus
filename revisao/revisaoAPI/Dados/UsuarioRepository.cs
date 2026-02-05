using MySql.Data.MySqlClient;
using System;
using revisao.Servicos; // <--- CHAMA A SEGURANÇA

namespace revisao.Dados
{
    public static class UsuarioRepository
    {
        public static string Logar(string login, string senhaTexto)
        {
            try 
            {
                // Note que aqui chama Security (e não seguranca)
                string senhaCriptografada = Security.CriptografarSenha(senhaTexto);

                using (var conn = Db.GetConnection()) // Note que aqui chama Db (e não bd)
                {
                    string sql = "SELECT nomeUsuario FROM usuarios WHERE loginUsuario = @login AND senhaHash = @senha AND ativo = 1";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@senha", senhaCriptografada);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read()) return reader.GetString("nomeUsuario"); 
                        }
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro no banco: " + ex.Message);
            }
        }
    }
}