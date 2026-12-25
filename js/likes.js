(function ($) {
    var toastTimer = null;

    function showLikeToast(message) {
        var $toast = $('#likeToast');
        if ($toast.length === 0) {
            $toast = $('<div class="like-toast" id="likeToast" role="status"></div>').appendTo('body');
        }

        $toast.text(message).addClass('show');
        clearTimeout(toastTimer);
        toastTimer = setTimeout(function () {
            $toast.removeClass('show');
        }, 2600);
    }

    $(document).on('click', '.js-like-btn', function (e) {
        e.preventDefault();
        e.stopPropagation();

        var articleId = String($(this).attr('data-article-id') || '');
        if (!articleId || articleId === '0') {
            showLikeToast('日志参数无效，无法点赞。');
            return;
        }

        var $buttons = $('.js-like-btn').filter(function () {
            return String($(this).attr('data-article-id')) === articleId;
        });
        if ($buttons.data('likeLoading')) {
            return;
        }

        $buttons.data('likeLoading', true).prop('disabled', true).addClass('is-loading');
        $.ajax({
            url: 'Handlers/ToggleLike.ashx',
            type: 'POST',
            dataType: 'json',
            data: { articleId: articleId },
            beforeSend: function (xhr) {
                xhr.setRequestHeader('X-Requested-With', 'XMLHttpRequest');
            }
        }).done(function (res) {
            if (res && res.success) {
                var liked = res.isLiked === true;
                $buttons.toggleClass('liked', liked);
                $buttons.find('.like-label').text(liked ? '已点赞' : '点赞');
                $buttons.find('.like-count').text(res.likesCount);
                $(document).trigger('like:changed', [res, articleId]);
            } else {
                showLikeToast((res && res.message) || '点赞操作失败，请稍后重试。');
            }
        }).fail(function (xhr) {
            var msg = '网络异常，点赞未完成，请检查连接后重试。';
            if (xhr.responseJSON && xhr.responseJSON.message) {
                msg = xhr.responseJSON.message;
            }
            showLikeToast(msg);
        }).always(function () {
            $buttons.data('likeLoading', false).prop('disabled', false).removeClass('is-loading');
        });
    });
}(jQuery));
