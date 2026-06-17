namespace controleBancario.Model
{
    public class ContaCorrente : Conta
    {
        public ContaCorrente(Cliente cliente, double saldo) : base(cliente, saldo) { }
        public ContaCorrente(Cliente cliente) : base(cliente) { }
    }
}

