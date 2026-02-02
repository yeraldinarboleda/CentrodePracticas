using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface ICorreoService
    {
        Task EnviarCorreoAsync(string destinatario, string asunto, string mensaje);
    }
}
