global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
using ExercircioGit6.Model;
using ExercircioGit6.Service;

namespace ExercircioGit;

public class Program
{

    public static void Main()
    {
        Produto produto = new Produto(1,"Violão",50.00m);

        ServiceProduto ServiceProduto = new ServiceProduto();

       ServiceProduto.CalcularProduto(produto);

        
        ServiceProduto.MostrarPrecoProduto(produto);

       

    }



}
