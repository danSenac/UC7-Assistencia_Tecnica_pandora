using System;

namespace AssistenciaTec.Model
{
    public class Tecnico
    {
        public int Id { get; set; }

        private string _nome = string.Empty;
        private string _email = string.Empty;
        private string _telefone = string.Empty;
        private string _endereco = string.Empty;
        private string _especialidade = string.Empty;

        public string Nome
        {
            get => _nome;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException(
                        "Nome é obrigatório.",
                        nameof(Nome)
                    );

                _nome = value;
            }
        }

        public string Email
        {
            get => _email;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException(
                        "Email é obrigatório.",
                        nameof(Email)
                    );

                _email = value;
            }
        }

        public string Telefone
        {
            get => _telefone;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException(
                        "Telefone é obrigatório.",
                        nameof(Telefone)
                    );

                _telefone = value;
            }
        }
        public string Endereco
        {
            get => _endereco;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException(
                        "Endereço é obrigatória.",
                        nameof(Endereco)
                    );

                _endereco = value;
            }
        }
        public string Especialidade
        {
            get => _especialidade;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException(
                        "Especialidade é obrigatória.",
                        nameof(Especialidade)
                    );

                _especialidade = value;
            }
        }
    }
}