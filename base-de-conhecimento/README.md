# Base de conhecimento

O que ficou de cada projeto, sempre no formato **erro que aconteceu, por que acontece, como fazer**.

- [C# e Windows Forms](csharp.md)
- [JavaScript, HTML e Node](javascript-e-node.md)
- [Engenharia de software](engenharia-de-software.md)

## O que se repetiu nas três matérias

1. **Validar na hora de usar, não só na hora de digitar.** Validação ao sair do campo não impede o clique no botão.
2. **Avisar não é parar.** Mostrar a mensagem de erro sem `return` deixa a conta seguir com valor errado.
3. **Faixa se escreve só com o limite de cima** (`< 18.5`, `< 25`, `< 30`). Com os dois limites sobra buraco entre 24,9 e 25.
4. **Cancelar é uma resposta.** `prompt` devolve `null` e `InputBox` devolve `""`; todo laço de leitura precisa dessa saída.
5. **Regra separada da tela** pode ser testada sem abrir janela. Foi assim que os defeitos das bordas apareceram.
6. **Bloco copiado envelhece torto.** Nas telas de cadastro, a cópia que ficou para trás era a que travava os botões.
7. **Senha nunca no código nem no repositório.** Apagar o arquivo não basta: ela continua no histórico.
