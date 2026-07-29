using AssistenciaTec.Data;
using AssistenciaTec.Model;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace AssistenciaTec.Repository
{
    public class TecnicoRepository
    {
        public int Salvar(Tecnico tecnico)
        {
            string sql = @"INSERT INTO tbl_tecnicos
                           (nome, email, telefone, endereco, especialidade)
                           OUTPUT INSERTED.tecnico_id
                           VALUES
                           (@Nome, @Email, @Telefone, @Endereco, @Especialidade)";

            using var conexao = Conexao.GetConexao();
            using var comando = new SqlCommand(sql, conexao);

            comando.Parameters.AddWithValue("@Nome", tecnico.Nome);
            comando.Parameters.AddWithValue("@Email", tecnico.Email);
            comando.Parameters.AddWithValue("@Telefone", tecnico.Telefone);
            comando.Parameters.AddWithValue("@Endereco", tecnico.Endereco);
            comando.Parameters.AddWithValue("@Especialidade", tecnico.Especialidade);

            return (int)comando.ExecuteScalar();
        }

        public List<Tecnico> ListarTodos()
        {
            var sql = "SELECT * FROM tbl_tecnicos ORDER BY nome ASC";

            using var conexao = Conexao.GetConexao();
            using var comando = new SqlCommand(sql, conexao);
            using var resultado = comando.ExecuteReader();

            List<Tecnico> tecnicos = new List<Tecnico>();

            while (resultado.Read())
            {
                Tecnico tecnico = new Tecnico();

                tecnico.Id = resultado.GetInt32(resultado.GetOrdinal("tecnico_id"));
                tecnico.Nome = resultado.GetString(resultado.GetOrdinal("nome"));
                tecnico.Email = resultado.GetString(resultado.GetOrdinal("email"));
                tecnico.Telefone = resultado.GetString(resultado.GetOrdinal("telefone"));
                tecnico.Endereco = resultado.GetString(resultado.GetOrdinal("endereco"));
                tecnico.Especialidade = resultado.GetString(resultado.GetOrdinal("especialidade"));

                tecnicos.Add(tecnico);
            }

            return tecnicos;
        }

        public int Excluir(int id)
        {
            var sql = "DELETE FROM tbl_tecnicos WHERE tecnico_id = @Id";

            using var conexao = Conexao.GetConexao();
            using var comando = new SqlCommand(sql, conexao);

            comando.Parameters.AddWithValue("@Id", id);

            return comando.ExecuteNonQuery();
        }

        public int Atualizar(Tecnico tecnico)
        {
            var sql = @"UPDATE tbl_tecnicos
                        SET nome = @Nome,
                            email = @Email,
                            telefone = @Telefone,
                            endereco = @Endereco,
                            especialidade = @Especialidade
                        WHERE tecnico_id = @Id";

            using var conexao = Conexao.GetConexao();
            using var comando = new SqlCommand(sql, conexao);

            comando.Parameters.AddWithValue("@Nome", tecnico.Nome);
            comando.Parameters.AddWithValue("@Email", tecnico.Email);
            comando.Parameters.AddWithValue("@Telefone", tecnico.Telefone);
            comando.Parameters.AddWithValue("@Endereco", tecnico.Endereco);
            comando.Parameters.AddWithValue("@Especialidade", tecnico.Especialidade);
            comando.Parameters.AddWithValue("@Id", tecnico.Id);

            return comando.ExecuteNonQuery();
        }

        public List<Tecnico> ListarPorNome(string nome)
        {
            var sql = @"SELECT *
                        FROM tbl_tecnicos
                        WHERE nome LIKE @Nome
                        ORDER BY nome ASC";

            using var conexao = Conexao.GetConexao();
            using var comando = new SqlCommand(sql, conexao);

            comando.Parameters.AddWithValue("@Nome", "%" + nome + "%");

            using var resultado = comando.ExecuteReader();

            List<Tecnico> tecnicos = new List<Tecnico>();

            while (resultado.Read())
            {
                Tecnico tecnico = new Tecnico();

                tecnico.Id = resultado.GetInt32(resultado.GetOrdinal("tecnico_id"));
                tecnico.Nome = resultado.GetString(resultado.GetOrdinal("nome"));
                tecnico.Email = resultado.GetString(resultado.GetOrdinal("email"));
                tecnico.Telefone = resultado.GetString(resultado.GetOrdinal("telefone"));
                tecnico.Endereco = resultado.GetString(resultado.GetOrdinal("endereco"));
                tecnico.Especialidade = resultado.GetString(resultado.GetOrdinal("especialidade"));

                tecnicos.Add(tecnico);
            }

            return tecnicos;
        }
    }
}