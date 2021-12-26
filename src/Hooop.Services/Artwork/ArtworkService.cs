using Hooop.Domain.Auctions;
using Hooop.Domain.Common;
using Hooop.Domain.Gallery;
using Hooop.Domain.Users;
using Hooop.Persistence;
using Hooop.Services.Common;
using Hooop.Shared.Artwork;
using Hooop.Shared.Auction;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;

namespace Hooop.Services
{
    public class ArtworkService : IArtworkService
    {
        public ArtworkService(ArtworkDbContext dbContext, IStorageService storageService, IOptions<AppSettings> appSettings,
            IEmailService emailService)
        {
            _dbContext = dbContext;
            _artworks = dbContext.Artworks;
            _categories = dbContext.Categories;
            _collections = dbContext.Collections;
            _uitgelicht = dbContext.Uitgelicht;
            this.storageService = storageService;
            _bids = dbContext.Bids;
            _appSettings = appSettings.Value;
            _emailService = emailService;
        }

        private readonly ArtworkDbContext _dbContext;
        private readonly DbSet<Artwork> _artworks;
        private readonly DbSet<Category> _categories;
        private readonly DbSet<Collection> _collections;
        private readonly DbSet<Uitgelicht> _uitgelicht;
        private readonly IStorageService storageService;
        private readonly IEmailService _emailService;
        private readonly DbSet<Domain.Events.Bid> _bids;
        private readonly AppSettings _appSettings;

        public async Task<ArtworkResponse.Create> CreateAsync(ArtworkRequest.Create request)
        {
            ArtworkResponse.Create response = new();

            var model = request.Artwork;

            Domain.Auctions.Auction auction = new Domain.Auctions.Auction(new Money((decimal)model.prijs), (AuctionType)model.auctionType, AuctionStatus.Active, model.Startdatum, model.Einddatum);

            var collection = await _collections.SingleOrDefaultAsync(c => c.Id == request.Artwork.CollectionId);
            var category = await _categories.SingleOrDefaultAsync(c => c.Id == request.Artwork.CategoryId);

            var imageFilename =  Guid.NewGuid().ToString();
            var imagePath = $"{storageService.StorageBaseUri}{imageFilename}";

            var artwork = _artworks.Add(new Artwork(model.Name, model.Description, category, auction, Marketstatus.Listed, collection, imagePath));
            await _dbContext.SaveChangesAsync();

            var uploadUri = storageService.CreateUploadUri(imageFilename);

            response.ArtworkId = artwork.Entity.Id;
            response.UploadUri = uploadUri;
            SendRegisteredArtworkEmail(_appSettings.EmailFrom,"", artwork.Entity.Id, artwork.Entity.Name);
            return response;

        }

        public async Task DeleteAsync(ArtworkRequest.Delete request)
        {
            //_artworks.RemoveIf(p => p.Id == request.ArtworkId);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<ArtworkResponse.Edit> EditAsync(ArtworkRequest.Edit request)
        {
            ArtworkResponse.Edit response = new();
            var artwork = await GetArtworkById(request.ArtworkId)
                .Select(x => new Artwork(x.Name, x.Description, x.Id, x.Category, x.Auction, x.Marketstatus, x.Collectie))
                .SingleOrDefaultAsync();

            if (artwork is not null)
            {
                var model = request.Artwork;



                // hier moet er nog vanalles gebeuren

                _dbContext.Entry(artwork).State = EntityState.Modified;
                await _dbContext.SaveChangesAsync();

                response.ArtworkId = artwork.Id;
            }
            
            return response;
        }

        public async Task<ArtworkResponse.GetDetail> GetDetailAsync(ArtworkRequest.GetDetail request)
        {
            ArtworkResponse.GetDetail response = new();
            response.Artwork = await GetArtworkById(request.ArtworkId)
                .Select(x => new ArtworkDTO.Detail
                {
                    Description = x.Description,
                    Id = x.Id,
                    Name = x.Name,
                    Price = (double)x.Auction.Price.Value,
                    BeginDatum = x.Auction.StartDate,
                    EindDatum = x.Auction.EndDate,
                    AuctionType = x.Auction.AuctionType.ToString(),
                    CollectieName = x.Collectie.Name,
                    CollectieId = x.Collectie.Id,
                    CategoryNaam = x.Category.Name,
                    CategoryId = x.Category.Id,
                    ImageUrl = x.ImageUrl,
                    Auction = new AuctionDTO.Detail
                    {
                        Id = x.Auction.Id,
                        Price = (double)x.Auction.Price.Value,
                        StartDate = x.Auction.StartDate,
                        EndDate = x.Auction.EndDate,
                        AuctionStatus = (int)x.Auction.AuctionStatus,
                        AuctionType = (int)x.Auction.AuctionType
                    }
                })
                .SingleOrDefaultAsync();
            return response;
        }



        public async Task<ArtworkResponse.GetIndex> GetIndexAsync(ArtworkRequest.GetIndex request)
        {
            ArtworkResponse.GetIndex response = new();
            //var query = _artworks.ForEachAsync(x => new ();
            //.AsQueryable().AsNoTracking();

            IQueryable<Artwork> query = _artworks.Select(x => new Artwork
            {
                Id = x.Id,
                Auction = x.Auction,
                Category = x.Category,
                Collectie = x.Collectie,
                Description = x.Description,
                ImageUrl = x.ImageUrl,
                Marketstatus = x.Marketstatus,
                Name = x.Name
            }).AsQueryable().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.SearchName))
                query = query.Where(x => x.Name.Contains(request.SearchName));

            switch (request.Status)
            {
                case "Active":
                    query = query.Where(x => x.Auction.AuctionStatus.Equals(AuctionStatus.Active));
                    break;
                case "NotActive":
                    query = query.Where(x => x.Auction.AuctionStatus.Equals(AuctionStatus.NotActive));
                    break;
                case "FixedPrice":
                    query = query.Where(x => x.Auction.AuctionType.Equals(AuctionType.FixedPrice));
                    break;
                case "TimedAuction":
                    query = query.Where(x => x.Auction.AuctionType.Equals(AuctionType.TimedAuction));
                    break;
            }

            //if (!string.IsNullOrWhiteSpace(request.Category))
            //    query = query.Where(x => x.Category.Name.Equals(request.Category, StringComparison.OrdinalIgnoreCase));

            if (request.MinimumPrice is not null)
                query = query.Where(x => x.Auction.Price.Value >= request.MinimumPrice);
            if (request.MaximumPrice is not null)
                query = query.Where(x => x.Auction.Price.Value <= request.MaximumPrice);

            if (request.Collection > 0)
                query = query.Where(x => x.Collectie.Id.Equals(request.Collection));

            if (request.Category > 0)
                query = query.Where(x => x.Category.Id.Equals(request.Category));

            response.TotalAmount = query.Count();

            query = query.Skip(request.Amount * request.Page);
            query = query.Take(request.Amount);

            query = query.OrderBy(x => x.Auction.EndDate);
            response.Artworks = await query.Select(x => new ArtworkDTO.Index
            {
                Id = x.Id,
                Name = x.Name,
                Price = (double)x.Auction.Price.Value,
                ImageUrl = x.ImageUrl
            }).ToListAsync();

            return response;
        }

        public List<ArtworkDTO.IndexApp> GetIndexAppAsync()
        {
            List<ArtworkDTO.IndexApp> response = _artworks.Select(x => new ArtworkDTO.IndexApp
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                BeginDatum = x.Auction.StartDate,
                EindDatum = x.Auction.EndDate,
                Price = (double)x.Auction.Price.Value,
                ImageUrl = x.ImageUrl,
                CollectieName = x.Collectie.Name,
                CategoryNaam = x.Category.Name
            }).ToList();
            return response;
        }
        private IQueryable<Artwork> GetArtworkById(int artworkId) => _artworks.AsNoTracking().Where(p => p.Id == artworkId);

        public async Task<ArtworkResponse.GetIndex> GetLatestAsync()
        {
            ArtworkResponse.GetIndex response = new();

            response.Artworks = await _artworks.AsNoTracking().OrderByDescending(x => x.Auction.StartDate).Select(x => new ArtworkDTO.Index 
            {
                Id = x.Id,
                Name = x.Name,
                Price = (double)x.Auction.Price.Value,
                ImageUrl = x.ImageUrl
            }).Take(4).ToListAsync();

            return response;
        }

        public async Task<ArtworkResponse.GetUitgelicht> GetUitgelichtAsync()
        {
            //ID OPHALEN
            Uitgelicht uitgelicht = _uitgelicht.SingleOrDefault();
            ArtworkResponse.GetUitgelicht response = new();
            if (uitgelicht is not null)
            {
  
                response.Artwork = await GetArtworkById(uitgelicht.ArtworkId).Select(x => new ArtworkDTO.Index
                {
                    Id = x.Id,
                    Name = x.Name,
                    Price = (double)x.Auction.Price.Value,
                    ImageUrl = x.ImageUrl
                }).SingleOrDefaultAsync();

                return response;
            } else
            {
                return response;
            }
        }

        public async Task<ArtworkResponse.GetUitgelicht> EditUitgelichtAsync(int artworkId)
        {
            ArtworkResponse.GetUitgelicht response = new();

            var uitgelicht = _uitgelicht.SingleOrDefault();

            if (uitgelicht is not null)
            {
                //HIER BESTAAT ER AL EEN UITGELICHT
                uitgelicht.ArtworkId = artworkId;

                response.Artwork = await GetArtworkById(uitgelicht.ArtworkId).Select(x => new ArtworkDTO.Index
                {
                    Id = x.Id,
                    Name = x.Name,
                    Price = (double)x.Auction.Price.Value,
                    ImageUrl = x.ImageUrl
                }).SingleOrDefaultAsync();

                _dbContext.Entry(uitgelicht).State = EntityState.Modified;
                await _dbContext.SaveChangesAsync();
            } else
            {
                //WAT MOET ER GEBEUREN ALS ER NOG GEEN UITGELICHT IS
                Uitgelicht nieuweUitgelicht = new Uitgelicht(artworkId);
                response.Artwork = await GetArtworkById(nieuweUitgelicht.ArtworkId).Select(x => new ArtworkDTO.Index
                {
                    Id = x.Id,
                    Name = x.Name,
                    Price = (double)x.Auction.Price.Value
                }).SingleOrDefaultAsync();

                _uitgelicht.Add(nieuweUitgelicht);
                await _dbContext.SaveChangesAsync();
            }
            return response;
        }




        public void SendRegisteredArtworkEmail(string email, string origin, int artworkId, string artworkName)
        {
            string message;
            message = $"<p>Een nieuwe artwork IS aangemaakt met de naam {artworkName}.</p>";

            _emailService.Send(
            to: email,
            subject: $"Nieuwe artwork {artworkId} op Hooop.eu",
            html: $@"<h4>Info:</h4>
                         <p>Beste admin,</p>
                         {message}"
            );
        }

        public void SendeditedArtworkEmail(string email, string origin, int artworkId, string artworkName)
        {
            string message;
            message = $"<p>U hebt onlangs artwork {artworkName} aangepast.</p>";

            _emailService.Send(
            to: email,
            subject: $"Wijziging aan artwork {artworkId} op Hooop.eu",
            html: $@"<h4>Info:</h4>
                         <p>Beste gebruiker,</p>
                         {message}"
            );
        }

        public async Task<ArtworkResponse.GetIndex> GetIndexByCategoryAsync(int id)
        {
            ArtworkResponse.GetIndex response = new();

            response.Artworks = await _artworks.AsNoTracking().Where(x => x.Category.Id == id).Select(x => new ArtworkDTO.Index
            {
                Id = x.Id,
                Name = x.Name,
                Price = (double)x.Auction.Price.Value,
                ImageUrl = x.ImageUrl
            }).ToListAsync();

            return response; ;
        }

        public async Task<ArtworkResponse.GetIndex> GetIndexByCollectieAsync(int id)
        {
            ArtworkResponse.GetIndex response = new();

            response.Artworks = await _artworks.AsNoTracking().Where(x => x.Collectie.Id == id).Select(x => new ArtworkDTO.Index
            {
                Id = x.Id,
                Name = x.Name,
                Price = (double)x.Auction.Price.Value,
                ImageUrl = x.ImageUrl
            }).ToListAsync();

            return response;
        }
    }
}
