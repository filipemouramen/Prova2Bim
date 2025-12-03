using Prova2Bim.Application.Services;
using Prova2Bim.Dominio.Entidades;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;



namespace Prova2Bim.Data.Repositorio
{
    public class CriancaRepository(IConfiguration configuration) : ICriancaRepository
    {
        private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string não pode ser nula.");

        public void Criar(Crianca crianca)
        {
            var sql = "INSERT INTO desenvolvimento.Crianca (idCrianca, NomeCrianca, Idade, CPF, TemAlergia, DescricaoAlergia, DescricaoAlergia, NomeDaMae, Telefone) VALUES (@idCrianca, @NomeCrianca, @Idade, @CPF, @TemAlergia, @DescricaoAlergia, @NomeDaMae, @Telefone)";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@idCrianca", crianca.idCrianca);
            cmd.Parameters.AddWithValue("@NomeCrianca", crianca.NomeCrianca);
            cmd.Parameters.AddWithValue("@Idade", crianca.Idade);
            cmd.Parameters.AddWithValue("@CPF", crianca.Cpf);
            cmd.Parameters.AddWithValue("@TemAlergia", crianca.TemAlergia);
            cmd.Parameters.AddWithValue("DescricaoAlergia", crianca.DescricaoAlergia);
            cmd.Parameters.AddWithValue("NomeDaMae", crianca.NomeDaMae);
            cmd.Parameters.AddWithValue("Telefone", crianca.Telefone);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Atualizar(Crianca crianca)
        {
            var sql = "UPDATE desenvolvimento.Crianca SET idCrianca = @idCrianca, NomeCrianca = @NomeCrianca, Idade = @Idade, CPF = @CPF, TemAlergia = @TemAlergia, DescricaoAlergia = @DescricaoAlergia, NomeDaMae = @NomeDaMae, Telefone = @Telefone;


            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@idCrianca", crianca.idCrianca);
            cmd.Parameters.AddWithValue("@NomeCrianca", crianca.NomeCrianca);
            cmd.Parameters.AddWithValue("@Idade", crianca.Idade);
            cmd.Parameters.AddWithValue("@CPF", crianca.Cpf);
            cmd.Parameters.AddWithValue("@TemAlergia", crianca.TemAlergia);
            cmd.Parameters.AddWithValue("DescricaoAlergia", crianca.DescricaoAlergia);
            cmd.Parameters.AddWithValue("NomeDaMae", crianca.NomeDaMae);
            cmd.Parameters.AddWithValue("Telefone", crianca.Telefone);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public Crianca BuscarPorCpf(string cpf)
        {
            var sql = "SELECT idCrianca, NomeCrianca, Idade, CPF, TemAlergia, DescricaoAlergia, DescricaoAlergia, NomeDaMae, Telefone) VALUES (@idCrianca, @NomeCrianca, @Idade, @CPF, @TemAlergia, @DescricaoAlergia, @NomeDaMae, @Telefone) WHERE cpf = @cpf";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@cpf", cpf);
            conn.Open();

            using var reader = cmd.ExecuteReader(CommandBehavior.SingleRow);
            if (reader.Read())
            {
                return new Crianca(
                    reader.GetInt32(0),
                    reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                    reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                    reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                    reader.IsDBNull(4) ? string.Empty : reader.GetString(4)
                );
            }
            return null;
        }

        public List<Crianca> BuscarTodas()
        {
            var lista = new List<Crianca>();
            var sql = "SELECT idCrianca, NomeCrianca, Idade, CPF, TemAlergia, DescricaoAlergia, DescricaoAlergia, NomeDaMae, Telefone";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var aluno = new Crianca(
                    reader.GetInt32(0),
                    reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                    reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                    reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                    reader.IsDBNull(4) ? string.Empty : reader.GetString(4)
                );
                lista.Add(crianca);
            }
            return lista;
        }



    }
}
