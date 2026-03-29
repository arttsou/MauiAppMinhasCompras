using SQLite;

namespace MauiAppMinhasCompras.Models
{
    public class Produto
    {

        string _descricao;
        string _categoria;
        double _qnt;
        double _preco;

        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string? Descricao { 
            get => _descricao;
            set 
            {
                if (value == null) 
                { 
                    throw new Exception("A descrição é obrigatória!");
                }

                _descricao = value;
            }
        }
        public double Qnt { 
            get => _qnt;
            set
            {
                if (value <= 0) 
                { 
                    throw new Exception("A quantidade deve ser maior que zero!");
                }
                _qnt = value;

            }
        }
        public double Preco { 
            get => _preco;
            set 
            {
                if (value <= 0)
                {
                    throw new Exception("O preço deve ser maior que zero!");
                }
                _preco = value;
            }
        }
        public string Categoria { 
            get => _categoria;
            set
            { 
                if(value == null) 
                { 
                    throw new Exception("A categoria é obrigatória!");
                }
                _categoria = value;

            } 
        }

        public double Total { get=> Qnt * Preco; }
    }
}
