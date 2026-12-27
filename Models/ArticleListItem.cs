using System;

namespace myasp.Models
{
    public class ArticleListItem
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Category { get; set; }

        public string Content { get; set; }

        public DateTime? CreateTime { get; set; }

        public int ReadCount { get; set; }

        public int UserId { get; set; }

        public string AuthorAccount { get; set; }

        public string AuthorAvatarUrl { get; set; }

        public int CommentCount { get; set; }

        public int LikesCount { get; set; }

        public bool IsLiked { get; set; }

        public string AuthorDisplay
        {
            get
            {
                if (UserId == 0)
                {
                    return "系统发布";
                }

                return string.IsNullOrWhiteSpace(AuthorAccount) ? "用户已注销" : AuthorAccount;
            }
        }
    }

    public class SiteStats
    {
        public int ArticleCount { get; set; }

        public int UserCount { get; set; }

        public int CommentCount { get; set; }

        public int LikeCount { get; set; }
    }
}
