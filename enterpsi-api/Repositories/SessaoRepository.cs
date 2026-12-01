using System.Collections.Generic;
using System.Linq;
using EnterPsi.Models;

namespace EnterPsi.Repositories
{
    public class SessaoRepository
    {
        private readonly PacienteRepository _pacienteRepo;

        public SessaoRepository(PacienteRepository pacienteRepo)
        {
            _pacienteRepo = pacienteRepo;
        }

        public List<Sessao>? ListarPorPaciente(int pacienteId)
        {
            var paciente = _pacienteRepo.BuscarPorId(pacienteId);
            return paciente?.Sessoes;
        }

        public Sessao? BuscarPorId(int pacienteId, int sessaoId)
        {
            var paciente = _pacienteRepo.BuscarPorId(pacienteId);
            return paciente?.Sessoes.FirstOrDefault(s => s.Id == sessaoId);
        }

        public bool Remover(int pacienteId, Sessao sessao)
        {
            var paciente = _pacienteRepo.BuscarPorId(pacienteId);
            return paciente != null && paciente.Sessoes.Remove(sessao);
        }
    }
}