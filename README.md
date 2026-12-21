# FATEC Sorocaba: Análise e Desenvolvimento de Sistemas

Atividades de três matérias, revisadas depois da entrega: o que tinha defeito foi corrigido, a regra foi separada da tela e ganhou teste. O histórico de commits das entregas originais foi mantido.

| Pasta | Matéria | O que tem |
|---|---|---|
| [linguagem-de-programacao-2](linguagem-de-programacao-2) | Linguagem de Programação 2 | 10 projetos em C# com Windows Forms |
| [programacao-web](programacao-web) | Programação Web | 16 atividades: HTML, CSS, JavaScript, Node e Express |
| [engenharia-de-software-2](engenharia-de-software-2) | Engenharia de Software 2 | Requisitos, casos de uso e diagramas de classe |
| [base-de-conhecimento](base-de-conhecimento) | | O que cada projeto ensinou, com o erro e a correção |

## Como rodar

**C#** (Windows, sem instalar nada: usa o compilador que já vem no sistema):

```powershell
powershell -ExecutionPolicy Bypass -File linguagem-de-programacao-2\compilar.ps1
powershell -STA -ExecutionPolicy Bypass -File linguagem-de-programacao-2\testar.ps1
```

O `04-triangulo` é .NET 8: `dotnet run --project linguagem-de-programacao-2/04-triangulo/WinFormsApp1`. O projeto final precisa de um SQL Server (serve o LocalDB) com o `banco.sql` executado.

**Web**: abra o `index.html` de cada pasta. Para os testes e o site em Express (Node 20 ou mais novo):

```sh
npm install --prefix programacao-web/17-express-e-ejs
node --test programacao-web/testes/web.test.js
npm start --prefix programacao-web/17-express-e-ejs   # http://localhost:3000
```

## Créditos

O projeto final de LP2 (cadastro de ferramentas) foi feito em grupo: Gabriel, Julia e Karen.
