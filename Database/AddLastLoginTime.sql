-- 为用户表增加最后登录时间列（可重复执行）
SET @col_exists := (
    SELECT COUNT(1)
    FROM information_schema.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
      AND TABLE_NAME = 'users'
      AND COLUMN_NAME = 'last_login_time'
);
SET @ddl := IF(
    @col_exists = 0,
    'ALTER TABLE users ADD COLUMN last_login_time DATETIME NULL COMMENT ''最后登录时间'' AFTER login_count',
    'SELECT 1'
);
PREPARE stmt FROM @ddl;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;
