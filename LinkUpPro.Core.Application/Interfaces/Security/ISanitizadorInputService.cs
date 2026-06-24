using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinkUpPro.Core.Application.Interfaces.Security
{
    public interface ISanitizadorInputService
    {
        string Sanitizar(string textOriginal);
        bool ContienePatronSospechoso(string texto);
    }
}
