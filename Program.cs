using GeradorDeSenhas;

// Configurar a codificação para exibir caracteres especiais corretamente
Console.OutputEncoding = System.Text.Encoding.UTF8;

// Criar uma instância do gerador de senhas
var gerador = new PasswordGenerator();

// Exibir o título do programa de forma bonita
ExibirTitulo();

// Variável de controle para continuar ou sair do programa
bool continuar = true;

// Loop principal - continua enquanto o usuário quiser gerar mais senhas
while (continuar)
{
    try
    {
        // 1. Pedir o comprimento da senha
        int comprimento = ObterComprimentoDaSenha();

        // 2. Pedir quais tipos de caracteres incluir
        Console.WriteLine();
        bool maiusculas = Perguntar("Incluir letras MAIÚSCULAS? (s/n): ");
        bool minusculas = Perguntar("Incluir letras minúsculas? (s/n): ");
        bool numeros    = Perguntar("Incluir números?           (s/n): ");
        bool simbolos   = Perguntar("Incluir símbolos?          (s/n): ");

        // 3. Validar se pelo menos uma opção foi selecionada
        if (!maiusculas && !minusculas && !numeros && !simbolos)
        {
            Console.WriteLine("\n⚠️  Selecione pelo menos uma opção!\n");
            continue;
        }

        Console.WriteLine();

        // 4. Gerar a senha com as opções escolhidas
        string senhaGerada = gerador.Gerar(comprimento, maiusculas, minusculas, numeros, simbolos);
        string forcaSenha = PasswordGenerator.AvaliarForca(senhaGerada);

        // 5. Exibir o resultado de forma formatada
        ExibirResultado(senhaGerada, forcaSenha);
    }
    catch (Exception ex)
    {
        // Se algo der errado, mostrar a mensagem de erro para o usuário
        Console.WriteLine($"❌ Erro: {ex.Message}\n");
    }

    // Perguntar se o usuário quer gerar outra senha
    continuar = Perguntar("Gerar outra senha? (s/n): ");
    Console.WriteLine();
}

Console.WriteLine("\n👋 Até mais!");

// ============= FUNÇÕES AUXILIARES =============


/// Exibe o título do programa de forma formatada

static void ExibirTitulo()
{
    Console.WriteLine("╔══════════════════════════════════╗");
    Console.WriteLine("║    GERADOR DE SENHAS ALEATÓRIAS  ║");
    Console.WriteLine("║                                  ║");
    Console.WriteLine("║  Crie senhas fortes e seguras!  ║");
    Console.WriteLine("╚══════════════════════════════════╝\n");
}


/// Obtém do usuário um comprimento válido para a senha (entre 4 e 128)

static int ObterComprimentoDaSenha()
{
    int comprimento = 0;
    
    while (comprimento < 4 || comprimento > 128)
    {
        Console.Write("Comprimento da senha (4-128): ");
        
        // Tentar converter a entrada do usuário para inteiro
        bool sucessoNaConversao = int.TryParse(Console.ReadLine(), out comprimento);
        
        // Se não conseguiu converter ou o valor está fora do intervalo permitido
        if (!sucessoNaConversao || comprimento < 4 || comprimento > 128)
        {
            Console.WriteLine("❌ Valor inválido. Digite um número entre 4 e 128.\n");
            comprimento = 0; // Resetar para tentar novamente
        }
    }
    
    return comprimento;
}


/// Exibe o resultado da geração da senha de forma formatada

static void ExibirResultado(string senha, string forca)
{
    // Definir cores de acordo com a força
    var corForca = forca switch
    {
        "MUITO FORTE" => ConsoleColor.Green,
        "FORTE" => ConsoleColor.Yellow,
        "MÉDIA" => ConsoleColor.Cyan,
        _ => ConsoleColor.Red
    };
    
    Console.WriteLine("═══════════════════════════════════════");
    Console.WriteLine($"✅ Senha gerada com sucesso!");
    Console.WriteLine("═══════════════════════════════════════");
    Console.WriteLine($"📝 Senha      : {senha}");
    Console.Write($"💪 Força      : ");
    
    Console.ForegroundColor = corForca;
    Console.WriteLine(forca);
    Console.ResetColor();
    
    Console.WriteLine($"📏 Comprimento: {senha.Length} caracteres");
    Console.WriteLine("═══════════════════════════════════════\n");
}


/// Faz uma pergunta ao usuário e retorna true se ele responder "sim" ou "s"

static bool Perguntar(string mensagem)
{
    Console.Write(mensagem);
    string? resposta = Console.ReadLine();
    
    // Retorna true se a resposta for "s" ou "sim" (case-insensitive)
    return resposta?.Trim().ToLower() is "s" or "sim" or "y" or "yes";
}