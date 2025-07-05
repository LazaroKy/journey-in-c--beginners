# Starting in C-Sharp World

## Fundamentals:

- Linguagem orientada a objetos e fortemente tipada.
- Arquivos de código-fonte em C# usam a extensão .cs. Por exemplo: `Program.cs`.
- `using (namespace)` o namespace é uma organização lógica dentro da biblioteca
- `Projeto.csproj` é o arquivo "base" do projeto, é nele onde define-se o tipo do projeto e informações como: SDK, dependências, versões e configurações.
- A partir do .NET 6 houveram algumas importantes adoções:
    - **"global using directives"** - Permite importar namespaces globais para todos os arquivos do projeto  
    Temos o `System` por padrão e em uma aplicação ASP.NET Core importa-se também namespaces da Microsoft  
    Você pode "controlar" esses `using` globais  
                        
       Crie um arquivo como `GlobalUsings.cs` no diretório da aplicação e defina os using globais, exemplo:
     ```c#  
         global using System;
     ```  
    > É possível desativar esses using globais, no `arquivo.csproj` defina como false o implictUsing, de seguinte forma:  

    ```c#
     <PropertyGroup>
      <ImplicitUsings>false</ImplicitUsings>
     </PropertyGroup>
     ```
    > Não afeta seu `using global` "explícito"

    - **"top-level statements"** (introduzido no .NET 5/popularizado no .NET 6) - Permite escrever o código principal diretamente, sem declarar namespace, classe e método Main explicitamente. Tudo o que escrever fica implícito dentro de um Main de uma classe gerada pelo compilador. 
    > Possível apenas um arquivo top-level por projeto.  
    > É usado em projetos simples, um PoC da vida.  

  
-  Pasta bin/ e obj/  
bin/: Programa compilado (executável)  
obj/: Arquivos temporários de build

## Data types

- **`string`**: usado para armazenar uma sequência de caracteres (texto).
- **`int`**: usado para armazenar números inteiros.
- **`double`**:  usado para armazenar números com ponto decimal (números de ponto flutuante).
- **`bool`**: usado para armazenar valores booleanos (**`true`** or **`false`**).
- **`var`**: permite que o compilador infira o tipo da variável com base no valor atribuído.
- **`char`**: usado para armazenar um único caractere.
- **`float`**: semelhante ao **`double`**, mas com menor precisão.
- **`decimal`**: usado para cálculos de alta precisão, geralmente em aplicações financeiras.
- **`long`**: usado para inteiros maiores do que os representados por **`int`**.
- **`short`**: usado para inteiros menores, consumindo menos memória do que **`int`**.