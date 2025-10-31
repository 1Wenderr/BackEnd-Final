using ApiAics.Repositorios.Interfaces;
using ApiAics.Models;
using ApiAics.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ApiAics.Repositorios
{
    public class CarrinhoRepositorio : ICarrinhoRepositorio
    {
        private readonly SistemaAicsDbContext _DbContext;
        public CarrinhoRepositorio(SistemaAicsDbContext sistemaAicsDbContext)
        {
            _DbContext = sistemaAicsDbContext;
        }
        public async Task<CarrinhoModel> Adicionar(CarrinhoModel carrinhoModel)
        {
            await _DbContext.Carrinho.AddAsync(carrinhoModel);
            await _DbContext.SaveChangesAsync();

            return carrinhoModel;
        }

        public async Task<bool> Apagar(int id)
        {
            CarrinhoModel carrinhoPorId = await BuscarPorId(id);
            if (carrinhoPorId == null)
            {
                throw new Exception($"Carrinho do Id {id} não foi encontrado.");
            }

            _DbContext.Carrinho.Remove(carrinhoPorId);
            await _DbContext.SaveChangesAsync();

            return true;
        }

        public async Task<CarrinhoModel> Atualizar(CarrinhoModel carrinhoModel, int id)
        {
            CarrinhoModel carrinhoPorId = await BuscarPorId(id);
            if (carrinhoPorId == null)
            {
                throw new Exception($"Carrinho do Id {id} não foi encontrado.");
            }

            carrinhoPorId.UsuarioId = carrinhoModel.UsuarioId;

            _DbContext.Carrinho.Update(carrinhoPorId);
            await _DbContext.SaveChangesAsync();

            return carrinhoPorId;

        }

        public async Task<CarrinhoModel> BuscarPorId(int id)
        {
            return await _DbContext.Carrinho
                .Include(c => c.Usuario)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<List<CarrinhoModel>> BuscarTodosCarrinhos()
        {
            return await _DbContext.Carrinho
                .Include(c => c.Usuario)
                .ToListAsync();
        }
    }
}
