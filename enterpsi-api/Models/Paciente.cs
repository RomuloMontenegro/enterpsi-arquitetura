using System;
using System.Collections.Generic;
using System.Linq;

namespace EnterPsi.Models
{
    public class Paciente
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string NomeResponsavel { get; set; } = string.Empty;
        public string DemandaClinica { get; set; } = string.Empty;

        public List<Sessao> Sessoes { get; set; }

        public Paciente()
        {
            Sessoes = new List<Sessao>();
        }

        // Padrão GRASP: Creator
        public Sessao AdicionarSessao(DateTime data, string anotacoes)
        {
            int proximoId = Sessoes.Count > 0 ? Sessoes.Max(s => s.Id) + 1 : 1;

            Sessao novaSessao = new Sessao
            {
                Id = proximoId,
                PacienteId = this.Id,
                Data = data,
                AnotacoesClinicas = anotacoes
            };

            Sessoes.Add(novaSessao);
            return novaSessao;
        }
    }
}