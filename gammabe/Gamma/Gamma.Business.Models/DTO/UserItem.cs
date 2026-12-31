using System;

namespace Gamma.Business.Models.DTO
{
    public class UserItem
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string FirstName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string UserTypeName { get; set; }
        public string StatusName { get; set; }
    }
}
