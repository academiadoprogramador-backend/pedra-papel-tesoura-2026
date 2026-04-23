using PedraPapelTesoura.ConsoleApp.Entidades;

namespace PedraPapelTesoura.ConsoleApp;

class Program
{
    static void Main() // Main é como se fosse o maestro de uma orquestra
    {
        while (true)
        {
            int escolhaJogador = Jogador.ObterEscolhaJogador();

            int escolhaComputador = Computador.ObterEscolhaComputador();

            Jogo.CompararEscolhas(escolhaJogador, escolhaComputador);

            Console.Write("Deseja continuar? (s/N): ");
            string? opcaoContinuar = Console.ReadLine()?.ToUpper();

            if (opcaoContinuar != "S")
                break;
        }
    }
}