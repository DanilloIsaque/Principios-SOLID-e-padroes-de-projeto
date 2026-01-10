using Alura.Adopet.Console.Modelos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Alura.Adopet.Console.Servicos.Arquivos
{
    public class PetsDoJson : LeitorDeArquivosJson<Pet>
    {
        public PetsDoJson(string caminhoArquivo) : base(caminhoArquivo)
        {
        }
    }
}
