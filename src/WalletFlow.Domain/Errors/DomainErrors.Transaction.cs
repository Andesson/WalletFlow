using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WalletFlow.Domain.Errors
{
    public sealed class TrasactionErrors : DomainError
    {
        private TrasactionErrors(string code, string message)
            : base(code, message) { }
        public static readonly TrasactionErrors ReleaseDateFuture =
            new("Movie.ReleaseDateFuture", "A data de lançamento não pode ser no futuro.");
    }
}
