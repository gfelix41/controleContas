namespace controleBancario.Model
{
    public class ContaCaixinha : Conta
    {
        public ContaCaixinha(Cliente cliente, double saldo) : base(cliente, saldo) { }
        public ContaCaixinha(Cliente cliente) : base(cliente) { }

        
        public new void Depositar(double valor)
        {
            if (valor < 1.00)
                throw new ArgumentException("Depósito mínimo é R$1,00.");

            saldo += valor + 1.00;
        }

        public override bool Sacar(double valor)
        {
            double totalDescontado = valor + 5.00;
            if (totalDescontado <= saldo)
            {
                saldo -= totalDescontado;
                return true;
            }
            return false;
        }
    }
}
