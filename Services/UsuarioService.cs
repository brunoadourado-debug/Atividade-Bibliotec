
using bibliotec.Interfaces;
using bibliotec.Models;

namespace bibliotec.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        public UsuarioService(IUsuarioRepository usuarioRepository)
        {
         _usuarioRepository = usuarioRepository;   
        }
        public async Task<Usuario?> AutenticarUsuario(string email, string senha)
        {
            return await _usuarioRepository.BuscarUsuario(email, senha);
        }
    }
}