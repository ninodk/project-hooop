namespace Hooop.Shared.User
{
    public static class UserRequest
    {
        public class GetIndex
        {
            
        }
        public class Create
        {
            public UserDTO.Mutate User { get; set; }
        }
    }
}
