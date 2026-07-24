namespace DBCommOcxDemo
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabForceControl;
        private System.Windows.Forms.TabPage tabMySQL;
        private System.Windows.Forms.TabPage tabRedis;

        // ====== ForceControl (原有力控) ======
        private System.Windows.Forms.GroupBox grpForceConnect;
        private System.Windows.Forms.Label lblForceAddr;
        private System.Windows.Forms.TextBox txtForceAddr;
        private System.Windows.Forms.Label lblForcePort;
        private System.Windows.Forms.TextBox txtForcePort;
        private System.Windows.Forms.Button btnForceOpenLocal;
        private System.Windows.Forms.Button btnForceOpenRemote;
        private System.Windows.Forms.Button btnForceClose;
        private System.Windows.Forms.Label lblForceStatus;

        private System.Windows.Forms.GroupBox grpForceData;
        private System.Windows.Forms.Label lblForceTagName;
        private System.Windows.Forms.TextBox txtForceTagName;
        private System.Windows.Forms.Button btnForceGetData;
        private System.Windows.Forms.Label lblForceTagValue;
        private System.Windows.Forms.TextBox txtForceTagValue;
        private System.Windows.Forms.Label lblForceSetValue;
        private System.Windows.Forms.TextBox txtForceSetValue;
        private System.Windows.Forms.Button btnForceSetData;
        private System.Windows.Forms.Button btnForceGetAllTags;
        private System.Windows.Forms.ListBox lstForceTags;
        private System.Windows.Forms.Label lblForceTagList;

        private System.Windows.Forms.GroupBox grpForceMultiThread;
        private System.Windows.Forms.Button btnStartMultiRead;
        private System.Windows.Forms.Label lblMultiReadInterval;
        private System.Windows.Forms.TextBox txtMultiReadInterval;
        private System.Windows.Forms.DataGridView dgvMultiRead;

        // ====== MySQL ======
        private System.Windows.Forms.GroupBox grpMySQLConn;
        private System.Windows.Forms.Label lblMySQLHost;
        private System.Windows.Forms.TextBox txtMySQLHost;
        private System.Windows.Forms.Label lblMySQLPort;
        private System.Windows.Forms.TextBox txtMySQLPort;
        private System.Windows.Forms.Label lblMySQLUser;
        private System.Windows.Forms.TextBox txtMySQLUser;
        private System.Windows.Forms.Label lblMySQLPwd;
        private System.Windows.Forms.TextBox txtMySQLPwd;
        private System.Windows.Forms.Label lblMySQLDb;
        private System.Windows.Forms.TextBox txtMySQLDb;
        private System.Windows.Forms.Button btnMySQLTest;
        private System.Windows.Forms.Button btnMySQLShowDb;

        private System.Windows.Forms.GroupBox grpMySQLQuery;
        private System.Windows.Forms.Label lblMySQLSQL;
        private System.Windows.Forms.TextBox txtMySQLSQL;
        private System.Windows.Forms.Button btnMySQLExec;
        private System.Windows.Forms.Button btnMySQLClear;
        private System.Windows.Forms.DataGridView dgvMySQL;
        private System.Windows.Forms.Label lblMySQLRows;

        private System.Windows.Forms.GroupBox grpMySQLData;
        private System.Windows.Forms.Label lblMySQLTable;
        private System.Windows.Forms.TextBox txtMySQLTable;
        private System.Windows.Forms.Button btnMySQLRead;
        private System.Windows.Forms.TextBox txtMySQLInsertSQL;
        private System.Windows.Forms.Label lblMySQLInsert;
        private System.Windows.Forms.Button btnMySQLWrite;

        // ====== Redis ======
        private System.Windows.Forms.GroupBox grpRedisConn;
        private System.Windows.Forms.Label lblRedisHost;
        private System.Windows.Forms.TextBox txtRedisHost;
        private System.Windows.Forms.Label lblRedisPort;
        private System.Windows.Forms.TextBox txtRedisPort;
        private System.Windows.Forms.Label lblRedisPwd;
        private System.Windows.Forms.TextBox txtRedisPwd;
        private System.Windows.Forms.Label lblRedisDb;
        private System.Windows.Forms.TextBox txtRedisDb;
        private System.Windows.Forms.Button btnRedisConnect;
        private System.Windows.Forms.Button btnRedisDisconnect;
        private System.Windows.Forms.Label lblRedisStatus;

        private System.Windows.Forms.GroupBox grpRedisString;
        private System.Windows.Forms.Label lblRedisKey;
        private System.Windows.Forms.TextBox txtRedisKey;
        private System.Windows.Forms.Label lblRedisValue;
        private System.Windows.Forms.TextBox txtRedisValue;
        private System.Windows.Forms.Label lblRedisTTL;
        private System.Windows.Forms.TextBox txtRedisTTL;
        private System.Windows.Forms.Button btnRedisSet;
        private System.Windows.Forms.Button btnRedisGet;
        private System.Windows.Forms.Button btnRedisDel;
        private System.Windows.Forms.Button btnRedisExists;

        private System.Windows.Forms.GroupBox grpRedisList;
        private System.Windows.Forms.Label lblRedisListKey;
        private System.Windows.Forms.TextBox txtRedisListKey;
        private System.Windows.Forms.TextBox txtRedisListValue;
        private System.Windows.Forms.Button btnRedisLPush;
        private System.Windows.Forms.Button btnRedisRPush;
        private System.Windows.Forms.Button btnRedisLPop;
        private System.Windows.Forms.Button btnRedisRPop;
        private System.Windows.Forms.ListBox lstRedisList;
        private System.Windows.Forms.Label lblRedisListValue;

        private System.Windows.Forms.GroupBox grpRedisInfo;
        private System.Windows.Forms.TextBox txtRedisInfo;
        private System.Windows.Forms.Button btnRedisPing;
        private System.Windows.Forms.Button btnRedisInfo;
        private System.Windows.Forms.Button btnRedisFlushDb;

        // ====== 日志 ======
        private System.Windows.Forms.GroupBox grpLog;
        private System.Windows.Forms.RichTextBox txtLog;
        private System.Windows.Forms.Button btnClearLog;

        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabForceControl = new TabPage();
            grpForceConnect = new GroupBox();
            lblForceAddr = new Label();
            txtForceAddr = new TextBox();
            lblForcePort = new Label();
            txtForcePort = new TextBox();
            btnForceOpenLocal = new Button();
            btnForceOpenRemote = new Button();
            btnForceClose = new Button();
            lblForceStatus = new Label();
            grpForceData = new GroupBox();
            lblForceTagName = new Label();
            txtForceTagName = new TextBox();
            btnForceGetData = new Button();
            lblForceTagValue = new Label();
            txtForceTagValue = new TextBox();
            lblForceSetValue = new Label();
            txtForceSetValue = new TextBox();
            btnForceSetData = new Button();
            btnForceGetAllTags = new Button();
            lblForceTagList = new Label();
            lstForceTags = new ListBox();
            grpForceMultiThread = new GroupBox();
            dgvMultiRead = new DataGridView();
            btnStartMultiRead = new Button();
            lblMultiReadInterval = new Label();
            txtMultiReadInterval = new TextBox();
            tabMySQL = new TabPage();
            grpMySQLConn = new GroupBox();
            lblMySQLHost = new Label();
            txtMySQLHost = new TextBox();
            lblMySQLPort = new Label();
            txtMySQLPort = new TextBox();
            lblMySQLUser = new Label();
            txtMySQLUser = new TextBox();
            lblMySQLPwd = new Label();
            txtMySQLPwd = new TextBox();
            lblMySQLDb = new Label();
            txtMySQLDb = new TextBox();
            btnMySQLTest = new Button();
            btnMySQLShowDb = new Button();
            grpMySQLQuery = new GroupBox();
            lblMySQLSQL = new Label();
            txtMySQLSQL = new TextBox();
            btnMySQLExec = new Button();
            btnMySQLClear = new Button();
            dgvMySQL = new DataGridView();
            lblMySQLRows = new Label();
            grpMySQLData = new GroupBox();
            lblMySQLTable = new Label();
            txtMySQLTable = new TextBox();
            btnMySQLRead = new Button();
            lblMySQLInsert = new Label();
            txtMySQLInsertSQL = new TextBox();
            btnMySQLWrite = new Button();
            tabRedis = new TabPage();
            grpRedisConn = new GroupBox();
            lblRedisHost = new Label();
            txtRedisHost = new TextBox();
            lblRedisPort = new Label();
            txtRedisPort = new TextBox();
            lblRedisPwd = new Label();
            txtRedisPwd = new TextBox();
            lblRedisDb = new Label();
            txtRedisDb = new TextBox();
            btnRedisConnect = new Button();
            btnRedisDisconnect = new Button();
            lblRedisStatus = new Label();
            grpRedisString = new GroupBox();
            lblRedisKey = new Label();
            txtRedisKey = new TextBox();
            lblRedisValue = new Label();
            txtRedisValue = new TextBox();
            lblRedisTTL = new Label();
            txtRedisTTL = new TextBox();
            btnRedisSet = new Button();
            btnRedisGet = new Button();
            btnRedisDel = new Button();
            btnRedisExists = new Button();
            grpRedisList = new GroupBox();
            lblRedisListKey = new Label();
            txtRedisListKey = new TextBox();
            lblRedisListValue = new Label();
            txtRedisListValue = new TextBox();
            btnRedisLPush = new Button();
            btnRedisRPush = new Button();
            btnRedisLPop = new Button();
            btnRedisRPop = new Button();
            lstRedisList = new ListBox();
            grpRedisInfo = new GroupBox();
            btnRedisPing = new Button();
            btnRedisInfo = new Button();
            btnRedisFlushDb = new Button();
            txtRedisInfo = new TextBox();
            grpLog = new GroupBox();
            txtLog = new RichTextBox();
            btnClearLog = new Button();
            tabControl1.SuspendLayout();
            tabForceControl.SuspendLayout();
            grpForceConnect.SuspendLayout();
            grpForceData.SuspendLayout();
            grpForceMultiThread.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMultiRead).BeginInit();
            tabMySQL.SuspendLayout();
            grpMySQLConn.SuspendLayout();
            grpMySQLQuery.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMySQL).BeginInit();
            grpMySQLData.SuspendLayout();
            tabRedis.SuspendLayout();
            grpRedisConn.SuspendLayout();
            grpRedisString.SuspendLayout();
            grpRedisList.SuspendLayout();
            grpRedisInfo.SuspendLayout();
            grpLog.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabForceControl);
            tabControl1.Controls.Add(tabMySQL);
            tabControl1.Controls.Add(tabRedis);
            tabControl1.Location = new Point(10, 10);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1370, 700);
            tabControl1.TabIndex = 0;
            // 
            // tabForceControl
            // 
            tabForceControl.Controls.Add(grpForceConnect);
            tabForceControl.Controls.Add(grpForceData);
            tabForceControl.Controls.Add(grpForceMultiThread);
            tabForceControl.Location = new Point(4, 33);
            tabForceControl.Name = "tabForceControl";
            tabForceControl.Size = new Size(1362, 663);
            tabForceControl.TabIndex = 0;
            tabForceControl.Text = "力控 ForceControl";
            // 
            // grpForceConnect
            // 
            grpForceConnect.Controls.Add(lblForceAddr);
            grpForceConnect.Controls.Add(txtForceAddr);
            grpForceConnect.Controls.Add(lblForcePort);
            grpForceConnect.Controls.Add(txtForcePort);
            grpForceConnect.Controls.Add(btnForceOpenLocal);
            grpForceConnect.Controls.Add(btnForceOpenRemote);
            grpForceConnect.Controls.Add(btnForceClose);
            grpForceConnect.Controls.Add(lblForceStatus);
            grpForceConnect.Location = new Point(15, 15);
            grpForceConnect.Name = "grpForceConnect";
            grpForceConnect.Size = new Size(1330, 100);
            grpForceConnect.TabIndex = 0;
            grpForceConnect.TabStop = false;
            grpForceConnect.Text = "数据库连接";
            // 
            // lblForceAddr
            // 
            lblForceAddr.AutoSize = true;
            lblForceAddr.Location = new Point(20, 30);
            lblForceAddr.Name = "lblForceAddr";
            lblForceAddr.Size = new Size(86, 24);
            lblForceAddr.TabIndex = 0;
            lblForceAddr.Text = "远程地址:";
            // 
            // txtForceAddr
            // 
            txtForceAddr.Location = new Point(106, 27);
            txtForceAddr.Name = "txtForceAddr";
            txtForceAddr.Size = new Size(250, 31);
            txtForceAddr.TabIndex = 1;
            txtForceAddr.Text = "192.168.53.100";
            // 
            // lblForcePort
            // 
            lblForcePort.AutoSize = true;
            lblForcePort.Location = new Point(310, 30);
            lblForcePort.Name = "lblForcePort";
            lblForcePort.Size = new Size(50, 24);
            lblForcePort.TabIndex = 2;
            lblForcePort.Text = "端口:";
            // 
            // txtForcePort
            // 
            txtForcePort.Location = new Point(366, 27);
            txtForcePort.Name = "txtForcePort";
            txtForcePort.Size = new Size(100, 31);
            txtForcePort.TabIndex = 3;
            txtForcePort.Text = "2006";
            // 
            // btnForceOpenLocal
            // 
            btnForceOpenLocal.Location = new Point(20, 60);
            btnForceOpenLocal.Name = "btnForceOpenLocal";
            btnForceOpenLocal.Size = new Size(200, 32);
            btnForceOpenLocal.TabIndex = 4;
            btnForceOpenLocal.Text = "本地连接 OpenLocalConnect";
            btnForceOpenLocal.Click += btnForceOpenLocal_Click;
            // 
            // btnForceOpenRemote
            // 
            btnForceOpenRemote.Location = new Point(235, 60);
            btnForceOpenRemote.Name = "btnForceOpenRemote";
            btnForceOpenRemote.Size = new Size(200, 32);
            btnForceOpenRemote.TabIndex = 5;
            btnForceOpenRemote.Text = "远程连接 OpenRemoteConnect";
            btnForceOpenRemote.Click += btnForceOpenRemote_Click;
            // 
            // btnForceClose
            // 
            btnForceClose.Location = new Point(450, 60);
            btnForceClose.Name = "btnForceClose";
            btnForceClose.Size = new Size(200, 32);
            btnForceClose.TabIndex = 6;
            btnForceClose.Text = "关闭连接 CloseConnect";
            btnForceClose.Click += btnForceClose_Click;
            // 
            // lblForceStatus
            // 
            lblForceStatus.AutoSize = true;
            lblForceStatus.ForeColor = Color.Gray;
            lblForceStatus.Location = new Point(700, 30);
            lblForceStatus.Name = "lblForceStatus";
            lblForceStatus.Size = new Size(126, 24);
            lblForceStatus.TabIndex = 7;
            lblForceStatus.Text = "Status: 未连接";
            // 
            // grpForceData
            // 
            grpForceData.Controls.Add(lblForceTagName);
            grpForceData.Controls.Add(txtForceTagName);
            grpForceData.Controls.Add(btnForceGetData);
            grpForceData.Controls.Add(lblForceTagValue);
            grpForceData.Controls.Add(txtForceTagValue);
            grpForceData.Controls.Add(lblForceSetValue);
            grpForceData.Controls.Add(txtForceSetValue);
            grpForceData.Controls.Add(btnForceSetData);
            grpForceData.Controls.Add(btnForceGetAllTags);
            grpForceData.Controls.Add(lblForceTagList);
            grpForceData.Controls.Add(lstForceTags);
            grpForceData.Location = new Point(15, 125);
            grpForceData.Name = "grpForceData";
            grpForceData.Size = new Size(1330, 240);
            grpForceData.TabIndex = 1;
            grpForceData.TabStop = false;
            grpForceData.Text = "实时数据读写";
            // 
            // lblForceTagName
            // 
            lblForceTagName.AutoSize = true;
            lblForceTagName.Location = new Point(20, 30);
            lblForceTagName.Name = "lblForceTagName";
            lblForceTagName.Size = new Size(151, 24);
            lblForceTagName.TabIndex = 0;
            lblForceTagName.Text = "点名 (TagName):";
            // 
            // txtForceTagName
            // 
            txtForceTagName.Location = new Point(177, 27);
            txtForceTagName.Name = "txtForceTagName";
            txtForceTagName.Size = new Size(333, 31);
            txtForceTagName.TabIndex = 1;
            txtForceTagName.Text = "FZ\\M1";
            // 
            // btnForceGetData
            // 
            btnForceGetData.Location = new Point(530, 24);
            btnForceGetData.Name = "btnForceGetData";
            btnForceGetData.Size = new Size(150, 32);
            btnForceGetData.TabIndex = 2;
            btnForceGetData.Text = "读取 GetData";
            btnForceGetData.Click += btnForceGetData_Click;
            // 
            // lblForceTagValue
            // 
            lblForceTagValue.AutoSize = true;
            lblForceTagValue.Location = new Point(20, 70);
            lblForceTagValue.Name = "lblForceTagValue";
            lblForceTagValue.Size = new Size(86, 24);
            lblForceTagValue.TabIndex = 3;
            lblForceTagValue.Text = "读到的值:";
            // 
            // txtForceTagValue
            // 
            txtForceTagValue.Location = new Point(122, 67);
            txtForceTagValue.Name = "txtForceTagValue";
            txtForceTagValue.ReadOnly = true;
            txtForceTagValue.Size = new Size(373, 31);
            txtForceTagValue.TabIndex = 4;
            // 
            // lblForceSetValue
            // 
            lblForceSetValue.AutoSize = true;
            lblForceSetValue.Location = new Point(700, 30);
            lblForceSetValue.Name = "lblForceSetValue";
            lblForceSetValue.Size = new Size(68, 24);
            lblForceSetValue.TabIndex = 5;
            lblForceSetValue.Text = "写入值:";
            // 
            // txtForceSetValue
            // 
            txtForceSetValue.Location = new Point(770, 27);
            txtForceSetValue.Name = "txtForceSetValue";
            txtForceSetValue.Size = new Size(300, 31);
            txtForceSetValue.TabIndex = 6;
            txtForceSetValue.Text = "100";
            // 
            // btnForceSetData
            // 
            btnForceSetData.Location = new Point(1090, 24);
            btnForceSetData.Name = "btnForceSetData";
            btnForceSetData.Size = new Size(150, 32);
            btnForceSetData.TabIndex = 7;
            btnForceSetData.Text = "写入 SetData";
            btnForceSetData.Click += btnForceSetData_Click;
            // 
            // btnForceGetAllTags
            // 
            btnForceGetAllTags.Location = new Point(20, 110);
            btnForceGetAllTags.Name = "btnForceGetAllTags";
            btnForceGetAllTags.Size = new Size(250, 32);
            btnForceGetAllTags.TabIndex = 8;
            btnForceGetAllTags.Text = "获取所有点名 GetAllTagName";
            btnForceGetAllTags.Click += btnForceGetAllTags_Click;
            // 
            // lblForceTagList
            // 
            lblForceTagList.AutoSize = true;
            lblForceTagList.Location = new Point(20, 150);
            lblForceTagList.Name = "lblForceTagList";
            lblForceTagList.Size = new Size(175, 24);
            lblForceTagList.TabIndex = 9;
            lblForceTagList.Text = "点名列表 (双击读取):";
            // 
            // lstForceTags
            // 
            lstForceTags.ItemHeight = 24;
            lstForceTags.Location = new Point(20, 175);
            lstForceTags.Name = "lstForceTags";
            lstForceTags.Size = new Size(1280, 124);
            lstForceTags.TabIndex = 10;
            lstForceTags.DoubleClick += lstForceTags_DoubleClick;
            // 
            // grpForceMultiThread
            // 
            grpForceMultiThread.Controls.Add(dgvMultiRead);
            grpForceMultiThread.Controls.Add(btnStartMultiRead);
            grpForceMultiThread.Controls.Add(lblMultiReadInterval);
            grpForceMultiThread.Controls.Add(txtMultiReadInterval);
            grpForceMultiThread.Location = new Point(15, 375);
            grpForceMultiThread.Name = "grpForceMultiThread";
            grpForceMultiThread.Size = new Size(1330, 280);
            grpForceMultiThread.TabIndex = 2;
            grpForceMultiThread.TabStop = false;
            grpForceMultiThread.Text = "多线程实时轮询";
            // 
            // dgvMultiRead
            // 
            dgvMultiRead.AllowUserToAddRows = false;
            dgvMultiRead.AllowUserToDeleteRows = false;
            dgvMultiRead.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMultiRead.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMultiRead.Location = new Point(15, 60);
            dgvMultiRead.Name = "dgvMultiRead";
            dgvMultiRead.ReadOnly = true;
            dgvMultiRead.RowHeadersVisible = false;
            dgvMultiRead.RowHeadersWidth = 62;
            dgvMultiRead.Size = new Size(1300, 210);
            dgvMultiRead.TabIndex = 2;
            // 
            // btnStartMultiRead
            // 
            btnStartMultiRead.Location = new Point(15, 25);
            btnStartMultiRead.Name = "btnStartMultiRead";
            btnStartMultiRead.Size = new Size(140, 28);
            btnStartMultiRead.TabIndex = 0;
            btnStartMultiRead.Text = "启动多线程读取";
            btnStartMultiRead.UseVisualStyleBackColor = true;
            btnStartMultiRead.Click += btnStartMultiRead_Click;
            // 
            // lblMultiReadInterval
            // 
            lblMultiReadInterval.AutoSize = true;
            lblMultiReadInterval.Location = new Point(170, 32);
            lblMultiReadInterval.Name = "lblMultiReadInterval";
            lblMultiReadInterval.Size = new Size(123, 24);
            lblMultiReadInterval.TabIndex = 3;
            lblMultiReadInterval.Text = "轮询间隔(ms):";
            // 
            // txtMultiReadInterval
            // 
            txtMultiReadInterval.Location = new Point(299, 25);
            txtMultiReadInterval.Name = "txtMultiReadInterval";
            txtMultiReadInterval.Size = new Size(80, 31);
            txtMultiReadInterval.TabIndex = 1;
            txtMultiReadInterval.Text = "1000";
            // 
            // tabMySQL
            // 
            tabMySQL.Controls.Add(grpMySQLConn);
            tabMySQL.Controls.Add(grpMySQLQuery);
            tabMySQL.Controls.Add(grpMySQLData);
            tabMySQL.Location = new Point(4, 33);
            tabMySQL.Name = "tabMySQL";
            tabMySQL.Size = new Size(1362, 663);
            tabMySQL.TabIndex = 1;
            tabMySQL.Text = "MySQL";
            // 
            // grpMySQLConn
            // 
            grpMySQLConn.Controls.Add(lblMySQLHost);
            grpMySQLConn.Controls.Add(txtMySQLHost);
            grpMySQLConn.Controls.Add(lblMySQLPort);
            grpMySQLConn.Controls.Add(txtMySQLPort);
            grpMySQLConn.Controls.Add(lblMySQLUser);
            grpMySQLConn.Controls.Add(txtMySQLUser);
            grpMySQLConn.Controls.Add(lblMySQLPwd);
            grpMySQLConn.Controls.Add(txtMySQLPwd);
            grpMySQLConn.Controls.Add(lblMySQLDb);
            grpMySQLConn.Controls.Add(txtMySQLDb);
            grpMySQLConn.Controls.Add(btnMySQLTest);
            grpMySQLConn.Controls.Add(btnMySQLShowDb);
            grpMySQLConn.Location = new Point(15, 15);
            grpMySQLConn.Name = "grpMySQLConn";
            grpMySQLConn.Size = new Size(1330, 100);
            grpMySQLConn.TabIndex = 0;
            grpMySQLConn.TabStop = false;
            grpMySQLConn.Text = "MySQL 连接";
            // 
            // lblMySQLHost
            // 
            lblMySQLHost.AutoSize = true;
            lblMySQLHost.Location = new Point(20, 30);
            lblMySQLHost.Name = "lblMySQLHost";
            lblMySQLHost.Size = new Size(50, 24);
            lblMySQLHost.TabIndex = 0;
            lblMySQLHost.Text = "主机:";
            // 
            // txtMySQLHost
            // 
            txtMySQLHost.Location = new Point(70, 27);
            txtMySQLHost.Name = "txtMySQLHost";
            txtMySQLHost.Size = new Size(180, 31);
            txtMySQLHost.TabIndex = 1;
            txtMySQLHost.Text = "127.0.0.1";
            // 
            // lblMySQLPort
            // 
            lblMySQLPort.AutoSize = true;
            lblMySQLPort.Location = new Point(270, 30);
            lblMySQLPort.Name = "lblMySQLPort";
            lblMySQLPort.Size = new Size(50, 24);
            lblMySQLPort.TabIndex = 2;
            lblMySQLPort.Text = "端口:";
            // 
            // txtMySQLPort
            // 
            txtMySQLPort.Location = new Point(320, 27);
            txtMySQLPort.Name = "txtMySQLPort";
            txtMySQLPort.Size = new Size(80, 31);
            txtMySQLPort.TabIndex = 3;
            txtMySQLPort.Text = "3306";
            // 
            // lblMySQLUser
            // 
            lblMySQLUser.AutoSize = true;
            lblMySQLUser.Location = new Point(420, 30);
            lblMySQLUser.Name = "lblMySQLUser";
            lblMySQLUser.Size = new Size(50, 24);
            lblMySQLUser.TabIndex = 4;
            lblMySQLUser.Text = "用户:";
            // 
            // txtMySQLUser
            // 
            txtMySQLUser.Location = new Point(470, 27);
            txtMySQLUser.Name = "txtMySQLUser";
            txtMySQLUser.Size = new Size(150, 31);
            txtMySQLUser.TabIndex = 5;
            txtMySQLUser.Text = "root";
            // 
            // lblMySQLPwd
            // 
            lblMySQLPwd.AutoSize = true;
            lblMySQLPwd.Location = new Point(640, 30);
            lblMySQLPwd.Name = "lblMySQLPwd";
            lblMySQLPwd.Size = new Size(50, 24);
            lblMySQLPwd.TabIndex = 6;
            lblMySQLPwd.Text = "密码:";
            // 
            // txtMySQLPwd
            // 
            txtMySQLPwd.Location = new Point(690, 27);
            txtMySQLPwd.Name = "txtMySQLPwd";
            txtMySQLPwd.PasswordChar = '*';
            txtMySQLPwd.Size = new Size(180, 31);
            txtMySQLPwd.TabIndex = 7;
            // 
            // lblMySQLDb
            // 
            lblMySQLDb.AutoSize = true;
            lblMySQLDb.Location = new Point(20, 65);
            lblMySQLDb.Name = "lblMySQLDb";
            lblMySQLDb.Size = new Size(68, 24);
            lblMySQLDb.TabIndex = 8;
            lblMySQLDb.Text = "数据库:";
            // 
            // txtMySQLDb
            // 
            txtMySQLDb.Location = new Point(85, 62);
            txtMySQLDb.Name = "txtMySQLDb";
            txtMySQLDb.Size = new Size(250, 31);
            txtMySQLDb.TabIndex = 9;
            txtMySQLDb.Text = "test";
            // 
            // btnMySQLTest
            // 
            btnMySQLTest.Location = new Point(400, 58);
            btnMySQLTest.Name = "btnMySQLTest";
            btnMySQLTest.Size = new Size(150, 32);
            btnMySQLTest.TabIndex = 10;
            btnMySQLTest.Text = "测试连接";
            btnMySQLTest.Click += btnMySQLTest_Click;
            // 
            // btnMySQLShowDb
            // 
            btnMySQLShowDb.Location = new Point(570, 58);
            btnMySQLShowDb.Name = "btnMySQLShowDb";
            btnMySQLShowDb.Size = new Size(180, 32);
            btnMySQLShowDb.TabIndex = 11;
            btnMySQLShowDb.Text = "显示所有数据库";
            btnMySQLShowDb.Click += btnMySQLShowDb_Click;
            // 
            // grpMySQLQuery
            // 
            grpMySQLQuery.Controls.Add(lblMySQLSQL);
            grpMySQLQuery.Controls.Add(txtMySQLSQL);
            grpMySQLQuery.Controls.Add(btnMySQLExec);
            grpMySQLQuery.Controls.Add(btnMySQLClear);
            grpMySQLQuery.Controls.Add(dgvMySQL);
            grpMySQLQuery.Controls.Add(lblMySQLRows);
            grpMySQLQuery.Location = new Point(15, 125);
            grpMySQLQuery.Name = "grpMySQLQuery";
            grpMySQLQuery.Size = new Size(1330, 340);
            grpMySQLQuery.TabIndex = 1;
            grpMySQLQuery.TabStop = false;
            grpMySQLQuery.Text = "SQL 查询 (SELECT)";
            // 
            // lblMySQLSQL
            // 
            lblMySQLSQL.AutoSize = true;
            lblMySQLSQL.Location = new Point(20, 25);
            lblMySQLSQL.Name = "lblMySQLSQL";
            lblMySQLSQL.Size = new Size(89, 24);
            lblMySQLSQL.TabIndex = 0;
            lblMySQLSQL.Text = "SQL 语句:";
            // 
            // txtMySQLSQL
            // 
            txtMySQLSQL.Location = new Point(20, 50);
            txtMySQLSQL.Multiline = true;
            txtMySQLSQL.Name = "txtMySQLSQL";
            txtMySQLSQL.Size = new Size(1000, 80);
            txtMySQLSQL.TabIndex = 1;
            txtMySQLSQL.Text = "SHOW DATABASES;";
            // 
            // btnMySQLExec
            // 
            btnMySQLExec.Location = new Point(1050, 50);
            btnMySQLExec.Name = "btnMySQLExec";
            btnMySQLExec.Size = new Size(130, 35);
            btnMySQLExec.TabIndex = 2;
            btnMySQLExec.Text = "执行 SQL";
            btnMySQLExec.Click += btnMySQLExec_Click;
            // 
            // btnMySQLClear
            // 
            btnMySQLClear.Location = new Point(1050, 95);
            btnMySQLClear.Name = "btnMySQLClear";
            btnMySQLClear.Size = new Size(130, 35);
            btnMySQLClear.TabIndex = 3;
            btnMySQLClear.Text = "清空结果";
            btnMySQLClear.Click += btnMySQLClear_Click;
            // 
            // dgvMySQL
            // 
            dgvMySQL.AllowUserToAddRows = false;
            dgvMySQL.AllowUserToDeleteRows = false;
            dgvMySQL.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMySQL.ColumnHeadersHeight = 34;
            dgvMySQL.Location = new Point(20, 145);
            dgvMySQL.Name = "dgvMySQL";
            dgvMySQL.ReadOnly = true;
            dgvMySQL.RowHeadersWidth = 62;
            dgvMySQL.Size = new Size(1290, 170);
            dgvMySQL.TabIndex = 4;
            // 
            // lblMySQLRows
            // 
            lblMySQLRows.AutoSize = true;
            lblMySQLRows.Location = new Point(20, 320);
            lblMySQLRows.Name = "lblMySQLRows";
            lblMySQLRows.Size = new Size(66, 24);
            lblMySQLRows.TabIndex = 5;
            lblMySQLRows.Text = "行数: 0";
            // 
            // grpMySQLData
            // 
            grpMySQLData.Controls.Add(lblMySQLTable);
            grpMySQLData.Controls.Add(txtMySQLTable);
            grpMySQLData.Controls.Add(btnMySQLRead);
            grpMySQLData.Controls.Add(lblMySQLInsert);
            grpMySQLData.Controls.Add(txtMySQLInsertSQL);
            grpMySQLData.Controls.Add(btnMySQLWrite);
            grpMySQLData.Location = new Point(15, 475);
            grpMySQLData.Name = "grpMySQLData";
            grpMySQLData.Size = new Size(1330, 80);
            grpMySQLData.TabIndex = 2;
            grpMySQLData.TabStop = false;
            grpMySQLData.Text = "数据表读写 (INSERT/UPDATE)";
            // 
            // lblMySQLTable
            // 
            lblMySQLTable.AutoSize = true;
            lblMySQLTable.Location = new Point(20, 30);
            lblMySQLTable.Name = "lblMySQLTable";
            lblMySQLTable.Size = new Size(50, 24);
            lblMySQLTable.TabIndex = 0;
            lblMySQLTable.Text = "表名:";
            // 
            // txtMySQLTable
            // 
            txtMySQLTable.Location = new Point(70, 27);
            txtMySQLTable.Name = "txtMySQLTable";
            txtMySQLTable.Size = new Size(250, 31);
            txtMySQLTable.TabIndex = 1;
            // 
            // btnMySQLRead
            // 
            btnMySQLRead.Location = new Point(340, 25);
            btnMySQLRead.Name = "btnMySQLRead";
            btnMySQLRead.Size = new Size(180, 32);
            btnMySQLRead.TabIndex = 2;
            btnMySQLRead.Text = "读取全表 SELECT *";
            btnMySQLRead.Click += btnMySQLRead_Click;
            // 
            // lblMySQLInsert
            // 
            lblMySQLInsert.AutoSize = true;
            lblMySQLInsert.Location = new Point(550, 30);
            lblMySQLInsert.Name = "lblMySQLInsert";
            lblMySQLInsert.Size = new Size(194, 24);
            lblMySQLInsert.TabIndex = 3;
            lblMySQLInsert.Text = "INSERT/UPDATE SQL:";
            // 
            // txtMySQLInsertSQL
            // 
            txtMySQLInsertSQL.Location = new Point(710, 27);
            txtMySQLInsertSQL.Name = "txtMySQLInsertSQL";
            txtMySQLInsertSQL.Size = new Size(450, 31);
            txtMySQLInsertSQL.TabIndex = 4;
            // 
            // btnMySQLWrite
            // 
            btnMySQLWrite.Location = new Point(1180, 25);
            btnMySQLWrite.Name = "btnMySQLWrite";
            btnMySQLWrite.Size = new Size(130, 32);
            btnMySQLWrite.TabIndex = 5;
            btnMySQLWrite.Text = "执行写入";
            btnMySQLWrite.Click += btnMySQLWrite_Click;
            // 
            // tabRedis
            // 
            tabRedis.Controls.Add(grpRedisConn);
            tabRedis.Controls.Add(grpRedisString);
            tabRedis.Controls.Add(grpRedisList);
            tabRedis.Controls.Add(grpRedisInfo);
            tabRedis.Location = new Point(4, 33);
            tabRedis.Name = "tabRedis";
            tabRedis.Size = new Size(1362, 663);
            tabRedis.TabIndex = 2;
            tabRedis.Text = "Redis";
            // 
            // grpRedisConn
            // 
            grpRedisConn.Controls.Add(lblRedisHost);
            grpRedisConn.Controls.Add(txtRedisHost);
            grpRedisConn.Controls.Add(lblRedisPort);
            grpRedisConn.Controls.Add(txtRedisPort);
            grpRedisConn.Controls.Add(lblRedisPwd);
            grpRedisConn.Controls.Add(txtRedisPwd);
            grpRedisConn.Controls.Add(lblRedisDb);
            grpRedisConn.Controls.Add(txtRedisDb);
            grpRedisConn.Controls.Add(btnRedisConnect);
            grpRedisConn.Controls.Add(btnRedisDisconnect);
            grpRedisConn.Controls.Add(lblRedisStatus);
            grpRedisConn.Location = new Point(15, 15);
            grpRedisConn.Name = "grpRedisConn";
            grpRedisConn.Size = new Size(1330, 90);
            grpRedisConn.TabIndex = 0;
            grpRedisConn.TabStop = false;
            grpRedisConn.Text = "Redis 连接";
            // 
            // lblRedisHost
            // 
            lblRedisHost.AutoSize = true;
            lblRedisHost.Location = new Point(20, 28);
            lblRedisHost.Name = "lblRedisHost";
            lblRedisHost.Size = new Size(50, 24);
            lblRedisHost.TabIndex = 0;
            lblRedisHost.Text = "主机:";
            // 
            // txtRedisHost
            // 
            txtRedisHost.Location = new Point(70, 25);
            txtRedisHost.Name = "txtRedisHost";
            txtRedisHost.Size = new Size(180, 31);
            txtRedisHost.TabIndex = 1;
            txtRedisHost.Text = "127.0.0.1";
            // 
            // lblRedisPort
            // 
            lblRedisPort.AutoSize = true;
            lblRedisPort.Location = new Point(270, 28);
            lblRedisPort.Name = "lblRedisPort";
            lblRedisPort.Size = new Size(50, 24);
            lblRedisPort.TabIndex = 2;
            lblRedisPort.Text = "端口:";
            // 
            // txtRedisPort
            // 
            txtRedisPort.Location = new Point(320, 25);
            txtRedisPort.Name = "txtRedisPort";
            txtRedisPort.Size = new Size(80, 31);
            txtRedisPort.TabIndex = 3;
            txtRedisPort.Text = "6379";
            // 
            // lblRedisPwd
            // 
            lblRedisPwd.AutoSize = true;
            lblRedisPwd.Location = new Point(420, 28);
            lblRedisPwd.Name = "lblRedisPwd";
            lblRedisPwd.Size = new Size(50, 24);
            lblRedisPwd.TabIndex = 4;
            lblRedisPwd.Text = "密码:";
            // 
            // txtRedisPwd
            // 
            txtRedisPwd.Location = new Point(470, 25);
            txtRedisPwd.Name = "txtRedisPwd";
            txtRedisPwd.PasswordChar = '*';
            txtRedisPwd.Size = new Size(180, 31);
            txtRedisPwd.TabIndex = 5;
            // 
            // lblRedisDb
            // 
            lblRedisDb.AutoSize = true;
            lblRedisDb.Location = new Point(670, 28);
            lblRedisDb.Name = "lblRedisDb";
            lblRedisDb.Size = new Size(75, 24);
            lblRedisDb.TabIndex = 6;
            lblRedisDb.Text = "DB索引:";
            // 
            // txtRedisDb
            // 
            txtRedisDb.Location = new Point(740, 25);
            txtRedisDb.Name = "txtRedisDb";
            txtRedisDb.Size = new Size(80, 31);
            txtRedisDb.TabIndex = 7;
            txtRedisDb.Text = "0";
            // 
            // btnRedisConnect
            // 
            btnRedisConnect.Location = new Point(20, 55);
            btnRedisConnect.Name = "btnRedisConnect";
            btnRedisConnect.Size = new Size(150, 28);
            btnRedisConnect.TabIndex = 8;
            btnRedisConnect.Text = "连接";
            btnRedisConnect.Click += btnRedisConnect_Click;
            // 
            // btnRedisDisconnect
            // 
            btnRedisDisconnect.Location = new Point(185, 55);
            btnRedisDisconnect.Name = "btnRedisDisconnect";
            btnRedisDisconnect.Size = new Size(150, 28);
            btnRedisDisconnect.TabIndex = 9;
            btnRedisDisconnect.Text = "断开";
            btnRedisDisconnect.Click += btnRedisDisconnect_Click;
            // 
            // lblRedisStatus
            // 
            lblRedisStatus.AutoSize = true;
            lblRedisStatus.ForeColor = Color.Gray;
            lblRedisStatus.Location = new Point(360, 60);
            lblRedisStatus.Name = "lblRedisStatus";
            lblRedisStatus.Size = new Size(126, 24);
            lblRedisStatus.TabIndex = 10;
            lblRedisStatus.Text = "Status: 未连接";
            // 
            // grpRedisString
            // 
            grpRedisString.Controls.Add(lblRedisKey);
            grpRedisString.Controls.Add(txtRedisKey);
            grpRedisString.Controls.Add(lblRedisValue);
            grpRedisString.Controls.Add(txtRedisValue);
            grpRedisString.Controls.Add(lblRedisTTL);
            grpRedisString.Controls.Add(txtRedisTTL);
            grpRedisString.Controls.Add(btnRedisSet);
            grpRedisString.Controls.Add(btnRedisGet);
            grpRedisString.Controls.Add(btnRedisDel);
            grpRedisString.Controls.Add(btnRedisExists);
            grpRedisString.Location = new Point(15, 115);
            grpRedisString.Name = "grpRedisString";
            grpRedisString.Size = new Size(1330, 100);
            grpRedisString.TabIndex = 1;
            grpRedisString.TabStop = false;
            grpRedisString.Text = "String 类型操作 (GET/SET/DEL)";
            // 
            // lblRedisKey
            // 
            lblRedisKey.AutoSize = true;
            lblRedisKey.Location = new Point(20, 28);
            lblRedisKey.Name = "lblRedisKey";
            lblRedisKey.Size = new Size(45, 24);
            lblRedisKey.TabIndex = 0;
            lblRedisKey.Text = "Key:";
            // 
            // txtRedisKey
            // 
            txtRedisKey.Location = new Point(60, 25);
            txtRedisKey.Name = "txtRedisKey";
            txtRedisKey.Size = new Size(300, 31);
            txtRedisKey.TabIndex = 1;
            txtRedisKey.Text = "mykey";
            // 
            // lblRedisValue
            // 
            lblRedisValue.AutoSize = true;
            lblRedisValue.Location = new Point(380, 28);
            lblRedisValue.Name = "lblRedisValue";
            lblRedisValue.Size = new Size(62, 24);
            lblRedisValue.TabIndex = 2;
            lblRedisValue.Text = "Value:";
            // 
            // txtRedisValue
            // 
            txtRedisValue.Location = new Point(435, 25);
            txtRedisValue.Name = "txtRedisValue";
            txtRedisValue.Size = new Size(450, 31);
            txtRedisValue.TabIndex = 3;
            // 
            // lblRedisTTL
            // 
            lblRedisTTL.AutoSize = true;
            lblRedisTTL.Location = new Point(900, 28);
            lblRedisTTL.Name = "lblRedisTTL";
            lblRedisTTL.Size = new Size(73, 24);
            lblRedisTTL.TabIndex = 4;
            lblRedisTTL.Text = "TTL(秒):";
            // 
            // txtRedisTTL
            // 
            txtRedisTTL.Location = new Point(970, 25);
            txtRedisTTL.Name = "txtRedisTTL";
            txtRedisTTL.Size = new Size(100, 31);
            txtRedisTTL.TabIndex = 5;
            txtRedisTTL.Text = "-1";
            // 
            // btnRedisSet
            // 
            btnRedisSet.Location = new Point(20, 60);
            btnRedisSet.Name = "btnRedisSet";
            btnRedisSet.Size = new Size(150, 30);
            btnRedisSet.TabIndex = 6;
            btnRedisSet.Text = "SET 设置";
            btnRedisSet.Click += btnRedisSet_Click;
            // 
            // btnRedisGet
            // 
            btnRedisGet.Location = new Point(185, 60);
            btnRedisGet.Name = "btnRedisGet";
            btnRedisGet.Size = new Size(150, 30);
            btnRedisGet.TabIndex = 7;
            btnRedisGet.Text = "GET 读取";
            btnRedisGet.Click += btnRedisGet_Click;
            // 
            // btnRedisDel
            // 
            btnRedisDel.Location = new Point(350, 60);
            btnRedisDel.Name = "btnRedisDel";
            btnRedisDel.Size = new Size(150, 30);
            btnRedisDel.TabIndex = 8;
            btnRedisDel.Text = "DEL 删除";
            btnRedisDel.Click += btnRedisDel_Click;
            // 
            // btnRedisExists
            // 
            btnRedisExists.Location = new Point(515, 60);
            btnRedisExists.Name = "btnRedisExists";
            btnRedisExists.Size = new Size(180, 30);
            btnRedisExists.TabIndex = 9;
            btnRedisExists.Text = "EXISTS 存在性";
            btnRedisExists.Click += btnRedisExists_Click;
            // 
            // grpRedisList
            // 
            grpRedisList.Controls.Add(lblRedisListKey);
            grpRedisList.Controls.Add(txtRedisListKey);
            grpRedisList.Controls.Add(lblRedisListValue);
            grpRedisList.Controls.Add(txtRedisListValue);
            grpRedisList.Controls.Add(btnRedisLPush);
            grpRedisList.Controls.Add(btnRedisRPush);
            grpRedisList.Controls.Add(btnRedisLPop);
            grpRedisList.Controls.Add(btnRedisRPop);
            grpRedisList.Controls.Add(lstRedisList);
            grpRedisList.Location = new Point(15, 225);
            grpRedisList.Name = "grpRedisList";
            grpRedisList.Size = new Size(650, 310);
            grpRedisList.TabIndex = 2;
            grpRedisList.TabStop = false;
            grpRedisList.Text = "List 类型操作 (队列/栈)";
            // 
            // lblRedisListKey
            // 
            lblRedisListKey.AutoSize = true;
            lblRedisListKey.Location = new Point(20, 28);
            lblRedisListKey.Name = "lblRedisListKey";
            lblRedisListKey.Size = new Size(45, 24);
            lblRedisListKey.TabIndex = 0;
            lblRedisListKey.Text = "Key:";
            // 
            // txtRedisListKey
            // 
            txtRedisListKey.Location = new Point(60, 25);
            txtRedisListKey.Name = "txtRedisListKey";
            txtRedisListKey.Size = new Size(250, 31);
            txtRedisListKey.TabIndex = 1;
            txtRedisListKey.Text = "mylist";
            // 
            // lblRedisListValue
            // 
            lblRedisListValue.AutoSize = true;
            lblRedisListValue.Location = new Point(20, 58);
            lblRedisListValue.Name = "lblRedisListValue";
            lblRedisListValue.Size = new Size(32, 24);
            lblRedisListValue.TabIndex = 2;
            lblRedisListValue.Text = "值:";
            // 
            // txtRedisListValue
            // 
            txtRedisListValue.Location = new Point(60, 55);
            txtRedisListValue.Name = "txtRedisListValue";
            txtRedisListValue.Size = new Size(250, 31);
            txtRedisListValue.TabIndex = 3;
            // 
            // btnRedisLPush
            // 
            btnRedisLPush.Location = new Point(340, 22);
            btnRedisLPush.Name = "btnRedisLPush";
            btnRedisLPush.Size = new Size(140, 30);
            btnRedisLPush.TabIndex = 4;
            btnRedisLPush.Text = "LPUSH 左入队";
            btnRedisLPush.Click += btnRedisLPush_Click;
            // 
            // btnRedisRPush
            // 
            btnRedisRPush.Location = new Point(490, 22);
            btnRedisRPush.Name = "btnRedisRPush";
            btnRedisRPush.Size = new Size(140, 30);
            btnRedisRPush.TabIndex = 5;
            btnRedisRPush.Text = "RPUSH 右入队";
            btnRedisRPush.Click += btnRedisRPush_Click;
            // 
            // btnRedisLPop
            // 
            btnRedisLPop.Location = new Point(340, 58);
            btnRedisLPop.Name = "btnRedisLPop";
            btnRedisLPop.Size = new Size(140, 30);
            btnRedisLPop.TabIndex = 6;
            btnRedisLPop.Text = "LPOP 左出队";
            btnRedisLPop.Click += btnRedisLPop_Click;
            // 
            // btnRedisRPop
            // 
            btnRedisRPop.Location = new Point(490, 58);
            btnRedisRPop.Name = "btnRedisRPop";
            btnRedisRPop.Size = new Size(140, 30);
            btnRedisRPop.TabIndex = 7;
            btnRedisRPop.Text = "RPOP 右出队";
            btnRedisRPop.Click += btnRedisRPop_Click;
            // 
            // lstRedisList
            // 
            lstRedisList.ItemHeight = 24;
            lstRedisList.Location = new Point(20, 100);
            lstRedisList.Name = "lstRedisList";
            lstRedisList.Size = new Size(610, 196);
            lstRedisList.TabIndex = 8;
            // 
            // grpRedisInfo
            // 
            grpRedisInfo.Controls.Add(btnRedisPing);
            grpRedisInfo.Controls.Add(btnRedisInfo);
            grpRedisInfo.Controls.Add(btnRedisFlushDb);
            grpRedisInfo.Controls.Add(txtRedisInfo);
            grpRedisInfo.Location = new Point(680, 225);
            grpRedisInfo.Name = "grpRedisInfo";
            grpRedisInfo.Size = new Size(665, 310);
            grpRedisInfo.TabIndex = 3;
            grpRedisInfo.TabStop = false;
            grpRedisInfo.Text = "Redis 状态 / 管理";
            // 
            // btnRedisPing
            // 
            btnRedisPing.Location = new Point(20, 25);
            btnRedisPing.Name = "btnRedisPing";
            btnRedisPing.Size = new Size(150, 32);
            btnRedisPing.TabIndex = 0;
            btnRedisPing.Text = "PING 测试";
            btnRedisPing.Click += btnRedisPing_Click;
            // 
            // btnRedisInfo
            // 
            btnRedisInfo.Location = new Point(185, 25);
            btnRedisInfo.Name = "btnRedisInfo";
            btnRedisInfo.Size = new Size(180, 32);
            btnRedisInfo.TabIndex = 1;
            btnRedisInfo.Text = "INFO 服务器信息";
            btnRedisInfo.Click += btnRedisInfo_Click;
            // 
            // btnRedisFlushDb
            // 
            btnRedisFlushDb.Location = new Point(380, 25);
            btnRedisFlushDb.Name = "btnRedisFlushDb";
            btnRedisFlushDb.Size = new Size(180, 32);
            btnRedisFlushDb.TabIndex = 2;
            btnRedisFlushDb.Text = "FLUSHDB 清空当前库";
            btnRedisFlushDb.Click += btnRedisFlushDb_Click;
            // 
            // txtRedisInfo
            // 
            txtRedisInfo.Font = new Font("Consolas", 9F);
            txtRedisInfo.Location = new Point(20, 70);
            txtRedisInfo.Multiline = true;
            txtRedisInfo.Name = "txtRedisInfo";
            txtRedisInfo.ReadOnly = true;
            txtRedisInfo.ScrollBars = ScrollBars.Vertical;
            txtRedisInfo.Size = new Size(625, 230);
            txtRedisInfo.TabIndex = 3;
            // 
            // grpLog
            // 
            grpLog.Controls.Add(txtLog);
            grpLog.Location = new Point(10, 720);
            grpLog.Name = "grpLog";
            grpLog.Size = new Size(1370, 400);
            grpLog.TabIndex = 1;
            grpLog.TabStop = false;
            grpLog.Text = "操作日志";
            // 
            // txtLog
            // 
            txtLog.BackColor = Color.White;
            txtLog.Font = new Font("Consolas", 9F);
            txtLog.Location = new Point(15, 25);
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.Size = new Size(1340, 365);
            txtLog.TabIndex = 0;
            txtLog.Text = "";
            // 
            // btnClearLog
            // 
            btnClearLog.Location = new Point(1280, 2);
            btnClearLog.Name = "btnClearLog";
            btnClearLog.Size = new Size(80, 20);
            btnClearLog.TabIndex = 0;
            btnClearLog.Text = "清空日志";
            btnClearLog.Click += btnClearLog_Click;
            // 
            // MainForm
            // 
            ClientSize = new Size(1390, 1200);
            Controls.Add(tabControl1);
            Controls.Add(grpLog);
            Font = new Font("微软雅黑", 9F);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "力控 / MySQL / Redis 数据桥接工具 (ForceControl 7.x)";
            Load += Form_Load;
            tabControl1.ResumeLayout(false);
            tabForceControl.ResumeLayout(false);
            grpForceConnect.ResumeLayout(false);
            grpForceConnect.PerformLayout();
            grpForceData.ResumeLayout(false);
            grpForceData.PerformLayout();
            grpForceMultiThread.ResumeLayout(false);
            grpForceMultiThread.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMultiRead).EndInit();
            tabMySQL.ResumeLayout(false);
            grpMySQLConn.ResumeLayout(false);
            grpMySQLConn.PerformLayout();
            grpMySQLQuery.ResumeLayout(false);
            grpMySQLQuery.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMySQL).EndInit();
            grpMySQLData.ResumeLayout(false);
            grpMySQLData.PerformLayout();
            tabRedis.ResumeLayout(false);
            grpRedisConn.ResumeLayout(false);
            grpRedisConn.PerformLayout();
            grpRedisString.ResumeLayout(false);
            grpRedisString.PerformLayout();
            grpRedisList.ResumeLayout(false);
            grpRedisList.PerformLayout();
            grpRedisInfo.ResumeLayout(false);
            grpRedisInfo.PerformLayout();
            grpLog.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
