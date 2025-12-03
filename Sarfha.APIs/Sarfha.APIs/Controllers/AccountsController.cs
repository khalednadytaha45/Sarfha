using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Sarfha.APIs.Dtos;
using Sarfha.APIs.Errors;
using Sarfha.APIs.Extensions;
using Sarfha.Core.Entities.Identitity;
using Sarfha.Core.Services;
using System.Security.Claims;

namespace Sarfha.APIs.Controllers
{
   
    public class AccountsController : BaseApiController
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly ITokenService _tokenService;
        private readonly IMapper _mapper;

        public AccountsController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, ITokenService tokenService, IMapper mapper)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
            _mapper = mapper;
        }
        [HttpPost("login")]
        public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if (user == null) return Unauthorized(new ApiResponse(401));
            var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, false);
            if(!result.Succeeded) return Unauthorized(new ApiResponse(401));
            return Ok(new UserDto()
            {
                DisplayName = user.DisplayName,
                Email = user.Email,
                Token = await _tokenService.CreateToken(user, _userManager)
            }) ;



        }


        [HttpPost("register")]
        public async Task<ActionResult<UserDto>> Register(RegisterDtos registerDtos)
        {
            if (CheckEmailExist(registerDtos.Email).Result.Value)
                return BadRequest(new ApiValidationErrorResponse() { Errors = new[] { "This Email already Is use" } });
             
            var user = new AppUser()
            {

                DisplayName = registerDtos.DisplayName,
                Email = registerDtos.Email,
                PhoneNumber = registerDtos.PhoneNumber,
                UserName = registerDtos.Email.Split("@")[0] 


            };
            var result = await _userManager.CreateAsync(user, registerDtos.Password);
            if (!result.Succeeded) return  Unauthorized(new ApiResponse(400));

            return Ok(new UserDto()
            {
                DisplayName = user.DisplayName,
                Email = user.Email,
                Token = await _tokenService.CreateToken(user, _userManager)

            });
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<UserDto>> GetCurrentUser()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var user = await _userManager.FindByEmailAsync(email);
            return Ok(new UserDto()
            {
                DisplayName = user.DisplayName,
                Email = user.Email,
                Token = await _tokenService.CreateToken(user , _userManager)
            });
        }

        [Authorize]
        [HttpPut("address")]
        public async Task<ActionResult<AddressDto>> UpdateAddress(AddressDto addressDto)
        {
            var address = _mapper.Map<AddressDto, Address>(addressDto);
           
            var appUser = await _userManager.FindUserWithAddressByEmailAsync(User);
            appUser.Address = address;
            var result = await _userManager.UpdateAsync(appUser);
            if (!result.Succeeded) return BadRequest(new ApiResponse(400, "An Error Occured During Updating the user address"));
            return Ok(_mapper.Map<Address, AddressDto>(appUser.Address));


        }

        [Authorize]
        [HttpGet("address")]
        public async Task<ActionResult<AddressDto>> GetUserAddress()
        {
            var appUser = await _userManager.FindUserWithAddressByEmailAsync(User);
            return Ok(_mapper.Map<Address, AddressDto>(appUser.Address));

        }

        [HttpGet("emailExists")]
        public async Task<ActionResult<bool>> CheckEmailExist(string email)
        {
            return await _userManager.FindByEmailAsync(email) != null;
        }

    }
}
