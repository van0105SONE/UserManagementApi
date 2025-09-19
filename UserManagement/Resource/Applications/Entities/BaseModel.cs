namespace UserManagement.Resource.Applications.Entities
{
    public class BaseModel
    {
       public Guid Id { get; set; }
       public String CreateBy { get; set; }
      
       public DateTime CreateDate { get; set; }
       
       public String UpdateBy { get; set; }
       
       public DateTime UpdateDate { get; set; }
    }
}
