using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsViews.Models
{
    public class NotificationDto
    {
        public long id { get; set; }
        public string userId { get; set; }
        public string title { get; set; }
        public string message { get; set; }
        public bool read { get; set; }
        public DateTime createdAt { get; set; }
    }
}
