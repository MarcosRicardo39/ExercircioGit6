using ExercircioGit6.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExercircioGit6.Service
{
    public class ServiceProduto
    {

        public void CalcularProduto(Produto produto)
        {
            produto.Preco = produto.Preco * 2;

        }


    }
}
