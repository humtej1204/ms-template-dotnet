namespace HaruTestApi.Customer.Domain
{
    public class CustomerModel
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Lastname { get; set; }
        public required string Email { get; set; }
        public required DateOnly DateOfBirth { get; set; }
    }
}
