using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartFAQ.BLL.Interfaces
{
    public interface INlpClient
    {
        Task<string?> RepondreAsync(
            string question,
            CancellationToken ct = default);
    }
}
