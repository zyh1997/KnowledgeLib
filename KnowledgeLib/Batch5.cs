using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

class Batch5
{
    static void Main()
    {
        var newKnowledgeItems = new List<string>
        {
            // Prism框架和MVVM模式
            "ID:81|Q:Prism框架中如何注册View和ViewModel的映射关系？|S:在Module的Initialize方法中注册。方法1：ViewModelLocationProvider.Register<MyView, MyViewModel>();（自动关联ViewModel，适用于页面导航）；方法2：IocManager.RegisterForNavigation<MyView>(\\\"MenuKey\\\");（用于菜单导航，通过Key定位页面）；方法3：IocManager.RegisterDialog<MyDialog, MyDialogViewModel>();（注册对话框）。使用示例：_regionManager.RequestNavigate(\\\"ContentRegion\\\", \\\"MenuKey\\\") 或 _dialogService.ShowDialog(\\\"MyDialog\\\")。注意：先Register后才能使用导航。|C:编程|CT:2025-01-16 07:00:00|UT:2025-01-16 07:00:00",

            "ID:82|Q:ABP框架中IocManager如何注册和解析依赖？|S:IocManager是ABP的依赖注入管理器。注册方式：1. 单例注册：IocManager.Register<IMyService, MyService>(DependencyLifeStyle.Singleton)；2. 瞬时注册（每次创建新实例）：IocManager.Register<IMyService, MyService>(DependencyLifeStyle.Transient)；3. 注册AutoMapper配置：IocManager.Register<QueriesAutoMapperConfigurations>(DependencyLifeStyle.Singleton); Configuration.Modules.AbpAutoMapper().Configurators.Add(IocManager.Resolve<QueriesAutoMapperConfigurations>().CreateMappings)。解析：var service = IocManager.Resolve<IMyService>();。|C:编程|CT:2025-01-16 07:10:00|UT:2025-01-16 07:10:00",

            "ID:83|Q:WPF对话框如何实现双击事件打开大图？|S:实现步骤：1. 在XAML中注册MouseLeftButtonDown事件：<Image MouseLeftButtonDown=\\\"Image_MouseLeftButtonDown\\\" />；2. 在ViewModel中定义打开大图的Command；3. 在Module中注册大图对话框：ViewModelLocationProvider.Register<BigImageDialog, BigImageDialogViewModel>(); IocManager.RegisterDialog<BigImageDialog, BigImageDialogViewModel>();；4. 在双击事件处理中调用：_dialogService.ShowDialog(\\\"BigImageDialog\\\", parameters)；5. 设置对话框位置：在Dialog的Loaded事件中设置_window.Left和_window.Top。传递参数使用DialogParameters：var parameters = new DialogParameters { { \\\"ImageGuid\\\", imageGuid } }。|C:编程|CT:2025-01-16 07:20:00|UT:2025-01-16 07:20:00",

            "ID:84|Q:LINQ查询性能慢如何优化？|S:性能优化技巧：1. 避免在循环中查询数据库，改用Join或一次性加载；2. 使用AsNoTracking()禁用实体跟踪：query.AsNoTracking()（只读场景性能提升明显）；3. 优化排序查询：将OrderBy().LastOrDefault()改为OrderByDescending().FirstOrDefault()（速度提升显著）；4. 使用Where筛选后再排序，减少排序数据量；5. 分页查询使用Skip和Take；6. 避免Select * ，只查询需要的字段；7. 使用日志记录：Logger.Debug(\\\"Start\\\"); ... Logger.Debug(\\\"Stop\\\"); 测量性能瓶颈。实测案例：GetAllList().OrderBy().LastOrDefault()耗时长，改为GetAll().Where().OrderByDescending().FirstOrDefault()速度飞快。|C:数据库|CT:2025-01-16 07:30:00|UT:2025-01-16 07:30:00",

            "ID:85|Q:如何实现异步方法和等待对话框配合使用？|S:使用using语句配合WaitingDialog。标准模式：using (_dialogService.WaitingDialog()) { var data = await LoadDataAsync().ConfigureAwait(true); }。ConfigureAwait说明：ConfigureAwait(true)在UI线程继续执行（适用于需要更新UI），ConfigureAwait(false)在任意线程执行（性能更好但不能直接操作UI）。分页加载示例：private async Task ReloadImages(int pgIndex) { _searchDto.PageIndex = pgIndex; using (_dialogService.WaitingDialog()) { PagedResultDto<QCImageResultDto> pagingDto = await _qcImageResultAppService.SearchWithPaging(_searchDto).ConfigureAwait(true); Items = new ObservableCollection<Item>(pagingDto.Items); } }|C:编程|CT:2025-01-16 07:40:00|UT:2025-01-16 07:40:00",

            "ID:86|Q:异常处理和日志记录的最佳实践？|S:try-catch-finally模式：try { var result = await ProcessAsync(); } catch (OperationCanceledException) { throw; // 任务取消异常应向上传递 } catch (Exception ex) { Logger.Error(ex.ToString()); return false; }。Logger使用：Logger.Debug(\\\"调试信息\\\")、Logger.Info(\\\"一般信息\\\")、Logger.Warn(\\\"警告\\\")、Logger.Error(\\\"错误信息\\\")。API异常处理：建议在接口层增加反序列化配置，如果传入冗余参数应抛出异常，防止特权升级和数据篡改。错误提示用户：catch后使用_dialogService.ShowMessage显示友好错误信息。|C:编程|CT:2025-01-16 07:50:00|UT:2025-01-16 07:50:00",

            "ID:87|Q:如何实现多任务并发执行并显示进度？|S:使用Task.WhenAll和进度条组件。步骤：1. 创建任务列表：var tasks = new List<Task<bool>>(); 2. 添加异步任务：tasks.Add(Task.Run(async () => { try { return await ProcessItemAsync(item); } catch (OperationCanceledException) { throw; } catch (Exception ex) { Logger.Error(ex.ToString()); return false; } })); 3. 显示进度并等待完成：var resList = DialogManager.ShowDataProgressBar(_dialogService, tasks.ToList()); 4. 检查结果：if (resList.All(u => u)) { _dialogService.ShowMessage(\\\"操作成功\\\", true); }。支持取消：传入CancellationToken。|C:编程|CT:2025-01-16 08:00:00|UT:2025-01-16 08:00:00",

            "ID:88|Q:WPF ListView如何添加滚动条？|S:使用ScrollViewer控制滚动行为。水平和垂直滚动条配置：<ListView ItemsSource=\\\"{Binding Items}\\\" ScrollViewer.HorizontalScrollBarVisibility=\\\"Disabled\\\" ScrollViewer.VerticalScrollBarVisibility=\\\"Auto\\\" Width=\\\"500\\\" Height=\\\"100\\\">。关键点：1. 必须设定Height，超过高度才显示垂直滚动条；2. 必须设定Width，否则内容会一行显示；3. HorizontalScrollBarVisibility设为Disabled禁用水平滚动，内容自动换行；4. VerticalScrollBarVisibility设为Auto按需显示。可选值：Disabled（禁用）、Auto（自动）、Hidden（隐藏但保留空间）、Visible（始终显示）。|C:编程|CT:2025-01-16 08:10:00|UT:2025-01-16 08:10:00",

            "ID:89|Q:如何配置接口的请求头Authorization？|S:使用Refit库配置HTTP客户端。接口定义：[Headers(\\\"Authorization: Bearer\\\")] [Get(\\\"/api/services/sqcs/XRayImageIntegratedInfo/GetByImageGuid\\\")] Task<XRayImageIntegratedInfoResultDto> GetByImageGuid(string imageGuid);。说明：1. Headers特性添加请求头；2. Authorization: Bearer表示使用Bearer令牌认证；3. Get/Post/Put/Delete特性指定HTTP方法和路径；4. 实际Token在客户端配置中注入，通常从登录响应中获取并保存。完整配置还需在HttpClientHandler中添加Token：request.Headers.Authorization = new AuthenticationHeaderValue(\\\"Bearer\\\", token);|C:编程|CT:2025-01-16 08:20:00|UT:2025-01-16 08:20:00",

            "ID:90|Q:WPF中如何设置控件的可见性Visibility？|S:Visibility属性控制控件显隐。三个枚举值：1. Visible：可见且占用布局空间；2. Hidden：不可见但占用布局空间（保留位置）；3. Collapsed：不可见且不占用布局空间。XAML绑定：<Border Visibility=\\\"{Binding IsShowBorder, Converter={StaticResource BoolToVisibilityConverter}}\\\" />或直接设置：<Border Visibility=\\\"Hidden\\\" />。代码设置：myControl.Visibility = Visibility.Collapsed;。常用转换器：BoolToVisibilityConverter（true→Visible，false→Collapsed）。应用场景：根据配置隐藏按钮，如不显示\\\"邻图显示\\\"按钮时设为Hidden。|C:编程|CT:2025-01-16 08:30:00|UT:2025-01-16 08:30:00"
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
