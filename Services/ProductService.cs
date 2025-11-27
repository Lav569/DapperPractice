using AutoMapper;
using DbPractice.Extensions;
using DbPractice.Models;
using DbPractice.Repositories;

namespace DbPractice.Services
{
    public class ProductService
    {
        private readonly ProductRepository _repo;
        private readonly IMapper _mapper;

        public ProductService(ProductRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task BulkInsertAsync(IEnumerable<ProductDto> dtos)
        {
            var entities = _mapper.Map<IEnumerable<ProductDb>>(dtos);
            foreach (var item in entities)
            {
               item.SetCreatedIdentity();
            }
            await _repo.BulkInsertAsync(entities);
        }

        public async Task UpdateBulkAsync(IEnumerable<ProductDto> dtos)
        {
            var entities = _mapper.Map<IEnumerable<ProductDb>>(dtos);
            foreach (var item in entities)
            {
               item.SetUpdatedIdentity();
            }
            await _repo.UpdateBulkAsync(entities);
        }

        public async Task UpdateBulkAsync(IEnumerable<ProductDto> dtos, params string[] columnsToUpdate)
        {
            var entities = _mapper.Map<IEnumerable<ProductDb>>(dtos);
            foreach (var item in entities)
            {
                item.SetUpdatedIdentity();
            }
            await _repo.UpdateBulkAsync(entities, [..columnsToUpdate, "UpdatedOn"]);
        }
    }
}
