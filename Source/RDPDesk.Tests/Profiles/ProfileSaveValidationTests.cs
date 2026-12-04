using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Threading;
using System.Xml.Linq;
using Xunit;

namespace RDPDesk.Tests.Profiles;

public class ProfileSaveValidationTests
{
    [Theory]
    [InlineData("ProfileChildWindow.xaml")]
    [InlineData("GroupChildWindow.xaml")]
    public void ValidConfigurationEnablesSave(string view) =>
        AssertSaveState(view, null, false, true);

    [Theory]
    [InlineData("ProfileChildWindow.xaml")]
    [InlineData("GroupChildWindow.xaml")]
    public void InvalidNameStillDisablesSave(string view) =>
        AssertSaveState(view, "TextBoxName", false, false);

    [Theory]
    [InlineData("ProfileChildWindow.xaml", true, false)]
    [InlineData("ProfileChildWindow.xaml", false, true)]
    [InlineData("GroupChildWindow.xaml", true, false)]
    [InlineData("GroupChildWindow.xaml", false, true)]
    public void PortValidationAppliesOnlyWhenOverridden(string view, bool overridden, bool enabled) =>
        AssertSaveState(view, "TextBoxRemoteDesktopPort", overridden, enabled);

    [Theory]
    [InlineData("ProfileChildWindow.xaml")]
    [InlineData("GroupChildWindow.xaml")]
    public void SaveValidationReferencesExistingControls(string view)
    {
        var root = LoadView(view);
        XNamespace x = "http://schemas.microsoft.com/winfx/2006/xaml";
        var names = root.DescendantsAndSelf().Select(e => (string)e.Attribute(x + "Name") ?? (string)e.Attribute("Name"))
            .Where(name => name != null).ToHashSet();
        foreach (var name in ElementNames(SaveStyle(root)))
            Assert.Contains(name, names);
    }

    private static void AssertSaveState(string view, string invalidControl, bool overridePort, bool expected)
    {
        RunOnSta(() =>
        {
            var styleXml = new XElement(SaveStyle(LoadView(view)));
            // Styling is unrelated to validation; load the actual production triggers without the application theme.
            styleXml.Attribute("BasedOn")?.Remove();
            styleXml.SetAttributeValue("xmlns", Presentation.NamespaceName);
            styleXml.SetAttributeValue(XNamespace.Xmlns + "x", "http://schemas.microsoft.com/winfx/2006/xaml");
            var style = (Style)XamlReader.Parse(styleXml.ToString());
            var panel = new StackPanel { DataContext = new ValidationState { RemoteDesktop_OverridePort = overridePort } };
            NameScope.SetNameScope(panel, new NameScope());
            var controls = new Dictionary<string, TextBox>();
            foreach (var name in ElementNames(styleXml))
            {
                var control = new TextBox { Name = name };
                panel.RegisterName(name, control);
                panel.Children.Add(control);
                control.SetBinding(TextBox.TextProperty, new Binding(nameof(ValidationState.Text)) { Mode = BindingMode.OneWay });
                controls.Add(name, control);
            }
            var save = new Button { Style = style };
            panel.Children.Add(save);
            panel.Measure(new Size(800, 600));
            panel.Arrange(new Rect(0, 0, 800, 600));
            panel.UpdateLayout();
            FlushBindings();
            Assert.DoesNotContain(controls.Values, control => Validation.GetHasError(control));
            if (invalidControl != null)
            {
                var expression = controls[invalidControl].GetBindingExpression(TextBox.TextProperty);
                Validation.MarkInvalid(expression, new ValidationError(new ExceptionValidationRule(), expression, "Invalid input", null));
                FlushBindings();
                Assert.True(Validation.GetHasError(controls[invalidControl]));
            }
            Assert.Equal(expected, save.IsEnabled);
        });
    }

    private static readonly XNamespace Presentation = "http://schemas.microsoft.com/winfx/2006/xaml/presentation";
    private static XElement LoadView(string view) =>
        XDocument.Load(Path.Combine(AppContext.BaseDirectory, "Fixtures", view)).Root;

    private static XElement SaveStyle(XElement root) => root.Descendants(Presentation + "Button")
        .Single(e => (string)e.Attribute("Command") == "{Binding SaveCommand}")
        .Element(Presentation + "Button.Style").Element(Presentation + "Style");

    private static IEnumerable<string> ElementNames(XElement element) =>
        Regex.Matches(element.ToString(), @"ElementName\s*=\s*(\w+)").Select(m => m.Groups[1].Value).Distinct();

    private static void FlushBindings() => Dispatcher.CurrentDispatcher.Invoke(DispatcherPriority.ContextIdle, new Action(() => { }));

    private static void RunOnSta(Action action)
    {
        Exception failure = null;
        var thread = new Thread(() =>
        {
            try { action(); }
            catch (Exception ex) { failure = ex; }
            finally { Dispatcher.CurrentDispatcher.InvokeShutdown(); }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (failure != null)
            ExceptionDispatchInfo.Capture(failure).Throw();
    }

    public sealed class ValidationState
    {
        public string Text => "Valid";
        public bool NameIsValid => true;
        public bool RemoteDesktop_Enabled => true;
        public bool RemoteDesktop_InheritHost => true;
        public bool RemoteDesktop_OverridePort { get; init; }
        public bool RemoteDesktop_OverrideGatewayServer => false;
        public bool RemoteDesktop_EnableGatewayServer => false;
        public string RemoteDesktop_GatewayServerLogonMethod => "Userpass";
        public bool RemoteDesktop_UseGatewayServerCredentials => false;
        public bool RemoteDesktop_IsGatewayServerPasswordEmpty => false;
        public CredentialsState RemoteDesktop_Credentials { get; } = new();
    }

    public sealed class CredentialsState
    {
        public bool HasError => false;
    }
}
