using CatalogoApi.Data;
using CatalogoApi.Models;
using static CatalogoApi.Services.TravelPackageService;

using Microsoft.EntityFrameworkCore;
using CatalogoApi.Models;

namespace CatalogoApi.Services
{
    public class TravelPackageService
    {
        private static readonly List<TravelPackage> _packages = new();
        private static int _nextId = 1;

        public List<TravelPackage> GetAll()
        {
            return _packages.Where(p => !p.IsDeleted).ToList();
        }

        public TravelPackage? GetById(int id)
        {
            return _packages.FirstOrDefault(p => p.Id == id && !p.IsDeleted);
        }

        public TravelPackage Create(TravelPackage package)
        {
            package.Id = _nextId++;
            _packages.Add(package);
            return package;
        }

        public bool Update(int id, TravelPackage updated)
        {
            var existing = _packages.FirstOrDefault(p => p.Id == id && !p.IsDeleted);
            if (existing == null) return false;

            existing.Title = updated.Title;
            existing.Description = updated.Description;
            existing.Price = updated.Price;
            existing.Duration = updated.Duration;
            existing.DestinationId = updated.DestinationId;
            existing.CompanyId = updated.CompanyId;

            return true;
        }

        public bool Delete(int id)
        {
            var package = _packages.FirstOrDefault(p => p.Id == id && !p.IsDeleted);
            if (package == null) return false;

            package.IsDeleted = true;
            return true;
        }
    }


}

