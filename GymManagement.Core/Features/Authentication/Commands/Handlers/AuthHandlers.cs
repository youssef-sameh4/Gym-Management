using GymManagement.Core.Bases;
using GymManagement.Core.Features.Authentication.Commands.Models;
using GymManagement.Data.Models;
using GymManagement.Services.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Core.Features.Authentication.Commands.Handlers
{
    public class AuthHandlers : ResponseHandler,
        IRequestHandler<RegisterCommand, Response<string>>,
          IRequestHandler<LoginCommand, Response<string>>
    {
        private readonly IAuthService _authService;

        public AuthHandlers(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<Response<string>> Handle(
    RegisterCommand request,
    CancellationToken cancellationToken)
        {
            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email
            };

            var result = await _authService.Register(
                user,
                request.Password,
                request.Role);

            if (result != "Success")
            {
                return BadRequest<string>(result);
            }

            return Success<string>("Register Successfully");
        }

        public async Task<Response<string>> Handle(
            LoginCommand request,
            CancellationToken cancellationToken)
        {
            var result = await _authService.Login(
                request.Email,
                request.Password);

            if (result == "Invalid Email Or Password")
            {
                return BadRequest<string>(result);
            }

            return Success<string>(result);
        }
    }
}
