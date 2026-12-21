# C# e Windows Forms

## Por projeto

| Projeto | Erro original | O que aprender |
|---|---|---|
| [01 volume](../linguagem-de-programacao-2/01-volume) | A mesma validação escrita duas vezes | `TryParse` devolve `bool` e já preenche o `out`: um método `LerPositivo` serve para todos os campos |
| [02 calculadora](../linguagem-de-programacao-2/02-calculadora) | Proibia zero até para somar; depois de Limpar usava o número antigo | Ler o campo no clique, não guardar em variável da classe. Zero só é problema na divisão |
| [03 IMC](../linguagem-de-programacao-2/03-imc) | Com peso inválido, lia o campo do resultado; a máscara `00.00` não aceitava 100 kg | Conferir qual campo está sendo lido. Na máscara, `9` é opcional e `0` é obrigatório |
| [04 triângulo](../linguagem-de-programacao-2/04-triangulo) | Aceitava lado negativo; arquivo salvo em Latin-1 quebrava acentos | Validar o domínio (`> 0`), não só o formato. Salvar sempre em UTF-8 |
| [05 strings](../linguagem-de-programacao-2/05-metodos-de-string) | Abrir a mesma tela duas vezes derrubava o programa | `OpenForms["FrmExercício3"]` procura por texto e devolve `null` se um acento muda. Procurar pelo tipo: `OfType<T>()` |
| [06 classes](../linguagem-de-programacao-2/06-classes) | Horista recebia sempre 0: o campo de horas existia e ninguém lia | Classe abstrata obriga a filha a ter `SalarioBruto`, mas não garante que os dados chegaram |
| [07 textos](../linguagem-de-programacao-2/07-textos-mdi) | Palíndromo falhava com acento; "Rr" não contava como par; erro avisado e conta feita mesmo assim | `Normalize(FormD)` separa letra e acento. Depois do aviso, `return` |
| [08 matrizes](../linguagem-de-programacao-2/08-matrizes) | Cancelar prendia num laço sem fim; cada média aparecia duas vezes | Tratar o `""` do `InputBox` como saída |
| [Prova](../linguagem-de-programacao-2/prova-vendas) | O total do mês acumulava o mês anterior | Acumulador nasce **dentro** do laço a que pertence |
| [Projeto final](../linguagem-de-programacao-2/projeto-final-ferramentas) | Senha do banco no código; ferramenta antiga não podia ser editada; botões travados depois de alterar | Ver abaixo |

## Lições do projeto final (WinForms com SQL Server)

- **Conexão no `App.config`**, com `Integrated Security`, que dispensa senha.
- **Abrir e fechar a conexão a cada operação** com `using`. O pool do ADO.NET reaproveita a conexão de verdade; uma global aberta morre na primeira queda da rede.
- **`throw ex` apaga a pilha do erro.** Use `throw;`, ou nem capture se não vai tratar.
- **`INSERT` sempre com a lista de colunas.** Sem ela, criar uma coluna no banco quebra o programa.
- **Parâmetros (`@nome`) em vez de juntar texto.** O projeto já fazia certo: é o que impede SQL Injection.
- **Regra de inclusão não vale para alteração.** "A data não pode ser antes de hoje" impedia editar qualquer cadastro antigo.
- **Traduzir o erro.** O SQL Server devolve 547 quando o registro está em uso; o usuário precisa ler isso em português.

## Detalhes que pegam

- `Random.Next(1, 3)` nunca devolve 3: o segundo limite fica de fora. E crie um `Random` só, não um por clique.
- `1 / i` com inteiros dá 0. Para a soma harmônica é `1.0 / i`.
- `texto.Replace("", "x")` lança `ArgumentException`.
- `Convert.ToInt16` estoura acima de 32.767: para `id`, `int`.
- `Convert.ToInt32("abc")` derruba o programa; `int.TryParse` devolve `false`.
- Classe de regra não abre `MessageBox`: quem fala com o usuário é a tela.
- `.vs/`, `bin/` e `obj/` não vão para o Git: guardam o nome do usuário do Windows e cópias do `App.config`.
