# Gerador de Senhas

Este projeto é um gerador de senhas aleatórias em C# feito usando .NET.
Ele permite escolher o comprimento da senha e quais tipos de caracteres incluir:
- letras maiúsculas
- letras minúsculas
- números
- símbolos

O programa também avalia a força da senha gerada e exibe o resultado de forma clara.

## Como usar
1. Execute o projeto com `dotnet run`.
2. Informe o tamanho da senha (entre 4 e 128).
3. Escolha se quer incluir maiúsculas, minúsculas, números e símbolos.
4. O programa mostrará a senha gerada e sua força.

## Arquivos principais
- `Program.cs`: interface de linha de comando e lógica de interação com o usuário.
- `PasswordGenerator.cs`: classe que monta a senha aleatória e calcula a força.
- `GeradorDeSenhas.csproj`: arquivo do projeto .NET.

## Observações
- O código usa `RandomNumberGenerator` para gerar caracteres de forma segura.
- O projeto está configurado para `net6.0`.
