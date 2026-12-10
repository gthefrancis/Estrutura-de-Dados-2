# Projeto Locação de Equipamentos

Aplicação Console em C# para controlar clientes, tipos de equipamentos, estoque por patrimônio e contratos de locação. O projeto aplica os conceitos de **fila (FIFO)** e **pilha (LIFO)** estudados em estruturas de dados.

## Funcionalidades

- Cadastro de clientes, tipos de equipamento e itens de patrimônio.
- Cadastro de contratos com numeração sequencial, datas e quantidades por tipo.
- Liberação de contratos com validação integral do estoque.
- Devolução de itens na ordem em que foram retirados, com registro individual de avarias.
- Rotatividade dos equipamentos: itens devolvidos em boas condições voltam ao final de sua fila.
- Consulta de disponibilidade, avarias e contratos em andamento.
- Cálculo do valor devido e remoção do contrato após a devolução do último item.
- Registro de reparo de um equipamento avariado, reintegrando-o ao final da fila.

## Diagrama de classes (UML)

O GitHub renderiza o diagrama Mermaid abaixo diretamente neste README. Os atributos de armazenamento principais e os métodos de domínio estão representados; detalhes de entrada do console e propriedades derivadas foram omitidos para facilitar a leitura.

```mermaid
classDiagram
    direction TB

    class Program {
        -Empresa empresa$
        -Main() void$
        -ExibirMenu() void$
        -CadastrarContrato() void$
        -LiberarContrato() void$
        -DevolverContrato() void$
    }

    class Empresa {
        -Dictionary clientes
        -Dictionary tipos
        -Dictionary itens
        -Dictionary contratos
        -int proximoContrato
        +CadastrarCliente(id, nome) void
        +CadastrarTipo(id, descricao, diaria) void
        +CadastrarItem(patrimonio, idTipo, avariado) void
        +BuscarCliente(id) Cliente
        +BuscarTipo(id) TipoEquipamento
        +BuscarContrato(numero) Contrato
        +CadastrarContrato(idCliente, saida, retorno, solicitacoes) Contrato
        +LiberarContrato(numero) IReadOnlyList~Item~
        +DevolverProximoItem(numero, avariado) decimal?
        +RegistrarReparo(patrimonio) void
    }

    class Cliente {
        +int Id
        +string Nome
    }

    class TipoEquipamento {
        -Queue~Item~ disponiveis
        +int Id
        +string Descricao
        +decimal ValorDiaria
        +int QuantidadeDisponivel
        ~Enfileirar(item) void
        ~Retirar() Item
    }

    class Item {
        +int Patrimonio
        +TipoEquipamento Tipo
        +bool Avariado
        ~RegistrarAvaria(avariado) void
    }

    class Contrato {
        -List~ItemContrato~ solicitacoes
        -Stack~Item~ itensLiberados
        +int Numero
        +Cliente Cliente
        +DateTime DataSaida
        +DateTime DataRetorno
        +bool Liberado
        +int QuantidadePendente
        +int Diarias
        ~RegistrarLiberacao(ordemSaida) void
        +ConsultarProximoItem() Item
        ~RetirarProximoItem() Item
        +CalcularValor() decimal
    }

    class ItemContrato {
        +TipoEquipamento Tipo
        +int Quantidade
    }

    Program --> Empresa : utiliza
    Empresa "1" o-- "0..*" Cliente : cadastra
    Empresa "1" o-- "0..*" TipoEquipamento : cadastra
    Empresa "1" o-- "0..*" Item : estoque
    Empresa "1" *-- "0..*" Contrato : controla
    Contrato "0..*" --> "1" Cliente : contratante
    Contrato "1" *-- "1..*" ItemContrato : solicita
    ItemContrato "0..*" --> "1" TipoEquipamento : tipo solicitado
    Item "0..*" --> "1" TipoEquipamento : pertence ao tipo
    TipoEquipamento "0..1" --> "0..*" Item : fila de disponíveis
    Contrato "0..1" --> "0..*" Item : pilha de pendentes
```

### Estrutura do projeto

```text
ProjetoLocacao/
├── Models/
│   ├── Cliente.cs
│   ├── TipoEquipamento.cs
│   ├── Item.cs
│   ├── ItemContrato.cs
│   └── Contrato.cs
├── Empresa.cs
├── Program.cs
├── ProjetoLocacao.csproj
├── ProjetoLocacao.sln
├── .gitignore
└── README.md
```

`Program` trata as entradas e saídas do console. `Empresa` coordena o estoque e o ciclo de vida dos contratos. As classes em `Models` representam as entidades e suas regras.

## Estruturas de dados

| Estrutura | Onde é usada | Finalidade |
| --- | --- | --- |
| `Queue<Item>` | `TipoEquipamento` | Fila de disponibilidade de cada tipo. |
| `Stack<Item>` | `Contrato` | Pilha dos itens liberados e ainda não devolvidos. |
| `List<ItemContrato>` | `Contrato` | Tipos e quantidades solicitados. |
| `Dictionary<int, T>` | `Empresa` | Cadastro e busca por identificador. |

### Fila de disponibilidade (FIFO)

Considere computadores com patrimônios 101, 102 e 103. A locação retira o primeiro item com `Dequeue()`. Quando ele retorna em boas condições, `Enqueue()` o coloca no final:

```text
Inicial:     [101, 102, 103]
Retirada:         [102, 103]
Devolução:        [102, 103, 101]
```

Itens avariados ficam no cadastro geral de patrimônio, mas fora da fila até que sejam reparados.

### Pilha do contrato (LIFO)

O enunciado determina que a conferência na devolução siga a mesma ordem da saída, embora a pilha inverta naturalmente a ordem de inserção. Por isso, primeiro registramos a ordem real de retirada e depois fazemos `Push()` em ordem inversa.

```text
Ordem de saída: 101, 102, 201
Ordem de Push:  201, 102, 101
Topo da pilha:  101
Ordem de Pop:   101, 102, 201
```

`Peek()` consulta o próximo patrimônio sem removê-lo; `Pop()` confirma a devolução. O usuário pode interromper a devolução e retomá-la depois, sem perder a ordem.

## Regras e decisões de implementação

- Identificadores de clientes, tipos e patrimônios são únicos dentro de seus respectivos cadastros; patrimônios são únicos em todo o estoque.
- O contrato é numerado automaticamente a partir de 1. A remoção de um contrato não reutiliza seu número durante a execução.
- O cadastro do contrato é um agendamento: não retira itens da fila nem reserva capacidade futura. A disponibilidade é conferida no momento da liberação, para todos os tipos antes de qualquer retirada.
- As datas são agendadas e não bloqueiam operações com base no relógio atual. Não há cálculo de multas, atrasos ou cobranças extras por avaria, pois não foram especificados.
- O período cobrado corresponde à diferença em dias entre as datas agendadas, com mínimo de uma diária. Exemplo: de 10/12 a 15/12 são cinco diárias; retirada e retorno no mesmo dia custam uma diária.
- Valor da locação = soma de (quantidade × valor da diária × número de diárias) para cada tipo contratado. Valores monetários utilizam `decimal`.
- Um contrato já liberado não pode ser liberado novamente. Somente itens de contratos liberados podem ser devolvidos.
- Os dados ficam em memória durante a execução. Ao fechar o programa, são perdidos; o enunciado não solicita persistência em banco de dados ou arquivo.
- A opção de registrar reparos é complementar ao enunciado e permite recuperar itens avariados.

## Como executar

Requisitos: SDK do .NET 8 ou Visual Studio com suporte a projetos .NET 8.

No Visual Studio, abra `ProjetoLocacao.sln` e execute com `Ctrl + F5`.

Pelo terminal, dentro da pasta do projeto:

```bash
dotnet build ProjetoLocacao.sln
dotnet run --project ProjetoLocacao.csproj
```

Nenhuma biblioteca externa é necessária.

## Menu

```text
0  - Finalizar
1  - Cadastrar cliente
2  - Cadastrar tipo de equipamento
3  - Cadastrar item de equipamento
4  - Cadastrar contrato
5  - Liberar equipamentos do contrato
6  - Devolver equipamentos do contrato
7  - Listar equipamentos disponíveis
8  - Listar equipamentos avariados
9  - Listar contratos
10 - Registrar reparo de equipamento
```

## Roteiro de testes manuais

Os cenários abaixo descrevem resultados esperados, para validação local do projeto.

### 1. Locação, devolução e rotatividade

1. Cadastre o cliente `1` (Empresa Alfa).
2. Cadastre o tipo `1` (Computador), com diária de `50,00`, e o tipo `2` (Impressora), com diária de `30,00`.
3. Cadastre os computadores `101`, `102` e `103` e a impressora `201`, todos sem avaria.
4. Cadastre um contrato para o cliente 1, de `10/12/2026` a `15/12/2026`, solicitando dois computadores e uma impressora.
5. Libere o contrato 1. A ordem de saída deve ser `101, 102, 201`; a fila de computadores deve conter apenas `103`.
6. Devolva o patrimônio `101` sem avaria, `102` com avaria e `201` sem avaria.
7. O valor devido deve ser **R$ 650,00** e o contrato deve ser removido.
8. A fila de computadores deve ser `103 -> 101`; a de impressoras deve conter `201`. O patrimônio `102` deve estar na lista de avariados.
9. Registre o reparo do patrimônio `102`. A fila de computadores deve passar a ser `103 -> 101 -> 102`.

### 2. Estoque insuficiente

- Com o estoque do cenário anterior, solicite um computador e duas impressoras em um novo contrato.
- Ao tentar liberá-lo, o programa deve informar falta de impressoras e não retirar nenhum computador da fila.
- O contrato deve permanecer agendado.

### 3. Validações e devolução parcial

- Tente cadastrar o mesmo patrimônio novamente: deve ser recusado.
- Tente cadastrar um contrato com data final anterior à inicial: deve ser recusado.
- Tente devolver um contrato ainda agendado ou liberar duas vezes o mesmo contrato: ambas as operações devem ser recusadas.
- Em um contrato liberado, devolva apenas um item e escolha `V`. Ao retomar a devolução, deve ser exibido o próximo patrimônio pendente. O valor final e a remoção só ocorrem após devolver todos os itens.
- Cadastre um item já avariado. Ele deve aparecer na consulta de avarias, mas não na fila de disponibilidade.
