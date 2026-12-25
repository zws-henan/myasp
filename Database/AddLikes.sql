-- 点赞功能数据库变更脚本（可重复执行，不影响已有数据）
-- 1. article 表增加 likes 计数字段
SET @likes_column_exists := (
    SELECT COUNT(*)
    FROM information_schema.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'article' AND COLUMN_NAME = 'likes'
);

SET @add_column_sql := IF(
    @likes_column_exists = 0,
    'ALTER TABLE article ADD COLUMN `likes` INT NOT NULL DEFAULT 0 COMMENT ''点赞数'' AFTER read_count',
    'SET @likes_noop = 1'
);

PREPARE add_column_stmt FROM @add_column_sql;
EXECUTE add_column_stmt;
DEALLOCATE PREPARE add_column_stmt;

-- 2. 新建 likes 点赞记录表（字段参考 comment 表，content 改为无文本）
CREATE TABLE IF NOT EXISTS `likes` (
  `id` int NOT NULL AUTO_INCREMENT,
  `user_id` int DEFAULT NULL COMMENT '点赞人id',
  `article_id` int DEFAULT NULL COMMENT '文章id',
  `create_time` datetime DEFAULT NULL COMMENT '点赞时间',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uk_likes_user_article` (`user_id`, `article_id`),
  KEY `idx_likes_article_id` (`article_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='文章点赞记录表';
