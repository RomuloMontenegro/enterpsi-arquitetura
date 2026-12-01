using System.Collections.Generic;
using System.Linq;
using EnterPsi.Database;
using EnterPsi.Models;

namespace EnterPsi.Repositories
{
    public class PacienteRepository
    {
        private readonly ConexaoBanco _db = ConexaoBanco.GetInstancia();

        public List<Paciente> ListarTodos() => _db.TabelaPacientes;

        public Paciente? BuscarPorId(int id) =>
            _db.TabelaPacientes.FirstOrDefault(p => p.Id == id);

        public Paciente Adicionar(Paciente paciente)
        {
            _db.TabelaPacientes.Add(paciente);
            return paciente;
        }

        public bool Remover(Paciente paciente) =>
            _db.TabelaPacientes.Remove(paciente);
    }
}