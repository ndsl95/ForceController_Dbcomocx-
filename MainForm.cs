using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Data;
using System.Reflection;
using MySqlConnector;
using StackExchange.Redis;
using AxDBCOMMOCXLibFC7;

namespace DBCommOcxDemo
{
    public partial class MainForm : Form
    {
        private AxDbCommOcxFC7 _axDbCommOcx;
        private bool _forceReady;

        private ConcurrentDictionary<string, string> _tagValues = new ConcurrentDictionary<string, string>();
        private List<Thread> _readerThreads;
        private CancellationTokenSource _readerCts;
        private volatile bool _readerRunning;

        private MySqlConnection _mysqlConn;
        private string _mysqlConnStr;

        private IConnectionMultiplexer _redisConn;
        private IDatabase _redisDb;

        // Redis 命令队列监听 -- 接收后端下发的控制指令
        private System.Windows.Forms.Timer _commandTimer;
        private const string COMMAND_QUEUE_KEY = "force:commands";

        public MainForm()
        {
            InitializeComponent();
        }

        private void Form_Load(object sender, EventArgs e)
        {
            Log("启动: 检测 DbCommOcx.ocx 注册状态...");
            try
            {
                if (_axDbCommOcx != null)
                    Log("[OK] DbCommOcx 控件已就绪 (AxDbCommOcxFC7)");
                else
                    Log("[提示] DbCommOcx 控件将在首次使用时创建");
            }
            catch (Exception ex)
            {
                Log("[错误] " + ex.Message);
            }

            LoadIniConfig();
            PerformAutoConnect();
        }

        private void LoadIniConfig()
        {
            try
            {
                string iniPath = IniFile.DefaultPath;
                if (!System.IO.File.Exists(iniPath))
                {
                    Log("[提示] config.ini 不存在，将使用默认值并创建默认配置");
                    try
                    {
                        IniFile.SaveConfig(new AppConfig(), iniPath);
                        Log("[OK] 已创建默认配置文件: " + iniPath);
                    }
                    catch (Exception ex2)
                    {
                        Log("[提示] 自动创建 config.ini 失败: " + ex2.Message);
                    }
                    return;
                }

                AppConfig cfg = IniFile.LoadConfig(iniPath);
                Log("[OK] 读取配置文件: " + iniPath);

                txtMySQLHost.Text = cfg.MySql.Host;
                txtMySQLPort.Text = cfg.MySql.Port;
                txtMySQLUser.Text = cfg.MySql.User;
                txtMySQLPwd.Text = cfg.MySql.Password;
                txtMySQLDb.Text = cfg.MySql.Database;

                txtRedisHost.Text = cfg.Redis.Host;
                txtRedisPort.Text = cfg.Redis.Port;
                txtRedisPwd.Text = cfg.Redis.Password;
                txtRedisDb.Text = cfg.Redis.Database;

                txtForceAddr.Text = cfg.ForceControl.Host;
                txtForcePort.Text = cfg.ForceControl.Port;

                Log("   MySQL: " + cfg.MySql.User + "@" + cfg.MySql.Host + ":" + cfg.MySql.Port + "/" + cfg.MySql.Database);
                Log("   Redis: " + cfg.Redis.Host + ":" + cfg.Redis.Port + " (DB " + cfg.Redis.Database + ")");
                Log("   力控:  " + cfg.ForceControl.Host + ":" + cfg.ForceControl.Port);
            }
            catch (Exception ex)
            {
                Log("[错误] 读取 config.ini 失败: " + ex.Message);
            }
        }

        private void PerformAutoConnect()
        {
            Log("========================================");
            Log("  开始自动连接 MySQL 和 Redis ...");
            Log("========================================");

            AutoConnectForceControl();
            AutoConnectMySQL();
            AutoConnectRedis();

            Log("========================================");
            Log("  自动连接流程完成");
            Log("========================================");
        }

        private void AutoConnectForceControl()
        {
            try
            {
                string host = string.IsNullOrWhiteSpace(txtForceAddr.Text) ? "127.0.0.1" : txtForceAddr.Text.Trim();
                int port;
                if (!int.TryParse(txtForcePort.Text, out port)) port = 2006;

                Log("");
                Log("--- 力控 自动连接 ---");
                Log("目标: " + host + ":" + port);

                if (!EnsureForceOcxCreated()) return;

                string remoteAddr = host;
                int remotePort = port;
                string localAddr = "";

                int result = _axDbCommOcx.OpenRemoteConnect(ref remoteAddr, remotePort, ref localAddr, 0);
                System.Threading.Thread.Sleep(600);
                bool isConnected = _axDbCommOcx.IsConnected();
                if (result > 0 && isConnected)
                {
                    Log("[力控 √ 连接成功]");
                    Log("  返回值: " + result);
                    lblForceStatus.Text = "Status: 已连接 " + host + ":" + port;
                }
                else
                {
                    Log("[力控 × 连接失败] 返回非零错误码");
                    Log("  返回值: " + result);
                    lblForceStatus.Text = "Status: 失败 (code=" + result + ")";
                }
            }
            catch (Exception ex)
            {
                Log("[力控 × 连接失败] " + ex.GetType().FullName);
                Log("  消息: " + ex.Message);
                if (ex.InnerException != null)
                {
                    Log("  内部异常: " + ex.InnerException.GetType().FullName);
                    Log("  内部消息: " + ex.InnerException.Message);
                }
                Log("  堆栈: " + ex.StackTrace);
                lblForceStatus.Text = "Status: 错误";
            }
        }

        private void AutoConnectMySQL()
        {
            try
            {
                _mysqlConnStr = BuildMySqlConnString();
                Log("");
                Log("--- MySQL 自动连接 ---");
                Log("连接字符串: " + _mysqlConnStr.Replace(txtMySQLPwd.Text, "******"));

                using (var testConn = new MySqlConnection(_mysqlConnStr))
                {
                    testConn.Open();
                    using (var cmd = new MySqlCommand("SELECT VERSION() as version, NOW() as now_time, USER() as user", testConn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string version = reader["version"].ToString();
                            string nowTime = reader["now_time"].ToString();
                            string user = reader["user"].ToString();
                            Log("[MySQL √ 连接成功]");
                            Log("  版本: " + version);
                            Log("  用户: " + user);
                            Log("  当前时间: " + nowTime);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Log("[MySQL × 连接失败] MySqlException");
                Log("  错误码: " + ex.Number);
                Log("  SQL状态: " + ex.SqlState);
                Log("  消息: " + ex.Message);
                if (ex.InnerException != null)
                {
                    Log("  内部异常: " + ex.InnerException.GetType().FullName);
                    Log("  内部消息: " + ex.InnerException.Message);
                }
                Log("  堆栈: " + ex.StackTrace);
            }
            catch (Exception ex)
            {
                Log("[MySQL × 连接失败] " + ex.GetType().FullName);
                Log("  消息: " + ex.Message);
                if (ex.InnerException != null)
                {
                    Log("  内部异常: " + ex.InnerException.GetType().FullName);
                    Log("  内部消息: " + ex.InnerException.Message);
                }
                Log("  堆栈: " + ex.StackTrace);
            }
        }

        private void AutoConnectRedis()
        {
            try
            {
                string host = string.IsNullOrWhiteSpace(txtRedisHost.Text) ? "127.0.0.1" : txtRedisHost.Text.Trim();
                if (!int.TryParse(txtRedisPort.Text, out int port)) port = 6379;
                string pwd = txtRedisPwd.Text ?? "";
                int db;
                if (!int.TryParse(txtRedisDb.Text, out db)) db = 0;

                Log("");
                Log("--- Redis 自动连接 ---");
                Log("目标: " + host + ":" + port + " (DB " + db + ")");

                var options = new ConfigurationOptions
                {
                    EndPoints = { { host, port } },
                    Password = string.IsNullOrWhiteSpace(pwd) ? null : pwd,
                    ConnectTimeout = 5000,
                    SyncTimeout = 3000,
                    AsyncTimeout = 3000,
                    AbortOnConnectFail = false,
                    ConnectRetry = 3,
                };

                _redisConn = ConnectionMultiplexer.Connect(options);
                _redisDb = _redisConn.GetDatabase(db);

                if (_redisConn.IsConnected)
                {
                    try
                    {
                        var pingMs = _redisDb.Ping().TotalMilliseconds;
                        Log("[Redis √ 连接成功]");
                        StartCommandListener();
                        Log("  PING: " + pingMs.ToString("F2") + " ms");
                        lblRedisStatus.Text = "Status: 已连接";
                    }
                    catch (Exception pingEx)
                    {
                        Log("[Redis √ 已连接，但 PING 失败]");
                        Log("  消息: " + pingEx.Message);
                    }
                }
                else
                {
                    Log("[Redis × 连接异常] IsConnected=false");
                    _redisConn.Dispose();
                    _redisConn = null;
                    _redisDb = null;
                }
            }
            catch (RedisConnectionException ex)
            {
                Log("[Redis × 连接失败] RedisConnectionException");
                Log("  消息: " + ex.Message);
                if (ex.InnerException != null)
                {
                    Log("  内部异常: " + ex.InnerException.GetType().FullName);
                    Log("  内部消息: " + ex.InnerException.Message);
                }
                Log("  堆栈: " + ex.StackTrace);
                _redisConn = null;
                _redisDb = null;
            }
            catch (Exception ex)
            {
                Log("[Redis × 连接失败] " + ex.GetType().FullName);
                Log("  消息: " + ex.Message);
                if (ex.InnerException != null)
                {
                    Log("  内部异常: " + ex.InnerException.GetType().FullName);
                    Log("  内部消息: " + ex.InnerException.Message);
                }
                Log("  堆栈: " + ex.StackTrace);
                _redisConn = null;
                _redisDb = null;
            }
        }

        // ============================================================
        // 力控 ForceControl
        // ============================================================
        private bool EnsureForceOcxCreated()
        {
            if (_forceReady && _axDbCommOcx != null && _axDbCommOcx.Created) return true;
            try
            {
                if (_axDbCommOcx != null)
                {
                    _axDbCommOcx.Dispose();
                    _axDbCommOcx = null;
                }
                _axDbCommOcx = new AxDbCommOcxFC7();
                this.Controls.Add(_axDbCommOcx);
                _axDbCommOcx.CreateControl();
                _axDbCommOcx.Visible = false;

                _forceReady = true;
                Log("[OK] 力控 COM 控件创建成功 (官方AxHost)");
                return true;
            }
            catch (Exception ex)
            {
                Log("[错误] 创建力控 COM 控件失败: " + ex.Message);
                _axDbCommOcx = null;
                _forceReady = false;
                return false;
            }
        }

        private void btnForceOpenLocal_Click(object sender, EventArgs e)
        {
            try
            {
                if (!EnsureForceOcxCreated()) return;
                Log("调用 OpenLocalConnect() ...");
                int result = _axDbCommOcx.OpenLocalConnect();
                Log("返回值: " + result);
                lblForceStatus.Text = "Status: Local=" + result;
            }
            catch (Exception ex)
            {
                Log("[错误] OpenLocalConnect: " + ex.Message);
                MessageBox.Show("连接失败: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnForceOpenRemote_Click(object sender, EventArgs e)
        {
            try
            {
                if (!EnsureForceOcxCreated()) return;
                int port;
                if (!int.TryParse(txtForcePort.Text, out port))
                {
                    MessageBox.Show("端口号必须是整数", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string remoteAddr = txtForceAddr.Text;
                Log("调用 OpenRemoteConnect('" + txtForceAddr.Text + "', " + port + ") ...");
                string localAddr = "";
                int result = _axDbCommOcx.OpenRemoteConnect(ref remoteAddr, port, ref localAddr, 0);
                System.Threading.Thread.Sleep(600);
                Log("返回值: " + result);
                lblForceStatus.Text = "Status: Remote=" + result;
            }
            catch (Exception ex)
            {
                Log("[错误] OpenRemoteConnect: " + ex.Message);
                MessageBox.Show("连接失败: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnForceClose_Click(object sender, EventArgs e)
        {
            try
            {
                if (!_forceReady)
                {
                    Log("[提示] 当前未连接");
                    return;
                }
                Log("调用 CloseConnect() ...");
                _axDbCommOcx.CloseConnect();
                Log("已关闭");
                lblForceStatus.Text = "Status: Closed";
            }
            catch (Exception ex)
            {
                Log("[错误] CloseConnect: " + ex.Message);
            }
        }

        private void btnForceGetData_Click(object sender, EventArgs e)
        {
            try
            {
                if (!EnsureForceOcxCreated()) return;
                string tagName = txtForceTagName.Text.Trim();
                if (string.IsNullOrEmpty(tagName))
                {
                    MessageBox.Show("请输入点名", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                Log("调用 GetData('" + tagName + "') ...");
                object value = _axDbCommOcx.GetData(tagName);
                if (value != null)
                {
                    Log("  GetData 返回类型: " + value.GetType().FullName);
                    if (value is Array arr)
                    {
                        var parts = new System.Text.StringBuilder();
                        for (int i = 0; i < arr.Length; i++)
                        {
                            if (i > 0) parts.Append(", ");
                            var item = arr.GetValue(i);
                            parts.Append(item?.ToString() ?? "(null)");
                        }
                        txtForceTagValue.Text = parts.ToString();
                        Log("[OK] 读到值(数组): " + parts.ToString());
                    }
                    else
                    {
                        txtForceTagValue.Text = value.ToString();
                        Log("[OK] 读到值: " + value.ToString());
                    }
                }
                else
                {
                    txtForceTagValue.Text = "(空)";
                    Log("[提示] 返回值为空");
                }
            }
            catch (Exception ex)
            {
                Log("[错误] GetData: " + ex.Message);
                MessageBox.Show("读取失败: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnForceSetData_Click(object sender, EventArgs e)
        {
            try
            {
                if (!EnsureForceOcxCreated()) return;
                string tagName = txtForceTagName.Text.Trim();
                string strValue = txtForceSetValue.Text.Trim();
                if (string.IsNullOrEmpty(tagName))
                {
                    MessageBox.Show("请输入点名", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                object valueToSet;
                double dblValue;
                if (double.TryParse(strValue, out dblValue))
                {
                    valueToSet = dblValue;
                    Log("调用 SetData('" + tagName + "', " + dblValue + ") [数值] ...");
                }
                else
                {
                    valueToSet = strValue;
                    Log("调用 SetData('" + tagName + "', '" + strValue + "') [字符串] ...");
                }
                object resultObj5 = _axDbCommOcx.SetData(tagName, valueToSet);
                int result = Convert.ToInt32(resultObj5);
                Log("返回值: " + result);
            }
            catch (Exception ex)
            {
                Log("[错误] SetData: " + ex.Message);
                MessageBox.Show("写入失败: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnForceGetAllTags_Click(object sender, EventArgs e)
        {
            try
            {
                if (!EnsureForceOcxCreated()) return;
                Log("调用 GetAllTagCount() ...");
                int count = _axDbCommOcx.GetAllTagCount();
                Log("总点数: " + count);

                if (count > 0)
                {
                    Log("调用 GetAllTagName() ...");
                    object names = _axDbCommOcx.GetAllTagName();
                    lstForceTags.Items.Clear();
                    if (names != null)
                    {
                        if (names is Array)
                        {
                            foreach (var n in (Array)names)
                                if (n != null) lstForceTags.Items.Add(n.ToString());
                        }
                        else if (names is System.Collections.IEnumerable)
                        {
                            foreach (var n in (System.Collections.IEnumerable)names)
                                if (n != null) lstForceTags.Items.Add(n.ToString());
                        }
                        else
                        {
                            lstForceTags.Items.Add(names.ToString());
                        }
                        Log("[OK] 读到 " + lstForceTags.Items.Count + " 个点名");
                    }
                }
            }
            catch (Exception ex)
            {
                Log("[错误] GetAllTags: " + ex.Message);
            }
        }

        private void lstForceTags_DoubleClick(object sender, EventArgs e)
        {
            if (lstForceTags.SelectedItem != null)
            {
                txtForceTagName.Text = lstForceTags.SelectedItem.ToString();
                btnForceGetData_Click(sender, e);
            }
        }

        private void btnStartMultiRead_Click(object sender, EventArgs e)
        {
            if (_readerRunning)
            {
                StopMultiRead();
            try { _commandTimer?.Stop(); _commandTimer?.Dispose(); _commandTimer = null; } catch { }
                return;
            }
            StartMultiRead();
        }

        private void StartMultiRead()
        {
            if (_readerRunning) return;

            if (_redisDb == null || _redisConn == null || !_redisConn.IsConnected)
            {
                Log("[多线程] Redis 未连接, 正在自动连接...");
                AutoConnectRedis();
                if (_redisDb == null || _redisConn == null || !_redisConn.IsConnected)
                    Log("[多线程] ⚠ Redis 连接失败, 将跳过 Redis 写入");
                else
                    Log("[多线程] Redis 已连接, 将同步写入点位数据");
            }

            string[] allTagNames = GetAllTagNamesForMultiRead();
            if (allTagNames == null || allTagNames.Length == 0)
            {
                Log("[错误] 没有可读取的点名, 请先连接力控并获取点名");
                return;
            }

            int intervalMs = 200;
            int maxThreads = 16;
            int groupSize = Math.Max(1, (allTagNames.Length + maxThreads - 1) / maxThreads);
            int threadCount = (allTagNames.Length + groupSize - 1) / groupSize;

            string host = txtForceAddr.Text.Trim();
            if (!int.TryParse(txtForcePort.Text, out int port)) port = 2006;

            _tagValues.Clear();
            dgvMultiRead.SuspendLayout();
            dgvMultiRead.Rows.Clear();
            dgvMultiRead.Columns.Clear();
            dgvMultiRead.Columns.Add("colName", "点名");
            dgvMultiRead.Columns.Add("colValue", "值");
            dgvMultiRead.Columns.Add("colTime", "更新时间");
            dgvMultiRead.Columns.Add("colThread", "线程");
            dgvMultiRead.Columns[0].Width = 300;
            dgvMultiRead.Columns[1].Width = 500;
            dgvMultiRead.Columns[2].Width = 120;
            dgvMultiRead.Columns[3].Width = 60;
            dgvMultiRead.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvMultiRead.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            foreach (var tag in allTagNames)
                dgvMultiRead.Rows.Add(tag, "", "", "");
            dgvMultiRead.ResumeLayout();

            _readerCts = new CancellationTokenSource();
            _readerThreads = new List<Thread>();

            for (int i = 0; i < threadCount; i++)
            {
                int threadIdx = i;
                int start = i * groupSize;
                int end = Math.Min(start + groupSize, allTagNames.Length);
                string[] myTags = new string[end - start];
                Array.Copy(allTagNames, start, myTags, 0, myTags.Length);

                var thread = new Thread(() =>
                {
                    AxDbCommOcxFC7 threadOcx = null;
                    try
                    {
                        threadOcx = new AxDbCommOcxFC7();
                        threadOcx.CreateControl();

                        string remoteAddr = host;
                        string localAddr = "";
                        int connResult = threadOcx.OpenRemoteConnect(ref remoteAddr, port, ref localAddr, 0);
                        Thread.Sleep(600);
                        if (connResult <= 0 || !threadOcx.IsConnected())
                        {
                            BeginInvoke(new Action(() =>
                                Log($"[线程{threadIdx}] 连接力控失败, connResult={connResult}")));
                            return;
                        }
                        BeginInvoke(new Action(() =>
                            Log($"[线程{threadIdx}] 已连接力控, 负责 {myTags.Length} 个点")));

                        while (!_readerCts.Token.IsCancellationRequested)
                        {
                            var batchValues = new (int rowIdx, string value, string time)[myTags.Length];
                            for (int j = 0; j < myTags.Length; j++)
                            {
                                if (_readerCts.Token.IsCancellationRequested) break;
                                try
                                {
                                    object val = threadOcx.GetData(myTags[j]);
                                    string disVal = FormatTagValue(val);
                                    string time = DateTime.Now.ToString("HH:mm:ss.fff");
                                    _tagValues[myTags[j]] = disVal;
                                    batchValues[j] = (start + j, disVal, time);
                                }
                                catch (Exception)
                                {
                                    batchValues[j] = (start + j, "ERR", "");
                                }
                            }
                            if (_readerCts.Token.IsCancellationRequested) break;

                            BeginInvoke(new Action(() =>
                            {
                                for (int j = 0; j < batchValues.Length; j++)
                                {
                                    var bv = batchValues[j];
                                    if (bv.rowIdx < dgvMultiRead.Rows.Count)
                                    {
                                        dgvMultiRead.Rows[bv.rowIdx].Cells[1].Value = bv.value;
                                        if (!string.IsNullOrEmpty(bv.time))
                                            dgvMultiRead.Rows[bv.rowIdx].Cells[2].Value = bv.time;
                                        dgvMultiRead.Rows[bv.rowIdx].Cells[3].Value = "T" + threadIdx;
                                    }
                                }
                            }));

                            WriteBatchToRedis(myTags, batchValues);

                            Thread.Sleep(intervalMs);
                        }
                    }
                    catch (Exception ex)
                    {
                        BeginInvoke(new Action(() =>
                            Log($"[线程{threadIdx}] 异常: {ex.Message}")));
                    }
                    finally
                    {
                        try { threadOcx?.CloseConnect(); } catch { }
                        try { threadOcx?.Dispose(); } catch { }
                    }
                })
                {
                    IsBackground = true,
                    Name = "ForceReader_" + i
                };
                thread.SetApartmentState(System.Threading.ApartmentState.STA);
                _readerThreads.Add(thread);
                thread.Start();
            }

            _readerRunning = true;
            btnStartMultiRead.Text = "停止多线程读取";
            Log($"[多线程] 已启动 {threadCount} 个线程 (每{groupSize}点/组), 每{intervalMs}ms轮询, 共 {allTagNames.Length} 个点");
        }

        private void StopMultiRead()
        {
            try { _readerCts?.Cancel(); } catch { }
            _readerRunning = false;
            _redisWriteCount = 0;
            btnStartMultiRead.Text = "启动多线程读取";
            Log("[多线程] 已停止");
        }

        private string[] GetAllTagNamesForMultiRead()
        {
            try
            {
                int count = _axDbCommOcx.GetAllTagCount();
                if (count <= 0) return new string[0];
                object names = _axDbCommOcx.GetAllTagName();
                var list = new List<string>();
                if (names is Array arr)
                {
                    foreach (var n in arr)
                        if (n != null) list.Add(n.ToString());
                }
                else if (names is System.Collections.IEnumerable ie)
                {
                    foreach (var n in ie)
                        if (n != null) list.Add(n.ToString());
                }
                return list.ToArray();
            }
            catch (Exception ex)
            {
                Log("[错误] GetAllTagNamesForMultiRead: " + ex.Message);
                return new string[0];
            }
        }

        private static string FormatTagValue(object val)
        {
            if (val == null) return "(null)";
            if (val is Array arr)
            {
                var sb = new System.Text.StringBuilder();
                for (int i = 0; i < arr.Length; i++)
                {
                    if (i > 0) sb.Append(", ");
                    sb.Append(arr.GetValue(i)?.ToString() ?? "(null)");
                }
                return sb.ToString();
            }
            return val.ToString();
        }

        private int _redisWriteCount;

        private void WriteBatchToRedis(string[] allTags, (int rowIdx, string value, string time)[] batch)
        {
            if (_redisDb == null) return;
            try
            {
                var groupEntries = new Dictionary<string, List<(string field, string value)>>();
                for (int i = 0; i < batch.Length; i++)
                {
                    string tag = allTags[i];
                    string val = batch[i].value;
                    if (string.IsNullOrEmpty(val) || val == "ERR" || val == "(null)")
                        continue;
                    if (ShouldSkipRedisTag(tag))
                        continue;

                    string group = GetTagGroup(tag);
                    if (string.IsNullOrEmpty(group)) continue;

                    if (!groupEntries.ContainsKey(group))
                        groupEntries[group] = new List<(string, string)>();
                    groupEntries[group].Add((tag, val));
                }

                foreach (var kv in groupEntries)
                {
                    var entries = new StackExchange.Redis.HashEntry[kv.Value.Count];
                    for (int i = 0; i < kv.Value.Count; i++)
                        entries[i] = new StackExchange.Redis.HashEntry(kv.Value[i].field, kv.Value[i].value);
                    _redisDb.HashSet(kv.Key, entries);
                }

                int newCount = Interlocked.Increment(ref _redisWriteCount);
                if (newCount == 1)
                {
                    BeginInvoke(new Action(() =>
                        Log($"[Redis] 首次写入成功! {groupEntries.Count} 个分组, 过滤掉 M 后缀和无效值")));
                }
            }
            catch { }
        }

        private static bool ShouldSkipRedisTag(string tagName)
        {
            int lastBackslash = tagName.LastIndexOf('\\');
            if (lastBackslash < 0) return false;
            string suffix = tagName.Substring(lastBackslash + 1);
            return System.Text.RegularExpressions.Regex.IsMatch(suffix, @"^M\d+$");
        }

        private static string GetTagGroup(string tagName)
        {
            int lastBackslash = tagName.LastIndexOf('\\');
            if (lastBackslash < 0) return "default";
            return tagName.Substring(0, lastBackslash);
        }

        // ============================================================
        // MySQL
        // ============================================================
        private string BuildMySqlConnString()
        {
            var builder = new MySqlConnectionStringBuilder
            {
                Server = string.IsNullOrWhiteSpace(txtMySQLHost.Text) ? "127.0.0.1" : txtMySQLHost.Text.Trim(),
                UserID = string.IsNullOrWhiteSpace(txtMySQLUser.Text) ? "root" : txtMySQLUser.Text.Trim(),
                Password = txtMySQLPwd.Text ?? "",
                Port = uint.TryParse(txtMySQLPort.Text, out uint p) ? p : 3306,
                Database = txtMySQLDb.Text ?? "",
                ConnectionTimeout = 10,
                Pooling = true,
                MinimumPoolSize = 0,
                MaximumPoolSize = 50,
                AllowPublicKeyRetrieval = true,
                SslMode = MySqlSslMode.None,
            };
            return builder.ConnectionString;
        }

        private void btnMySQLTest_Click(object sender, EventArgs e)
        {
            try
            {
                _mysqlConnStr = BuildMySqlConnString();
                Log("MySQL 测试连接: " + _mysqlConnStr);
                using (var testConn = new MySqlConnection(_mysqlConnStr))
                {
                    testConn.Open();
                    using (var cmd = new MySqlCommand("SELECT VERSION() as version, NOW() as now_time, USER() as user", testConn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string version = reader["version"].ToString();
                            string nowTime = reader["now_time"].ToString();
                            string user = reader["user"].ToString();
                            Log("[OK] MySQL 连接成功");
                            Log("   版本: " + version);
                            Log("   用户: " + user);
                            Log("   当前时间: " + nowTime);
                            MessageBox.Show("MySQL 连接成功!\n版本: " + version, "提示",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log("[错误] MySQL 连接失败: " + ex.Message);
                MessageBox.Show("连接失败: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMySQLShowDb_Click(object sender, EventArgs e)
        {
            try
            {
                _mysqlConnStr = BuildMySqlConnString();
                Log("MySQL: 查询数据库列表...");
                using (var conn = new MySqlConnection(_mysqlConnStr))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand("SHOW DATABASES", conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        dgvMySQL.DataSource = null;
                        DataTable dt = new DataTable();
                        dt.Load(reader);
                        dgvMySQL.DataSource = dt;
                        lblMySQLRows.Text = "行数: " + dt.Rows.Count;
                        Log("[OK] 找到 " + dt.Rows.Count + " 个数据库");
                    }
                }
            }
            catch (Exception ex)
            {
                Log("[错误] " + ex.Message);
                MessageBox.Show("查询失败: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMySQLExec_Click(object sender, EventArgs e)
        {
            string sql = txtMySQLSQL.Text.Trim();
            if (string.IsNullOrEmpty(sql))
            {
                MessageBox.Show("请输入 SQL 语句", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                _mysqlConnStr = BuildMySqlConnString();
                Log("MySQL 执行: " + sql);
                string sqlUpper = sql.ToUpperInvariant().TrimStart();
                bool isSelect = sqlUpper.StartsWith("SELECT") || sqlUpper.StartsWith("SHOW") ||
                                 sqlUpper.StartsWith("DESCRIBE") || sqlUpper.StartsWith("EXPLAIN");
                using (var conn = new MySqlConnection(_mysqlConnStr))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        if (isSelect)
                        {
                            using (var reader = cmd.ExecuteReader())
                            {
                                dgvMySQL.DataSource = null;
                                DataTable dt = new DataTable();
                                dt.Load(reader);
                                dgvMySQL.DataSource = dt;
                                lblMySQLRows.Text = "行数: " + dt.Rows.Count;
                                Log("[OK] 查询返回 " + dt.Rows.Count + " 行");
                            }
                        }
                        else
                        {
                            int affected = cmd.ExecuteNonQuery();
                            Log("[OK] 非查询执行完成，受影响 " + affected + " 行");
                            lblMySQLRows.Text = "受影响行: " + affected;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log("[错误] " + ex.Message);
                MessageBox.Show("执行失败: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMySQLClear_Click(object sender, EventArgs e)
        {
            dgvMySQL.DataSource = null;
            lblMySQLRows.Text = "行数: 0";
            Log("[提示] 已清空结果");
        }

        private void btnMySQLRead_Click(object sender, EventArgs e)
        {
            string table = txtMySQLTable.Text.Trim();
            if (string.IsNullOrEmpty(table))
            {
                MessageBox.Show("请输入表名", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                _mysqlConnStr = BuildMySqlConnString();
                string sql = "SELECT * FROM " + table;
                Log("MySQL 读取全表: " + sql);
                using (var conn = new MySqlConnection(_mysqlConnStr))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        dgvMySQL.DataSource = null;
                        DataTable dt = new DataTable();
                        dt.Load(reader);
                        dgvMySQL.DataSource = dt;
                        lblMySQLRows.Text = "行数: " + dt.Rows.Count;
                        Log("[OK] 读取 " + table + " 共 " + dt.Rows.Count + " 行");
                    }
                }
            }
            catch (Exception ex)
            {
                Log("[错误] " + ex.Message);
                MessageBox.Show("读取失败: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMySQLWrite_Click(object sender, EventArgs e)
        {
            string sql = txtMySQLInsertSQL.Text.Trim();
            if (string.IsNullOrEmpty(sql))
            {
                MessageBox.Show("请输入 INSERT/UPDATE SQL", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                _mysqlConnStr = BuildMySqlConnString();
                Log("MySQL 写入执行: " + sql);
                using (var conn = new MySqlConnection(_mysqlConnStr))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        int affected = cmd.ExecuteNonQuery();
                        Log("[OK] 受影响 " + affected + " 行");
                        MessageBox.Show("执行成功，受影响 " + affected + " 行", "提示",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                Log("[错误] " + ex.Message);
                MessageBox.Show("写入失败: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================================================
        // Redis
        // ============================================================
        private void btnRedisConnect_Click(object sender, EventArgs e)
        {
            try
            {
                string host = string.IsNullOrWhiteSpace(txtRedisHost.Text) ? "127.0.0.1" : txtRedisHost.Text.Trim();
                if (!int.TryParse(txtRedisPort.Text, out int port)) port = 6379;
                string pwd = txtRedisPwd.Text ?? "";
                int db;
                if (!int.TryParse(txtRedisDb.Text, out db)) db = 0;

                var options = new ConfigurationOptions
                {
                    EndPoints = { { host, port } },
                    Password = string.IsNullOrWhiteSpace(pwd) ? null : pwd,
                    ConnectTimeout = 5000,
                    SyncTimeout = 3000,
                    AsyncTimeout = 3000,
                    AbortOnConnectFail = false,
                    ConnectRetry = 3,
                };

                Log("Redis 正在连接到 " + host + ":" + port + " (DB " + db + ") ...");
                _redisConn = ConnectionMultiplexer.Connect(options);
                _redisDb = _redisConn.GetDatabase(db);

                bool isConn = _redisConn.IsConnected;
                lblRedisStatus.Text = "Status: " + (isConn ? "已连接" : "异常");
                if (isConn)
                {
                    Log("[OK] Redis 连接成功");
                    try
                    {
                        Log("   PING -> " + _redisDb.Ping().TotalMilliseconds + " ms");
                    }
                    catch (Exception ex2)
                    {
                        Log("   [提示] PING 测试: " + ex2.Message);
                    }
                    MessageBox.Show("Redis 连接成功!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    Log("[警告] Redis 连接异常 (IsConnected=false)");
                }
            }
            catch (Exception ex)
            {
                Log("[错误] Redis 连接失败: " + ex.Message);
                MessageBox.Show("Redis 连接失败: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRedisDisconnect_Click(object sender, EventArgs e)
        {
            try
            {
                if (_redisConn == null)
                {
                    Log("[提示] 当前没有 Redis 连接");
                    return;
                }
                _redisConn.Close();
                _redisConn.Dispose();
                _redisConn = null;
                _redisDb = null;
                lblRedisStatus.Text = "Status: 已断开";
                Log("[OK] Redis 连接已关闭");
            }
            catch (Exception ex)
            {
                Log("[错误] " + ex.Message);
            }
        }

        private void btnRedisPing_Click(object sender, EventArgs e)
        {
            try
            {
                if (_redisDb == null) { Log("[错误] 请先连接 Redis"); return; }
                var ms = _redisDb.Ping().TotalMilliseconds;
                Log("[OK] PING: " + ms.ToString("F2") + " ms");
                txtRedisInfo.AppendText("PING " + ms.ToString("F2") + " ms\n");
            }
            catch (Exception ex) { Log("[错误] " + ex.Message); }
        }

        private void btnRedisInfo_Click(object sender, EventArgs e)
        {
            try
            {
                if (_redisConn == null) { Log("[错误] 请先连接 Redis"); return; }
                var server = _redisConn.GetServer(_redisConn.GetEndPoints()[0]);
                var info = server.InfoRaw();
                txtRedisInfo.Text = info;
                Log("[OK] INFO 已获取");
            }
            catch (Exception ex) { Log("[错误] " + ex.Message); }
        }

        private void btnRedisSet_Click(object sender, EventArgs e)
        {
            try
            {
                if (_redisDb == null) { Log("[错误] 请先连接 Redis"); return; }
                string key = txtRedisKey.Text.Trim();
                string value = txtRedisValue.Text;
                if (string.IsNullOrEmpty(key))
                {
                    MessageBox.Show("请输入 Key", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                int ttlSeconds;
                if (int.TryParse(txtRedisTTL.Text, out ttlSeconds) && ttlSeconds > 0)
                {
                    _redisDb.StringSet(key, value, TimeSpan.FromSeconds(ttlSeconds));
                    Log("[OK] SET " + key + " = " + value + " (TTL=" + ttlSeconds + "s)");
                }
                else
                {
                    _redisDb.StringSet(key, value);
                    Log("[OK] SET " + key + " = " + value);
                }
            }
            catch (Exception ex) { Log("[错误] " + ex.Message); }
        }

        private void btnRedisGet_Click(object sender, EventArgs e)
        {
            try
            {
                if (_redisDb == null) { Log("[错误] 请先连接 Redis"); return; }
                string key = txtRedisKey.Text.Trim();
                if (string.IsNullOrEmpty(key))
                {
                    MessageBox.Show("请输入 Key", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                RedisValue value = _redisDb.StringGet(key);
                if (value.HasValue)
                {
                    txtRedisValue.Text = value.ToString();
                    Log("[OK] GET " + key + " = " + value.ToString());
                }
                else
                {
                    txtRedisValue.Text = "";
                    Log("[提示] GET " + key + " = (nil，键不存在)");
                }
            }
            catch (Exception ex) { Log("[错误] " + ex.Message); }
        }

        private void btnRedisDel_Click(object sender, EventArgs e)
        {
            try
            {
                if (_redisDb == null) { Log("[错误] 请先连接 Redis"); return; }
                string key = txtRedisKey.Text.Trim();
                if (string.IsNullOrEmpty(key)) return;
                bool deleted = _redisDb.KeyDelete(key);
                Log("[OK] DEL " + key + " -> " + (deleted ? "成功" : "键不存在"));
            }
            catch (Exception ex) { Log("[错误] " + ex.Message); }
        }

        private void btnRedisExists_Click(object sender, EventArgs e)
        {
            try
            {
                if (_redisDb == null) { Log("[错误] 请先连接 Redis"); return; }
                string key = txtRedisKey.Text.Trim();
                if (string.IsNullOrEmpty(key)) return;
                bool exists = _redisDb.KeyExists(key);
                Log("[OK] EXISTS " + key + " -> " + (exists ? "存在" : "不存在"));
                if (exists)
                {
                    var ttl = _redisDb.KeyTimeToLive(key);
                    if (ttl.HasValue)
                        Log("   TTL: " + ttl.Value.TotalSeconds.ToString("F0") + " 秒");
                }
            }
            catch (Exception ex) { Log("[错误] " + ex.Message); }
        }

        private void btnRedisLPush_Click(object sender, EventArgs e)
        {
            try
            {
                if (_redisDb == null) { Log("[错误] 请先连接 Redis"); return; }
                string key = txtRedisListKey.Text.Trim();
                string val = txtRedisListValue.Text;
                if (string.IsNullOrEmpty(key)) return;
                long len = _redisDb.ListLeftPush(key, val);
                Log("[OK] LPUSH " + key + " " + val + " -> 列表长度 " + len);
                RefreshRedisList(key);
            }
            catch (Exception ex) { Log("[错误] " + ex.Message); }
        }

        private void btnRedisRPush_Click(object sender, EventArgs e)
        {
            try
            {
                if (_redisDb == null) { Log("[错误] 请先连接 Redis"); return; }
                string key = txtRedisListKey.Text.Trim();
                string val = txtRedisListValue.Text;
                if (string.IsNullOrEmpty(key)) return;
                long len = _redisDb.ListRightPush(key, val);
                Log("[OK] RPUSH " + key + " " + val + " -> 列表长度 " + len);
                RefreshRedisList(key);
            }
            catch (Exception ex) { Log("[错误] " + ex.Message); }
        }

        private void btnRedisLPop_Click(object sender, EventArgs e)
        {
            try
            {
                if (_redisDb == null) { Log("[错误] 请先连接 Redis"); return; }
                string key = txtRedisListKey.Text.Trim();
                if (string.IsNullOrEmpty(key)) return;
                RedisValue val = _redisDb.ListLeftPop(key);
                if (val.HasValue)
                    Log("[OK] LPOP " + key + " -> " + val.ToString());
                else
                    Log("[提示] LPOP " + key + " -> (空，列表无元素)");
                RefreshRedisList(key);
            }
            catch (Exception ex) { Log("[错误] " + ex.Message); }
        }

        private void btnRedisRPop_Click(object sender, EventArgs e)
        {
            try
            {
                if (_redisDb == null) { Log("[错误] 请先连接 Redis"); return; }
                string key = txtRedisListKey.Text.Trim();
                if (string.IsNullOrEmpty(key)) return;
                RedisValue val = _redisDb.ListRightPop(key);
                if (val.HasValue)
                    Log("[OK] RPOP " + key + " -> " + val.ToString());
                else
                    Log("[提示] RPOP " + key + " -> (空，列表无元素)");
                RefreshRedisList(key);
            }
            catch (Exception ex) { Log("[错误] " + ex.Message); }
        }

        private void RefreshRedisList(string key)
        {
            try
            {
                RedisValue[] values = _redisDb.ListRange(key);
                lstRedisList.Items.Clear();
                int i = 0;
                foreach (var v in values)
                {
                    lstRedisList.Items.Add("[" + i + "] " + v.ToString());
                    i++;
                }
            }
            catch (Exception ex)
            {
                Log("[错误] 刷新列表失败: " + ex.Message);
            }
        }

        private void btnRedisFlushDb_Click(object sender, EventArgs e)
        {
            try
            {
                if (_redisConn == null || _redisDb == null)
                {
                    Log("[错误] 请先连接 Redis");
                    return;
                }
                var confirm = MessageBox.Show("确认清空当前 Redis DB " + txtRedisDb.Text + " 的所有数据?",
                    "警告", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                if (confirm != DialogResult.OK) return;
                var server = _redisConn.GetServer(_redisConn.GetEndPoints()[0]);
                server.FlushDatabase(int.TryParse(txtRedisDb.Text, out int db) ? db : 0);
                Log("[OK] FLUSHDB - 当前数据库已清空");
            }
            catch (Exception ex)
            {
                Log("[错误] " + ex.Message);
            }
        }

        // ============================================================
        // 日志
        // ============================================================
        private void btnClearLog_Click(object sender, EventArgs e)
        {
            txtLog.Clear();
        }

        private void Log(string msg)
        {
            string time = DateTime.Now.ToString("HH:mm:ss.fff");
            txtLog.AppendText("[" + time + "] " + msg + "\n");
            txtLog.ScrollToCaret();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            StopMultiRead();
            try { _commandTimer?.Stop(); _commandTimer?.Dispose(); _commandTimer = null; } catch { }
            try
            {
                if (_axDbCommOcx != null)
                {
                    try { _axDbCommOcx.CloseConnect(); System.Threading.Thread.Sleep(600); } catch { }
                    _axDbCommOcx.Dispose();
                    _axDbCommOcx = null;
                }
            }
            catch { }
            try
            {
                if (_mysqlConn != null)
                {
                    _mysqlConn.Close();
                    _mysqlConn.Dispose();
                    _mysqlConn = null;
                }
            }
            catch { }
            try
            {
                if (_redisConn != null)
                {
                    _redisConn.Close();
                    _redisConn.Dispose();
                    _redisConn = null;
                }
            }
            catch { }
            base.OnFormClosing(e);
        }

        // ============================================================
        // Redis 命令队列监听 — 处理后端下发的设备控制指令
        // ============================================================
        private void StartCommandListener()
        {
            if (_commandTimer != null) return;
            _commandTimer = new System.Windows.Forms.Timer();
            _commandTimer.Interval = 1000;
            _commandTimer.Tick += CommandTimer_Tick;
            _commandTimer.Start();
            Log("[控制下发] 命令队列监听已启动 (Redis Key: " + COMMAND_QUEUE_KEY + ")");
        }

        private void CommandTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                if (_redisDb == null || !_redisConn.IsConnected) return;
                var raw = _redisDb.ListRightPop(COMMAND_QUEUE_KEY);
                if (!raw.HasValue) return;

                var json = raw.ToString();
                var cmd = System.Text.Json.JsonSerializer.Deserialize<ControlCommand>(json);
                if (cmd == null || string.IsNullOrEmpty(cmd.TagName))
                {
                    Log("[控制下发] 收到无效命令: " + json);
                    return;
                }
                if (!EnsureForceOcxCreated())
                {
                    Log("[控制下发] 力控OCX未就绪, 命令已丢弃: " + cmd.TagName);
                    return;
                }
                Log("[控制下发] 执行 SetData('" + cmd.TagName + "', " + cmd.Value + ")");
                object valueObj = cmd.Value;
                double dbl;
                if (cmd.Value is long lv) valueObj = lv;
                else if (cmd.Value is string s && double.TryParse(s, out dbl)) valueObj = dbl;
                object resultObj = _axDbCommOcx.SetData(cmd.TagName, valueObj);
                int result = Convert.ToInt32(resultObj);
                if (result > 0)
                    Log("[控制下发] 成功: " + cmd.TagName + " = " + cmd.Value + " (返回: " + result + ")");
                else
                    Log("[控制下发] 失败: " + cmd.TagName + " = " + cmd.Value + " (返回: " + result + ")");
            }
            catch (Exception ex)
            {
                Log("[控制下发] 异常: " + ex.Message);
            }
        }

        private class ControlCommand
        {
            public string TagName { get; set; }
            public object Value { get; set; }
        }
    }
}
