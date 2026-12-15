namespace Vertical_Slicing_Architecture.Features.AuthenticationManagment    .SignUp
{
    public class SignUpUserResponse
    {
        public Guid userId { get; set; }
        public bool RequiredEmailVerification { get; set; }
    }
}
