function lerNumero(texto) {
    return texto === null || texto.trim() === "" ? NaN : Number(texto.replace(",", "."));
}

const n1 = lerNumero(prompt("Informe o primeiro número:"));
const n2 = lerNumero(prompt("Informe o segundo número:"));

if (Number.isNaN(n1) || Number.isNaN(n2)) {
    alert("Informe dois números.");
} else {
    alert(`Soma: ${n1 + n2}`);
    alert(`Subtração: ${n1 - n2}`);
    alert(`Produto: ${n1 * n2}`);
    // Em JavaScript dividir por zero não dá erro: dá Infinity ou NaN. Por isso o teste.
    alert(n2 === 0 ? "Divisão: não dá para dividir por zero" : `Divisão: ${n1 / n2}`);
    alert(n2 === 0 ? "Resto: não dá para dividir por zero" : `Resto da divisão: ${n1 % n2}`);
}
