using FluentNHibernate.Mapping;
using Zephyr.Auth.Example.Domain.Users.Entities;

namespace Zephyr.Auth.Example.Infra.Users.Mappings;

public class UsersMap : ClassMap<User>
{
    public UsersMap()
    {
        Table("Users");

        Id(x => x.Id).GeneratedBy.GuidComb();
        Map(x => x.Email).Not.Nullable();
        Map(x => x.Username).Not.Nullable();
        Map(x => x.Password).Not.Nullable();
        Map(x => x.IsActive).Not.Nullable();
    }
}
