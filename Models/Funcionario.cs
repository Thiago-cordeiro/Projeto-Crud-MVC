namespace appChamados.Models
{
    public class Funcionario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public bool EhTI { get; set; } // true = funcionário de TI
    }
}
