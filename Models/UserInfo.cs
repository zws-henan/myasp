using System;

namespace myasp.Models
{
    public class UserInfo
    {
        public int Id { get; set; }

        public string Account { get; set; }

        public string PasswordHash { get; set; }

        public string ImageUrl { get; set; }

        public int Validate { get; set; }

        public int LoginCount { get; set; }

        public DateTime? CreateTime { get; set; }

        public int Manager { get; set; }

        public bool IsApproved
        {
            get { return Validate == 1; }
        }

        public bool IsManager
        {
            get { return Manager == 1; }
        }
    }
}
