public interface ILoginService
{
    public Task<LoginResponseDto> LoginAsync(LoginDto dto);
}