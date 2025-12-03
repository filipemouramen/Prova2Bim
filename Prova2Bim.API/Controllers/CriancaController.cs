using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using Prova2Bim.Dominio.Entidades;
using Prova2Bim.Dominio.Interfaces;

namespace Prova2Bim.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CriancasController : ControllerBase
    {
        private readonly ICriancaService _criancaService;

        public CriancasController(ICriancaService criancaService)
        {
            _criancaService = criancaService;
        }

        [HttpPost]
        public IActionResult CriarCrianca(Crianca crianca)
        {
            try
            {
                _criancaService.Criar(crianca);

                return CreatedAtAction(nameof(BuscarPorCpf), new { cpf = crianca.Cpf }, crianca);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{cpf}")]
        public IActionResult BuscarPorCpf(string cpf)
        {
            try
            {
                var crianca = _criancaService.BuscarPorCpf(cpf);

                if (crianca == null)
                {
                    return NotFound(new { message = "Criança com CPF não encontrada." });
                }
                return Ok(crianca);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet]
        public IActionResult BuscarTodas()
        {
            try
            {
                var criancas = _criancaService.BuscarTodas();

                return Ok(criancas);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        public IActionResult AtualizarCrianca(Crianca crianca)
        {
            try
            {
                _criancaService.Atualizar(crianca);

                return NoContent();
            }
            catch (Exception ex) when (ex.Message.Contains("Criança não encontrada"))
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Ocorreu um erro interno ao atualizar a criança.", error = ex.Message });
            }
        }

    }
}