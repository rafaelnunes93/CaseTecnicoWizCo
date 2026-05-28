using Abp.Domain.Entities;
using Wiz.Domain.UserAggregate.Enums;
using Wiz.Domain.UserAggregate.ValueObjects;
using System.Text.Json.Serialization;
using IAggregateRoot = Wiz.Domain.SeedWork.IAggregateRoot;

namespace Wiz.Domain.UserAggregate
{
    public class User : Entity, IAggregateRoot
    {
        public User()
        {

        }

        public User(string name, string email, string password, TypeUser typeUser, bool active)
        {
            Name = name;
            Email = new Email(email);
            Password = new Password(password);
            TypeUser = typeUser;
            Active = active;
        }

        public string Name { get; set; }
        public Email Email { get; set; }
        [JsonIgnore]
        public Password Password { get; set; }
        public TypeUser TypeUser { get; set; }
        public bool Active { get; set; }

        public static User CreateByAdmin(string name, string email, string password, TypeUser typeUser, bool active)
        {
            return new User(name, email, password, typeUser, active);
        }

        public static User CreateByPublic(string name, string email, string password)
        {
            return new User(name, email, password, TypeUser.User, true);
        }
    }
}
