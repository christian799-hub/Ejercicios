using SocialMedia.Core.CustomEntities;
using SocialMedia.Core.Entities;
using SocialMedia.Core.QueryFilters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialMedia.Core.Interfaces
{
    public interface ICommentService
    {
        Task<IEnumerable<ComentariosRecientesMayoresResponse>> GetComentariosRecientesUsuariosMayores();

    }
}