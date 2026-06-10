using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

class Batch4
{
    static void Main()
    {
        var newKnowledgeItems = new List<string>
        {
            // Entity Framework数据库迁移
            "ID:71|Q:Entity Framework如何添加数据库字段并迁移？|S:完整步骤：1. 在实体类中添加字段属性，如：public bool ScanA2B { get; set; } = true; 2. 将Migrations项目设置为启动项目；3. 打开程序包管理器控制台，选择默认项目为Migrations；4. 输入命令：Add-Migration 描述性名字（如Add_ScanA2B_DeviceDisplayConfig）；5. 系统自动生成迁移文件xxxxxx_Add_ScanA2B_DeviceDisplayConfig.cs；6. 在迁移文件中的Up方法添加：migrationBuilder.AddColumn，在Down方法添加：migrationBuilder.DropColumn；7. 运行Update-Database或启动EFDatabaseMigrator应用迁移。删除迁移：Remove-Migration 迁移名。|C:数据库|CT:2025-01-16 05:00:00|UT:2025-01-16 05:00:00",

            "ID:72|Q:如何在ABP框架中添加新功能菜单的完整流程？|S:8步完整流程：1. 在Core项目的Features中定义菜单常量（如SQCSFeatures.PersonnelPerformance）；2. 在EFDatabaseMigrator的DefaultEditionCreator中添加：CreateFeatureIfNotExists(defaultEdition.Id, SQCSFeatures.PersonnelPerformance, true)；3. 运行EFDatabaseMigrator将菜单项写入数据库AbpFeature表；4. 在SQCSNavigationProvider中添加菜单导航（控制菜单顺序）；5. 在客户端Module中定义菜单项；6. 在MenuNames中定义菜单名称；7. 创建本地化资源文件.xls并设置属性为\\\"如果较新则复制\\\"；8. 在PreInitialize中注册本地化源。|C:编程|CT:2025-01-16 05:10:00|UT:2025-01-16 05:10:00",

            "ID:73|Q:历史复审配置与实时复审有什么区别？|S:主要区别：1. 配置文件不同：实时复审用appsettings.InTimeReinspection.json，历史复审用appsettings.OutTimeReinspection.json；2. RabbitMQ路由不同：实时复审用/intime_reinspect，历史复审用/outtime_reinspect；3. 任务数量配置：历史复审有MaxOutTimeReinspectTasks配置（默认10000），控制一次最多生成的任务数；4. 时间范围：实时复审针对新鲜图像（当天或近期），历史复审可查询历史任意时间段；5. 界面布局相同：都包括机场、业务类型、时间范围、AI判图结果、判图员结果、安检通道等筛选条件。|C:编程|CT:2025-01-16 05:20:00|UT:2025-01-16 05:20:00",

            "ID:74|Q:图像导出功能有哪些类型及实现方式？|S:质控系统支持4种导出方式：1. ExportDatas：导出到U盘保存为CSV文件（包含图像元数据）；2. BurnImages：刻录到光盘；3. ExportImages：导出选中图像保存为指定格式（TIFF、IMG、PNG、JPEG等）；4. ExportShareImages：导出到共享文件夹保存为CSV格式。实现位置：Nuctech.Client.SQCS.Queries.Services.Imp.IntegratedImageConvertService。注意：导出PNG/JPEG时需包含复审标记框，检查SqcUserMarks字段并使用JsonConvert反序列化标记数据。|C:编程|CT:2025-01-16 05:30:00|UT:2025-01-16 05:30:00",

            "ID:75|Q:如何实现带进度条的大数据量Excel导出？|S:分三步实现：1. ExportExcelCreateHeader创建表头（dataStartRow=2，数据从第3行开始）；2. ExportExcelCreateRows分批写入数据（每批处理一定数量避免内存溢出）；3. ExportExcelSaveFile保存文件。核心逻辑：在ExportExcelAsync中，判断start参数，第一条创建表头，中间批次写入数据，最后一条保存文件。进度显示：使用Progress或IProgress<T>接口报告进度百分比。测试技巧：可通过循环复制数据模拟大量记录：for (int i = 0; i < 10; i++) imageLists.AddRange(imageList);|C:编程|CT:2025-01-16 05:40:00|UT:2025-01-16 05:40:00",

            "ID:76|Q:图像标记框数据如何保存和显示？|S:标记框保存在SqcUserMarks字段中，格式为JSON字符串。数据结构：[{\\\"type\\\":0,\\\"sub_type\\\":0,\\\"view_id\\\":0,\\\"category\\\":\\\"火种类\\\",\\\"ObjectName\\\":\\\"打火机\\\",\\\"x\\\":0.0,\\\"y\\\":0.0,...}]。读取和显示：1. 判断是否有标记：if (!integratedImage.SqcUserMarks.IsNullOrEmpty())；2. 反序列化：var ctrlMarks = JsonConvert.DeserializeObject<CheckClientSuspectMark[]>(integratedImage.SqcUserMarks)；3. 遍历绘制标记框。导出图像时必须包含标记框，否则复审质控员的标注会丢失。|C:编程|CT:2025-01-16 05:50:00|UT:2025-01-16 05:50:00",

            "ID:77|Q:如何配置共享文件夹并设置访问权限？|S:Windows共享文件夹配置：1. 右键点击文件夹选择\\\"属性\\\"；2. 切换到\\\"共享\\\"选项卡，点击\\\"高级共享\\\"；3. 勾选\\\"共享此文件夹\\\"，设置共享名称；4. 点击\\\"权限\\\"按钮，添加或删除用户；5. 分配权限级别：读取、更改、完全控制；6. 切换到\\\"安全\\\"选项卡，点击\\\"编辑\\\"；7. 添加Everyone或特定用户，分配NTFS权限；8. 确认并保存。访问共享：\\\\\\\\计算机名\\\\共享名 或 \\\\\\\\IP地址\\\\共享名。注意：网络共享和NTFS权限取交集，两者都需要配置。|C:系统|CT:2025-01-16 06:00:00|UT:2025-01-16 06:00:00",

            "ID:78|Q:安检机图像显示顺序如何根据过图方向配置？|S:问题：不同安检机左右顺序不一致，邻图显示顺序与实际不符。解决方案：1. 在DeviceDisplayConfigDto实体类添加字段：public int ScanA2B { get; set; } = 1（表示过图方向，1为A到B，0为B到A）；2. 数据库表DeviceDisplayConfig添加列ScanA2B；3. 使用Entity Framework迁移更新数据库；4. 同步功能从FTP读取Setting.ini获取过图方向；5. 显示图像时根据ScanA2B值决定左右顺序。配置来源：从安检机FTP的Setting.ini文件中读取ScanA2B参数。|C:编程|CT:2025-01-16 06:10:00|UT:2025-01-16 06:10:00",

            "ID:79|Q:多实例SQL Server如何配置连接？|S:当同一台机器安装多个SQL Server实例（如SQLSERVER2008和SQLSERVER2016）时，连接字符串格式：Server=机器名\\\\\\\\实例名;Database=数据库名;User ID=用户名;Password=密码。示例：Server=USER-20211125IC\\\\\\\\MSSQLSERVER2016;Database=SQCS;User ID=sa;Password=pstech。本机连接默认实例：Server=.;Database=SQCS;... 或 Server=localhost;... 或 Server=(local);...。查看实例名：SQL Server配置管理器或运行services.msc查看SQL Server服务名称。注意：所有用到数据库的地方（服务端、客户端、EFDatabaseMigrator）都需要修改连接字符串。|C:数据库|CT:2025-01-16 06:20:00|UT:2025-01-16 06:20:00",

            "ID:80|Q:如何配置同一用户多次登录系统？|S:默认情况下系统不允许同一用户重复登录。配置方法：1. 服务端appsettings.json的CoreSQCSConfig节点添加：\\\"IsAllowSameUserLoginSystemMultipleTimes\\\": true（默认false）；2. 客户端所有配置文件（appsettings.CarryOn.json、appsettings.CheckIn.json、appsettings.Development.json、appsettings.InTimeReinspection.json、appsettings.OutTimeReinspection.json等）的AuthenticationConfig节点添加：\\\"IsRepeatLogined\\\": true；3. 服务端AuthenticateModel和客户端AuthenticateModel、UserLoginInfo添加属性：public bool IsRepeatLogined { get; set; }；4. 在ExecuteLoginCommand和GetAndSaveToken方法中增加判断处理。用途：满足一个用户同时登录不同客户端的需求。|C:编程|CT:2025-01-16 06:30:00|UT:2025-01-16 06:30:00"
        };

        string filePath = "Knowledge.txt";
        var existingLines = File.Exists(filePath)
            ? new List<string>(File.ReadAllLines(filePath, Encoding.UTF8))
            : new List<string>();

        existingLines.AddRange(newKnowledgeItems);
        File.WriteAllLines(filePath, existingLines, Encoding.UTF8);

        Console.WriteLine("成功添加 " + newKnowledgeItems.Count + " 条新知识到Knowledge.txt");
        Console.WriteLine("当前知识库总计 " + existingLines.Count + " 条记录");
    }
}
