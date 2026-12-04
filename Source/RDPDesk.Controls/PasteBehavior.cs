using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using RDPDesk.Utilities;

namespace RDPDesk.Controls;

/// <summary>Normalizes a pasted URL to a single remote host without changing the clipboard.</summary>
public static class PasteBehavior
{
    public static readonly DependencyProperty ConvertUrlsToHostsProperty =
        DependencyProperty.RegisterAttached(
            "ConvertUrlsToHosts",
            typeof(bool),
            typeof(PasteBehavior),
            new PropertyMetadata(false, OnChanged));

    public static void SetConvertUrlsToHosts(UIElement element, bool value) =>
        element.SetValue(ConvertUrlsToHostsProperty, value);

    public static bool GetConvertUrlsToHosts(UIElement element) =>
        (bool)element.GetValue(ConvertUrlsToHostsProperty);

    private static void OnChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        // The pasting event bubbles from the editable text box inside the ComboBox template.
        if (d is not (ComboBox or TextBox))
            return;

        // Register the handler once.
        DataObject.RemovePastingHandler(d, OnPasting);

        if (GetConvertUrlsToHosts((UIElement)d))
            DataObject.AddPastingHandler(d, OnPasting);
    }

    private static void OnPasting(object sender, DataObjectPastingEventArgs e)
    {
        if (sender is not UIElement element)
            return;

        string text;

        try
        {
            text = e.SourceDataObject.GetData(DataFormats.UnicodeText, true) as string;
        }
        catch (ExternalException)
        {
            // Clipboard is locked by another process or its data can't be read (COMException) - default paste.
            return;
        }

        if (text == null)
            return;

        var converted = text;

        // Normalize only one URL. Host validation still rejects lists and subnets.
        if (GetConvertUrlsToHosts(element))
            converted = InputConverter.TryGetHostFromUrl(converted, out var host) ? host : converted;

        if (converted == text)
            return;

        // The default paste inserts the converted text instead.
        e.DataObject = new DataObject(DataFormats.UnicodeText, converted);
        e.FormatToApply = DataFormats.UnicodeText;
    }
}
