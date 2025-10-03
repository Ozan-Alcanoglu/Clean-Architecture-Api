using System.ComponentModel.DataAnnotations;

namespace BackendServiceHub.Models
{
    public class BaseEntity<T> where T : class
    {
        [Key]
        public int Id { get; set; }
    }
}