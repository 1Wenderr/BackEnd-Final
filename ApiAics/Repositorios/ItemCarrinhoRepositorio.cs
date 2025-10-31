using ApiAics.Repositorios.Interfaces;
using ApiAics.Models;
using ApiAics.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ApiAics.Repositorios
{
    public class ItemCarrinhoRepositorio : IItemCarrinhoRepositorio
    {
        private readonly SistemaAicsDbContext _DbContext;
        public ItemCarrinhoRepositorio(SistemaAicsDbContext sistemaAicsDbContext)
        {
            _DbContext = sistemaAicsDbContext;
        }
        public async Task<ItemCarrinhoModel> Adicionar(ItemCarrinhoModel itemCarrinhoModel)
        {
            await _DbContext.ItemCarrinho.AddAsync(itemCarrinhoModel);
            await _DbContext.SaveChangesAsync();

            return itemCarrinhoModel;
        }

        public async Task<bool> Apagar(int id)
        {
            ItemCarrinhoModel itemCarrinhoPorId = await BuscarPorId(id);
            if (itemCarrinhoPorId == null)
            {
                throw new Exception($"ItemCarrinho do Id {id} não foi encontrado.");
            }

            _DbContext.ItemCarrinho.Remove(itemCarrinhoPorId);
            await _DbContext.SaveChangesAsync();

            return true;
        }

        public async Task<ItemCarrinhoModel> Atualizar(ItemCarrinhoModel itemCarrinhoModel, int id)
        {
            ItemCarrinhoModel itemCarrinhoPorId = await BuscarPorId(id);
            if (itemCarrinhoPorId == null)
            {
                throw new Exception($"ItemCarrinho do Id {id} não foi encontrado.");
            }

            itemCarrinhoPorId.CarrinhoId = itemCarrinhoModel.CarrinhoId;
            itemCarrinhoPorId.ProdutoId = itemCarrinhoModel.ProdutoId;
            itemCarrinhoPorId.Quantidade = itemCarrinhoModel.Quantidade;
           
            _DbContext.ItemCarrinho.Update(itemCarrinhoPorId);
            await _DbContext.SaveChangesAsync();

            return itemCarrinhoPorId;
        }

        public async Task<ItemCarrinhoModel> BuscarPorCarrinhoEProduto(int carrinhoId, int produtoId)
        {
            return await _DbContext.ItemCarrinho
                .FirstOrDefaultAsync(i => i.CarrinhoId == carrinhoId && i.ProdutoId == produtoId);
        }

        public async Task<ItemCarrinhoModel> BuscarPorId(int id)
        {
            return await _DbContext.ItemCarrinho
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public Task<List<ItemCarrinhoModel>> BuscarTodos()
        {
            return _DbContext.ItemCarrinho
                .Include(i => i.Produto)
                .Include(i => i.Carrinho)
                .ToListAsync();
        }
    }
}
