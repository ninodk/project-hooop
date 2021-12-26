using FluentValidation;
using System;

namespace Hooop.Shared.User
{
    public static class UserDTO
    {
        public class Index
        {
            public string UserId { get; set; }
            public string Picture { get; set; }
            public string Email { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Username { get; set; }
            public string Status { get; set; }
            public string Role { get; set; }
        }
        public class Detail : Index
        {
            public string ProfileImage { get; set; }
            public string Phonenumber { get; set; }
            public DateTime DateOfBirth { get; set; }
            //User metadata
            public string BannerImage { get; set; }
            public string Bio { get; set; }
            public string City { get; set; }
            public string Street { get; set; }
            public string Postalcode { get; set; }
            public string Province { get; set; }
            public string Country { get; set; }
        }
        public class Mutate
        {
            public string ProfilePic { get; set; }
            public string BannerImage { get; set; }
            public string Username { get; set; }
            public string Firstname { get; set; }
            public string Lastname { get; set; }
            public string Bio { get; set; }
            public string Email { get; set; }
            public string Password { get; set; }
            public string Phonenumber { get; set; }
            public string Role { get; set; }
            public DateTime DateOfBirth { get; set; }
            public string City { get; set; }
            public string Street { get; set; }
            public string Postalcode { get; set; }
            public string Province { get; set; }
            public string Country { get; set; }

            public class Validator : AbstractValidator<Mutate>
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
