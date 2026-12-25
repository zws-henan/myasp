using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net;
using System.Web;
using System.Web.Script.Serialization;

namespace myasp.Services
{
    public class WeatherInfo
    {
        public bool IsAvailable { get; set; }

        public string City { get; set; }

        public string WeatherText { get; set; }

        public string TemperatureText { get; set; }

        public string DateText { get; set; }

        public string UpdateTimeText { get; set; }

        public string Message { get; set; }
    }

    public static class WeatherService
    {
        public static WeatherInfo GetWeather()
        {
            string city = ConfigurationManager.AppSettings["WeatherCity"];
            if (string.IsNullOrWhiteSpace(city))
            {
                city = "洛阳";
            }

            string cacheKey = "AMap_Weather_" + city;
            var cached = HttpRuntime.Cache[cacheKey] as WeatherInfo;
            if (cached != null)
            {
                return cached;
            }

            string key = (ConfigurationManager.AppSettings["AmapWebServiceKey"] ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(key))
            {
                return Unavailable(city, "尚未配置高德 Web 服务 Key");
            }

            try
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                string url = "https://restapi.amap.com/v3/weather/weatherInfo?extensions=base&city=" +
                             Uri.EscapeDataString(city) + "&key=" + Uri.EscapeDataString(key);

                var request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "GET";
                request.Timeout = 6000;
                request.ReadWriteTimeout = 6000;
                request.UserAgent = "Mozilla/5.0 ASP.NET Weather";

                string json;
                using (var response = (HttpWebResponse)request.GetResponse())
                using (var stream = response.GetResponseStream())
                using (var reader = new StreamReader(stream))
                {
                    json = reader.ReadToEnd();
                }

                var data = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(json);
                if (data == null || Convert.ToString(data["status"]) != "1")
                {
                    string info = data != null && data.ContainsKey("info") ? Convert.ToString(data["info"]) : "接口返回异常";
                    return Unavailable(city, "高德天气查询失败：" + info);
                }

                Dictionary<string, object> live = null;
                var lives = data["lives"] as IEnumerable;
                if (lives != null)
                {
                    foreach (object item in lives)
                    {
                        live = item as Dictionary<string, object>;
                        if (live != null)
                        {
                            break;
                        }
                    }
                }

                if (live == null)
                {
                    return Unavailable(city, "未获取到该城市的实况天气");
                }

                string reportTime = ValueOf(live, "reporttime");
                DateTime parsedTime;
                string dateText = reportTime;
                string updateText = string.Empty;
                if (DateTime.TryParse(reportTime, out parsedTime))
                {
                    dateText = parsedTime.ToString("yyyy年MM月dd日");
                    updateText = "数据更新于 " + parsedTime.ToString("HH:mm");
                }

                var result = new WeatherInfo
                {
                    IsAvailable = true,
                    City = ValueOf(live, "city"),
                    WeatherText = ValueOf(live, "weather"),
                    TemperatureText = ValueOf(live, "temperature") + "℃",
                    DateText = dateText,
                    UpdateTimeText = updateText
                };
                if (string.IsNullOrWhiteSpace(result.City))
                {
                    result.City = city;
                }

                HttpRuntime.Cache.Insert(cacheKey, result, null, DateTime.Now.AddMinutes(30), TimeSpan.Zero);
                return result;
            }
            catch
            {
                return Unavailable(city, "天气服务暂时连接失败，请稍后刷新");
            }
        }

        private static string ValueOf(Dictionary<string, object> source, string key)
        {
            return source.ContainsKey(key) && source[key] != null ? Convert.ToString(source[key]) : string.Empty;
        }

        private static WeatherInfo Unavailable(string city, string message)
        {
            return new WeatherInfo
            {
                IsAvailable = false,
                City = city,
                WeatherText = "暂不可用",
                TemperatureText = "--",
                DateText = DateTime.Now.ToString("yyyy年MM月dd日"),
                Message = message
            };
        }
    }
}
