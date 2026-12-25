using System;

namespace myasp.Models
{
    public class ReplyItem
    {
        public int Id { get; set; }

        public int CommentId { get; set; }

        public int UserId { get; set; }

        public string Account { get; set; }

        public string Content { get; set; }

        public DateTime? CreateTime { get; set; }

        public bool CanDelete { get; set; }

        public string AuthorDisplay
        {
            get { return UserId == 0 ? "系统发布" : (string.IsNullOrWhiteSpace(Account) ? "用户已注销" : Account); }
        }
    }
}
