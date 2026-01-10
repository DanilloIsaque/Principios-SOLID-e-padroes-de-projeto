using FluentResults;
using System;
using System.Collections.Generic;
using System.Text;

namespace Alura.Adopet.Console.Comandos
{
    public interface IDepoisDaExecucao
    {
        event Action<Result>? DepoisDaExecucao;
    }
}
