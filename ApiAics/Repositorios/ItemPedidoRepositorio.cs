using ApiAics.Repositorios.Interfaces;
using ApiAics.Models;
using ApiAics.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ApiAics.Repositorios
{
    public class ItemPedidoRepositorio : IItemPedidoRepositorio
    {
        private readonly SistemaAicsDbContext _DbContext;
        public ItemPedidoRepositorio(SistemaAicsDbContext sistemaAicsDbContext)
        {
            _DbContext = sistemaAicsDbContext;
        }
        public async Task<ItemPedidoModel> Adicionar(ItemPedidoModel itemPedidoModel)
        {
            await _DbContext.ItemPedido.AddAsync(itemPedidoModel);
            await _DbContext.SaveChangesAsync();

            return itemPedidoModel;
        }

        public async Task<bool> Apagar(int id)
        {
            ItemPedidoModel itemPedidoPorId = await BuscarPorId(id);
            if (itemPedidoPorId == null)
            {
                throw new Exception($"ItemPedido do Id {id} não foi encontrado.");
            }

            _DbContext.ItemPedido.Remove(itemPedidoPorId);
            await _DbContext.SaveChangesAsync();

            return true;
        }

        public async Task<ItemPedidoModel> Atualizar(ItemPedidoModel itemPedidoModel, int id)
        {
            ItemPedidoModel itemPedidoPorId = await BuscarPorId(id);
            if (itemPedidoPorId == null)
            {
                throw new Exception($"ItemPedido do Id {id} não foi encontrado.");
            }

            itemPedidoPorId.PedidoId = itemPedidoModel.PedidoId;
            itemPedidoPorId.ProdutoId = itemPedidoModel.ProdutoId;
            itemPedidoPorId.Quantidade = itemPedidoModel.Quantidade;
            itemPedidoPorId.PrecoUnitario = itemPedidoModel.PrecoUnitario;

            _DbContext.ItemPedido.Update(itemPedidoPorId);
            await _DbContext.SaveChangesAsync();

            return itemPedidoPorId;
        }

        public async Task<ItemPedidoModel> BuscarPorId(int id)
        {
            return await _DbContext.ItemPedido
                .Include(ip => ip.Produto)
                .Include(ip => ip.Pedido) 
                .FirstOrDefaultAsync(ip => ip.Id == id);
        }

        public async Task<List<ItemPedidoModel>> BuscarPorPedido(int pedidoId)
        {
            return await _DbContext.ItemPedido
                .Include(ip => ip.Produto)
                .Where(ip => ip.PedidoId == pedidoId)
                .ToListAsync();
        }

        public async Task<List<ItemPedidoModel>> BuscarTodosItens()
        {
            return await _DbContext.ItemPedido
                .Include(ip => ip.Produto)
                .Include(ip => ip.Pedido) 
                .ToListAsync();
        }
    }
}
