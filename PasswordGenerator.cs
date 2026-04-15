using System.Security.Cryptography;
using System.Text;

namespace GeradorDeSenhas;

/// Classe responsável por gerar senhas aleatórias seguras
/// e avaliar a força delas
public class PasswordGenerator
{
    // Constantes com os conjuntos de caracteres disponíveis
    private const string Minusculas = "abcdefghijklmnopqrstuvwxyz";
    private const string Maiusculas = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string Numeros    = "0123456789";
    private const string Simbolos   = "!@#$%^&*()-_=+[]{}|;:,.<>?";

    /// Gera uma senha aleatória segura com base nos parâmetros fornecidos
    /// <param name="comprimento">Tamanho da senha desejada</param>
    /// <param name="usarMaiusculas">Se deve incluir letras maiúsculas</param>
    /// <param name="usarMinusculas">Se deve incluir letras minúsculas</param>
    /// <param name="usarNumeros">Se deve incluir números</param>
    /// <param name="usarSimbolos">Se deve incluir símbolos especiais</param>
    /// <returns>Uma senha aleatória gerada</returns>
    /// 
    public string Gerar(int comprimento, bool usarMaiusculas, bool usarMinusculas,
                        bool usarNumeros, bool usarSimbolos)
    {
        // Criar um StringBuilder para montar o pool de caracteres
        var construtorCaracteres = new StringBuilder();

        // Adicionar os tipos de caracteres selecionados pelo usuário
        if (usarMinusculas) construtorCaracteres.Append(Minusculas);
        if (usarMaiusculas) construtorCaracteres.Append(Maiusculas);
        if (usarNumeros)    construtorCaracteres.Append(Numeros);
        if (usarSimbolos)   construtorCaracteres.Append(Simbolos);

        // Validar se pelo menos um tipo de caractere foi selecionado
        if (construtorCaracteres.Length == 0)
            throw new InvalidOperationException("Selecione pelo menos um tipo de caractere.");

        // Converter para string e criar um array para armazenar a senha
        string poolDeCaracteres = construtorCaracteres.ToString();
        var senhaArray = new char[comprimento];

        // ETAPA 1: Garantir que pelo menos um caractere de cada categoria seja incluído
        // Isso garante que a senha tenha diversidade de caracteres
        int posicaoAtual = 0;
        
        if (usarMinusculas) senhaArray[posicaoAtual++] = ObterCaractereAleatorio(Minusculas);
        if (usarMaiusculas) senhaArray[posicaoAtual++] = ObterCaractereAleatorio(Maiusculas);
        if (usarNumeros)    senhaArray[posicaoAtual++] = ObterCaractereAleatorio(Numeros);
        if (usarSimbolos)   senhaArray[posicaoAtual++] = ObterCaractereAleatorio(Simbolos);

        // ETAPA 2: Preencher o resto da senha com caracteres aleatórios do pool
        for (int i = posicaoAtual; i < comprimento; i++)
            senhaArray[i] = ObterCaractereAleatorio(poolDeCaracteres);

        // ETAPA 3: Embaralhar a senha para que ela não tenha um padrão previsível
        // Usar RandomNumberGenerator para garantir segurança criptográfica
        char[] senhaEmbaralhadaArray = senhaArray
            .OrderBy(_ => RandomNumberGenerator.GetInt32(int.MaxValue))
            .ToArray();
        
        return new string(senhaEmbaralhadaArray);
    }

  
    /// Obtém um caractere aleatório de um conjunto específico de caracteres
    /// Usa geradores criptograficamente seguros
    /// <param name="conjunto">String contendo os caracteres disponíveis</param>
    /// <returns>Um caractere aleatório do conjunto</returns>
    private static char ObterCaractereAleatorio(string conjunto)
    {
        // Gerar um número aleatório entre 0 e o tamanho do conjunto
        int indiceAleatorio = RandomNumberGenerator.GetInt32(conjunto.Length);
        return conjunto[indiceAleatorio];
    }

   
    /// Avalia a força da senha com base em vários critérios
    /// <param name="senha">A senha a ser avaliada</param>
    /// <returns>Um string indicando a força: FRACA, MÉDIA, FORTE ou MUITO FORTE</returns>
    public static string AvaliarForca(string senha)
    {
        // Sistema de pontuação para avaliar a força
        // Quanto mais critérios atendidos, mais forte é a senha
        int pontos = 0;

        // Critério 1: Comprimento mínimo de 8 caracteres
        if (senha.Length >= 8)  
            pontos++;
        
        // Critério 2: Comprimento mínimo de 16 caracteres (senhas muito longas são mais seguras)
        if (senha.Length >= 16) 
            pontos++;
        
        // Critério 3: Contém letras maiúsculas
        if (senha.Any(char.IsUpper))  
            pontos++;
        
        // Critério 4: Contém letras minúsculas
        if (senha.Any(char.IsLower))  
            pontos++;
        
        // Critério 5: Contém números
        if (senha.Any(char.IsDigit))  
            pontos++;
        
        // Critério 6: Contém caracteres especiais (não letras nem números)
        if (senha.Any(c => !char.IsLetterOrDigit(c))) 
            pontos++;

        // Retornar a classificação de força baseada na pontuação
        return pontos switch
        {
            <= 2 => "FRACA",         // 0-2 pontos: Senha fraca
            <= 4 => "MÉDIA",         // 3-4 pontos: Senha de força média
            5    => "FORTE",         // 5 pontos: Senha forte
            _    => "MUITO FORTE"    // 6 pontos: Senha muito forte
        };
    }
}