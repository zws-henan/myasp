-- ============================================================
-- 课程大作业规范化整改：article 增加分类字段 + 补齐物理外键约束
-- 说明：保留全部现有测试数据，不修改原有标题、正文、作者、时间与计数
-- ============================================================
USE `articlesystem`;
SET NAMES utf8mb4;

-- 1. article 新增分类字段
ALTER TABLE `article`
    ADD COLUMN `category` varchar(50) NOT NULL DEFAULT '技术编程' COMMENT '日志分类' AFTER `title`;

-- 2. 现有文章按标题关键词归入分类（仅填充新增的 category 字段）
UPDATE `article` SET `category` = CASE
    WHEN `title` IN ('怎么发布或修改日志？', '为什么提示账号未审核？', '删除日志会删掉评论吗？') OR `title` LIKE '%登录%' THEN '系统帮助'
    WHEN `title` LIKE '%MySQL%' OR `title` LIKE '%ASP.NET%' OR `title` LIKE '%大模型%' OR `title` LIKE '%量子%'
         OR `title` LIKE '%6G%' OR `title` LIKE '%人工智能%' OR `title` LIKE '%数字人民币%' OR `title` LIKE '%充电桩%' THEN '技术编程'
    WHEN `title` LIKE '%高校%' OR `title` LIKE '%双减%' OR `title` LIKE '%教育%' OR `title` LIKE '%专业%'
         OR `title` LIKE '%课后%' OR `title` LIKE '%人才%' THEN '校园学习'
    WHEN `title` LIKE '%球%' OR `title` LIKE '%马拉松%' OR `title` LIKE '%运动%' OR `title` LIKE '%电影%'
         OR `title` LIKE '%音乐%' OR `title` LIKE '%博物馆%' OR `title` LIKE '%饮食%' OR `title` LIKE '%健康%'
         OR `title` LIKE '%心理%' OR `title` LIKE '%流感%' THEN '文体生活'
    ELSE '新闻资讯'
END;

-- 3. 添加 4 组物理外键（外键关联列已确认无孤儿数据；CASCADE 与代码中的显式级联清理保持一致）
ALTER TABLE `comment`
    ADD CONSTRAINT `fk_comment_article` FOREIGN KEY (`article_id`) REFERENCES `article` (`id`) ON DELETE CASCADE ON UPDATE CASCADE;

ALTER TABLE `reply`
    ADD CONSTRAINT `fk_reply_comment` FOREIGN KEY (`comment_id`) REFERENCES `comment` (`id`) ON DELETE CASCADE ON UPDATE CASCADE;

ALTER TABLE `likes`
    ADD CONSTRAINT `fk_likes_user` FOREIGN KEY (`user_id`) REFERENCES `users` (`id`) ON DELETE CASCADE ON UPDATE CASCADE;

ALTER TABLE `likes`
    ADD CONSTRAINT `fk_likes_article` FOREIGN KEY (`article_id`) REFERENCES `article` (`id`) ON DELETE CASCADE ON UPDATE CASCADE;
