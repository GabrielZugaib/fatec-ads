// 1. Função construtora (jeito antigo). O método fica no prototype: um só para todos os retângulos.
function Retangulo(base, altura) {
    this.base = base;
    this.altura = altura;
}
Retangulo.prototype.calcularArea = function () {
    return this.base * this.altura;
};

// 2. Classes com herança
class Conta {
    constructor(correntista, banco, numero, saldo) {
        this.correntista = correntista;
        this.banco = banco;
        this.numero = numero;
        this.saldo = saldo;
    }

    toString() {
        return `Nome: ${this.correntista}\nBanco: ${this.banco}\nConta: ${this.numero}\nSaldo: ${this.saldo.toFixed(2)}`;
    }
}

class Corrente extends Conta {
    constructor(correntista, banco, numero, saldo, saldoEspecial) {
        super(correntista, banco, numero, saldo); // obrigatório antes de usar o this
        this.saldoEspecial = saldoEspecial;
    }

    toString() {
        return `CONTA CORRENTE\n${super.toString()}\nEspecial: ${this.saldoEspecial.toFixed(2)}`;
    }
}

class Poupanca extends Conta {
    constructor(correntista, banco, numero, saldo, juros, vencimento) {
        super(correntista, banco, numero, saldo);
        this.juros = juros;
        this.vencimento = vencimento;
    }

    toString() {
        return `CONTA POUPANÇA\n${super.toString()}\nJuros: ${this.juros}%\nVencimento: ${this.vencimento}`;
    }
}

function perguntarNumero(texto) {
    while (true) {
        const valor = Number((prompt(texto) ?? "0").replace(",", "."));
        if (!Number.isNaN(valor)) return valor;
        alert("Digite um número.");
    }
}

function perguntarConta(tipo) {
    return [prompt(`Nome do correntista (${tipo}):`), prompt("Banco:"), prompt("Número da conta:"),
        perguntarNumero("Saldo inicial:")];
}

const retangulo = new Retangulo(perguntarNumero("Digite a base do retângulo:"), perguntarNumero("Digite a altura do retângulo:"));
alert("A área do retângulo é: " + retangulo.calcularArea());

alert(String(new Corrente(...perguntarConta("conta corrente"), perguntarNumero("Limite de saldo especial:"))));
alert(String(new Poupanca(...perguntarConta("poupança"), perguntarNumero("Taxa de juros (%):"), prompt("Data de vencimento (DD/MM):"))));
