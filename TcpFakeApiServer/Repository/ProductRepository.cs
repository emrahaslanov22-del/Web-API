using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TcpFakeApiServer.DataAcsess;
using TcpFakeApiServer.Entities;

namespace TcpFakeApiServer.Repository
{
    public class ProductRepository
    {
        private readonly StepDBContext _context;

        public ProductRepository(StepDBContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await _context.Products.ToListAsync();
        }
        public async Task<Product?> GetAsync(int id)
        {
            return await _context.Products.SingleOrDefaultAsync(p => p.Id == id);
        }

        public bool Add(Product product)
        {
            _context.Products.Add(product);
            var result = _context.SaveChanges();
            return result > 0;
        }

        public bool Update(Product product)
        {
            _context.Products.Update(product);
            var result = _context.SaveChanges();
            return result > 0;
        }
        public bool Delete(int id)
        {
            var item = _context.Products.SingleOrDefault(p => p.Id == id);
            if (item != null)
                _context.Products.Remove(item);
            var result = _context.SaveChanges();
            return result > 0;
        }
    }
}
