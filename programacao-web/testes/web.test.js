// node --test programacao-web/testes/
// Os scripts das páginas usam prompt e alert: aqui eles rodam num sandbox com respostas prontas.
const { test } = require("node:test");
const assert = require("node:assert/strict");
const fs = require("node:fs");
const path = require("node:path");
const vm = require("node:vm");

const raiz = path.join(__dirname, "..");

function rodar(arquivo, respostas = [], extra = {}) {
    const avisos = [];
    const fila = [...respostas];
    const contexto = vm.createContext({
        alert: (t) => avisos.push(String(t)),
        prompt: () => {
            if (fila.length === 0) throw new Error("pediu resposta a mais");
            return fila.shift();
        },
        console: { log: (...t) => avisos.push(t.join(" ")) },
        ...extra,
    });
    vm.runInContext(fs.readFileSync(path.join(raiz, arquivo), "utf8"), contexto);
    return { avisos, contexto, sobrou: fila.length };
}

test("06 média aceita vírgula e recusa nota inválida", () => {
    assert.deepEqual(rodar("06-media-e-operacoes/media.js", ["Ana", "7,5", "8", "9", "10"]).avisos, ["Ana, sua média é: 8.63"]);
    assert.match(rodar("06-media-e-operacoes/media.js", ["Ana", "abc", "8", "9", "10"]).avisos[0], /0 a 10/);
});

test("06 operações não divide por zero", () => {
    const { avisos } = rodar("06-media-e-operacoes/operacoes.js", ["6", "0"]);
    assert.equal(avisos[0], "Soma: 6");
    assert.match(avisos[3], /não dá/);
});

test("07 jokenpô: as 9 combinações", () => {
    const { contexto } = rodar("07-jokenpo/jokenpo.js", [null]); // cancelar não quebra
    const certo = { PEDRA: "TESOURA", TESOURA: "PAPEL", PAPEL: "PEDRA" };
    for (const j of Object.keys(certo)) for (const c of Object.keys(certo)) {
        const esperado = j === c ? "EMPATE MEU NOBRE" : certo[j] === c ? "VOCÊ GANHOU" : "VOCÊ PERDEU";
        assert.equal(contexto.decidir(j, c), esperado, `${j} x ${c}`);
    }
});

test("07 jokenpô: jogar papel não dá mais erro", () => {
    for (let i = 0; i < 30; i++) assert.equal(rodar("07-jokenpo/jokenpo.js", ["errado", " papel "]).avisos.length, 2);
});

test("08 pesquisa repete resposta inválida e resume certo", () => {
    const { avisos } = rodar("08-pesquisa-de-cinema/pesquisa.js",
        ["abc", "20", "f", "4", "30", "M", "9", "1", "41", "o", "3"]);
    const fim = avisos.at(-1);
    for (const t of ["30.3 anos", "velha: 41", "nova: 20", "\"Péssimo\": 1", "66.7%", "Mulheres: 1", "Outros: 1"]) assert.ok(fim.includes(t), t);
});

test("09 funções", () => {
    const f = rodar("09-funcoes/funcoes.js", ["x"]).contexto;
    assert.equal(f.retornarMaior(3, 10, 9), 10);
    assert.deepEqual([...f.ordemCrescente(10, 9, 1)], [1, 9, 10]);
    assert.equal(f.ehPalindromo("Socorram-me, subi no ônibus em Marrocos!"), true);
    assert.equal(f.ehPalindromo("fatec"), false);
    assert.equal(f.ehPalindromo(""), false);
    assert.equal(f.diaDaSemana("2026-05-13"), "Quarta-feira");
    assert.equal(f.diaDaSemana("2026-02-31"), null);
    assert.equal(f.diaDaSemana("ontem"), null);
});

test("10 IMC: vírgula e bordas das faixas", () => {
    assert.match(rodar("10-imc/imc.js", ["1,75", "70"]).avisos[0], /22\.86[\s\S]*NORMAL/);
    for (const [imc, nome] of [[18.49, "MAGREZA"], [24.95, "NORMAL"], [29.95, "SOBREPESO"], [39.95, "OBESIDADE\n"], [40, "OBESIDADE GRAVE"]]) {
        assert.ok(rodar("10-imc/imc.js", ["1", String(imc)]).avisos[0].includes(nome), `${imc}`);
    }
    assert.match(rodar("10-imc/imc.js", [null, null]).avisos[0], /maiores que zero/);
});

test("11 objetos: saldo e CPF privado saem preenchidos", () => {
    const { avisos } = rodar("11-objetos/objetos.js");
    assert.ok(avisos.some((a) => a.includes("Saldo R$ 1050 para o CPF 777")));
    assert.ok(!avisos.some((a) => a.includes("undefined")));
});

test("12 contas", () => {
    const { avisos, sobrou } = rodar("12-classes-e-heranca/contas.js",
        ["2,5", "4", "Ana", "Banco X", "1", "100", "50", "Bia", "Banco Y", "2", "200", "0,5", "10/01"]);
    assert.equal(sobrou, 0);
    assert.match(avisos[0], /10$/);
    assert.match(avisos[1], /CONTA CORRENTE[\s\S]*Saldo: 100\.00[\s\S]*Especial: 50\.00/);
    assert.match(avisos[2], /CONTA POUPANÇA[\s\S]*Juros: 0\.5%/);
});

test("15 validação de formulário", () => {
    const { conferir } = rodar("15-validacao-de-formulario/validar.js").contexto;
    const ok = { nome: "Gabriel Zugaib", email: "a@b.com", comentario: "um comentário bem comprido", primeiraVez: "Sim" };
    assert.equal(conferir(ok), null);
    assert.equal(conferir({ ...ok, nome: "Ana" })[0], "idNome");
    assert.equal(conferir({ ...ok, email: "a@b" })[0], "idEmail");
    assert.equal(conferir({ ...ok, comentario: "curto" })[0], "idComentario");
    assert.equal(conferir({ ...ok, primeiraVez: "" })[0], "radSim");
});

async function pedir(servidor, endereco) {
    await new Promise((ok) => servidor.listening ? ok() : servidor.once("listening", ok));
    const r = await fetch(`http://127.0.0.1:${servidor.address().port}${endereco}`);
    return { status: r.status, tipo: r.headers.get("content-type"), texto: await r.text() };
}

test("16 rotas na mão: acento certo e 404", async () => {
    const servidor = require("../16-node-basico/Exercicio7.js").listen(0);
    const ok = await pedir(servidor, "/historia?a=1");
    assert.equal(ok.status, 200);
    assert.match(ok.tipo, /charset=utf-8/);
    assert.match(ok.texto, /História/);
    assert.equal((await pedir(servidor, "/nada")).status, 404);
    servidor.close();
});

const temExpress = fs.existsSync(path.join(raiz, "17-express-e-ejs/node_modules/express"));
test("17 express: todas as páginas abrem", { skip: !temExpress && "rode npm install em 17-express-e-ejs" }, async () => {
    const servidor = require("../17-express-e-ejs/app.js").listen(0);
    for (const e of ["/", "/informacao/historia", "/informacao/cursos", "/informacao/professores", "/admin/formulario_adicionar_usuario"]) {
        const r = await pedir(servidor, e);
        assert.equal(r.status, 200, e);
        assert.match(r.texto, /<h1>.+<\/h1>/, e);
    }
    assert.equal((await pedir(servidor, "/nada")).status, 404);
    servidor.close();
});
