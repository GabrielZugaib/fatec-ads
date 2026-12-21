const OPCOES = ["PEDRA", "PAPEL", "TESOURA"];
const VENCE = { PEDRA: "TESOURA", TESOURA: "PAPEL", PAPEL: "PEDRA" }; // quem ganha de quem

function decidir(jogador, computador) {
    if (jogador === computador) return "EMPATE MEU NOBRE";
    return VENCE[jogador] === computador ? "VOCÊ GANHOU" : "VOCÊ PERDEU";
}

function sortear() {
    return OPCOES[Math.floor(Math.random() * OPCOES.length)];
}

function perguntar() {
    while (true) {
        const resposta = prompt("Escolha Pedra, Papel ou Tesoura");
        if (resposta === null) return null; // Cancelar devolve null, e null não tem toUpperCase
        const escolha = resposta.trim().toUpperCase();
        if (OPCOES.includes(escolha)) return escolha;
        alert("Opção inválida! Aprende a jogar meu nobre.");
    }
}

const jogador = perguntar();
if (jogador !== null) {
    const computador = sortear();
    alert(`Você escolheu: ${jogador}!\n` +
        `O super computador quântico escolheu: ${computador}!\n` +
        `O resultado da batalha lendária: ${decidir(jogador, computador)}!`);
}
