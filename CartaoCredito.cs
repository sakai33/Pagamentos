using System;

namespace Pagamentos
{
    internal class CartaoCredito : Pagamento
    {
        public string NumeroCartao;
        public int Parcelas;

        public void PegarNumero()
        {
            Console.WriteLine("Digite o número do cartão:");
            NumeroCartao = Console.ReadLine();
        }

        public void PegarParcelas()
        {
            Console.WriteLine("Digite o número de parcelas:");
            string entrada = Console.ReadLine();

            if (int.TryParse(entrada, out int resultado))
            {
                Parcelas = resultado;
            }
            else
            {
                Console.WriteLine("Valor inválido para parcelas. Definindo como 1.");
                Parcelas = 1;
            }
        }

        public void Processar()
        {
            PegarNumero();
            PegarParcelas();

            Console.WriteLine("--- Resumo do Pagamento ---");
            Console.WriteLine($"Pagamento de R${Valor} realizado no cartão {NumeroCartao} em {Parcelas}x.");
        }
    }
}