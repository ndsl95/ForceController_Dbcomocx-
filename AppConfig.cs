using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace DBCommOcxDemo
{
    public class AppConfig
    {
        public ForceControlConfig ForceControl { get; set; } = new ForceControlConfig();
        public MySqlConfig MySql { get; set; } = new MySqlConfig();
        public RedisConfig Redis { get; set; } = new RedisConfig();
    }

    public class ForceControlConfig
    {
        public string Host { get; set; } = "127.0.0.1";
        public string Port { get; set; } = "2006";
    }

    public class MySqlConfig
    {
        public string Host { get; set; } = "127.0.0.1";
        public string Port { get; set; } = "3306";
        public string User { get; set; } = "root";
        public string Password { get; set; } = "";
        public string Database { get; set; } = "test";
    }

    public class RedisConfig
    {
        public string Host { get; set; } = "127.0.0.1";
        public string Port { get; set; } = "6379";
        public string Password { get; set; } = "";
        public string Database { get; set; } = "0";
    }

    public static class IniFile
    {
        public static string DefaultPath
        {
            get
            {
                string exePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
                string exeDir = Path.GetDirectoryName(exePath);
                return Path.Combine(exeDir, "config.ini");
            }
        }

        public static Dictionary<string, Dictionary<string, string>> Load(string path)
        {
            var data = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
            string currentSection = "";
            data[currentSection] = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            if (!File.Exists(path)) return data;

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            foreach (string rawLine in lines)
            {
                string line = rawLine.Trim();
                if (string.IsNullOrEmpty(line)) continue;
                if (line.StartsWith(";") || line.StartsWith("#")) continue;

                if (line.StartsWith("[") && line.EndsWith("]"))
                {
                    currentSection = line.Substring(1, line.Length - 2).Trim();
                    if (!data.ContainsKey(currentSection))
                        data[currentSection] = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    continue;
                }

                int eqIdx = line.IndexOf('=');
                if (eqIdx > 0)
                {
                    string key = line.Substring(0, eqIdx).Trim();
                    string value = line.Substring(eqIdx + 1).Trim();
                    if (value.Length >= 2 && value.StartsWith("\"") && value.EndsWith("\""))
                        value = value.Substring(1, value.Length - 2);
                    data[currentSection][key] = value;
                }
            }

            return data;
        }

        public static AppConfig LoadConfig(string path = null)
        {
            string p = path ?? DefaultPath;
            var result = new AppConfig();
            if (!File.Exists(p)) return result;

            var data = Load(p);

            if (data.ContainsKey("ForceControl"))
            {
                var sec = data["ForceControl"];
                if (sec.ContainsKey("Host")) result.ForceControl.Host = sec["Host"];
                if (sec.ContainsKey("Port")) result.ForceControl.Port = sec["Port"];
            }

            if (data.ContainsKey("MySQL"))
            {
                var sec = data["MySQL"];
                if (sec.ContainsKey("Host")) result.MySql.Host = sec["Host"];
                if (sec.ContainsKey("Port")) result.MySql.Port = sec["Port"];
                if (sec.ContainsKey("User")) result.MySql.User = sec["User"];
                if (sec.ContainsKey("Username")) result.MySql.User = sec["Username"];
                if (sec.ContainsKey("Password")) result.MySql.Password = sec["Password"];
                if (sec.ContainsKey("Pwd")) result.MySql.Password = sec["Pwd"];
                if (sec.ContainsKey("Database")) result.MySql.Database = sec["Database"];
                if (sec.ContainsKey("DB")) result.MySql.Database = sec["DB"];
            }

            if (data.ContainsKey("Redis"))
            {
                var sec = data["Redis"];
                if (sec.ContainsKey("Host")) result.Redis.Host = sec["Host"];
                if (sec.ContainsKey("Port")) result.Redis.Port = sec["Port"];
                if (sec.ContainsKey("User")) result.Redis.Password = sec["User"];
                if (sec.ContainsKey("Username")) result.Redis.Password = sec["Username"];
                if (sec.ContainsKey("Password")) result.Redis.Password = sec["Password"];
                if (sec.ContainsKey("Pwd")) result.Redis.Password = sec["Pwd"];
                if (sec.ContainsKey("Database")) result.Redis.Database = sec["Database"];
                if (sec.ContainsKey("DB")) result.Redis.Database = sec["DB"];
            }

            return result;
        }

        public static void SaveConfig(AppConfig config, string path = null)
        {
            string p = path ?? DefaultPath;
            var sb = new StringBuilder();
            sb.AppendLine("; ============================================================");
            sb.AppendLine("; 力控 / MySQL / Redis 数据桥接工具 - 应用配置文件");
            sb.AppendLine("; 修改后保存，重启程序生效");
            sb.AppendLine("; ============================================================");
            sb.AppendLine("");
            sb.AppendLine("[ForceControl]");
            sb.AppendLine("Host=" + config.ForceControl.Host);
            sb.AppendLine("Port=" + config.ForceControl.Port);
            sb.AppendLine("");
            sb.AppendLine("[MySQL]");
            sb.AppendLine("Host=" + config.MySql.Host);
            sb.AppendLine("Port=" + config.MySql.Port);
            sb.AppendLine("User=" + config.MySql.User);
            sb.AppendLine("Password=" + config.MySql.Password);
            sb.AppendLine("Database=" + config.MySql.Database);
            sb.AppendLine("");
            sb.AppendLine("[Redis]");
            sb.AppendLine("Host=" + config.Redis.Host);
            sb.AppendLine("Port=" + config.Redis.Port);
            sb.AppendLine("Password=" + config.Redis.Password);
            sb.AppendLine("Database=" + config.Redis.Database);
            sb.AppendLine("");

            File.WriteAllText(p, sb.ToString(), new UTF8Encoding(false));
        }
    }
}
