// Aceita vírgula: parseFloat("7,5") pararia na vírgula e daria 7.
function lerNumero(texto) {
    return texto === null || texto.trim() === "" ? NaN : Number(texto.replace(",", "."));
}

function calcularMedia(notas) {
    return notas.reduce((soma, nota) => soma + nota, 0) / notas.length;
}

const nome = prompt("Informe o seu nome");
const notas = [1, 2, 3, 4].map((n) => lerNumero(prompt(`Informe a nota ${n}`)));

if (notas.some((nota) => Number.isNaN(nota) || nota < 0 || nota > 10)) {
    alert("Todas as notas devem ser números de 0 a 10.");
} else {
    alert(`${nome}, sua média é: ${calcularMedia(notas).toFixed(2)}`);
}
