function lerNumero(texto) {
    return texto === null || texto.trim() === "" ? NaN : Number(texto.replace(",", "."));
}

function retornarMaior(...numeros) {
    return Math.max(...numeros);
}

function ordemCrescente(...numeros) {
    return numeros.sort((a, b) => a - b); // sem a função o sort compara como texto: 10 viria antes de 9
}

// NFD separa a letra do acento; o replace fica só com letras e números.
function ehPalindromo(texto) {
    const limpo = texto.toLowerCase().normalize("NFD").replace(/[^a-z0-9]/g, "");
    return limpo !== "" && limpo === [...limpo].reverse().join("");
}

function estaContida(palavra, busca) {
    return palavra.toLowerCase().includes(busca.toLowerCase());
}

const DIAS = ["Domingo", "Segunda-feira", "Terça-feira", "Quarta-feira", "Quinta-feira", "Sexta-feira", "Sábado"];

// Monta a data por partes: new Date("2026-05-13") é lida em UTC e no Brasil cai no dia anterior.
function diaDaSemana(texto) {
    const partes = /^(\d{4})-(\d{2})-(\d{2})$/.exec(texto);
    if (!partes) return null;
    const [ano, mes, dia] = partes.slice(1).map(Number);
    const data = new Date(ano, mes - 1, dia);
    const existe = data.getMonth() === mes - 1 && data.getDate() === dia; // 31/02 viraria 03/03
    return existe ? DIAS[data.getDay()] : null;
}

function perguntarNumeros() {
    const numeros = [1, 2, 3].map((n) => lerNumero(prompt(`Número ${n}:`)));
    if (!numeros.some(Number.isNaN)) return numeros;
    alert("Digite três números.");
    return null;
}

const opcao = prompt("Escolha a função (1 a 5):\n1- Maior de 3\n2- Ordem crescente\n3- Palíndromo\n4- Subconjunto\n5- Dia da semana");

switch (opcao) {
    case "1": {
        const numeros = perguntarNumeros();
        if (numeros) alert("O maior é: " + retornarMaior(...numeros));
        break;
    }
    case "2": {
        const numeros = perguntarNumeros();
        if (numeros) alert("Ordem: " + ordemCrescente(...numeros).join(", "));
        break;
    }
    case "3":
        alert(ehPalindromo(prompt("Digite a palavra ou frase:") ?? "") ? "É palíndromo" : "Não é palíndromo");
        break;
    case "4": {
        const palavra = (prompt("Palavra principal:") ?? "").trim();
        const busca = (prompt("Palavra para buscar:") ?? "").trim();
        if (!palavra || !busca) alert("Digite as duas palavras.");
        else alert(estaContida(palavra, busca) ? "É um subconjunto" : "Não é um subconjunto");
        break;
    }
    case "5":
        alert("Dia da semana: " + (diaDaSemana((prompt("Digite a data (AAAA-MM-DD):") ?? "").trim()) ?? "data inválida"));
        break;
    default:
        alert("Opção inválida.");
}
