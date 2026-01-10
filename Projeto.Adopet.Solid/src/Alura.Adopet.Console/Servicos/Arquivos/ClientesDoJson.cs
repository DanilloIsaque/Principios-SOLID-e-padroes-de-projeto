using Alura.Adopet.Console.Modelos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Alura.Adopet.Console.Servicos.Arquivos
{
    public class ClientesDoJson : LeitorDeArquivosJson<Cliente>
    {
        public ClientesDoJson(string caminhoArquivo) : base(caminhoArquivo)
        {
        }
    }
}
