using ArtLife.Data;
using System.Collections.Generic;
using System.Linq;

namespace ArtLife.Services
{
    public class ArtworkService
    {
        private readonly ArtLifeDbContext _context;

        public ArtworkService(ArtLifeDbContext context)
        {
            _context = context;
        }

        public void AddArtwork(string title, string description, string author)
        {
            var art = new Artwork
            {
                Title = title,
                Description = description,
                Author = author
            };

            _context.Artworks.Add(art);
            _context.SaveChanges();
        }

        public List<Artwork> GetAll()
        {
            return _context.Artworks.ToList();
        }

        public List<Artwork> SearchByAuthor(string author)
        {
            return _context.Artworks
                .Where(x => x.Author == author)
                .ToList();
        }
    }
}