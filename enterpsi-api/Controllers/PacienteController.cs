using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using EnterPsi.Services;

namespace EnterPsi.Controllers
{
    [ApiController]
    [Route("api/pacientes")]
    public class PacienteController : ControllerBase
    {
        private readonly PacienteService _pacienteService;
        private readonly SessaoService _sessaoService;

        public PacienteController(PacienteService pacienteService, SessaoService sessaoService)
        {
            _pacienteService = pacienteService;
            _sessaoService = sessaoService;
        }

        [HttpGet]
        public IActionResult Listar() => Ok(_pacienteService.ListarTodos());

        [HttpGet("{id}")]
        public IActionResult Buscar(int id)
        {
            var paciente = _pacienteService.BuscarPorId(id);
            return paciente == null ? NotFound(new { erro = "Paciente não encontrado." }) : Ok(paciente);
        }

        [HttpPost]
        public IActionResult Criar([FromBody] CriarPacienteDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nome) || string.IsNullOrWhiteSpace(dto.DemandaClinica))
                return BadRequest(new { erro = "Nome e demanda clínica são obrigatórios." });

            var responsavel = string.IsNullOrWhiteSpace(dto.NomeResponsavel) ? "Próprio" : dto.NomeResponsavel;
            var criado = _pacienteService.Criar(dto.Nome, responsavel, dto.DemandaClinica);
            return CreatedAtAction(nameof(Buscar), new { id = criado.Id }, criado);
        }

        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, [FromBody] AtualizarDemandaDto dto)
        {
            var atualizado = _pacienteService.AtualizarDemanda(id, dto.DemandaClinica);
            return atualizado == null ? NotFound(new { erro = "Paciente não encontrado." }) : Ok(atualizado);
        }

        [HttpDelete("{id}")]
        public IActionResult Remover(int id)
        {
            var removido = _pacienteService.Remover(id);
            return removido ? NoContent() : NotFound(new { erro = "Paciente não encontrado." });
        }

        [HttpGet("{id}/resumo")]
        public async Task<IActionResult> Resumo(int id)
        {
            try
            {
                var resumo = await _sessaoService.ObterResumoClinicoAsync(id);
                return resumo == null ? NotFound(new { erro = "Paciente não encontrado." }) : Ok(resumo);
            }
            catch
            {
                return StatusCode(503, new { erro = "Microserviço de análise indisponível no momento." });
            }
        }
    }

    public record CriarPacienteDto(string Nome, string NomeResponsavel, string DemandaClinica);
    public record AtualizarDemandaDto(string DemandaClinica);
}