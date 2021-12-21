using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.Bid
{
    public interface IBidService
    {
        Task<BidResponse.GetIndex> GetIndexAsync(BidRequest.GetIndex request);
        Task<BidResponse.Create> CreateAsync(BidRequest.Create request);
    }
}