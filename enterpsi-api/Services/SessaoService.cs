using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using EnterPsi.Models;
using EnterPsi.Repositories;

namespace EnterPsi.Services
{
    public class SessaoService
    {
        private readonly PacienteRepository _pacienteRepo;
        private readonly SessaoRepository _sessaoRepo;
        private readonly HttpClient _httpClient;
        private readonly string _analyticsUrl;

        public SessaoService(
            PacienteRepository pacienteRepo,
            SessaoRepository sessaoRepo,
            HttpClient httpClient)
        {
            _pacienteRepo = pacienteRepo;
            _sessaoRepo = sessaoRepo;
            _httpClient = httpClient;
            _analyticsUrl = Environment.GetEnvironmentVariable("ANALYTICS_URL")
                            ?? "http://localhost:3001";
        }

        public List<Sessao>? ListarPorPaciente(int pacienteId) =>
            _sessaoRepo.ListarPorPaciente(pacienteId);

        public Sessao? Criar(int pacienteId, DateTime data, string anotacoesClinicas)
        {
            var paciente = _pacienteRepo.BuscarPorId(pacienteId);
            if (paciente == null) return null;

            return paciente.AdicionarSessao(data, anotacoesClinicas);
        }

        public Sessao? AtualizarAnotacoes(int pacienteId, int sessaoId, string novasAnotacoes)
        {
            var sessao = _sessaoRepo.BuscarPorId(pacienteId, sessaoId);
            if (sessao == null) return null;

            sessao.AnotacoesClinicas = novasAnotacoes;
            return sessao;
        }

        public bool Remover(int pacienteId, int sessaoId)
        {
            var sessao = _sessaoRepo.BuscarPorId(pacienteId, sessaoId);
            if (sessao == null) return false;

            return _sessaoRepo.Remover(pacienteId, sessao);
        }

        public async Task<JsonElement?> ObterResumoClinicoAsync(int pacienteId)
        {
            var paciente = _pacienteRepo.BuscarPorId(pacienteId);
            if (paciente == null) return null;

            var payload = new
            {
                pacienteNome = paciente.Nome,
                sessoes = paciente.Sessoes
            };

            var response = await _httpClient.PostAsJsonAsync(
                $"{_analyticsUrl}/analisar-evolucao", payload);

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<JsonElement>();
        }
    }
}