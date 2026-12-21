// Devolve o primeiro campo com problema e a mensagem, ou null quando está tudo certo.
function conferir({ nome, email, comentario, primeiraVez }) {
    if (nome.trim().length < 10) return ["idNome", "O nome não pode ter menos que 10 caracteres."];
    if (!/^\S+@\S+\.\S+$/.test(email.trim())) return ["idEmail", "Por favor, preencha um e-mail válido."];
    if (comentario.trim().length < 20) return ["idComentario", "O comentário deve ter no mínimo 20 caracteres."];
    if (primeiraVez === "") return ["radSim", "Responda se é a primeira vez nesta página."];
    return null;
}

// O return false no onsubmit é o que impede o envio.
function validar() {
    const campos = document.getElementById("formularioPrincipal").elements;
    const dados = {
        nome: campos.idNome.value,
        email: campos.idEmail.value,
        comentario: campos.idComentario.value,
        primeiraVez: campos.opcaoPesquisa.value, // o grupo de radios já traz o valor marcado, ou ""
    };

    const problema = conferir(dados);
    if (problema) {
        const [campo, mensagem] = problema;
        alert(mensagem);
        document.getElementById(campo).focus();
        return false;
    }

    alert(dados.primeiraVez === "Sim" ? "Volte sempre a esta página!" : "Que bom que você voltou a visitar esta página!");
    return true;
}
