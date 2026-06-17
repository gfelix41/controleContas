namespace controleBancario.Model
{
    public class Conta
    {
        private long numero;
        protected double saldo;  
        protected Cliente titular; 

        public Conta(Cliente cliente, double saldo)
        {
            if (numero <= 999)
                throw new ArgumentException("Número da conta deve ser superior a 999.");

            this.titular = cliente;
            this.saldo = saldo;
        }

        public Conta(Cliente cliente) : this(cliente, 10.00) { }

        public double Saldo { get => saldo; }
        public long Numero { get => numero; }
        public Cliente Titular { get => titular; }

        public void Depositar(double valor)
        {
            saldo += valor;
        }

        public virtual bool Sacar(double valor)
        {
            if (valor + 0.10 <= saldo)
            {
                saldo -= valor + 0.10;
                return true;
            }
            return false;
        }

        public virtual void Transferir(Conta destino, double valor)
        {
            if (Sacar(valor))
                destino.Depositar(valor);
        }
    }
}

