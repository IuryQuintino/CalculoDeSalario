Sistema de Cadastro de Funcionários em C# 🏢
Um projeto de console simples, desenvolvido em C#, para gerenciar o cadastro de funcionários de diferentes categorias e calcular seus salários. O principal objetivo deste projeto é demonstrar a aplicação prática dos pilares da Programação Orientada a Objetos (POO).

Status: Projeto Concluído ✔️

🚀 Funcionalidades
Cadastro de Múltiplos Tipos de Funcionários:

Administrativo

Técnico

Estagiário

Cálculo Automático de Salário: Cada categoria de funcionário possui uma regra de cálculo específica implementada de forma polimórfica.

Armazenamento em Memória: Os funcionários cadastrados são armazenados em uma lista de objetos durante a execução do programa.

Relatório Final: Ao final da execução, um relatório completo é exibido no console com os dados de todos os funcionários e seus respectivos salários finais.

🛠️ Tecnologias Utilizadas
C#: Linguagem de programação principal.

.NET: Plataforma de desenvolvimento. O projeto é compatível com .NET 6 ou superior.

⚙️ Como Executar
Para executar este projeto, você precisará ter o SDK do .NET instalado em sua máquina.

Pré-requisitos
.NET SDK 6.0 ou superior

Passos
Clone o repositório:

Bash

git clone https://github.com/seu-usuario/seu-repositorio.git
Navegue até o diretório do projeto:

Bash

cd seu-repositorio
Execute a aplicação:

Bash

dotnet run
O programa será compilado e iniciado no seu terminal.

💻 Demonstração de Uso
Ao executar o programa, um menu interativo será apresentado:

Plaintext

--- Sistema de Cadastro de Funcionários (C#) ---

[1] Cadastrar Funcionário Administrativo
[2] Cadastrar Funcionário Técnico
[3] Cadastrar Estagiário
[0] Sair e Gerar Relatório
Escolha uma opção: 1
Digite o nome do funcionário: Ana Souza
Digite o salário base: R$ 3000
Funcionário(a) Ana Souza cadastrado com sucesso!

...

========================================
     RELATÓRIO FINAL DE FUNCIONÁRIOS
========================================
Nome: Ana Souza
Tipo: Administrativo
Salário Final: R$ 3.300,00
-------------------------
Nome: Carlos Silva
Tipo: Tecnico
Salário Final: R$ 3.000,00
-------------------------
💡 Conceitos de POO Aplicados
Este projeto foi estruturado para aplicar os seguintes conceitos fundamentais da Programação Orientada a Objetos:

1. Abstração
A classe Funcionario é abstrata (abstract class), servindo como um contrato que define atributos e métodos comuns a todos os tipos de funcionários, sem poder ser instanciada diretamente.

O método CalcularSalario() é abstrato (abstract method), forçando cada classe filha a implementar sua própria regra de cálculo.

2. Herança
As classes Administrativo, Tecnico e Estagiario herdam (:) da classe Funcionario.

Elas reutilizam as propriedades Nome, SalarioBase e o método ExibirDados() da classe pai, evitando a duplicação de código.

3. Polimorfismo
O polimorfismo é evidenciado na geração do relatório final. Uma única lista (List<Funcionario>) armazena objetos de diferentes tipos.

Ao chamar o método funcionario.ExibirDados(), o sistema invoca a implementação correta do método CalcularSalario() (override) para cada objeto, seja ele Administrativo, Tecnico ou Estagiario.

4. Encapsulamento
As informações de cada funcionário (Nome e SalarioBase) são protegidas dentro de cada objeto. O acesso a elas é feito através de propriedades públicas ({ get; set; }), que definem a interface de comunicação com o objeto.

👨‍💻 Autor

Feito por Iury Quintino Lucas.
