using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pagamentos
{
    internal class Pix : Pagamento
    {
        string ChavePix;
        string CodigoCopiaECola;


        public void PegarChave()
        {
            Console.WriteLine("Digite a chave pix:");
            ChavePix = Console.ReadLine();
        }
        public void Processar()
        {
            PegarChave();
            Console.WriteLine($"Chave Pix {ChavePix} validada. Aguardando recebimento instantaneo");
        }

    }
}
