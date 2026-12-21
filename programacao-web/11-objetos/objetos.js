// Seis jeitos de criar objeto em JavaScript, do mais antigo ao mais novo. Saída no console (F12).

 
var aluno1 = new Object();

aluno1.ra="1001";
aluno1.nome="Gabriel";
console.log(`ra=${aluno1.ra} nome=${aluno1.nome}`);

var aluno2 = {};
aluno2.ra = 1234;
aluno2["nome"]="Ronaldo";
console.log("ra="+aluno2.ra + " nome="+ aluno2["nome"])
aluno2["email do aluno"] = "aluno@example.com";
console.log("Email do aluno= "+ aluno2["email do aluno"]);

var aluno3 = {
    ra:"1234567890",
    nome:"Rivaldo",
};
console.log("ra="+ aluno3.ra+ " nome= "+aluno3.nome);

function Aluno(ra,nome) {
    this.ra=ra;
    this.nome=nome;
    this.MostraDados = function(){
        return "ra=" + this.ra + " nome=" + this.nome;

    }

}
var aluno4 = new Aluno("123","Jonas");
console.log(aluno4.MostraDados());
console.log(aluno4.nome);

function Aluno2(){
    let ra;
    let nome;
    this.setRa = function(value) {
            this.ra = value;
    };
    this.getRa=function(){
        return this.ra;

    };
    this.setNome=function(value){
            this.nome = value;
    };
    this.getNome=function(){
        return this.nome;

    };
}

var aluno6 = new Aluno2();
aluno6.setNome("Nickolas");
aluno6.setRa("99999");
console.log("ra=" + aluno6.getRa() + " nome=" + aluno6.getNome());

function AlunoADS(){
    let numLab;
    this.setnumLab = function(value){
        this.numLab = value;
    }
    this.getnumLab = function(){
        return this.numLab;
    }
}
AlunoADS.prototype= new Aluno2();
let aluno7 = new AlunoADS();
aluno7.setNome('Ricardo');
aluno7.setRa('9191919');
aluno7.setnumLab(8);
console.log(`Ra= ${aluno7.getRa()} nome= ${aluno7.getNome()} numLab= ${aluno7.getnumLab()} `);

class Aluno1{
    constructor(){
        this._ra = "";
        this._nome = "";
    }
    setNome(value){
        this._nome = value;
    }
    getNome(){
        return this._nome;
    }
    setRa(value){
        this._ra = value;
    }
    getRa(){
        return this._ra;
    }
}
var objAluno = new Aluno1();
objAluno.setNome('Eduardo');
objAluno.setRa('123');
console.log(`Nome= ${objAluno.getNome()} Ra=${objAluno.getRa()}`);

class AlunoADS1 extends Aluno1{
    constructor(){
        super();
        this._numLab = "";
    }
    setNumLab(value){
        this._numLab=value;
    }
    getnumLab(){
        return this._numLab;
    }
}
var objAlunoADS = new AlunoADS1();
objAlunoADS.setNome("Caio");
objAlunoADS.setRa("123456");
objAlunoADS.setNumLab("6");
console.log(`Nome= ${objAlunoADS.getNome()} ra=${objAlunoADS.getRa()} NumLab=${objAlunoADS.getnumLab()}`);

var obj1 = new Object();
var obj2 = obj1;
obj1.nome="Dolly";
console.log(obj2.nome);

class ContaBancaria {
#cpf; // privado: fora da classe, conta.#cpf é erro de sintaxe

constructor(nome, saldoInicial) {
    this.nome = nome;
    this.saldo = saldoInicial;
}

setCpf(value) {
    this.#cpf = value; // era this.cpf: criava outro campo, público, e o privado ficava undefined
}

getCpf() {
    return this.#cpf;
}

getSaldo() {
    return this.saldo; // era this.saldoInicial, que é só o nome do parâmetro do construtor
}

depositar(valor) {
    this.saldo += valor;
    this.#registrarTransacao(valor); // método privado
}

#registrarTransacao(valor) {
    console.log(`Depósito de R$ ${valor} realizado. Saldo R$ ${this.getSaldo()} para o CPF ${this.#cpf}`);
}
}
const conta = new ContaBancaria("Gustavo", 1000);
conta.setCpf(777);
conta.depositar(50);

const arr = [
['codigo',1],
['nome',"João"],
['idade', 23]
];

const obj = Object.fromEntries(arr);
console.log(obj);
console.log(obj.nome);
console.log(JSON.stringify(obj));
//converte em json para a informação chegar pronta para o objeto

const objEmpresa={
    empresa: "ZF do Brasil"
};
const funcionario=
Object.create(objEmpresa, {nome: {value:'Jorge'}, endereco: { value:'Av. São Paulo'}});

console.log(funcionario.empresa);
console.log(funcionario.nome);
console.log(funcionario.endereco);

const objNovaEmpresa = {
    empresa: 'Empresa Exemplo'
};
const objVeiculo = {
    placa: 'ABC-1234'
}
const motorista = Object.assign({cpf: "555"}, objNovaEmpresa,objVeiculo);
console.log(motorista);
