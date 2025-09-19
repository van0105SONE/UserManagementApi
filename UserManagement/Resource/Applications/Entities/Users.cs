namespace UserManagement.Resource.Applications.Entities
{
    public class Users : BaseModel
    {
        public  String FirstName { get; set; }
        public  String LastName { get; set; }
        public  String Username { get; set; }
        
        public  String PasswordHash { get; set; }
        public  String PhoneNumber { get; set; }
        
        public String Email { get; set; }
        
    }
}
