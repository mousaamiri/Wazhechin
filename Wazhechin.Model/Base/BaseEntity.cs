using System.ComponentModel.DataAnnotations;

namespace Wazhechin.Model.Base
{
    public class BaseEntity
    {
        [Key]
        public int Id { get; set; }
        protected BaseEntity()
        {
        }

        protected BaseEntity(int id)
        {
            Id = id;
        }
    }
}
