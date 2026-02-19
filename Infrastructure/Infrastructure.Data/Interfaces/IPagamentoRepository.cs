using Infrastructure.Data.Models;

namespace Infrastructure.Data.Interfaces
{
    public interface IPagamentoRepository
    {
        Task<PagamentoModel> BuscarPagamentoPorId(Guid id);

        Task AtualizarPagamentoAsync(PagamentoModel pagamentoModel);
    }
}
