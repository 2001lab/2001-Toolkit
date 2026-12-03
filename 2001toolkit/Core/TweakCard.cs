using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;

namespace _2001toolkit.Core;

public static class TweakCard
{
    public static Brush B(string hex) => (Brush)new BrushConverter().ConvertFromString(hex)!;

    static readonly ControlTemplate Tpl = (ControlTemplate)XamlReader.Parse(
        "<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' " +
        "xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='Button'>" +
        "<Border x:Name='bd' Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' " +
        "BorderThickness='{TemplateBinding BorderThickness}' CornerRadius='6' Padding='{TemplateBinding Padding}'>" +
        "<ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/></Border>" +
        "<ControlTemplate.Triggers><Trigger Property='IsMouseOver' Value='True'>" +
        "<Setter TargetName='bd' Property='Opacity' Value='0.8'/></Trigger></ControlTemplate.Triggers>" +
        "</ControlTemplate>");

    public static void Style(Button b, bool primary)
    {
        b.Foreground = B(primary ? "#151515" : "#CFCFCF");
        b.Background = B(primary ? "#DCDCDC" : "#2A2A2A");
        b.BorderBrush = B(primary ? "#DCDCDC" : "#444444");
    }

    public static Button Btn(string text, bool primary)
    {
        var b = new Button
        {
            Content = text,
            Padding = new Thickness(14, 6, 14, 6),
            Margin = new Thickness(0, 0, 8, 8),
            BorderThickness = new Thickness(1),
            Cursor = Cursors.Hand,
            Template = Tpl
        };
        Style(b, primary);
        return b;
    }

    public static Border Card(UIElement child, Thickness margin) => new Border
    {
        Background = B("#1F1F1F"),
        BorderBrush = B("#2E2E2E"),
        BorderThickness = new Thickness(1),
        CornerRadius = new CornerRadius(10),
        Padding = new Thickness(18),
        Margin = margin,
        Child = child
    };

    public static UIElement Create(Tweak t)
    {
        var title = new TextBlock
        {
            Text = t.Name,
            FontSize = 15,
            FontWeight = FontWeights.SemiBold,
            TextWrapping = TextWrapping.Wrap,
            Foreground = B("#F0F0F0")
        };

        var badgeText = new TextBlock { FontSize = 11 };
        var badge = new Border
        {
            CornerRadius = new CornerRadius(5),
            BorderThickness = new Thickness(1),
            Padding = new Thickness(8, 2, 8, 2),
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(10, 0, 0, 0),
            Child = badgeText
        };

        var desc = new TextBlock
        {
            Text = t.Description,
            TextWrapping = TextWrapping.Wrap,
            Foreground = B("#9A9A9A"),
            Margin = new Thickness(0, 8, 0, 10)
        };

        var buttons = new WrapPanel();
        var choiceButtons = new List<(Button b, int v)>();

        void Refresh()
        {
            bool on;
            string label;
            if (t is ChoiceTweak c)
            {
                int cur = c.Current();
                label = ChoiceTweak.LabelOf(cur);
                on = cur == 4;
                foreach (var (btn, v) in choiceButtons) Style(btn, v == cur);
            }
            else
            {
                on = t.IsApplied();
                label = on ? "Applied" : "Default";
            }
            badgeText.Text = label;
            badgeText.Foreground = B(on ? "#F0F0F0" : "#808080");
            badge.Background = B(on ? "#3A3A3A" : "#232323");
            badge.BorderBrush = B(on ? "#5A5A5A" : "#333333");
        }

        void Run(Action action)
        {
            try { action(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error"); }
            Refresh();
        }

        Button Add(string text, bool primary, Action action)
        {
            var b = Btn(text, primary);
            b.Click += (_, _) => Run(action);
            buttons.Children.Add(b);
            return b;
        }

        if (t is ChoiceTweak ct)
        {
            foreach (var o in ChoiceTweak.Options)
            {
                int v = o.Value;
                var b = Add(o.Label, false, () => ct.Select(v));
                choiceButtons.Add((b, v));
            }
        }
        else
        {
            Add("Apply", true, t.Apply);
        }
        Add("Restore Default", false, t.Revert);
        Refresh();

        var header = new Grid();
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(badge, 1);
        header.Children.Add(title);
        header.Children.Add(badge);

        var panel = new StackPanel();
        panel.Children.Add(header);
        panel.Children.Add(desc);
        if (!string.IsNullOrEmpty(t.Note))
        {
            panel.Children.Add(new TextBlock
            {
                Text = "Note: " + t.Note,
                TextWrapping = TextWrapping.Wrap,
                Foreground = B("#C9C9C9"),
                FontStyle = FontStyles.Italic,
                Margin = new Thickness(0, 0, 0, 10)
            });
        }
        panel.Children.Add(buttons);

        return Card(panel, new Thickness(0, 0, 14, 14));
    }
}