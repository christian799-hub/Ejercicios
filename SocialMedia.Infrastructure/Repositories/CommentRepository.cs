using Microsoft.EntityFrameworkCore;
using SocialMedia.Core.CustomEntities;
using SocialMedia.Core.Entities;
using SocialMedia.Core.Enum;
using SocialMedia.Core.Interfaces;
using SocialMedia.Infrastructure.Data;
using SocialMedia.Infrastructure.Queries;

namespace SocialMedia.Infrastructure.Repositories
{
    public class CommentRepository : BaseRepository<Comment>, ICommentRepository
    {
        private readonly IDapperContext _dapper;
        //private readonly SocialMediaContext _context;
        public CommentRepository(SocialMediaContext context, IDapperContext dapper) : base(context)
        {
            _dapper = dapper;
            //_context = context;
        }

        public async Task<IEnumerable<ComentariosRecientesMayoresResponse>> GetComentariosRecientesUsuariosMayores()
        {
            try
            {
                var sql = CommentQueries.Post3MesesAtrasMayores25;

                return await _dapper.QueryAsync<ComentariosRecientesMayoresResponse>(sql);
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }
    }
}
