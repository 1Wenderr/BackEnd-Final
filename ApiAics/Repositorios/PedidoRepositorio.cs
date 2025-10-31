using ApiAics.Repositorios.Interfaces;
using ApiAics.Models;
using ApiAics.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ApiAics.Enums;

namespace ApiAics.Repositorios
{
    public class PedidoRepositorio : IPedidoRepositorio
    {
        private readonly SistemaAicsDbContext _DbContext;
        public PedidoRepositorio(SistemaAicsDbContext sistemaAicsDbContext)
        {
            _DbContext = sistemaAicsDbContext;
        }
        public async Task<PedidoModel> Adicionar(PedidoModel pedido)
        {
            await _DbContext.Pedido.AddAsync(pedido);
            await _DbContext.SaveChangesAsync();

            return pedido;
        }

        public async Task<bool> Apagar(int id)
        {
            PedidoModel pedidoPorId = await BuscarPorId(id);
            if (pedidoPorId == null)
            {
                throw new Exception($"Pedido do Id {id} não foi encontrado.");
            }

            _DbContext.Pedido.Remove(pedidoPorId);
            await _DbContext.SaveChangesAsync();

            return true;
        }

        public async Task<PedidoModel> Atualizar(PedidoModel pedido, int id)
        {
            PedidoModel pedidoPorId = await BuscarPorId(id);
            if (pedidoPorId == null)
            {
                throw new Exception($"Pedido do Id {id} não foi encontrado.");
            }

            pedidoPorId.UsuarioId = pedido.UsuarioId;
            pedidoPorId.DataPedido = pedido.DataPedido;
            pedidoPorId.ValorTotal = pedido.ValorTotal;
            pedidoPorId.Status = pedido.Status;

            // Atualiza itens do pedido
            if (pedido.Itens != null)
            {
                // Remove todos os itens antigos
                _DbContext.Set<ItemPedidoModel>().RemoveRange(pedidoPorId.Itens);

                // Adiciona novos itens (mesmo que vazio)
                pedidoPorId.Itens = pedido.Itens;
            }

            _DbContext.Pedido.Update(pedidoPorId);
            await _DbContext.SaveChangesAsync();

            return pedidoPorId;
        }

        public async Task<bool> AtualizarStatus(int id, StatusPedido novoStatus)
        {
            return await Task.Run(() =>
            {
                PedidoModel pedidoPorId = _DbContext.Pedido.Find(id);
                if (pedidoPorId == null)
                {
                    throw new Exception($"Pedido do Id {id} não foi encontrado.");
                }

                pedidoPorId.Status = novoStatus;
                _DbContext.Pedido.Update(pedidoPorId);
                _DbContext.SaveChanges();

                return true;
            });
        }

        public async Task<PedidoModel> BuscarPorId(int id)
        {
            return await _DbContext.Pedido
                .Include(x => x.Usuario)
                .Include(x => x.Itens)
                .ThenInclude(i => i.Produto)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<PedidoModel>> BuscarPorStatus(StatusPedido status)
        {
            return await _DbContext.Pedido
                .Include(x => x.Usuario)
                .Include(x => x.Itens)
                .ThenInclude(i => i.Produto)
                .Where(x => x.Status == status)
                .ToListAsync();
        }

        public async Task<List<PedidoModel>> BuscarPorUsuario(int usuarioId)
        {
            return await _DbContext.Pedido
                .Include(x => x.Usuario)
                .Include(x => x.Itens)
                .ThenInclude(i => i.Produto)
                .Where(x => x.UsuarioId == usuarioId)
                .ToListAsync();
        }

       

        public async Task<List<PedidoModel>> BuscarTodosPedidos()
        {
            return await _DbContext.Pedido
                .Include(x => x.Usuario)
                .Include(x => x.Itens)
                .ThenInclude(i => i.Produto)
                .ToListAsync();
        }
    }
}
