using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

class AddKnowledgeFromLog
{
    static void Main()
    {
        var newKnowledgeItems = new List<string>
        {
            // Git相关知识条目
            "ID:21|Q:如何配置Git用户名和邮箱？|S:全局配置（所有项目生效）：git config --global user.name \"用户名\" 和 git config --global user.email \"邮箱\"；单个项目配置：在项目目录下执行 git config user.name \"用户名\" 和 git config user.email \"邮箱\"。查看配置：git config user.name 和 git config user.email|C:工具|CT:2025-01-15 20:00:00|UT:2025-01-15 20:00:00",

            "ID:22|Q:Git如何克隆指定分支的代码？|S:克隆默认分支：git clone 仓库地址；克隆指定分支：git clone -b 分支名 仓库地址。示例：git clone -b releasev1.0 https://pm.nuctech.tech/project/delivery/software-group/sqc-v1.git。克隆后会自动切换到指定分支。|C:工具|CT:2025-01-15 20:10:00|UT:2025-01-15 20:10:00",

            "ID:23|Q:如何让Git忽略本地配置文件的修改？|S:使用 git update-index --skip-worktree 文件路径。这样Git会忽略该文件的本地修改，不会提交到仓库。示例：git update-index --skip-worktree src/appsettings.Development.json。取消忽略：git update-index --no-skip-worktree 文件路径。查看被忽略的文件：git ls-files -v | grep ^S|C:工具|CT:2025-01-15 20:20:00|UT:2025-01-15 20:20:00",

            "ID:24|Q:Git如何创建新分支并提交代码？|S:完整流程：1. 拉取最新代码：git pull origin develop；2. 创建并切换到新分支：git checkout -b feat/#bug/xxx/描述；3. 修改代码后查看状态：git status；4. 添加文件：git add . ；5. 提交：git commit -m \"fix bug xxx 描述\"；6. 推送到远程：git push origin 分支名；7. 在GitLab创建合并请求（Merge Request）。|C:工具|CT:2025-01-15 20:30:00|UT:2025-01-15 20:30:00",

            "ID:25|Q:Git如何查看文件差异？|S:查看工作区与暂存区的差异：git diff；查看暂存区与最后一次提交的差异：git diff --cached 或 git diff --staged；查看工作区与最后一次提交的差异：git diff HEAD；查看两个分支的差异：git diff 分支1...分支2；查看指定文件的差异：git diff 文件路径。|C:工具|CT:2025-01-15 20:40:00|UT:2025-01-15 20:40:00",

            "ID:26|Q:Git如何切换到指定版本？|S:切换到指定分支：git checkout 分支名；切换到指定提交版本：git checkout 提交哈希值。示例：git checkout 69ce5075。注意：切换到具体提交会进入\"分离头指针\"状态，如需保留修改应创建新分支：git checkout -b 新分支名 提交哈希值。返回主分支：git checkout master 或 git checkout develop|C:工具|CT:2025-01-15 20:50:00|UT:2025-01-15 20:50:00",

            "ID:27|Q:Git常用分支命名规范是什么？|S:常见分支命名规范：1. 主分支：master/main（生产环境）、develop（开发环境）；2. 功能分支：feature/功能名 或 feat/#issue编号/描述；3. 修复分支：fix/bug描述 或 fix/#bug编号/描述；4. 发布分支：release/版本号（如releasev1.0）；5. 热修复分支：hotfix/问题描述。建议使用小写字母和连字符，避免使用空格和特殊字符。|C:工具|CT:2025-01-15 21:00:00|UT:2025-01-15 21:00:00",

            // 数据库相关知识条目
            "ID:28|Q:SQL Server多实例如何配置连接字符串？|S:当同一台机器安装多个SQL Server实例时，连接字符串格式：Server=机器名\\\\实例名;Database=数据库名;User ID=用户名;Password=密码。示例：Server=USER-20211125IC\\\\MSSQLSERVER2016;Database=SQCS;User ID=sa;Password=pstech。使用本机默认实例：Server=. 或 Server=localhost。查看实例名：打开SQL Server配置管理器查看。|C:数据库|CT:2025-01-15 21:10:00|UT:2025-01-15 21:10:00",

            "ID:29|Q:常用的SQL Server连接字符串格式有哪些？|S:1. Windows身份验证：Server=服务器地址;Database=数据库名;Integrated Security=True; 2. SQL Server身份验证：Server=服务器地址;Database=数据库名;User ID=用户名;Password=密码;Persist Security Info=True; 3. 指定端口：Server=IP地址,端口号;... 4. 命名实例：Server=服务器\\\\实例名;... 5. 本地连接：Server=. 或 Server=localhost 或 Server=(local)|C:数据库|CT:2025-01-15 21:20:00|UT:2025-01-15 21:20:00",

            // 项目开发配置相关
            "ID:30|Q:NuGet包编译错误如何解决？|S:当提示找不到NuGet包或版本冲突时：1. 删除用户目录下的NuGet缓存文件夹，路径：C:\\\\Users\\\\用户名\\\\.nuget\\\\packages\\\\包名；2. 清理解决方案：生成->清理解决方案；3. 删除项目bin和obj文件夹；4. 重新还原NuGet包：在解决方案上右键->还原NuGet包；5. 重新生成解决方案。如toolkit.imgcontrols报错，删除对应版本文件夹后重新编译。|C:编程|CT:2025-01-15 21:30:00|UT:2025-01-15 21:30:00",

            "ID:31|Q:如何在ABP框架中添加新的功能菜单？|S:完整步骤：1. 在Core项目的Features中定义菜单常量；2. 在FeatureProvider中注册菜单；3. 在AuthorizationProvider中添加权限；4. 在EFDatabaseMigrator的DefaultEditionCreator中添加菜单项；5. 运行EFDatabaseMigrator写入数据库；6. 在NavigationProvider中添加菜单导航；7. 在客户端Module中注册View和ViewModel；8. 在Localization资源文件中添加多语言翻译；9. 在appsettings.json中配置菜单显示。|C:编程|CT:2025-01-15 21:40:00|UT:2025-01-15 21:40:00",

            "ID:32|Q:ABP框架如何配置本地化资源文件？|S:1. 创建Excel格式的本地化文件（.xls），第一列为Key，后续列为各语言翻译；2. 将Excel文件放在Localizations文件夹下；3. 设置Excel文件属性为\"如果较新则复制\"；4. 在Module的PreInitialize方法中注册：Configuration.Localization.Sources.Add(new DictionaryBasedLocalizationSource(资源名, new ExcelFileLocalizationDictionaryProvider(\"路径\")))；5. 在代码中使用：L(\"Key\")获取翻译文本。|C:编程|CT:2025-01-15 21:50:00|UT:2025-01-15 21:50:00",

            "ID:33|Q:appsettings配置文件的作用和使用方法？|S:appsettings.json是.NET Core应用的配置文件。常见配置项：1. 数据库连接字符串ConnectionStrings；2. 应用设置AppSettings（如业务类型、机场代码、工作站类型等）；3. 日志配置Logging；4. API地址配置。环境特定配置：appsettings.Development.json（开发）、appsettings.Production.json（生产）。读取配置：IConfiguration注入后使用Configuration[\"Key\"]或Configuration.GetSection(\"Section\")。|C:编程|CT:2025-01-15 22:00:00|UT:2025-01-15 22:00:00",

            "ID:34|Q:开发环境如何配置hosts文件访问内网服务？|S:1. 找到hosts文件位置：C:\\\\Windows\\\\System32\\\\drivers\\\\etc\\\\hosts；2. 使用管理员权限打开记事本；3. 添加IP和域名映射，格式：IP地址 空格 域名。示例：192.168.1.251 nc-xa.nuctech.tech；4. 保存文件（可能需要先修改文件权限）；5. 刷新DNS缓存：ipconfig /flushdns；6. 测试：ping 域名 查看是否解析到正确IP。|C:系统|CT:2025-01-15 22:10:00|UT:2025-01-15 22:10:00",

            "ID:35|Q:如何配置WebDAV连接到网络存储？|S:WebDAV是基于HTTP的文件共享协议。Windows配置：1. 打开文件资源管理器；2. 右键\"此电脑\"->\"映射网络驱动器\"；3. 输入WebDAV地址（如https://nc-xa.nuctech.tech/remote.php/dav/files/用户名）；4. 勾选\"使用其他凭据连接\"；5. 输入用户名和密码；6. 完成后可像本地磁盘一样访问。Linux使用：mount -t davfs WebDAV地址 挂载点。|C:网络|CT:2025-01-15 22:20:00|UT:2025-01-15 22:20:00",

            "ID:36|Q:Swagger文档如何访问和使用？|S:Swagger是API文档和测试工具。访问方式：在浏览器打开 http://服务器地址:端口/swagger/index.html。示例：http://localhost:6001/swagger/index.html。使用方法：1. 展开API接口查看请求参数和响应格式；2. 点击\"Try it out\"测试接口；3. 填写参数后点击\"Execute\"执行；4. 查看响应结果和状态码。在生产环境建议禁用Swagger以提高安全性。|C:编程|CT:2025-01-15 22:30:00|UT:2025-01-15 22:30:00",

            "ID:37|Q:Git合并请求（Merge Request）如何创建？|S:在GitLab中创建MR的步骤：1. 推送代码到远程分支：git push origin 分支名；2. 登录GitLab进入项目页面；3. 点击\"Merge Requests\"->\"New merge request\"；4. 选择源分支（你的功能分支）和目标分支（如develop）；5. 填写标题和描述（说明改动内容）；6. 指定审核人员（Reviewers）；7. 点击\"Create merge request\"。也可使用PowerShell脚本自动创建（如create_mr.ps1）。|C:工具|CT:2025-01-15 22:40:00|UT:2025-01-15 22:40:00",

            "ID:38|Q:如何在不同环境间同步代码文件？|S:使用文件同步工具（如iSync）的步骤：1. 配置服务端路径（远程开发环境）和本地文件夹路径；2. 打开同步工具后切换到项目文件夹；3. 点击比较查看差异文件；4. 对于无法自动比较的文件（如JSON），需要手工检查和替换；5. 选择需要同步的文件并执行同步；6. 注意：忽略.git文件夹，避免破坏版本控制；7. 同步后在远程环境使用Git提交更改。|C:工具|CT:2025-01-15 22:50:00|UT:2025-01-15 22:50:00",

            "ID:39|Q:如何在GitLab记录和登记工时？|S:GitLab工时记录格式：在议题（Issue）回复中使用 /spend 命令。格式：/spend 时长 日期（可选） 和 工作描述。示例：/spend 8h 【中心立项】 #650 处理判图站待处理任务显示问题。补登某日期工时：/spend 8h 2025-03-18 人员绩效管理界面优化。工时会自动统计到项目报表中，便于项目管理和绩效考核。|C:工具|CT:2025-01-15 23:00:00|UT:2025-01-15 23:00:00",

            "ID:40|Q:开发环境如何配置代理访问GitLab？|S:访问公司内网GitLab时的代理配置：1. 确认不使用全局代理（关闭VPN软件，猫咪图标应为紫色而非橙色或绿色）；2. 如需代理，在Git Bash中配置：git config --global http.proxy http://代理地址:端口；3. 取消代理：git config --global --unset http.proxy；4. 或直接在公司网络环境访问：https://pm.nuctech.tech 无需代理；5. 检查网络连通性：ping pm.nuctech.tech。|C:网络|CT:2025-01-15 23:10:00|UT:2025-01-15 23:10:00"
        };

        // 读取现有的Knowledge.txt
        string filePath = "Knowledge.txt";
        var existingLines = File.Exists(filePath)
            ? new List<string>(File.ReadAllLines(filePath, Encoding.UTF8))
            : new List<string>();

        // 添加新的知识条目
        existingLines.AddRange(newKnowledgeItems);

        // 写回文件
        File.WriteAllLines(filePath, existingLines, Encoding.UTF8);

        Console.WriteLine("成功添加 {0} 条新知识到Knowledge.txt", newKnowledgeItems.Count);
        Console.WriteLine("当前知识库总计 {0} 条记录", existingLines.Count);
    }
}
