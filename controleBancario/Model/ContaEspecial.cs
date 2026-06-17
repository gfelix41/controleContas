namespace controleBancario.Model
{
    public class ContaEspecial : Conta
    {
        private double limite;

        public ContaEspecial(Cliente cliente, double saldo, double limite)
            : base(cliente, saldo)
        {
            this.limite = limite;
        }

        public ContaEspecial(Cliente cliente, double limite)
            : base(cliente)          
        {
            this.limite = limite;
        }

        public double Limite { get => limite; }

        public override bool Sacar(double valor)
        {
            if (valor <= limite + saldo)
            {
               
                return base.Sacar(valor);
            }
            return false;
        }

        public override void Transferir(Conta destino, double valor)
        {
            if (Sacar(valor))
                destino.Depositar(valor);
        }
    }
}

