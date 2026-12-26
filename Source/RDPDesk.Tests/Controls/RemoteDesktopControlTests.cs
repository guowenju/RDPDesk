using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms.Integration;
using System.Windows.Interop;
using System.Windows.Threading;
using RDPDesk.Controls;
using RDPDesk.Models.RemoteDesktop;
using RDPDesk.Settings;
using Xunit;

namespace RDPDesk.Tests.Controls;

/// <summary>
/// 在独立的 STA 线程上创建真实标签，不显示窗口，也不触发会发起远程连接的 Loaded 事件。
/// </summary>
[Collection("Dialog airspace")]
public class RemoteDesktopControlTests(RemoteDesktopControlTests.TestDispatcher ui)
    : IClassFixture<RemoteDesktopControlTests.TestDispatcher>
{
    /// <summary>
    /// 连续创建并关闭标签。临时移出视图应保留客户端，永久关闭才释放，重复关闭不重复计数。
    /// </summary>
    [Fact]
    public void ClosingTabsDisposesEachHostedClientOnce() => ui.Dispatcher.Invoke(() =>
    {
        // 只注册键盘输入站点，模拟 Dragablz 在移除视图之前调用 CloseTab 的时序。
        using var source = new HwndSource(new HwndSourceParameters(nameof(RemoteDesktopControlTests)) { WindowStyle = 0 });
        var initialCount = ConfigurationManager.Current.RemoteDesktopTabCount;
        for (var i = 0; i < 10; i++)
        {
            var tab = new RemoteDesktopControl(Guid.NewGuid(), new RemoteDesktopSessionInfo());
            var host = Assert.IsType<WindowsFormsHost>(tab.FindName("RdpHost"));
            var client = host.Child;
            ((IKeyboardInputSink)source).RegisterKeyboardInputSink(host);
            Assert.Equal(initialCount + 1, ConfigurationManager.Current.RemoteDesktopTabCount);

            tab.RaiseEvent(new RoutedEventArgs(FrameworkElement.UnloadedEvent));
            Assert.False(client.IsDisposed);
            Assert.Contains(host, source.ChildKeyboardInputSinks);

            tab.CloseTab();
            Assert.True(client.IsDisposed);
            Assert.DoesNotContain(host, source.ChildKeyboardInputSinks);
            tab.CloseTab();
            Assert.Equal(initialCount, ConfigurationManager.Current.RemoteDesktopTabCount);
        }
    });

    /// <summary>
    /// 模拟连接时关闭。未激活的 ActiveX 会拒绝断开，仍须释放宿主并拦截迟到的重连命令。
    /// </summary>
    [Fact]
    public void ClosingWhileConnectingReleasesClientAndPreventsReconnect() => ui.Dispatcher.Invoke(() =>
    {
        var initialCount = ConfigurationManager.Current.RemoteDesktopTabCount;
        var tab = new RemoteDesktopControl(Guid.NewGuid(), new RemoteDesktopSessionInfo()) { IsConnecting = true };
        var client = Assert.IsType<WindowsFormsHost>(tab.FindName("RdpHost")).Child;

        tab.CloseTab();
        tab.ReconnectCommand.Execute(null);

        Assert.True(client.IsDisposed);
        Assert.False(tab.IsConnecting);
        Assert.False(tab.IsConnected);
        Assert.Equal(initialCount, ConfigurationManager.Current.RemoteDesktopTabCount);
    });

    /// <summary>
    /// 在布局等待期间关闭标签，确认延迟任务返回后不会修改宿主尺寸。
    /// </summary>
    [Fact]
    public Task ClosingTabStopsPendingDisplayUpdate() => ui.Dispatcher.InvokeAsync(async () =>
    {
        var session = new RemoteDesktopSessionInfo { DesktopWidth = 1280, DesktopHeight = 720 };
        var tab = new RemoteDesktopControl(Guid.NewGuid(), session) { IsConnected = true };
        var client = Assert.IsType<WindowsFormsHost>(tab.FindName("RdpHost")).Child;
        var resize = tab.AdjustScreenAsync(force: true);
        Assert.False(resize.IsCompleted);
        tab.CloseTab();
        await resize;

        Assert.True(client.IsDisposed);
        Assert.False(tab.IsConnected);
        Assert.Equal(0, tab.WindowsFormsHostMaxWidth);
        Assert.Equal(0, tab.WindowsFormsHostMaxHeight);
    }).Task.Unwrap();

    /// <summary>
    /// 多个测试共用一个空的 WPF 应用提供静态样式和消息循环，不加载主窗口或用户配置。
    /// </summary>
    public sealed class TestDispatcher : IDisposable
    {
        private readonly Thread _thread;
        public Dispatcher Dispatcher { get; }

        /// <summary>
        /// 在控件所属的线程上准备资源，让异步布局操作也能回到该线程。
        /// </summary>
        public TestDispatcher()
        {
            var ready = new TaskCompletionSource<Dispatcher>(TaskCreationOptions.RunContinuationsAsynchronously);
            _thread = new Thread(() =>
            {
                Application application;
                try
                {
                    application = new Application();
                    foreach (var key in new[] { "HeaderTextBlock", "ProgressRingLarge", "DefaultButton", "MessageTextBlock" })
                        application.Resources[key] = new Style();
                }
                catch (Exception ex)
                {
                    ready.SetException(ex);
                    return;
                }

                ready.SetResult(application.Dispatcher);
                application.Run();
            }) { IsBackground = true };
            _thread.SetApartmentState(ApartmentState.STA);
            _thread.Start();
            Dispatcher = ready.Task.GetAwaiter().GetResult();
        }

        /// <summary>
        /// 关闭测试用消息循环，避免 STA 线程影响后续测试。
        /// </summary>
        public void Dispose()
        {
            Dispatcher.Invoke(() => Application.Current.Shutdown());
            _thread.Join();
        }
    }
}
