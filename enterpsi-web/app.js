// Na Fase 5 (deploy na nuvem), basta substituir pela URL pública da API C#
const API_URL = "https://enterpsi-api.onrender.com/api";

let pacienteSelecionado = null;

const formPaciente = document.getElementById("form-paciente");
const listaPacientes = document.getElementById("lista-pacientes");
const estadoVazio = document.getElementById("estado-vazio");
const areaProntuario = document.getElementById("area-prontuario");
const tituloPaciente = document.getElementById("titulo-paciente");
const subtituloPaciente = document.getElementById("subtitulo-paciente");
const resumoOrigem = document.getElementById("resumo-origem");
const resumoConteudo = document.getElementById("resumo-conteudo");
const formSessao = document.getElementById("form-sessao");
const listaSessoes = document.getElementById("lista-sessoes");

function escapeHtml(texto = "") {
  return String(texto)
    .replace(/&/g, "&amp;")
    .replace(/</g, "&lt;")
    .replace(/>/g, "&gt;")
    .replace(/"/g, "&quot;");
}

// ---------- CRUD 1: PACIENTES ----------

async function carregarPacientes() {
  try {
    const res = await fetch(`${API_URL}/pacientes`);
    const pacientes = await res.json();
    renderizarPacientes(pacientes);
  } catch (err) {
    listaPacientes.innerHTML = `<div class="card">Erro ao ligar à API C#. Verifique se o servidor está ativo.</div>`;
  }
}

function renderizarPacientes(pacientes) {
  if (!pacientes.length) {
    listaPacientes.innerHTML = `<div class="card muted">Nenhum paciente cadastrado.</div>`;
    return;
  }

  listaPacientes.innerHTML = pacientes
    .map((p) => {
      const ativo = pacienteSelecionado && pacienteSelecionado.id === p.id ? "ativo" : "";
      return `
        <div class="item-card ${ativo}">
          <div class="item-titulo">${escapeHtml(p.nome)}</div>
          <div class="muted"><strong>Responsável:</strong> ${escapeHtml(p.nomeResponsavel)}</div>
          <div class="muted"><strong>Demanda:</strong> ${escapeHtml(p.demandaClinica)}</div>
          <div class="acoes">
            <button class="btn-primary" onclick="selecionarPaciente(${p.id})">Abrir Prontuário</button>
            <button class="btn-warning" onclick="editarDemanda(${p.id}, '${escapeHtml(p.demandaClinica).replace(/'/g, "\\'")}')">Editar Demanda</button>
            <button class="btn-danger" onclick="excluirPaciente(${p.id})">Excluir</button>
          </div>
        </div>
      `;
    })
    .join("");
}

formPaciente.addEventListener("submit", async (e) => {
  e.preventDefault();

  const nome = document.getElementById("paciente-nome").value.trim();
  const nomeResponsavel = document.getElementById("paciente-responsavel").value.trim();
  const demandaClinica = document.getElementById("paciente-demanda").value.trim();

  await fetch(`${API_URL}/pacientes`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ nome, nomeResponsavel, demandaClinica })
  });

  formPaciente.reset();
  carregarPacientes();
});

async function editarDemanda(id, demandaAtual) {
  const novaDemanda = prompt("Atualizar demanda clínica:", demandaAtual);
  if (!novaDemanda || !novaDemanda.trim()) return;

  await fetch(`${API_URL}/pacientes/${id}`, {
    method: "PUT",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ demandaClinica: novaDemanda.trim() })
  });

  await carregarPacientes();
  if (pacienteSelecionado && pacienteSelecionado.id === id) {
    selecionarPaciente(id);
  }
}

async function excluirPaciente(id) {
  if (!confirm("Tem a certeza de que pretende excluir este paciente e as suas sessões?")) return;

  await fetch(`${API_URL}/pacientes/${id}`, { method: "DELETE" });

  if (pacienteSelecionado && pacienteSelecionado.id === id) {
    pacienteSelecionado = null;
    areaProntuario.classList.add("hidden");
    estadoVazio.classList.remove("hidden");
  }

  carregarPacientes();
}

// ---------- PRONTUÁRIO + MICROSERVIÇO + CRUD 2 (SESSÕES) ----------

async function selecionarPaciente(id) {
  const resPaciente = await fetch(`${API_URL}/pacientes/${id}`);
  if (!resPaciente.ok) return;

  pacienteSelecionado = await resPaciente.json();

  tituloPaciente.textContent = pacienteSelecionado.nome;
  subtituloPaciente.textContent = `Responsável: ${pacienteSelecionado.nomeResponsavel} • Demanda: ${pacienteSelecionado.demandaClinica}`;

  estadoVazio.classList.add("hidden");
  areaProntuario.classList.remove("hidden");

  await Promise.all([
    carregarPacientes(),
    carregarSessoes(id),
    carregarResumo(id)
  ]);
}

async function carregarResumo(pacienteId) {
  resumoConteudo.innerHTML = `<p class="muted">A consultar microserviço...</p>`;

  try {
    const res = await fetch(`${API_URL}/pacientes/${pacienteId}/resumo`);
    if (!res.ok) throw new Error("Microserviço indisponível");
    const r = await res.json();

    resumoOrigem.textContent = r.processadoPor || "Microserviço Node.js";
    const diasTexto = r.diasDesdeUltimaSessao === null ? "—" : `${r.diasDesdeUltimaSessao} dia(s)`;

    resumoConteudo.innerHTML = `
      <div class="metrica">
        <span>Status de Acompanhamento</span>
        <strong>${escapeHtml(r.statusAcompanhamento)}</strong>
      </div>
      <div class="metrica">
        <span>Total de Sessões</span>
        <strong>${r.totalSessoes}</strong>
      </div>
      <div class="metrica">
        <span>Última Sessão</span>
        <strong>${diasTexto}</strong>
      </div>
      <div class="metrica">
        <span>Média de Caracteres/Anotação</span>
        <strong>${r.mediaCaracteresAnotacoes}</strong>
      </div>
    `;
  } catch (err) {
    resumoOrigem.textContent = "Offline";
    resumoConteudo.innerHTML = `<p class="muted">Microserviço de análise indisponível no momento.</p>`;
  }
}

async function carregarSessoes(pacienteId) {
  const res = await fetch(`${API_URL}/pacientes/${pacienteId}/sessoes`);
  const sessoes = await res.json();

  if (!sessoes.length) {
    listaSessoes.innerHTML = `<div class="card muted">Nenhuma sessão registrada para este paciente.</div>`;
    return;
  }

  listaSessoes.innerHTML = sessoes
    .map((s) => {
      const dataFormatada = new Date(s.data).toLocaleDateString("pt-BR");
      return `
        <div class="item-card">
          <div class="muted"><strong>Sessão #${s.id}</strong> • ${dataFormatada}</div>
          <p>${escapeHtml(s.anotacoesClinicas)}</p>
          <div class="acoes">
            <button class="btn-warning" onclick="editarSessao(${pacienteId}, ${s.id}, '${escapeHtml(s.anotacoesClinicas).replace(/'/g, "\\'")}')">Editar Anotações</button>
            <button class="btn-danger" onclick="excluirSessao(${pacienteId}, ${s.id})">Excluir</button>
          </div>
        </div>
      `;
    })
    .join("");
}

formSessao.addEventListener("submit", async (e) => {
  e.preventDefault();
  if (!pacienteSelecionado) return;

  const dataInput = document.getElementById("sessao-data").value;
  const anotacoesClinicas = document.getElementById("sessao-anotacoes").value.trim();

  await fetch(`${API_URL}/pacientes/${pacienteSelecionado.id}/sessoes`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({
      data: dataInput ? `${dataInput}T12:00:00` : null,
      anotacoesClinicas
    })
  });

  formSessao.reset();
  await Promise.all([
    carregarSessoes(pacienteSelecionado.id),
    carregarResumo(pacienteSelecionado.id)
  ]);
});

async function editarSessao(pacienteId, sessaoId, anotacaoAtual) {
  const novasAnotacoes = prompt("Editar anotações clínicas:", anotacaoAtual);
  if (!novasAnotacoes || !novasAnotacoes.trim()) return;

  await fetch(`${API_URL}/pacientes/${pacienteId}/sessoes/${sessaoId}`, {
    method: "PUT",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ anotacoesClinicas: novasAnotacoes.trim() })
  });

  await Promise.all([
    carregarSessoes(pacienteId),
    carregarResumo(pacienteId)
  ]);
}

async function excluirSessao(pacienteId, sessaoId) {
  if (!confirm("Excluir esta sessão?")) return;

  await fetch(`${API_URL}/pacientes/${pacienteId}/sessoes/${sessaoId}`, {
    method: "DELETE"
  });

  await Promise.all([
    carregarSessoes(pacienteId),
    carregarResumo(pacienteId)
  ]);
}

// Inicialização
carregarPacientes();