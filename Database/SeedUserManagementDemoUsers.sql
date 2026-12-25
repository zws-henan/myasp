-- 用户管理页演示账号（6 个，统一密码 123456，MD5 存储；可重复执行，账号存在则跳过）
-- 普通用户：王晓明(已审核)、李思雨(已审核)、陈宇航(待审核)、赵一诺(待审核)
-- 管理员：教研管理员、运营管理员（禁删）
INSERT INTO users (
    account, pwd, birthday, address, sex, img_url,
    phone, qq, email, validate, login_count,
    last_login_time, create_time, manager
)
SELECT
    t.account, t.pwd, t.birthday, t.address, t.sex, t.img_url,
    t.phone, t.qq, t.email, t.validate, t.login_count,
    t.last_login_time, t.create_time, t.manager
FROM (
    SELECT '王晓明' AS account, 'e10adc3949ba59abbe56e057f20f883e' AS pwd,
           '2003-03-15' AS birthday, '河南省 洛阳市 洛龙区' AS address, 0 AS sex, '/images/50.jpg' AS img_url,
           '13800001001' AS phone, '10001001' AS qq, 'wangxiaoming@example.com' AS email,
           1 AS validate, 28 AS login_count,
           DATE_SUB(NOW(), INTERVAL 2 HOUR) AS last_login_time,
           DATE_SUB(NOW(), INTERVAL 30 DAY) AS create_time, 0 AS manager
    UNION ALL
    SELECT '李思雨', 'e10adc3949ba59abbe56e057f20f883e',
           '2004-07-21', '河南省 郑州市 金水区', 1, 'images/avatar-default.gif',
           '13900001002', '10001002', 'lisiyu@example.com',
           1, 45,
           DATE_SUB(NOW(), INTERVAL 15 MINUTE),
           DATE_SUB(NOW(), INTERVAL 20 DAY), 0
    UNION ALL
    SELECT '陈宇航', 'e10adc3949ba59abbe56e057f20f883e',
           '2005-01-09', '河南省 开封市 龙亭区', 0, 'images/avatar-default.gif',
           '13700001003', '10001003', 'chenyuhang@example.com',
           0, 0, NULL,
           DATE_SUB(NOW(), INTERVAL 2 DAY), 0
    UNION ALL
    SELECT '赵一诺', 'e10adc3949ba59abbe56e057f20f883e',
           '2004-11-28', '河南省 新乡市 红旗区', 1, '/images/50.jpg',
           '13600001004', '10001004', 'zhaoyinuo@example.com',
           0, 0, NULL,
           DATE_SUB(NOW(), INTERVAL 1 DAY), 0
    UNION ALL
    SELECT '教研管理员', 'e10adc3949ba59abbe56e057f20f883e',
           '1995-05-12', '河南省 洛阳市 涧西区', 0, '/images/50.jpg',
           '13500001005', '10001005', 'jiaoyan.admin@example.com',
           1, 8,
           DATE_SUB(NOW(), INTERVAL 40 MINUTE),
           DATE_SUB(NOW(), INTERVAL 60 DAY), 1
    UNION ALL
    SELECT '运营管理员', 'e10adc3949ba59abbe56e057f20f883e',
           '1994-09-03', '河南省 郑州市 中原区', 1, 'images/avatar-default.gif',
           '13400001006', '10001006', 'yunying.admin@example.com',
           1, 3,
           DATE_SUB(NOW(), INTERVAL 3 HOUR),
           DATE_SUB(NOW(), INTERVAL 50 DAY), 1
) t
WHERE NOT EXISTS (
    SELECT 1 FROM users u WHERE u.account = t.account
);
