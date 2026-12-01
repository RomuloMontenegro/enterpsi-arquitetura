const express = require("express");
const cors = require("cors");

const app = express();
app.use(cors());
app.use(express.json());

app.get("/health", (req, res) => {
  res.json({ status: "ok", servico: "enterpsi-analytics (Node.js)" });
});

app.post("/analisar-evolucao", (req, res) => {
  const { pacienteNome, sessoes = [] } = req.body;
  const totalSessoes = sessoes.length;

  if (totalSessoes === 0) {
    return res.json({
      paciente: pacienteNome,
      totalSessoes: 0,
      diasDesdeUltimaSessao: null,
      statusAcompanhamento: "Sem sessões registradas",
      mediaCaracteresAnotacoes: 0,
      processadoPor: "Microserviço Node.js/Express"
    });
  }

  const somaCaracteres = sessoes.reduce((acc, s) => {
    const texto = s.anotacoesClinicas || s.AnotacoesClinicas || "";
    return acc + texto.length;
  }, 0);

  const datas = sessoes
    .map((s) => new Date(s.data || s.Data))
    .filter((d) => !isNaN(d.getTime()))
    .sort((a, b) => b - a);

  let diasDesdeUltima = 0;
  if (datas.length > 0) {
    const diffMs = Date.now() - datas[0].getTime();
    diasDesdeUltima = Math.max(0, Math.floor(diffMs / (1000 * 60 * 60 * 24)));
  }

  let status = "Acompanhamento regular";
  if (diasDesdeUltima > 14) status = "Atenção: retorno pendente";
  if (totalSessoes >= 5 && diasDesdeUltima <= 14) status = "Evolução consistente";

  res.json({
    paciente: pacienteNome,
    totalSessoes,
    diasDesdeUltimaSessao: diasDesdeUltima,
    statusAcompanhamento: status,
    mediaCaracteresAnotacoes: Math.round(somaCaracteres / totalSessoes),
    processadoPor: "Microserviço Node.js/Express"
  });
});

const PORT = process.env.PORT || 3001;
app.listen(PORT, () => {
  console.log(`Microserviço EnterPsi Analytics rodando na porta ${PORT}`);
});