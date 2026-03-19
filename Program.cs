using Pagamentos;

CartaoCredito cartao = new CartaoCredito();
Pix pix = new Pix();
Boleto boleto = new Boleto();

cartao.Processar();
pix.Processar();
boleto.Processar();

