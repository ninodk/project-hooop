using FluentValidation;

namespace Hooop.Shared.User
{
    public static class UserDTO
    {
        public class Index
        {
            public int UserId { get; set; }
            public string Email { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Status { get; set; }
            public string Role { get; set; }
        }
        public class Detail : Index
        {

        }
        public class Create
        {
            public string Firstname { get; set; }
            public string Lastname { get; set; }
            public string Email { get; set; }
            public string Password { get; set; }
            public class Validator : AbstractValidator<Create>
            {
                public Validator()
                {
                    RuleFor(x => x.Firstname).NotEmpty().Length(1, 100);
                    RuleFor(x => x.Lastname).NotEmpty().Length(1, 100);
                    RuleFor(x => x.Email).NotEmpty().EmailAddress();
                    RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
                }
            }
        }
    }
}
