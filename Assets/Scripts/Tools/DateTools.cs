using System;
#pragma warning disable CS0618 // 类型或成员已过时
using static System.TimeZone;

#pragma warning restore CS0618 // 类型或成员已过时

namespace XiaoBei.Tools {


    public class DateTools {

        /// <summary>
        /// 时间戳起点
        /// </summary>
        private static DateTime originTime = new(1970, 1, 1);

        /// <summary>
        /// 2024-05-25 21:39:52
        /// </summary>
        public static string yyyy_MM_dd_HH_mm_ss = "yyyy-MM-dd HH:mm:ss";

        /// <summary>
        /// 获取当前本地时间戳  13位 毫秒
        /// </summary>
        /// <returns></returns>
        public static long GetCurrentTimeUnix() {
            TimeSpan cha = DateTime.Now - CurrentTimeZone.ToLocalTime(originTime);
            long t = (long)cha.TotalMilliseconds;
            return t;
        }

        /// <summary>
        /// 获取当前时间戳 10位 秒
        /// </summary>
        /// <returns></returns>
        public static long GetCurrentTimeSeconds() {
            TimeSpan cha = DateTime.Now - CurrentTimeZone.ToLocalTime(originTime);
            long t = (long)cha.TotalSeconds;
            return t;
        }

        /// <summary>
        /// 获取指定时间戳
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public static long GetTimestamp(DateTime dateTime) {
            TimeSpan cha = dateTime - CurrentTimeZone.ToLocalTime(originTime);
            long t = (long)cha.TotalSeconds;
            return t;
        }

        /// <summary>
        /// 获取当前UTC0时间戳
        /// 以秒为单位（临时的，以后使用服务器时间）
        /// </summary>
        /// <returns>返回秒数</returns>
        public static int GetUTC0TimeStamp() {
            return (int)Math.Floor((DateTime.UtcNow - originTime).TotalSeconds);
        }

        /// <summary>
        /// 当天0点的时时间戳
        /// </summary>
        /// <returns></returns>
        public static long GetTodaySeconds() {
            TimeSpan cha = DateTime.Today - CurrentTimeZone.ToLocalTime(originTime);
            long t = (long)cha.TotalSeconds;
            return t;
        }

        /// <summary>
        /// 获取当天前后offset天的0点时间戳(单位秒)
        /// </summary>
        public static long GetTodaySeconds(int offset) {
            TimeSpan cha = DateTime.Today.AddDays(offset) - CurrentTimeZone.ToLocalTime(originTime);
            long t = (long)cha.TotalSeconds;
            return t;
        }

        /// <summary>
        /// 获取本周周一0点的时间戳
        /// </summary>
        /// <returns></returns>
        public static long GetMonDaySeconds() {
            TimeSpan cha = GetWeekFirstDay() - CurrentTimeZone.ToLocalTime(originTime);
            long t = (long)cha.TotalSeconds;
            return t;
        }

        /// <summary>
        /// 获取本周的第一天    周一为第一天
        /// </summary>
        /// <returns></returns>
        public static DateTime GetWeekFirstDay() {
            //获取当前日期的星期    周日是0   周一是1
            int weeknow = Convert.ToInt32(DateTime.Today.DayOfWeek);
            weeknow = weeknow == 0 ? 7 - 1 : weeknow - 1; //如果今天是周日  获取往前推六天的日期
            int daydiff = -1 * weeknow; //得到往前推的天数
            DateTime FirstDay = DateTime.Today.AddDays(daydiff); //获取往前推的日期
            return FirstDay;
        }

        /// <summary>
        /// 获取本周的最后一天 周日为最后一天
        /// </summary>
        /// <returns></returns>
        public static DateTime GetWeekLastDay() {
            int lastWeekDay = Convert.ToInt32(DateTime.Today.DayOfWeek); //获取当前日期的星期
            lastWeekDay = lastWeekDay == 0 ? 7 - lastWeekDay : lastWeekDay; //往后推算日期
            int lastWeekDiff = 7 - lastWeekDay; //得到往后推算日期的天数
            DateTime LastDay = DateTime.Today.AddDays(lastWeekDiff);
            return LastDay;
        }

        /// <summary>
        /// 获取下周一
        /// </summary>
        /// <returns></returns>
        public static DateTime GetNextWeekMonDay() {
            int lastWeekDay = Convert.ToInt32(DateTime.Today.DayOfWeek); //获取当前日期的星期
            lastWeekDay = lastWeekDay == 0 ? 7 - lastWeekDay : lastWeekDay; //往后推算日期
            int lastWeekDiff = 7 - lastWeekDay + 1; //得到往后推算日期的天数
            DateTime LastDay = DateTime.Today.AddDays(lastWeekDiff);
            return LastDay;
        }

        /// <summary>
        /// 时间戳转换为本地时间对象
        /// </summary>
        /// <returns></returns>
        public static DateTime GetUnixDateTime(long unix) {
            //long unix = 1500863191;
            DateTime dtStart = CurrentTimeZone.ToLocalTime(originTime);
            DateTime newTime = dtStart.AddMilliseconds(unix);
            return newTime;
        }

        public static string SecondFormatHhMmSs2(long second) {
            string str = "";
            long hour = second / 3600;
            long min = second % 3600 / 60;
            long sec = second % 60;
            if (hour < 10) {
                str += "0" + hour.ToString();
            } else {
                str += hour.ToString();
            }

            str += "h ";
            if (min < 10) {
                str += "0" + min.ToString();
            } else {
                str += min.ToString();
            }

            str += "m ";
            if (sec < 10) {
                str += "0" + sec.ToString();
            } else {
                str += sec.ToString();
            }

            str += "s";
            return str;
        }

        public static string SecondFormatDdHhMm(long second) {
            string str = "";
            long day = second / 86400;
            long hour = second % 86400 / 3600;
            long min = second % 86400 % 3600 / 60;
            if (day < 10) {
                str += "0" + day.ToString();
            } else {
                str += day.ToString();
            }

            str += ":";
            if (hour < 10) {
                str += "0" + hour.ToString();
            } else {
                str += hour.ToString();
            }

            str += ":";
            if (min < 10) {
                str += "0" + min.ToString();
            } else {
                str += min.ToString();
            }

            return str;
        }

        public static string SecondFormatHhMmSs(long second) {
            string str = "";
            long hour = second / 3600;
            long min = second % 3600 / 60;
            long sec = second % 60;
            if (hour < 10) {
                str += "0" + hour.ToString();
            } else {
                str += hour.ToString();
            }

            str += ":";
            if (min < 10) {
                str += "0" + min.ToString();
            } else {
                str += min.ToString();
            }

            str += ":";
            if (sec < 10) {
                str += "0" + sec.ToString();
            } else {
                str += sec.ToString();
            }

            return str;
        }

        public static string SecondFormatMmSs(long second) {
            string str = "";
            long min = second / 60;
            long sec = second % 60;
            if (min < 10) {
                str += "0" + min.ToString();
            } else {
                str += min.ToString();
            }

            str += ":";
            if (sec < 10) {
                str += "0" + sec.ToString();
            } else {
                str += sec.ToString();
            }

            return str;
        }

        public static string SecondFormatDdHhMmSs(long second) {
            string str = "";
            long day = second / 86400;
            long hour = second % 86400 / 3600;
            long min = second % 86400 % 3600 / 60;
            long sec = second % 60;
            if (day < 10) {
                str += "0" + day.ToString();
            } else {
                str += day.ToString();
            }

            str += "d ";
            if (hour < 10) {
                str += "0" + hour.ToString();
            } else {
                str += hour.ToString();
            }

            str += "h ";
            if (min < 10) {
                str += "0" + min.ToString();
            } else {
                str += min.ToString();
            }

            str += "m ";
            if (sec < 10) {
                str += "0" + sec.ToString();
            } else {
                str += sec.ToString();
            }

            str += "s";
            return str;
        }

        public static long GetDayRemainingTime() {
            //获取当前时间
            DateTime DateTime1 = DateTime.Now;
            //第二天的0点00分00秒
            DateTime DateTime2 = DateTime.Now.AddDays(1).Date;
            //把2个时间转成TimeSpan,方便计算
            TimeSpan ts1 = new(DateTime1.Ticks);
            TimeSpan ts2 = new(DateTime2.Ticks);
            //时间比较，得出差值
            TimeSpan ts = ts1.Subtract(ts2).Duration();
            //结果
            return (long)ts.TotalSeconds;
        }

        /// <summary>
        /// 获取当前DateTime时间
        /// </summary>
        /// <returns></returns>
        public static DateTime GetNowDateTime() {
            return DateTime.Now;
        }

        /// <summary>
        /// 获取当前Unix时间(秒)
        /// </summary>
        /// <returns></returns>
        public static int GetNowUnixTime() {
            return DateTime2Unix(GetNowDateTime());
        }

        /// <summary>
        /// 检测DateTime是否是当日
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        public static bool isToday(DateTime dt) {
            if (GetDateFirst(dt).Equals(GetNowDateTime())) {
                return true;
            } else {
                return false;
            }
        }

        /// <summary>
        /// 检测Unix时间是否是当日(秒)
        /// </summary>
        /// <param name="timeStamp"></param>
        /// <returns></returns>
        public static bool isToday(string timeStamp) {
            DateTime dt = Unix2DateTime(timeStamp);
            if (GetDateFirst(dt).Equals(GetDateFirst(GetNowDateTime()))) {
                return true;
            } else {
                return false;
            }
        }

        /// <summary>
        /// 时间戳转为C#格式时间
        /// </summary>
        /// <param name="timeStamp">Unix时间戳格式(秒)</param>
        /// <returns>C#格式时间(DateTime)</returns>
        public static DateTime Unix2DateTime(string timeStamp) {
            DateTime dtStart = CurrentTimeZone.ToLocalTime(originTime);
            long lTime = long.Parse(timeStamp + "0000000");
            TimeSpan toNow = new(lTime);
            return dtStart.Add(toNow);
        }

        /// <summary>
        /// DateTime时间格式转换为Unix时间戳格式(秒)
        /// </summary>
        /// <param name="time"> DateTime时间格式</param>
        /// <returns>Unix时间戳格式(秒)</returns>
        public static int DateTime2Unix(DateTime time) {
            DateTime startTime = CurrentTimeZone.ToLocalTime(originTime);
            return (int)(time - startTime).TotalSeconds;
        }

        /// <summary>
        /// 获取当前日期的星期几(星期天为7)
        /// </summary>
        /// <returns></returns>
        public static int GetCurrentDayOfWeek() {
            int dayOfWeek = Convert.ToInt32(DateTime.Now.DayOfWeek) < 1 ? 7 : Convert.ToInt32(DateTime.Now.DayOfWeek);
            return dayOfWeek;
        }

        /// <summary>
        /// 获取本周一
        /// </summary>
        /// <returns></returns>
        public static DateTime GetCurrentMonday() {
            DateTime monday = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day).AddDays(1 - GetCurrentDayOfWeek());
            return monday;
        }

        /// <summary>
        /// 获取本周日(星期天)
        /// </summary>
        /// <returns></returns>
        public static DateTime GetCurrentSunday() {
            DateTime sunday = GetCurrentMonday().AddDays(6);
            return sunday;
        }


        /// <summary>
        /// 获取DateTime的日期部分：2005-06-07
        /// </summary>
        /// <param name="T"></param>
        /// <returns></returns>
        public static string GetDateFirst(DateTime T, int a = 0) {
            if (a == 1) {
                return T.Year + "." + TwoChar(T.Month) + "." + TwoChar(T.Day);
            }

            return T.Year + "-" + TwoChar(T.Month) + "-" + TwoChar(T.Day);
        }


        /// <summary>
        /// 获取DateTime的时间部分：12:23:34
        /// </summary>
        /// <param name="T"></param>
        /// <returns></returns>
        public static string GetDateLast(DateTime T) {
            return TwoChar(T.Hour) + ":" + TwoChar(T.Minute) + ":" + TwoChar(T.Second);
        }

        /// <summary>
        /// 获取两个日期之间的差值
        /// </summary>
        /// <param name="howtocompare">比较的方式可为：year month day hour minute second</param>
        /// <param name="startDate">开始日期</param>
        /// <param name="endDate">结束日期</param>
        /// <returns>时间差</returns>
        public static double GetDateDiff(string howtocompare, DateTime startDate, DateTime endDate) {
            double diff = 0;
            try {
                TimeSpan TS = new(endDate.Ticks - startDate.Ticks);

                switch (howtocompare.ToLower()) {
                    case "year":
                        diff = Convert.ToDouble(TS.TotalDays / 365);
                        break;
                    case "month":
                        diff = Convert.ToDouble(TS.TotalDays / 365 * 12);
                        break;
                    case "day":
                        diff = Convert.ToDouble(TS.TotalDays);
                        break;
                    case "hour":
                        diff = Convert.ToDouble(TS.TotalHours);
                        break;
                    case "minute":
                        diff = Convert.ToDouble(TS.TotalMinutes);
                        break;
                    case "second":
                        diff = Convert.ToDouble(TS.TotalSeconds);
                        break;
                }
            }
            catch (Exception) {
                diff = 0;
            }

            return diff;
        }

        /// <summary>
        /// 比较时间
        /// </summary>
        /// <param name="date1">小的时间</param>
        /// <param name="date2">大的时间</param>
        /// <returns></returns>
        public static TimeSpan ComparisonTime(DateTime date1, DateTime date2) {
            TimeSpan inter = new();
            try {
                inter = date1 - date2;
            }
            catch (Exception) { }

            return inter;
        }

        /// <summary>
        /// 将n转化为2位符号数， 0-99 转化为00-99
        /// </summary>
        /// <param name="n"></param>
        /// <returns></returns>
        private static string TwoChar(int n) {
            return (n < 10 ? "0" : "") + n;
        }

        public static long ModifyTime(DateTime date, int timeZone = 0, bool getSecond = true) {
            DateTime startTime = new(1970, 1, 1, timeZone, 0, 0);
            TimeSpan ts = date - startTime;
            return getSecond ? (long)ts.TotalSeconds : (long)ts.TotalMilliseconds;
        }


        /// <summary>
        /// 转为 yyyy_MM_dd_HH_mm_ss 2024-5-25 21:43:21
        /// </summary>
        /// <param name="timestampSeconds"></param>
        /// <returns></returns>
        public static string TimestampFormat(long timestampSeconds) {
            DateTime seconds = originTime.AddSeconds(timestampSeconds);
            // 将UTC时间转换为本地时间（如果需要）
            DateTime localDateTime = seconds.ToLocalTime();

            string formattedDateTime = localDateTime.ToString(yyyy_MM_dd_HH_mm_ss);
            return formattedDateTime;
        }


    }

}