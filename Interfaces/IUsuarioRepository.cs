using bibliotec.Models;

namespace bibliotec.Interfaces
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> BuscarUsuario(string email, string senha);        
    }
}