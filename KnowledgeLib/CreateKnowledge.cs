using System;
using System.IO;
using System.Text;

class CreateKnowledge
{
    static void Main()
    {
        var lines = new string[]
        {
            "ID:1|Q:如何在C#中读取文本文件？|S:使用System.IO.File.ReadAllLines()方法可以读取文本文件的所有行。示例代码：string[] lines = File.ReadAllLines(\"文件路径.txt\");|C:编程|CT:2025-01-15 10:30:00|UT:2025-01-15 10:30:00",
            "ID:2|Q:Windows Forms中如何实现搜索高亮显示？|S:可以使用RichTextBox控件，配合SelectionBackColor属性来实现文本高亮。先使用Find方法查找文本位置，然后设置选中文本的背景色。|C:编程|CT:2025-01-15 11:00:00|UT:2025-01-15 11:00:00",
            "ID:3|Q:如何解决找不到引用命名空间错误？|S:1. 检查项目引用中是否添加了相应的程序集；2. 在代码顶部添加using语句；3. 确保.NET Framework版本兼容；4. 清理并重新生成解决方案。|C:编程|CT:2025-01-15 12:00:00|UT:2025-01-15 12:00:00",
            "ID:4|Q:数据库连接字符串配置在哪里？|S:可以在App.config或Web.config文件的connectionStrings节点中配置。示例：<add name=\"MyDB\" connectionString=\"Server=localhost;Database=MyDatabase;...\" providerName=\"System.Data.SqlClient\" />|C:数据库|CT:2025-01-15 13:00:00|UT:2025-01-15 13:00:00",
            "ID:5|Q:如何备份SQL Server数据库？|S:使用SSMS：右键数据库->任务->备份->选择完整备份；或使用T-SQL命令：BACKUP DATABASE [数据库名] TO DISK = 'D:\\Backup\\数据库名.bak' WITH FORMAT;|C:数据库|CT:2025-01-15 14:00:00|UT:2025-01-15 14:00:00",
            "ID:6|Q:Git如何撤销最近一次提交？|S:如果只是想修改提交信息：git commit --amend；如果想完全撤销：git reset --soft HEAD~1（保留更改）或 git reset --hard HEAD~1（丢弃更改）|C:工具|CT:2025-01-15 15:00:00|UT:2025-01-15 15:00:00",
            "ID:7|Q:网络请求超时如何处理？|S:1. 增加HttpClient的Timeout属性值；2. 使用异步方法配合CancellationToken；3. 实现重试机制；4. 检查网络连接和防火墙设置；5. 优化服务器响应时间。|C:网络|CT:2025-01-15 16:00:00|UT:2025-01-15 16:00:00",
            "ID:8|Q:如何配置IIS应用程序池？|S:打开IIS管理器->应用程序池->选择目标池->高级设置。关键配置：.NET CLR版本、托管管道模式、启动模式、回收设置、标识等。建议根据应用需求调整内存限制和CPU使用率。|C:系统|CT:2025-01-15 17:00:00|UT:2025-01-15 17:00:00",
            "ID:9|Q:SQL Server不能通过IP远程访问怎么办？|S:【完整解决方案】1. 启用TCP/IP协议：打开SQL Server配置管理器->SQL Server网络配置->实例的协议->启用TCP/IP；2. 配置TCP/IP端口：右键TCP/IP->属性->IP地址->IPAll->TCP端口设为1433；3. 重启SQL Server服务；4. 开启SQL Server Browser服务并设为自动启动；5. 配置Windows防火墙：添加入站规则允许1433端口；6. 启用混合身份验证：SSMS右键服务器->属性->安全性->SQL Server和Windows身份验证模式；7. 创建SQL登录账号并授权；8. 测试连接：使用telnet 服务器IP 1433测试端口是否通；9. 连接字符串示例：Server=192.168.1.100,1433;Database=MyDB;User Id=sa;Password=***;|C:数据库|CT:2025-01-15 18:00:00|UT:2025-01-15 18:00:00",
            "ID:10|Q:如何检查SQL Server端口是否开放？|S:方法1：在SQL Server服务器上运行 netstat -ano | findstr 1433 查看端口监听状态；方法2：在客户端使用 telnet 服务器IP 1433 测试连接；方法3：使用PortQry工具：portqry -n 服务器IP -p tcp -e 1433；方法4：SQL Server配置管理器中查看TCP/IP属性的IP地址标签页。|C:数据库|CT:2025-01-15 18:10:00|UT:2025-01-15 18:10:00",
            "ID:11|Q:SQL Server身份验证模式如何修改？|S:1. 打开SSMS连接到数据库；2. 右键服务器实例->属性；3. 选择\"安全性\"页面；4. 在\"服务器身份验证\"区域选择\"SQL Server和Windows身份验证模式\"；5. 点击确定；6. 重启SQL Server服务使更改生效。注意：修改后需要创建SQL登录账号才能使用SQL Server身份验证。|C:数据库|CT:2025-01-15 18:20:00|UT:2025-01-15 18:20:00",
            "ID:12|Q:防火墙如何开放SQL Server端口？|S:Windows防火墙配置步骤：1. 打开控制面板->Windows Defender防火墙->高级设置；2. 点击\"入站规则\"->\"新建规则\"；3. 选择\"端口\"->下一步；4. 选择TCP，特定本地端口输入1433->下一步；5. 选择\"允许连接\"->下一步；6. 勾选域、专用、公用->下一步；7. 输入规则名称如\"SQL Server\"->完成。Linux系统使用：firewall-cmd --permanent --add-port=1433/tcp && firewall-cmd --reload|C:系统|CT:2025-01-15 18:30:00|UT:2025-01-15 18:30:00",
            "ID:13|Q:Entity Framework连接SQL Server报错怎么办？|S:常见错误及解决方案：1. 连接字符串错误：检查Server、Database、User Id、Password是否正确；2. 提供程序未找到：安装对应版本的EntityFramework和System.Data.SqlClient NuGet包；3. 网络相关错误：确保SQL Server允许远程连接且防火墙已开放；4. 登录失败：检查SQL Server身份验证模式和用户权限；5. 超时错误：在连接字符串中添加 Connection Timeout=30。|C:数据库|CT:2025-01-15 18:40:00|UT:2025-01-15 18:40:00",
            "ID:14|Q:如何查看SQL Server当前连接数？|S:使用以下T-SQL查询：SELECT DB_NAME(dbid) as 数据库名, COUNT(dbid) as 连接数 FROM sys.sysprocesses WHERE dbid > 0 GROUP BY dbid, DB_NAME(dbid) ORDER BY 连接数 DESC; 查看所有连接详情：SELECT session_id, login_name, host_name, program_name, client_interface_name FROM sys.dm_exec_sessions WHERE is_user_process = 1;|C:数据库|CT:2025-01-15 18:50:00|UT:2025-01-15 18:50:00",
            "ID:15|Q:C#如何实现异步文件读取？|S:使用async/await模式：public async Task<string> ReadFileAsync(string path) { using (StreamReader reader = new StreamReader(path, Encoding.UTF8)) { return await reader.ReadToEndAsync(); } } 或使用File类：string content = await File.ReadAllTextAsync(path, Encoding.UTF8);|C:编程|CT:2025-01-15 19:00:00|UT:2025-01-15 19:00:00",
            "ID:16|Q:如何解决端口被占用问题？|S:1. 查找占用端口的进程：netstat -ano | findstr 端口号；2. 记下最后一列的PID；3. 查看进程详情：tasklist | findstr PID号；4. 结束进程：taskkill /F /PID 进程号；5. 或使用资源监视器：运行resmon->网络->侦听端口，找到对应端口右键结束进程。|C:系统|CT:2025-01-15 19:10:00|UT:2025-01-15 19:10:00",
            "ID:17|Q:Visual Studio编译错误MSB3644如何解决？|S:错误原因：找不到.NET Framework SDK引用程序集。解决方法：1. 安装对应版本的.NET Framework Developer Pack；2. 修改项目文件，添加<FrameworkPathOverride>指向正确的引用程序集路径；3. 使用Visual Studio Installer修复或添加.NET桌面开发工作负载；4. 检查PATH环境变量是否包含.NET Framework路径。|C:编程|CT:2025-01-15 19:20:00|UT:2025-01-15 19:20:00",
            "ID:18|Q:Docker容器如何访问宿主机的SQL Server？|S:1. Windows系统：使用host.docker.internal作为服务器地址，连接字符串：Server=host.docker.internal,1433;...；2. Linux系统：使用宿主机的网关IP（通常是172.17.0.1）或使用--network host模式运行容器；3. 确保SQL Server允许远程连接且防火墙已开放1433端口；4. 在SQL Server中创建允许从任何IP连接的登录账号。|C:数据库|CT:2025-01-15 19:30:00|UT:2025-01-15 19:30:00",
            "ID:19|Q:WinForms应用如何实现主题切换？|S:1. 创建主题类存储颜色方案；2. 使用递归遍历所有控件设置BackColor、ForeColor等属性；3. 保存主题选择到配置文件；4. 示例代码：private void ApplyTheme(Control control, Theme theme) { control.BackColor = theme.BackColor; control.ForeColor = theme.ForeColor; foreach(Control child in control.Controls) ApplyTheme(child, theme); }|C:编程|CT:2025-01-15 19:40:00|UT:2025-01-15 19:40:00",
            "ID:20|Q:如何优化SQL Server查询性能？|S:1. 添加合适的索引（避免过度索引）；2. 避免SELECT *，只查询需要的列；3. 使用WHERE条件过滤数据；4. 避免在WHERE子句中使用函数；5. 使用EXISTS代替IN；6. 分页查询使用OFFSET FETCH；7. 定期更新统计信息：UPDATE STATISTICS；8. 使用执行计划分析瓶颈；9. 避免隐式类型转换；10. 合理使用存储过程。|C:数据库|CT:2025-01-15 19:50:00|UT:2025-01-15 19:50:00"
        };

        File.WriteAllLines("Knowledge.txt", lines, Encoding.UTF8);
        Console.WriteLine("Knowledge.txt已创建（UTF-8编码）");
        Console.WriteLine("共写入 {0} 条记录", lines.Length);
    }
}
