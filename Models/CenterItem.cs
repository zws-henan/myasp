using System;

namespace myasp.Models
{
    public class CenterItem
    {
        public int ArticleId { get; set; }

        public int CommentId { get; set; }

        public string Title { get; set; }

        public string Content { get; set; }

        public DateTime? ArticleCreateTime { get; set; }

        public int ReadCount { get; set; }

        public int LikesCount { get; set; }

        public bool IsLiked { get; set; }

        public string AuthorAccount { get; set; }

        public int AuthorUserId { get; set; }

        public string MyCommentContent { get; set; }

        public DateTime? ActionTime { get; set; }

        public string AuthorDisplay
        {
            get { return AuthorUserId == 0 ? "系统发布" : (string.IsNullOrWhiteSpace(AuthorAccount) ? "用户已注销" : AuthorAccount); }
        }
    }

    public class UserCenterCounts
    {
        public int PublishCount { get; set; }

        public int LikeCount { get; set; }

        public int CommentCount { get; set; }
    }
}
