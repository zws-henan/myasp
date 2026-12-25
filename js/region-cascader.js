(function (global) {
    'use strict';

    function stripBySuffix(name, suffixes) {
        var text = (name || '').trim();
        for (var i = 0; i < suffixes.length; i++) {
            var suffix = suffixes[i];
            if (text.length > suffix.length && text.slice(-suffix.length) === suffix) {
                return text.slice(0, text.length - suffix.length);
            }
        }
        return text;
    }

    function shortProvince(name) {
        return stripBySuffix(name, ['维吾尔自治区', '壮族自治区', '回族自治区', '特别行政区', '自治区', '省', '市']);
    }

    function shortCity(name) {
        return stripBySuffix(name, ['地区', '自治州', '盟', '市']);
    }

    function shortDistrict(name) {
        return stripBySuffix(name, ['区', '县', '市', '旗']);
    }

    function prefixMatch(text, candidates) {
        if (!text) {
            return null;
        }

        var best = null;
        var bestLength = 0;
        for (var i = 0; i < candidates.length; i++) {
            var candidate = candidates[i];
            for (var j = 0; j < candidate.keys.length; j++) {
                var key = candidate.keys[j];
                if (key && key.length > bestLength && text.indexOf(key) === 0) {
                    best = candidate;
                    bestLength = key.length;
                }
            }
        }
        return best ? { item: best.item, length: bestLength } : null;
    }

    global.RegionCascader = {
        init: function (opts) {
            var $p = $(opts.provinceSelector);
            var $c = $(opts.citySelector);
            var $d = $(opts.districtSelector);
            var $tip = $(opts.tipSelector);
            var provinces = global.CHINA_AREA_DATA || [];
            var municipalityCodes = ['110000', '120000', '310000', '500000'];
            var initial = opts.initial || {};

            function findByValue(items, value) {
                for (var i = 0; i < items.length; i++) {
                    if (items[i].name === value) {
                        return items[i];
                    }
                }
                return null;
            }

            function fillSelect($select, items, placeholder) {
                $select.empty();
                $select.append($('<option></option>').val('').text(placeholder));
                for (var i = 0; i < items.length; i++) {
                    var option = $('<option></option>').val(items[i].name).text(items[i].name);
                    option.attr('data-code', items[i].code || '');
                    $select.append(option);
                }
            }

            function currentProvince() {
                return findByValue(provinces, $p.val());
            }

            function currentCity() {
                var p = currentProvince();
                return p ? findByValue(p.cities, $c.val()) : null;
            }

            function fillCities(province, selectedCityName) {
                var cities = province ? province.cities : [];
                fillSelect($c, cities, '请选择城市');
                if (selectedCityName) {
                    $c.val(selectedCityName);
                }
            }

            function fillDistricts(city, selectedDistrictName) {
                var districts = city ? city.districts : [];
                fillSelect($d, districts, '请选择区县');
                if (selectedDistrictName) {
                    $d.val(selectedDistrictName);
                }
            }

            fillSelect($p, provinces, '请选择省份');

            $p.on('change', function () {
                var p = currentProvince();
                fillCities(p, '');
                fillDistricts(null, '');
                $tip.removeClass('is-warning').text('');
            });

            $c.on('change', function () {
                fillDistricts(currentCity(), '');
                $tip.removeClass('is-warning').text('');
            });

            if (initial.fromPostback) {
                var pp = findByValue(provinces, initial.province || '');
                $p.val(pp ? pp.name : '');
                fillCities(pp, initial.city || '');
                fillDistricts(currentCity(), initial.district || '');
                if (!$p.val() || !$c.val() || !$d.val()) {
                    $tip.addClass('is-warning').text('请确认省、市、区县三项均已正确选择。');
                }
                return;
            }

            var address = (initial.address || '').trim();
            var compact = address.replace(/[\s,，、;；\-_/]/g, '');
            var pCandidates = provinces.map(function (p) {
                return { item: p, keys: [p.name, shortProvince(p.name)] };
            });
            var pMatch = prefixMatch(compact, pCandidates);
            var province = pMatch ? pMatch.item : null;

            if (!province) {
                $tip.addClass('is-warning').text(address ? '未能自动识别原地址“' + address + '”，请手动选择省、市、区县。' : '请选择省、市、区县。');
                return;
            }

            $p.val(province.name);
            fillCities(province, '');
            var rest = compact.substring(pMatch.length);
            var city = null;

            if (municipalityCodes.indexOf(province.code) !== -1) {
                city = province.cities.length ? province.cities[0] : null;
                if (city) {
                    $c.val(city.name);
                    var cityPrefix = prefixMatch(rest, [{ item: city, keys: [city.name, shortCity(city.name)] }]);
                    if (cityPrefix) {
                        rest = rest.substring(cityPrefix.length);
                    }
                    fillDistricts(city, '');
                }
            } else {
                var cityCandidates = province.cities.map(function (c) {
                    return { item: c, keys: [c.name, shortCity(c.name)] };
                });
                var cMatch = prefixMatch(rest, cityCandidates);
                if (cMatch) {
                    city = cMatch.item;
                    $c.val(city.name);
                    rest = rest.substring(cMatch.length);
                    fillDistricts(city, '');
                } else {
                    fillDistricts(null, '');
                }
            }

            var districtSelected = false;
            if (city && rest) {
                var dCandidates = city.districts.map(function (d) {
                    return { item: d, keys: [d.name, shortDistrict(d.name)] };
                });
                var dMatch = prefixMatch(rest, dCandidates);
                if (dMatch) {
                    $d.val(dMatch.item.name);
                    districtSelected = $d.val() === dMatch.item.name;
                }
            }

            if (districtSelected) {
                $tip.removeClass('is-warning').text('已自动识别原地址并默认选中省、市、区县。');
            } else {
                $tip.addClass('is-warning').text('原地址为“' + address + '”，已自动匹配可识别的省、市；原地址未包含区县，请补选区县后保存。');
            }
        }
    };
}(window));
