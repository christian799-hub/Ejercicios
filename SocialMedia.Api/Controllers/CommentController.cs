using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SocialMedia.Api.Responses;
using SocialMedia.Core.CustomEntities;
using SocialMedia.Core.Entities;
using SocialMedia.Core.Interfaces;
using SocialMedia.Core.QueryFilters;
using SocialMedia.Infrastructure.DTOs;
using SocialMedia.Infrastructure.Validators;
using System.Net;

namespace SocialMedia.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentController : ControllerBase
    {
        private readonly ICommentService _commentService;
        private readonly IMapper _mapper;
        private readonly IValidationService _validationService;
        public CommentController(ICommentService commentService,
            IMapper mapper,
            IValidationService validationService)
        {
            _commentService = commentService;
            _mapper = mapper;
            _validationService = validationService;
        }

        [HttpGet("dapper/5")]
        public async Task<IActionResult> GetPostSinComentariosActivo()
        {
            var Comments = await _commentService.GetComentariosRecientesUsuariosMayores(); // Sin Comentarios activos


            var response = new ApiResponse<IEnumerable<ComentariosRecientesMayoresResponse>>(Comments);

            return Ok(response);
        }

    }
}