using System;

class Program
{
    static string[,] tabuleiro = {
        { "1", "2", "3" },
        { "4", "5", "6" },
        { "7", "8", "9" }
    };

    static void Main()
    {
        int jogador = 1;
        int escolha;
        string marca;
        bool fimDeJogo = false;
        int jogadas = 0;

        do
        {
            Console.Clear();
            ExibirTabuleiro();

            jogador = (jogador % 2 == 0) ? 2 : 1;
            marca = (jogador == 1) ? "X" : "O";

            Console.WriteLine("Jogador {0}, escolha uma posição (1-9): ", jogador);
            while (!int.TryParse(Console.ReadLine(), out escolha) || escolha < 1 || escolha > 9 || !PosicaoValida(escolha))
            {
                Console.WriteLine("Escolha inválida! Tente novamente:");
            }

            PreencherTabuleiro(escolha, marca);
            jogadas++;

            fimDeJogo = VerificarVencedor();

            jogador++;
        } while (!fimDeJogo && jogadas < 9);

        Console.Clear();
        ExibirTabuleiro();

        if (fimDeJogo)
            Console.WriteLine("Parabéns! Jogador {0} venceu!", (jogador - 1) % 2 == 0 ? 2 : 1);
        else
            Console.WriteLine("Empate!");
    }

    static void ExibirTabuleiro()
    {
        Console.WriteLine(" {0} | {1} | {2} ", tabuleiro[0, 0], tabuleiro[0, 1], tabuleiro[0, 2]);
        Console.WriteLine("---+---+---");
        Console.WriteLine(" {0} | {1} | {2} ", tabuleiro[1, 0], tabuleiro[1, 1], tabuleiro[1, 2]);
        Console.WriteLine("---+---+---");
        Console.WriteLine(" {0} | {1} | {2} ", tabuleiro[2, 0], tabuleiro[2, 1], tabuleiro[2, 2]);
    }

    static bool PosicaoValida(int escolha)
    {
        int linha = (escolha - 1) / 3;
        int coluna = (escolha - 1) % 3;
        return tabuleiro[linha, coluna] != "X" && tabuleiro[linha, coluna] != "O";
    }

    static void PreencherTabuleiro(int escolha, string marca)
    {
        int linha = (escolha - 1) / 3;
        int coluna = (escolha - 1) % 3;
        tabuleiro[linha, coluna] = marca;
    }

    static bool VerificarVencedor()
    {
        // Horizontal
        for (int i = 0; i < 3; i++)
            if (tabuleiro[i, 0] == tabuleiro[i, 1] && tabuleiro[i, 1] == tabuleiro[i, 2])
                return true;

        // Vertical
        for (int j = 0; j < 3; j++)
            if (tabuleiro[0, j] == tabuleiro[1, j] && tabuleiro[1, j] == tabuleiro[2, j])
                return true;

        // Diagonal principal (i = j)
        if (tabuleiro[0, 0] == tabuleiro[1, 1] && tabuleiro[1, 1] == tabuleiro[2, 2])
            return true;

        // Diagonal secundária (i + j = 2)
        if (tabuleiro[0, 2] == tabuleiro[1, 1] && tabuleiro[1, 1] == tabuleiro[2, 0])
            return true;

        return false;
    }
}