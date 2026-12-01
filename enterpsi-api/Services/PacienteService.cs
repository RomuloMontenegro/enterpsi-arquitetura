using System.Collections.Generic;
using EnterPsi.Factories;
using EnterPsi.Models;
using EnterPsi.Repositories;

namespace EnterPsi.Services
{
    public class PacienteService
    {
        private readonly PacienteRepository _repository;

        public PacienteService(PacienteRepository repository)
        {
            _repository = repository;
        }

        public List<Paciente> ListarTodos() => _repository.ListarTodos();

        public Paciente? BuscarPorId(int id) => _repository.BuscarPorId(id);

        public Paciente Criar(string nome, string nomeResponsavel, string demandaClinica)
        {
            var novoPaciente = PacienteFactory.CriarPaciente(nome, nomeResponsavel, demandaClinica);
            return _repository.Adicionar(novoPaciente);
        }

        public Paciente? AtualizarDemanda(int id, string novaDemanda)
        {
            var paciente = _repository.BuscarPorId(id);
            if (paciente == null) return null;

            paciente.DemandaClinica = novaDemanda;
            return paciente;
        }

        public bool Remover(int id)
        {
            var paciente = _repository.BuscarPorId(id);
            if (paciente == null) return false;

            return _repository.Remover(paciente);
        }
    }
}