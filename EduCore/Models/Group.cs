using System;
using System.Collections.Generic;
using System.Text;

namespace EduCore.Models
{
    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int? TeacherId { get; set; }
        public Teacher Teacher { get; set; }
    }
}
