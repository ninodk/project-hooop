namespace Hooop.Shared.User
{
    public static class UserRequest
    {
        public class GetIndex
        {
            
        }
        public class Create
        {
            public UserDTO.Create User { get; set; }
        }
    }
}
