using ApiAics.Repositorios.Interfaces;
using ApiAics.Models;
using ApiAics.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ApiAics.Repositorios
{
    public class CategoriaRepositorio : ICategoriaRepositorio
    {
        private readonly SistemaAicsDbContext _DbContext;
        public CategoriaRepositorio(SistemaAicsDbContext sistemaAicsDbContext)
        {
            _DbContext = sistemaAicsDbContext;
        }
        public async Task<CategoriaModel> Adicionar(CategoriaModel categoriaModel)
        {
            await _DbContext.Categoria.AddAsync(categoriaModel);
            await _DbContext.SaveChangesAsync();

            return categoriaModel;
        }

        public async Task<bool> Apagar(int id)
        {
            CategoriaModel categoriaPorId = await BuscarPorId(id);
            if (categoriaPorId == null)
            {
                throw new Exception($"Categoria do Id {id} não foi encontrado.");
            }

            _DbContext.Categoria.Remove(categoriaPorId);
            await _DbContext.SaveChangesAsync();

            return true;
        }

        public async Task<CategoriaModel> Atualizar(CategoriaModel categoriaModel, int id)
        {
            CategoriaModel categoriaPorId = await BuscarPorId(id);
            if (categoriaPorId == null)
            {
                throw new Exception($"Categoria do Id {id} não foi encontrado.");
            }

            categoriaPorId.Nome = categoriaModel.Nome;
            categoriaPorId.Descricao = categoriaModel.Descricao;
            
            _DbContext.Categoria.Update(categoriaPorId);
            await _DbContext.SaveChangesAsync();

            return categoriaPorId;
        }

        public async Task<CategoriaModel> BuscarPorId(int id)
        {
            return await _DbContext.Categoria
                .Include(c => c.Produtos)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<List<CategoriaModel>> BuscarTodasCategorias()
        {
            return await _DbContext.Categoria
                .Include(c => c.Produtos)
                .ToListAsync();
        }
    }
}
