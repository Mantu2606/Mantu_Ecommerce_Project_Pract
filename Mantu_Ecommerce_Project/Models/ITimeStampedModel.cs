namespace Mantu_Ecommerce_Project.Models
{
    public interface ITimeStampedModel
    {
        DateTime CreatedAt {  get; set; } 
        DateTime LastModified { get; set; }
    }
}
