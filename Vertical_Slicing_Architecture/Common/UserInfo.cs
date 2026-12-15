namespace Vertical_Slicing_Architecture.Common
{
    namespace Vertical_Slicing_Architecture.Common
    {
        public class UserInfo
        {
            public Guid? Id { get; init; }

            public string? Role { get; init; }

            public bool IsAuthenticated =>
                Id.HasValue && Id.Value != Guid.Empty;
        }
    }
}
