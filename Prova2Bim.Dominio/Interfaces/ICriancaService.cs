using Prova2Bim.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prova2Bim.Dominio.Interfaces
{
    public interface ICriancaService
    {
        public void Criar(Crianca crianca);
        public void Atualizar(Crianca crianca);
        public Crianca BuscarPorCpf(string cpf);
        public List<Crianca> BuscarTodas();
    }
}
