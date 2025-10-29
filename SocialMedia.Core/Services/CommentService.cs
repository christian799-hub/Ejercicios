using SocialMedia.Core.CustomEntities;
using SocialMedia.Core.Entities;
using SocialMedia.Core.Exceptions;
using SocialMedia.Core.Interfaces;
using SocialMedia.Core.QueryFilters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialMedia.Core.Services
{
    public class CommentService : ICommentService
    {

        public readonly IUnitOfWork _unitOfWork;

        public CommentService(
            IUnitOfWork unitOfWork)
        {

            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ComentariosRecientesMayoresResponse>> GetComentariosRecientesUsuariosMayores()
        {
            return await _unitOfWork.CommentRepository.GetComentariosRecientesUsuariosMayores();
        }
    }
}