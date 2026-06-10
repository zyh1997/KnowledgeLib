$content = @"
ID:1|Q:如何在C#中读取文本文件？|S:使用System.IO.File.ReadAllLines()方法可以读取文本文件的所有行。示例代码：string[] lines = File.ReadAllLines("文件路径.txt");|C:编程|CT:2025-01-15 10:30:00|UT:2025-01-15 10:30:00
ID:2|Q:Windows Forms中如何实现搜索高亮显示？|S:可以使用RichTextBox控件，配合SelectionBackColor属性来实现文本高亮。先使用Find方法查找文本位置，然后设置选中文本的背景色。|C:编程|CT:2025-01-15 11:00:00|UT:2025-01-15 11:00:00
ID:3|Q:如何解决找不到引用命名空间错误？|S:1. 检查项目引用中是否添加了相应的程序集；2. 在代码顶部添加using语句；3. 确保.NET Framework版本兼容；4. 清理并重新生成解决方案。|C:编程|CT:2025-01-15 12:00:00|UT:2025-01-15 12:00:00
ID:4|Q:数据库连接字符串配置在哪里？|S:可以在App.config或Web.config文件的connectionStrings节点中配置。示例：<add name="MyDB" connectionString="Server=localhost;Database=MyDatabase;..." providerName="System.Data.SqlClient" />|C:数据库|CT:2025-01-15 13:00:00|UT:2025-01-15 13:00:00
ID:5|Q:如何备份SQL Server数据库？|S:使用SSMS：右键数据库->任务->备份->选择完整备份；或使用T-SQL命令：BACKUP DATABASE [数据库名] TO DISK = 'D:\Backup\数据库名.bak' WITH FORMAT;|C:数据库|CT:2025-01-15 14:00:00|UT:2025-01-15 14:00:00
ID:6|Q:Git如何撤销最近一次提交？|S:如果只是想修改提交信息：git commit --amend；如果想完全撤销：git reset --soft HEAD~1（保留更改）或 git reset --hard HEAD~1（丢弃更改）|C:工具|CT:2025-01-15 15:00:00|UT:2025-01-15 15:00:00
ID:7|Q:网络请求超时如何处理？|S:1. 增加HttpClient的Timeout属性值；2. 使用异步方法配合CancellationToken；3. 实现重试机制；4. 检查网络连接和防火墙设置；5. 优化服务器响应时间。|C:网络|CT:2025-01-15 16:00:00|UT:2025-01-15 16:00:00
ID:8|Q:如何配置IIS应用程序池？|S:打开IIS管理器->应用程序池->选择目标池->高级设置。关键配置：.NET CLR版本、托管管道模式、启动模式、回收设置、标识等。建议根据应用需求调整内存限制和CPU使用率。|C:系统|CT:2025-01-15 17:00:00|UT:2025-01-15 17:00:00
"@

[System.IO.File]::WriteAllText("Knowledge.txt", $content, [System.Text.Encoding]::UTF8)
Write-Host "Knowledge.txt文件已创建（UTF-8编码）"
