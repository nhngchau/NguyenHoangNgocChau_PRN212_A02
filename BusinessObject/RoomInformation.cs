using System; // Add this
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject
{
    [Table("RoomInformation")]
    public class RoomInformation
    {
        [Key]
        public int RoomID { get; set; }

        [Required]
        [MaxLength(50)] 
        public string RoomNumber { get; set; } = string.Empty;

        [MaxLength(220)] 
        public string? RoomDetailDescription { get; set; }

        public int? RoomMaxCapacity { get; set; }

        [ForeignKey("RoomType")]
        public int RoomTypeID { get; set; }

     
        public byte? RoomStatus { get; set; }

        [Column(TypeName = "money")]
        public decimal? RoomPricePerDay { get; set; }
      

        public virtual RoomType? RoomType { get; set; }
        public virtual ICollection<BookingDetail>? BookingDetails { get; set; }

        public RoomInformation()
        {
            BookingDetails = new HashSet<BookingDetail>();
        }
    }
}