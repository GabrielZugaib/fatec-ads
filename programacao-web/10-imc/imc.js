class CalculadoraImc {
    #altura;
    #peso;

    constructor(altura, peso) {
        if (!(altura > 0) || !(peso > 0)) throw new RangeError("Altura e peso devem ser maiores que zero.");
        this.#altura = altura;
        this.#peso = peso;
    }

    get imc() {
        return this.#peso / this.#altura ** 2;
    }

    // Só o limite de cima de cada faixa. Com ">= 18.5 && <= 24.9" o 24,95 não entrava
    // em nenhuma e caía no último else, que é obesidade grave.
    get classificacao() {
        const imc = this.imc;
        if (imc < 18.5) return { nome: "MAGREZA", grau: "0" };
        if (imc < 25) return { nome: "NORMAL", grau: "0" };
        if (imc < 30) return { nome: "SOBREPESO", grau: "I" };
        if (imc < 40) return { nome: "OBESIDADE", grau: "II" };
        return { nome: "OBESIDADE GRAVE", grau: "III" };
    }

    toString() {
        const { nome, grau } = this.classificacao;
        return `Seu IMC é: ${this.imc.toFixed(2)}\nClassificação: ${nome}\nGrau de obesidade: ${grau}`;
    }
}

// parseFloat("1,75") para na vírgula e dá 1: o IMC saía mais de 3 vezes maior.
function lerNumero(texto) {
    return texto === null ? NaN : Number(texto.replace(",", "."));
}

try {
    const altura = lerNumero(prompt("Digite sua altura em metros (ex.: 1,75):"));
    const peso = lerNumero(prompt("Digite o seu peso em kg:"));
    alert(String(new CalculadoraImc(altura, peso)));
} catch (erro) {
    alert(erro.message);
}
