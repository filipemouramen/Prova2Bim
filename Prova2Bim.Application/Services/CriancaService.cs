using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Prova2Bim.Dominio.Entidades;
using Prova2Bim.Dominio.Interfaces;

namespace Prova2Bim.Application.Services
{
    public class CriancaService : ICriancaService
    {
        private readonly ICriancaRepository _criancaRepository;

        public CriancaService(ICriancaRepository criancaRepository)
        {
            _criancaRepository = criancaRepository;
        }

        public void Criar(Crianca crianca)
        {

            var criancaExistente = _criancaRepository.BuscarPorCpf(crianca.Cpf);

            if (criancaExistente != null)
            {
                throw new InvalidOperationException("Não é permitido cadastrar crianças com o mesmo CPF.");
            }


            if (crianca.TemAlergia && string.IsNullOrWhiteSpace(crianca.DescricaoAlergia))
            {
                throw new InvalidOperationException("A descrição da alergia é obrigatória quando a criança tem alergia! Por favor preencher!");
            }

            _criancaRepository.Criar(crianca);
        }

        public void Atualizar(Crianca crianca)
        {
            Crianca buscaCrianca = _criancaRepository.BuscarPorCpf(crianca.Cpf);

            if (buscaCrianca == null)
                throw new Exception("Criança não encontrada. Este CPF foi cadastrado?");

            _criancaRepository.Atualizar(buscaCrianca);
        }

        public Crianca BuscarPorCpf(string cpf)
        {
            return _criancaRepository.BuscarPorCpf(cpf);
        }

        public List<Crianca> BuscarTodas()
        {
            var listaCrianca = _criancaRepository.BuscarTodas();

            if (listaCrianca.Count == 0)
                throw new Exception("Nenhuma criança encontrada!");

            return _criancaRepository.BuscarTodas();
        }
    }
}