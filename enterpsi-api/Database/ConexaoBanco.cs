using System;
using System.Collections.Generic;
using EnterPsi.Factories;
using EnterPsi.Models;

namespace EnterPsi.Database
{
    public class ConexaoBanco
    {
        private static ConexaoBanco? _instancia;

        // Simulação de um banco de dados em memória
        public List<Paciente> TabelaPacientes { get; set; }

        // Construtor privado impede que outras classes usem "new ConexaoBanco()"
        private ConexaoBanco()
        {
            TabelaPacientes = new List<Paciente>();
            PopularDadosIniciais();
            Console.WriteLine("Conexão com o banco estabelecida.");
        }

        // Padrão GoF: Singleton
        public static ConexaoBanco GetInstancia()
        {
            if (_instancia == null)
            {
                _instancia = new ConexaoBanco();
            }
            return _instancia;
        }

        private void PopularDadosIniciais()
        {
            var p1 = PacienteFactory.CriarPaciente(
                "Lucas Almeida",
                "Mariana Almeida",
                "Ansiedade escolar e dificuldade de concentração"
            );
            p1.AdicionarSessao(DateTime.Now.AddDays(-10), "Primeira sessão de acolhimento e mapeamento da rotina escolar.");
            p1.AdicionarSessao(DateTime.Now.AddDays(-3), "Paciente apresentou melhora na comunicação e relatou técnicas de respiração.");

            var p2 = PacienteFactory.CriarPaciente(
                "Beatriz Costa",
                "Própria",
                "Estresse ocupacional e qualidade do sono"
            );
            p2.AdicionarSessao(DateTime.Now.AddDays(-20), "Anamnese inicial concluída. Definidos objetivos terapêuticos.");

            TabelaPacientes.Add(p1);
            TabelaPacientes.Add(p2);
        }
    }
}