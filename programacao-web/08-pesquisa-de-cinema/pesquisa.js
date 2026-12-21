const QTD_PESSOAS = 3;

function resumir(respostas) {
    const idades = respostas.map((p) => p.idade);
    const contar = (teste) => respostas.filter(teste).length;
    return {
        media: idades.reduce((a, b) => a + b, 0) / respostas.length,
        maior: Math.max(...idades),
        menor: Math.min(...idades),
        pessimo: contar((p) => p.opiniao === 1),
        otimoBom: (contar((p) => p.opiniao >= 3) / respostas.length) * 100,
        mulheres: contar((p) => p.sexo === "F"),
        homens: contar((p) => p.sexo === "M"),
        outros: contar((p) => p.sexo === "O"),
    };
}

// Repete a pergunta até a resposta valer; antes um "abc" na idade virava NaN e estragava a média.
function perguntar(texto, ler, vale) {
    while (true) {
        const resposta = prompt(texto);
        if (resposta === null) return null;
        const valor = ler(resposta.trim());
        if (vale(valor)) return valor;
        alert("Resposta inválida, tente de novo.");
    }
}

function entrevistar() {
    const respostas = [];
    for (let i = 1; i <= QTD_PESSOAS; i++) {
        alert(`Bem-vindo à pesquisa, entrevistado n° ${i}`);
        const idade = perguntar("Digite a sua idade:", Number, (n) => Number.isInteger(n) && n > 0 && n < 130);
        if (idade === null) return null;
        const sexo = perguntar("Digite seu sexo:\n(F-Feminino)\n(M-Masculino)\n(O-Outros)",
            (t) => t.toUpperCase(), (t) => ["F", "M", "O"].includes(t));
        if (sexo === null) return null;
        const opiniao = perguntar("Opinião:\n(1-Péssimo)\n(2-Regular)\n(3-Bom)\n(4-Ótimo)",
            Number, (n) => [1, 2, 3, 4].includes(n));
        if (opiniao === null) return null;
        respostas.push({ idade, sexo, opiniao });
    }
    return respostas;
}

const respostas = entrevistar();
if (respostas === null) {
    alert("Pesquisa cancelada.");
} else {
    const r = resumir(respostas);
    alert("--- RESULTADO DA PESQUISA ---\n" +
        `Média das idades: ${r.media.toFixed(1)} anos\n` +
        `Pessoa mais velha: ${r.maior} anos\n` +
        `Pessoa mais nova: ${r.menor} anos\n` +
        `Quantidade de "Péssimo": ${r.pessimo}\n` +
        `Porcentagem de "Ótimo" e "Bom": ${r.otimoBom.toFixed(1)}%\n` +
        `Mulheres: ${r.mulheres}\nHomens: ${r.homens}\nOutros: ${r.outros}`);
}
