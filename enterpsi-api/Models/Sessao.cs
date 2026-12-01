using System;

namespace EnterPsi.Models
{
    public class Sessao
    {
        public int Id { get; set; }
        public int PacienteId { get; set; }
        public DateTime Data { get; set; }
        public string AnotacoesClinicas { get; set; } = string.Empty;
    }
}