namespace Core.Entities
{
    public class Owner : EntityBase
    {
        public string Name{ get; set; } = string.Empty;
        public string JobTitle{ get; set; } = string.Empty;
        public string AvatarUrl{ get; set; } = string.Empty;
        public Guid? AdressId { get; set; }   // Nullable FK
        public Address? Adress { get; set; }

    }
}
