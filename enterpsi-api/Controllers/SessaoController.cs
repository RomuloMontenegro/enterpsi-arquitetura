using System;
using Microsoft.AspNetCore.Mvc;
using EnterPsi.Services;

namespace EnterPsi.Controllers
{
    [ApiController]
    [Route("api/pacientes/{pacienteId}/sessoes")]
    public class SessaoController : ControllerBase
    {
        private readonly SessaoService _sessaoService;

        public SessaoController(SessaoService sessaoService)
        {
            _sessaoService = sessaoService;
        }

        [HttpGet]
        public IActionResult Listar(int pacienteId)
        {
            var sessoes = _sessaoService.ListarPorPaciente(pacienteId);
            return sessoes == null ? NotFound(new { erro = "Paciente não encontrado." }) : Ok(sessoes);
        }

        [HttpPost]
        public IActionResult Criar(int pacienteId, [FromBody] CriarSessaoDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.AnotacoesClinicas))
                return BadRequest(new { erro = "As anotações clínicas são obrigatórias." });

            var dataSessao = dto.Data ?? DateTime.Now;
            var criada = _sessaoService.Criar(pacienteId, dataSessao, dto.AnotacoesClinicas);
            return criada == null ? NotFound(new { erro = "Paciente não encontrado." }) : Ok(criada);
        }

        [HttpPut("{sessaoId}")]
        public IActionResult Atualizar(int pacienteId, int sessaoId, [FromBody] AtualizarSessaoDto dto)
        {
            var atualizada = _sessaoService.AtualizarAnotacoes(pacienteId, sessaoId, dto.AnotacoesClinicas);
            return atualizada == null ? NotFound(new { erro = "Sessão não encontrada." }) : Ok(atualizada);
        }

        [HttpDelete("{sessaoId}")]
        public IActionResult Remover(int pacienteId, int sessaoId)
        {
            var removida = _sessaoService.Remover(pacienteId, sessaoId);
            return removida ? NoContent() : NotFound(new { erro = "Sessão não encontrada." });
        }
    }

    public record CriarSessaoDto(DateTime? Data, string AnotacoesClinicas);
    public record AtualizarSessaoDto(string AnotacoesClinicas);
}