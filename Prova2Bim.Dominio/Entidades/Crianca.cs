using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prova2Bim.Dominio.Entidades
{
    public class Crianca
    {
        public Crianca(int idcrianca, string nomeCrianca, int idade, string cpf, bool temAlergia, string descricaoAlegria, string nomeDaMae, int telefone)
        {
            idCrianca = idcrianca;
            NomeCrianca = nomeCrianca;
            Idade = idade;
            Cpf = cpf;
            TemAlergia = temAlergia;
            DescricaoAlergia = descricaoAlegria;
            NomeDaMae = nomeDaMae;
            Telefone = telefone;
        }

        public int idCrianca { get; private set; }
        public string NomeCrianca { get; private set; }
        public int Idade { get; private set; }
        public string Cpf { get; private set; }
        public bool TemAlergia { get; private set; }
        public string DescricaoAlergia {  get; private set; }
        public string NomeDaMae {  get; private set; }
        public int Telefone {  get; private set; }

    }
}
