namespace controleBancario.Model
{
    public class Cliente
    {
        private string email;
        private int anoNascimento;
        private string nome;
        private string cpf;

        public Cliente(string nome, string cpf)
        {
            if (cpf.Length != 11)
                throw new ArgumentException("CPF deve ter 11 dígitos.");

            this.nome = nome;
            this.cpf = cpf;
        }

        public string Nome { get => nome; }
        public string Cpf { get => cpf; }
        public string Email { get => email; set => email = value; }
        public int AnoNascimento { get => anoNascimento; set => anoNascimento = value; }
    }
}
