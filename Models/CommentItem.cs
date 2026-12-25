using System;
using System.Collections.Generic;

namespace myasp.Models
{
    public class CommentItem
    {
        public int Id { get; set; }

        public int ArticleId { get; set; }

        public int UserId { get; set; }

        public string Account { get; set; }

        public string AvatarUrl { get; set; }

        public string Content { get; set; }

        public DateTime? CreateTime { get; set; }

        public bool IsArticleAuthor { get; set; }

        public bool CanDelete { get; set; }

        public string AuthorDisplay
        {
            get { return UserId == 0 ? "系统发布" : (string.IsNullOrWhiteSpace(Account) ? "用户已注销" : Account); }
        }

        public List<ReplyItem> Replies { get; set; } = new List<ReplyItem>();
    }
}
