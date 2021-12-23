using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.Auction
{
    public interface IAuctionService
    {
        Task<AuctionResponse.GetIndex> GetIndexAsync(AuctionRequest.GetIndex request);
        Task<AuctionResponse.GetDetail> GetDetailAsync(AuctionRequest.GetDetail request);
        Task<AuctionResponse.Edit> EditAsync(AuctionRequest.Edit request);
    }
}
