using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Prova2Bim.Dominio.Entidades;

namespace Prova2Bim.Dominio.Interfaces
{
    public interface ICriancaRepository
    {
        public void Criar(Crianca crianca);
        public void Atualizar(Crianca crianca);
        public Crianca BuscarPorCpf(string cpf);
        public List<Crianca> BuscarTodas();
    }
}