using MaskChat.Src.Application.Shared.Helper;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace MaskChat.Src.Application.Shared.Type
{
    public class BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = TimerHelper.Utc7Now;
        public DateTime UpdatedAt { get; set; }
    }
}