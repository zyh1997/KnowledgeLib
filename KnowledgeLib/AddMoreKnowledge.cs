using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

class AddMoreKnowledge
{
    static void Main()
    {
        var newKnowledgeItems = new List<string>
        {
            // WPF/XAML开发知识
            "ID:41|Q:WPF中如何实现数据绑定？|S:WPF使用Binding进行数据绑定。语法：Text=\"{Binding PropertyName}\"。双向绑定：Text=\"{Binding PropertyName, Mode=TwoWay}\"。绑定到转换器：Text=\"{Binding Path=PropertyName, Converter={StaticResource ConverterName}}\"。在ViewModel中使用INotifyPropertyChanged接口通知属性变更：RaisePropertyChanged(\"PropertyName\")。|C:编程|CT:2025-01-16 00:00:00|UT:2025-01-16 00:00:00",

            "ID:42|Q:WPF如何注册和使用事件？|S:XAML中注册事件：1. 直接绑定：Click=\"btnClick\"；2. 使用Interaction.Triggers（需引用Microsoft.Xaml.Behaviors）：<b:EventTrigger EventName=\"Loaded\"><b:InvokeCommandAction Command=\"{Binding OnLoadedCommand}\" /></b:EventTrigger>。后台代码处理：private void btnClick(object sender, RoutedEventArgs e) { }。ICommand绑定：<Button Command=\"{Binding MyCommand}\" />。|C:编程|CT:2025-01-16 00:10:00|UT:2025-01-16 00:10:00",

            "ID:43|Q:WPF中DataGrid如何动态控制列的显示隐藏？|S:方法1：在代码中访问DataGrid的Columns集合：dataGrid.Columns[index].Visibility = Visibility.Collapsed; 方法2：在XAML中绑定Visibility：<DataGridTextColumn Visibility=\"{Binding IsShowColumn, Converter={StaticResource BoolToVisibilityConverter}}\" />。方法3：在OnLoaded事件中删除列：AllFields.RemoveAt(index)。注意：需先在XAML中给DataGrid命名：x:Name=\"dataGrid\"。|C:编程|CT:2025-01-16 00:20:00|UT:2025-01-16 00:20:00",

            "ID:44|Q:WPF如何实现颜色转换器？|S:创建转换器类继承IValueConverter：public class ColorConverter : IValueConverter { public object Convert(object value, ...) { if (value.ToString() == \"找回\") return Brushes.Green; else return Brushes.Red; } }。在XAML中注册：<UserControl.Resources><local:ColorConverter x:Key=\"ColorConverter\"/></UserControl.Resources>。使用：Foreground=\"{Binding Path=PropertyName, Converter={StaticResource ColorConverter}}\"。|C:编程|CT:2025-01-16 00:30:00|UT:2025-01-16 00:30:00",

            "ID:45|Q:WPF中如何实现鼠标双击事件？|S:方法1：直接使用MouseDoubleClick事件（仅部分控件支持）：MouseDoubleClick=\"OnMouseDoubleClick\"。方法2：使用MouseLeftButtonDown判断点击次数：private void OnMouseDown(object sender, MouseButtonEventArgs e) { if (e.ClickCount == 2) { // 双击逻辑 } }。方法3：使用Interaction.Triggers：<b:EventTrigger EventName=\"MouseDoubleClick\"><b:InvokeCommandAction Command=\"{Binding DoubleClickCommand}\" /></b:EventTrigger>。|C:编程|CT:2025-01-16 00:40:00|UT:2025-01-16 00:40:00",

            // ABP框架知识
            "ID:46|Q:ABP框架中Repository如何使用？|S:Repository是仓储模式，用于数据访问。使用方法：1. 注入仓储：private readonly IRepository<实体类> _repository；2. 查询所有：var list = await _repository.GetAllListAsync()；3. 条件查询：var list = await _repository.GetAllListAsync(u => u.Name == \"test\")；4. 分页查询：var query = _repository.GetAll().Skip((pageIndex-1)*pageSize).Take(pageSize)；5. 无跟踪查询（性能优化）：query.AsNoTracking()。|C:编程|CT:2025-01-16 00:50:00|UT:2025-01-16 00:50:00",

            "ID:47|Q:ABP框架中Dto和实体类的映射如何配置？|S:使用AutoMapper进行映射。步骤：1. 创建映射配置类继承Profile；2. 在构造函数中配置映射：CreateMap<Entity, Dto>()；3. 双向映射：CreateMap<Entity, Dto>().ReverseMap()；4. 自定义映射：CreateMap<Entity, Dto>().ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.FullName))；5. 注册配置：Configuration.Modules.AbpAutoMapper().Configurators.Add(config => { })；6. 使用：var dto = entity.MapTo<Dto>();。|C:编程|CT:2025-01-16 01:00:00|UT:2025-01-16 01:00:00",

            "ID:48|Q:ABP框架分页查询如何实现？|S:完整实现步骤：1. 定义分页输入Dto继承PagedResultRequestDto，包含PageIndex和PageSize；2. 查询总数：int totalCount = await query.CountAsync()；3. 分页查询：var items = await query.Skip((input.PageIndex-1)*input.PageSize).Take(input.PageSize).ToListAsync()；4. 返回分页结果：return new PagedResultDto<Dto>(totalCount, items.MapTo<List<Dto>>())；5. 客户端处理：TotalCount = result.TotalCount; Items = new ObservableCollection<Item>(result.Items)。|C:编程|CT:2025-01-16 01:10:00|UT:2025-01-16 01:10:00",

            "ID:49|Q:ABP框架中WhereIf如何使用？|S:WhereIf用于条件查询，当条件为true时才应用Where。语法：query.WhereIf(条件, 表达式)。示例：var query = _repository.GetAll().WhereIf(!string.IsNullOrEmpty(name), u => u.Name.Contains(name)).WhereIf(beginTime != null, u => u.CreateTime >= beginTime).WhereIf(endTime != null, u => u.CreateTime <= endTime)；好处：避免多个if判断，使代码更简洁。注意：需引用Abp.Linq.Extensions命名空间。|C:编程|CT:2025-01-16 01:20:00|UT:2025-01-16 01:20:00",

            "ID:50|Q:ABP框架授权特性AbpAuthorize如何使用？|S:用于接口权限控制。使用方法：1. 在接口方法上添加特性：[AbpAuthorize] 或 [AbpAuthorize(\"PermissionName\")]；2. 在AuthorizationProvider中定义权限：context.CreatePermission(\"PermissionName\", L(\"DisplayName\"))；3. 在Feature中定义功能：CreateFeature(\"FeatureName\", defaultValue: \"true\")；4. 用户访问时系统自动验证权限；5. 客户端调用无权限接口时返回401未授权。示例：[AbpAuthorize(\"SQCS.PersonnelPerformance\")]。|C:编程|CT:2025-01-16 01:30:00|UT:2025-01-16 01:30:00",

            // SQL查询优化
            "ID:51|Q:SQL中如何查询组织层级结构？|S:使用自连接查询。查询科室（二级）：SELECT b.* FROM InspectorWorkGroup a JOIN InspectorWorkGroup b ON a.Id=b.ParentId WHERE a.ParentId IS NULL；查询班组（三级）：SELECT c.* FROM InspectorWorkGroup a JOIN InspectorWorkGroup b ON a.Id=b.ParentId JOIN InspectorWorkGroup c ON b.Id=c.ParentId；LINQ写法：from a in list join b in list on a.Id equals b.ParentId where a.ParentId == null select b；适用于部门、组织等树形结构查询。|C:数据库|CT:2025-01-16 01:40:00|UT:2025-01-16 01:40:00",

            "ID:52|Q:SQL如何查询前N条和后N条记录？|S:查询前N条：SELECT TOP(N) * FROM Table WHERE Id<当前Id ORDER BY Id DESC；查询后N条：SELECT TOP(N) * FROM Table WHERE Id>当前Id ORDER BY Id；查询并保持正序：SELECT * FROM (SELECT TOP(N) * FROM Table WHERE Id<当前Id ORDER BY Id DESC) t ORDER BY t.Id；LINQ写法：query.Where(x => x.Id < currentId).OrderByDescending(x => x.Id).Take(N)；常用于分页、邻近记录查询等场景。|C:数据库|CT:2025-01-16 01:50:00|UT:2025-01-16 01:50:00",

            "ID:53|Q:LINQ查询如何避免超时？|S:优化技巧：1. 使用AsNoTracking()禁用实体跟踪提高性能；2. 避免在循环中查询数据库，改用Join或Include；3. 使用ToList()将LINQ转为内存查询：var list = query.ToList()；4. 分步查询减少复杂度：先查主表再关联；5. 使用group by代替多次Select：group type by type.BusinessType into result select new { Count = result.Count() }；6. 添加合适的数据库索引；7. 连接字符串添加超时设置：Connection Timeout=60。|C:数据库|CT:2025-01-16 02:00:00|UT:2025-01-16 02:00:00",

            // 项目配置和业务知识
            "ID:54|Q:如何配置工作站类型WorkstationModel？|S:在appsettings.json的WorkStationConfig中配置：\"WorkstationModel\": 数字。类型说明：0=管理员工作站（可配置所有功能）；1=质控员判图站；2=实时复审站；3=历史复审站。不同类型工作站显示不同菜单和功能。示例：管理员站配置通道号、设备参数等；判图站只显示判图相关功能。配置位置：Nuctech.Client.SQCS.CQWorkStation\\appsettings.Development.json。|C:编程|CT:2025-01-16 02:10:00|UT:2025-01-16 02:10:00",

            "ID:55|Q:业务类型BusinessType有哪些及如何配置？|S:业务类型包括：CheckIn（行检）、CarryOn（旅检）、Cargo（货检）。配置位置：服务端appsettings.json中：\"BusinessType\": \"CarryOn\"。作用：1. 区分不同安检场景的数据；2. 统计报表按业务类型分组；3. 图像查询按业务类型筛选。注意：客户端和服务端、复审引擎的配置必须一致。SQL查询：SELECT BusinessType FROM XRayImageIntegratedInfo GROUP BY BusinessType。|C:编程|CT:2025-01-16 02:20:00|UT:2025-01-16 02:20:00",

            "ID:56|Q:如何实现条件化显示配置（如IsShowAirport）？|S:完整实现步骤：1. 在appsettings.json添加配置：\"SystemSettingConfig\": { \"IsShowAirport\": \"true\" }；2. 创建配置类：public class SystemSettingConfig { public bool IsShowAirport { get; set; } }；3. 在构造函数中注入配置：public MyClass(SystemSettingConfig config)；4. 根据配置控制显示：if(config.IsShowAirport) { panel.Visibility = Visibility.Visible; } else { panel.Visibility = Visibility.Collapsed; }；5. 动态删除列：AllFields.RemoveAt(index)。|C:编程|CT:2025-01-16 02:30:00|UT:2025-01-16 02:30:00",

            "ID:57|Q:如何实现三级联动下拉框（机场-科室-班组）？|S:实现思路：1. 选择机场时清空科室和班组：SelectedDepartment = null; SelectedGroup = null；2. 加载科室列表：DepartmentItems = await GetDepartments(airportName)；3. 选择科室时清空班组并加载班组列表；4. 属性变更通知：private string _selected; public string Selected { get { return _selected; } set { if (_selected != value) { _selected = value; RaisePropertyChanged(\"Selected\"); LoadNextLevel(); } } }；5. 服务端提供级联查询接口。|C:编程|CT:2025-01-16 02:40:00|UT:2025-01-16 02:40:00",

            // 开发技巧和工具
            "ID:58|Q:WPF中如何实现等待加载遮罩层？|S:使用DialogService的WaitingDialog方法。用法：using (_dialogService.WaitingDialog()) { // 执行耗时操作，如数据加载 var data = await LoadDataAsync(); }。作用：1. 显示加载动画；2. 防止用户重复点击；3. 自动在操作完成后关闭。注意：必须使用using语句确保遮罩层正确关闭。也可手动控制：var dialog = _dialogService.WaitingDialog(); try { } finally { dialog.Dispose(); }。|C:编程|CT:2025-01-16 02:50:00|UT:2025-01-16 02:50:00",

            "ID:59|Q:如何注册View和ViewModel的对应关系？|S:在Module的Initialize方法中注册。方法1：ViewModelLocationProvider.Register<MyView, MyViewModel>();（导航时自动实例化ViewModel）。方法2：IocManager.RegisterForNavigation<MyView>(\"NavigationKey\");（用于菜单导航）。方法3：IocManager.RegisterDialog<MyDialog, MyDialogViewModel>();（用于对话框）。使用：_regionManager.RequestNavigate(\"ContentRegion\", \"NavigationKey\") 或 _dialogService.ShowDialog(\"MyDialog\")。|C:编程|CT:2025-01-16 03:00:00|UT:2025-01-16 03:00:00",

            "ID:60|Q:Entity Framework如何避免循环引用问题？|S:解决方案：1. 在查询时使用DTO而非实体：query.Select(x => new Dto { })；2. 使用AsNoTracking()：query.AsNoTracking()；3. 在导航属性上添加[JsonIgnore]特性；4. AutoMapper配置时忽略导航属性：CreateMap<Entity, Dto>().ForMember(dest => dest.Navigation, opt => opt.Ignore())；5. API返回前转换为DTO：return items.MapTo<List<Dto>>();。推荐使用DTO模式，避免直接返回实体类。|C:编程|CT:2025-01-16 03:10:00|UT:2025-01-16 03:10:00"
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
