using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pagamentos
{
    internal class Boleto : Pagamento
    {
        string CodigoBarras;
        DateTime DataVencimento;

        public void PegarData()
        {
            Console.WriteLine("Digite a data de vencimento");
            DataVencimento = DateTime.Parse(Console.ReadLine());
        }

        public void Processar()
        {
            PegarData();
            Console.WriteLine($"Boleto gerado com sucesso. Vencimento para o dia {DataVencimento}");
        }
    }
}
