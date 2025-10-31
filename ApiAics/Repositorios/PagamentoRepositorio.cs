using ApiAics.Repositorios.Interfaces;
using ApiAics.Models;
using ApiAics.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ApiAics.Enums;
using System.Linq;

namespace ApiAics.Repositorios
{
    public class PagamentoRepositorio : IPagamentoRepositorio
    {
        private readonly SistemaAicsDbContext _DbContext;
        public PagamentoRepositorio(SistemaAicsDbContext sistemaAicsDbContext)
        {
            _DbContext = sistemaAicsDbContext;
        }

        public async Task<PagamentoModel> Adicionar(PagamentoModel pagamento)
        {
            // Verifica ProdutoId válido
            var produto = await _DbContext.Produto.FindAsync(pagamento.ProdutoId);
            if (produto == null)
                throw new Exception("Produto não encontrado.");

            // Define valor do pagamento com base no produto (confiança no backend)
            pagamento.Valor = produto.Preco;
            pagamento.DataPagamento = pagamento.DataPagamento == default ? DateTime.Now : pagamento.DataPagamento;

            await _DbContext.Pagamento.AddAsync(pagamento);
            await _DbContext.SaveChangesAsync();

            // Recarrega com includes para retornar produto/pedido/usuario vinculados
            return await BuscarPorId(pagamento.Id);
        }

        public async Task<bool> Apagar(int id)
        {
            PagamentoModel pagamentoPorId = await BuscarPorId(id);
            if (pagamentoPorId == null)
                return false;

            _DbContext.Pagamento.Remove(pagamentoPorId);
            await _DbContext.SaveChangesAsync();
            return true;
        }

        public async Task<PagamentoModel> Atualizar(PagamentoModel pagamento, int id)
        {
            PagamentoModel pagamentoPorId = await BuscarPorId(id);
            if (pagamentoPorId == null)
                throw new Exception($"Pagamento para o ID: {id} não foi encontrado.");

            // Atualiza campos permitidos
            pagamentoPorId.DataPagamento = pagamento.DataPagamento;
            pagamentoPorId.PedidoId = pagamento.PedidoId;
            pagamentoPorId.UsuarioId = pagamento.UsuarioId;
            pagamentoPorId.Status = pagamento.Status;
            pagamentoPorId.Metodo = pagamento.Metodo;

            // Se trocar produto, atualiza valor com novo produto (validação)
            if (pagamento.ProdutoId != pagamentoPorId.ProdutoId && pagamento.ProdutoId > 0)
            {
                var novoProduto = await _DbContext.Produto.FindAsync(pagamento.ProdutoId);
                if (novoProduto == null)
                    throw new Exception("Novo produto não encontrado.");
                pagamentoPorId.ProdutoId = novoProduto.Id;
                pagamentoPorId.Valor = novoProduto.Preco;
            }

            _DbContext.Pagamento.Update(pagamentoPorId);
            await _DbContext.SaveChangesAsync();

            return await BuscarPorId(pagamentoPorId.Id);
        }

        public async Task<bool> AtualizarStatus(int id, StatusPagamento novoStatus)
        {
            PagamentoModel pagamentoPorId = await BuscarPorId(id);
            if (pagamentoPorId == null)
                return false;

            pagamentoPorId.Status = novoStatus;
            _DbContext.Pagamento.Update(pagamentoPorId);
            await _DbContext.SaveChangesAsync();
            return true;
        }

        public async Task<PagamentoModel> BuscarPorId(int id)
        {
            return await _DbContext.Pagamento
                .Include(p => p.Pedido)
                .Include(p => p.Usuario)
                .Include(p => p.Produto)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<PagamentoModel>> BuscarPorPedido(int pedidoId)
        {
            return await _DbContext.Pagamento
                .Include(p => p.Pedido)
                .Include(p => p.Usuario)
                .Include(p => p.Produto)
                .Where(p => p.PedidoId == pedidoId)
                .ToListAsync();
        }

        public async Task<List<PagamentoModel>> BuscarPorUsuario(int usuarioId)
        {
            return await _DbContext.Pagamento
                .Include(p => p.Pedido)
                .Include(p => p.Usuario)
                .Include(p => p.Produto)
                .Where(p => p.UsuarioId == usuarioId)
                .ToListAsync();
        }

        public async Task<List<PagamentoModel>> BuscarTodos()
        {
            return await _DbContext.Pagamento
                .Include(p => p.Pedido)
                .Include(p => p.Usuario)
                .Include(p => p.Produto)
                .ToListAsync();
        }
    }
}
