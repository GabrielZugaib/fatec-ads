# JavaScript, HTML e Node

## Por projeto

| Projeto | Erro original | O que aprender |
|---|---|---|
| [06 média e operações](../programacao-web/06-media-e-operacoes) | "7,5" virava 7 | `parseFloat` para na vírgula. Trocar por ponto e usar `Number` |
| [07 jokenpô](../programacao-web/07-jokenpo) | Jogar papel quebrava: variável com nome errado | O `\|\|` só avalia a última opção quando as outras falham, então o erro aparecia só às vezes. Testar as 9 combinações |
| [08 cinema](../programacao-web/08-pesquisa-de-cinema) | Uma idade "abc" estragava a média | `NaN` contamina toda a conta: validar na entrada |
| [09 funções](../programacao-web/09-funcoes) | Palíndromo falhava com acento; data inexistente passava | `normalize("NFD")`; `new Date(2026, 1, 31)` vira 3 de março sem avisar |
| [10 IMC](../programacao-web/10-imc) | IMC 24,95 saía como obesidade grave | Buraco entre as faixas cai no último `else` |
| [11 objetos](../programacao-web/11-objetos) | Saldo e CPF saíam `undefined` | `this.cpf` e `this.#cpf` são campos diferentes; ler propriedade que não existe não dá erro |
| [12 herança](../programacao-web/12-classes-e-heranca) | Getter e setter que só repassavam o valor | Se não valida nada, use o campo direto. `super(...)` vem antes do `this` |
| [13 eventos](../programacao-web/13-eventos-da-janela) | O aviso repetia a cada clique | Guardar o estado (`quebrada`) e conferir em todos os eventos |
| [14 DOM](../programacao-web/14-dom) | Sem defeito | `label for` ligado ao `id` aumenta a área de clique e ajuda leitor de tela |
| [15 formulário](../programacao-web/15-validacao-de-formulario) | Pergunta sem resposta passava | `return false` no `onsubmit` segura o envio; o grupo de rádios já tem `.value` |
| [16 Node](../programacao-web/16-node-basico) | Acento quebrado; endereço errado respondia 200 | Mandar `charset=utf-8` e o status certo (404) |
| [17 Express](../programacao-web/17-express-e-ejs) | Só rodava dentro da pasta; página em branco | `path.join(__dirname, ...)`; partes comuns em `include` |

## Detalhes que pegam

- **`<head>` não tem conteúdo visível**: título e texto vão no `<body>`. E página em português leva `lang="pt-BR"`.
- **`sort()` sem função compara como texto**: `[10, 9, 1]` vira `[1, 10, 9]`.
- **Dividir por zero não dá erro**: dá `Infinity` ou `NaN`.
- **`new Date("2026-05-13")` é lida em UTC**: no Brasil cai no dia 12.
- **`#campo` é privado de verdade**; `_campo` é só um combinado.
- **`==` converte, `===` não.** Use sempre `===`.

## Síncrono e assíncrono (atividade 16)

`readFileSync` para tudo até o arquivo chegar; `readFile` segue adiante e chama a função depois. Num servidor, a versão síncrona trava todos os visitantes. Por isso `1, 3, 2` é a ordem certa do Exercicio2A. Arquivo feito no Windows termina a linha com `\r\n`: separe com `split(/\r?\n/)`.
